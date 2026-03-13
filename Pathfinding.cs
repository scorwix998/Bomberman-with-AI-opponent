using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemy;
    [SerializeField] public Grid grid;
    [SerializeField] private Transform player;

    [Header("Settings")]
    [SerializeField] public float speed = 1000f;
    [SerializeField] private int minEscapePathLengthForBomb = 3;

    private Rigidbody2D enemyRb;
    private bool gameStarted = false;

    public enum EnemyState
    {
        EscapeDanger,
        CollectPickup,
        BreakDestructible,
        ChasePlayer,
        Idle,
        Waiting
    }

    public EnemyState currentState;
    private EnemyState lastLoggedState;

    private List<Node> currentPath = new List<Node>();
    private Node targetNode;

    public List<Node> dangerousNodes = new List<Node>();
    public List<Node> itemNodes = new List<Node>();
    public List<Node> breakableNodes = new List<Node>();

    private Coroutine waitForClearCoroutine = null;

    [System.Serializable]
    public class PendingBomb
    {
        public Vector2 position;
        public int explosionRadius;
        public List<Node> predictedNodes = new List<Node>();
        public bool exploded;
    }

    private readonly List<PendingBomb> pendingBombs = new List<PendingBomb>();

    public IEnumerable<PendingBomb> GetPendingBombs()
    {
        return pendingBombs;
    }

    public PendingBomb RegisterPendingBomb(Vector2 position, int explosionRadius)
    {
        PendingBomb bomb = new PendingBomb
        {
            position = new Vector2(Mathf.Round(position.x), Mathf.Round(position.y)),
            explosionRadius = explosionRadius,
            exploded = false
        };

        bomb.predictedNodes = ComputeExplosionNodes(bomb.position, bomb.explosionRadius);
        ApplyDangerDelta(bomb.predictedNodes, +1);
        pendingBombs.Add(bomb);
        SyncDangerousNodesList();
        return bomb;
    }

    public void MarkPendingBombExploded(PendingBomb bomb)
    {
        if (bomb == null) return;
        bomb.exploded = true;
    }

    public void UnregisterPendingBomb(PendingBomb bomb)
    {
        if (bomb == null) return;

        ApplyDangerDelta(bomb.predictedNodes, -1);
        pendingBombs.Remove(bomb);
        SyncDangerousNodesList();
    }

    public void RefreshPendingBombDanger()
    {
        foreach (PendingBomb bomb in pendingBombs)
        {
            if (bomb == null || bomb.exploded)
                continue;

            ApplyDangerDelta(bomb.predictedNodes, -1);
            bomb.predictedNodes = ComputeExplosionNodes(bomb.position, bomb.explosionRadius);
            ApplyDangerDelta(bomb.predictedNodes, +1);
        }

        SyncDangerousNodesList();
    }

    private void ApplyDangerDelta(List<Node> nodes, int delta)
    {
        if (nodes == null) return;

        foreach (Node node in nodes)
        {
            if (node == null) continue;
            node.dangerCount = Mathf.Max(0, node.dangerCount + delta);
        }
    }

    private void SyncDangerousNodesList()
    {
        dangerousNodes.Clear();
        foreach (Node node in grid.nodeArray)
        {
            if (node != null && node.IsDangerous)
                dangerousNodes.Add(node);
        }
    }

    private List<Node> ComputeExplosionNodes(Vector2 position, int explosionRadius)
    {
        List<Node> nodes = new List<Node>();

        Node center = GetNodeAtPosition(position);
        if (center != null)
            nodes.Add(center);

        AddExplosionDirection(position, Vector2.up, explosionRadius, nodes);
        AddExplosionDirection(position, Vector2.down, explosionRadius, nodes);
        AddExplosionDirection(position, Vector2.left, explosionRadius, nodes);
        AddExplosionDirection(position, Vector2.right, explosionRadius, nodes);

        return nodes;
    }

    private void AddExplosionDirection(Vector2 position, Vector2 direction, int explosionRadius, List<Node> nodes)
    {
        for (int i = 1; i <= explosionRadius; i++)
        {
            Vector2 checkPos = position + direction * i;
            Node node = GetNodeAtPosition(checkPos);

            if (node == null)
                break;

            if (node.destructible)
            {
                if (!nodes.Contains(node))
                    nodes.Add(node);
                break;
            }

            if (!node.walkable)
                break;

            if (!nodes.Contains(node))
                nodes.Add(node);

            if (node.hasBomb)
                break;
        }
    }

    private Node GetNodeAtPosition(Vector2 position)
    {
        int x = Mathf.RoundToInt(position.x);
        int y = Mathf.RoundToInt(position.y);

        if (x < 0 || y < 0 || x >= grid.nodeArray.GetLength(0) || y >= grid.nodeArray.GetLength(1))
            return null;

        return grid.nodeArray[x, y];
    }

    void Start()
    {
        enemyRb = enemy.GetComponent<Rigidbody2D>();
        if (enemyRb == null)
        {
            enemyRb = GetComponent<Rigidbody2D>();
            Debug.LogError("[INIT] Enemy Rigidbody2D is missing!");
        }

        StartCoroutine(DelayedStart());
    }

    void FixedUpdate()
    {
        if (!gameStarted) return;

        if (currentState != lastLoggedState)
        {
            Debug.Log($"[STATE] Enemy state: {currentState}");
            lastLoggedState = currentState;
        }

        if (currentState == EnemyState.Waiting)
        {
            enemyRb.velocity = Vector2.zero;
            return;
        }

        if (IsEnemyInDanger())
        {
            if (currentState != EnemyState.EscapeDanger)
            {
                PlanEscape();
            }
            FollowPath();
            return;
        }

        if (currentPath != null && currentPath.Count > 0)
        {
            FollowPath();
            return;
        }

        EnemyBombController bombController = enemy.GetComponent<EnemyBombController>();
        if (currentState != EnemyState.Waiting &&
            (bombController == null || !bombController.isPlacingBomb))
        {
            DecideNextAction();
        }
    }

    private void DecideNextAction()
    {
        if (HasPickupsInRange(6))
        {
            PlanPathToClosestPickup();
            return;
        }

        EnemyBombController bombController = enemy.GetComponent<EnemyBombController>();

        if (bombController != null && IsPlayerInBombRange() && bombController.bombsRemaining > 0)
        {
            if (CanPlaceBombWithSafeEscapePath())
            {
                StartCoroutine(bombController.PlaceBomb());
                PlanEscape();
                return;
            }
        }

        if (bombController != null && bombController.bombsRemaining > 0)
        {
            if (IsAdjacentToDestructible())
            {
                if (CanPlaceBombWithSafeEscapePath())
                {
                    StartCoroutine(bombController.PlaceBomb());
                    PlanEscape();
                    return;
                }

                currentState = EnemyState.Idle;
                enemyRb.velocity = Vector2.zero;
                return;
            }

            PlanPathToClosestDestructible();
            return;
        }

        if (IsNodeReachable(grid.nodeArray[Mathf.RoundToInt(player.position.x), Mathf.RoundToInt(player.position.y)]))
        {
            PlanPathToPlayer();
            return;
        }

        currentState = EnemyState.Idle;
        enemyRb.velocity = Vector2.zero;
    }

    private bool CanPlaceBombWithSafeEscapePath()
    {
        Node start = CurrentNode();
        EnemyBombController bombController = enemy.GetComponent<EnemyBombController>();
        if (start == null || bombController == null)
            return false;

        HashSet<Node> predictedDanger = new HashSet<Node>(ComputeExplosionNodes(start.position, bombController.explosionRadius));

        List<Node> candidateSafeNodes = GetAllWalkableNodes()
            .Where(n => n != null &&
                        n != start &&
                        !n.hasBomb &&
                        !predictedDanger.Contains(n) &&
                        !n.IsDangerous)
            .ToList();

        foreach (Node safeNode in candidateSafeNodes)
        {
            List<Node> path = AStar(start, safeNode);
            if (path == null || path.Count < minEscapePathLengthForBomb)
                continue;

            bool pathHasCurrentDanger = path.Any(n => n != null && n.IsDangerous);
            if (pathHasCurrentDanger)
                continue;

            return true;
        }

        return false;
    }

    private void PlanEscape()
    {
        currentState = EnemyState.EscapeDanger;

        Node startNode = CurrentNode();

        if (!IsEnemyInDanger() && IsNodeSafe(startNode))
        {
            currentPath.Clear();
            enemyRb.velocity = Vector2.zero;
            return;
        }

        List<Node> safeNodes = GetAllWalkableNodes().Where(IsNodeSafe).ToList();

        if (safeNodes.Count == 0)
        {
            safeNodes = GetAllWalkableNodes().Where(n => n.walkable).ToList();
        }

        Node bestNode = FindClosestNodeByPath(startNode, safeNodes);

        if (bestNode == null)
        {
            StartWaitingForClear();
            return;
        }

        BuildPath(startNode, bestNode);
    }

    private void FollowPath()
    {
        if (currentPath == null || currentPath.Count == 0)
        {
            enemyRb.velocity = Vector2.zero;

            if (currentState == EnemyState.EscapeDanger)
            {
                if (!IsEnemyInDanger())
                {
                    currentState = EnemyState.Idle;
                    DecideNextAction();
                    return;
                }
            }

            currentState = EnemyState.Idle;
            return;
        }

        if (currentState == EnemyState.EscapeDanger && currentPath.Count > 0)
        {
            Node endNode = currentPath[currentPath.Count - 1];

            if (endNode.IsDangerous)
            {
                PlanEscape();
                return;
            }
        }

        Node next = currentPath[0];
        Vector2 dir = ((Vector2)next.position - (Vector2)enemy.transform.position).normalized;
        enemyRb.velocity = dir * speed * Time.deltaTime;

        if (Vector2.Distance(enemy.transform.position, next.position) < 0.1f)
        {
            currentPath.RemoveAt(0);
        }
    }

    private void PlanPathToPlayer()
    {
        currentState = EnemyState.ChasePlayer;
        Node start = CurrentNode();
        Node target = grid.nodeArray[Mathf.RoundToInt(player.position.x), Mathf.RoundToInt(player.position.y)];
        BuildPath(start, target);
    }

    private void PlanPathToClosestPickup()
    {
        currentState = EnemyState.CollectPickup;

        itemNodes.RemoveAll(n => n == null || !n.hasItem);
        Node start = CurrentNode();

        List<Node> pickups = itemNodes
            .Where(p => GetLogicalDistance(start, p) <= 6)
            .ToList();

        if (pickups.Count == 0)
        {
            PlanPathToClosestDestructible();
            return;
        }

        Node chosenPickup = null;
        List<Node> safePath = null;
        int shortestPathLen = int.MaxValue;

        foreach (Node p in pickups)
        {
            List<Node> candidatePath = AStar(start, p);
            if (candidatePath == null || candidatePath.Count == 0)
                continue;

            if (candidatePath.Any(n => n.IsDangerous))
                continue;

            if (candidatePath.Count < shortestPathLen)
            {
                shortestPathLen = candidatePath.Count;
                chosenPickup = p;
                safePath = candidatePath;
            }
        }

        if (chosenPickup == null)
        {
            PlanPathToClosestDestructible();
            return;
        }

        currentPath = safePath;
    }

    private void PlanPathToClosestDestructible()
    {
        currentState = EnemyState.BreakDestructible;
        Node start = CurrentNode();

        List<Node> destructibles = GetAllDestructibleNodes().Where(n => !n.IsDangerous).ToList();
        if (destructibles.Count == 0)
            return;

        Node closestWalkable = null;
        float bestDistance = float.MaxValue;

        foreach (Node d in destructibles)
        {
            foreach (Node n in grid.GetNeighbours(d))
            {
                if (n.walkable && !n.IsDangerous)
                {
                    float dist = GetDistance(start, n);
                    if (dist < bestDistance)
                    {
                        bestDistance = dist;
                        closestWalkable = n;
                    }
                }
            }
        }

        if (IsAdjacentToDestructible())
            return;

        if (closestWalkable == null)
            return;

        BuildPath(start, closestWalkable);
    }

    private int GetLogicalDistance(Node a, Node b)
    {
        int dx = Mathf.Abs((int)a.position.x - (int)b.position.x);
        int dy = Mathf.Abs((int)a.position.y - (int)b.position.y);
        return dx + dy;
    }

    private void BuildPath(Node start, Node target)
    {
        StopWaitingForClear();
        currentPath = AStar(start, target);

        if (currentPath == null || currentPath.Count == 0)
        {
            StartWaitingForClear();
        }
    }

    private List<Node> AStar(Node start, Node target)
    {
        List<Node> openSet = new List<Node> { start };
        HashSet<Node> closedSet = new HashSet<Node>();

        foreach (Node node in grid.nodeArray)
        {
            if (node == null) continue;
            node.GCost = int.MaxValue;
            node.HCost = 0;
            node.parent = null;
        }

        start.GCost = 0;
        start.HCost = GetDistance(start, target);
        start.parent = null;

        while (openSet.Count > 0)
        {
            Node current = openSet.OrderBy(n => n.FCost).First();
            openSet.Remove(current);
            closedSet.Add(current);

            if (current == target)
                return RetracePath(start, current);

            foreach (Node neighbour in grid.GetNeighbours(current))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                if (currentState != EnemyState.EscapeDanger && neighbour.IsDangerous)
                    continue;

                int newCost = current.GCost + GetDistance(current, neighbour);

                if (newCost < neighbour.GCost || !openSet.Contains(neighbour))
                {
                    neighbour.GCost = newCost;
                    neighbour.HCost = GetDistance(neighbour, target);
                    neighbour.parent = current;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }

        return null;
    }

    private List<Node> RetracePath(Node start, Node end)
    {
        List<Node> path = new List<Node>();
        Node current = end;

        while (current != start)
        {
            path.Add(current);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }

    private void StartWaitingForClear()
    {
        if (waitForClearCoroutine != null) return;

        currentState = EnemyState.Waiting;

        if (currentPath != null && currentPath.Count > 0)
            currentPath.Clear();

        enemyRb.velocity = Vector2.zero;
        waitForClearCoroutine = StartCoroutine(WaitForClearRoutine());
    }

    private void StopWaitingForClear()
    {
        if (waitForClearCoroutine != null)
        {
            StopCoroutine(waitForClearCoroutine);
            waitForClearCoroutine = null;
        }
    }

    private IEnumerator WaitForClearRoutine()
    {
        while (true)
        {
            if (!gameStarted) yield break;

            Node start = CurrentNode();
            List<Node> safeNodes = GetAllWalkableNodes().Where(IsNodeSafe).ToList();

            if (safeNodes.Count > 0)
            {
                Node best = FindClosestNodeByPath(start, safeNodes);
                if (best != null)
                {
                    StopWaitingForClear();
                    currentState = EnemyState.Idle;
                    yield break;
                }
            }

            yield return new WaitForSeconds(0.25f);
        }
    }

    public bool IsNodeReachable(Node target)
    {
        return AStar(CurrentNode(), target) != null;
    }

    private Node CurrentNode()
    {
        return grid.nodeArray[Mathf.RoundToInt(enemy.transform.position.x), Mathf.RoundToInt(enemy.transform.position.y)];
    }

    private bool IsEnemyInDanger()
    {
        Node node = CurrentNode();
        return node.IsDangerous || NodeHasBomb(node);
    }

    private bool NodeHasBomb(Node node)
    {
        return node.hasBomb;
    }

    private bool IsNodeSafe(Node node)
    {
        return node.walkable && !node.IsDangerous;
    }

    private bool HasPickupsInRange(int range)
    {
        itemNodes.RemoveAll(n => n == null || !n.hasItem);
        if (itemNodes.Count == 0)
            return false;

        Node start = CurrentNode();

        return itemNodes.Any(p =>
            GetLogicalDistance(start, p) <= range &&
            !p.IsDangerous &&
            !NodeHasBomb(p)
        );
    }

    private bool IsPlayerInBombRange()
    {
        Vector2 enemyPos = enemy.transform.position;
        Vector2 playerPos = player.position;
        int radius = enemy.GetComponent<EnemyBombController>().explosionRadius;

        bool aligned = Mathf.Round(enemyPos.x) == Mathf.Round(playerPos.x) || Mathf.Round(enemyPos.y) == Mathf.Round(playerPos.y);
        bool inRange = Vector2.Distance(enemyPos, playerPos) <= radius;
        return aligned && inRange;
    }

    private bool IsAdjacentToDestructible()
    {
        Node node = CurrentNode();
        return grid.GetNeighbours(node).Any(n => n.destructible);
    }

    private int GetDistance(Node a, Node b)
    {
        int dx = Mathf.Abs((int)a.position.x - (int)b.position.x);
        int dy = Mathf.Abs((int)a.position.y - (int)b.position.y);
        return 10 * (dx + dy);
    }

    public List<Node> GetAllWalkableNodes()
    {
        return grid.nodeArray.Cast<Node>().Where(n => n.walkable).ToList();
    }

    public List<Node> GetAllDestructibleNodes()
    {
        breakableNodes.Clear();
        foreach (Node n in grid.nodeArray)
        {
            if (n.destructible) breakableNodes.Add(n);
        }
        return breakableNodes;
    }

    private Node FindClosestNodeByPath(Node start, List<Node> targets)
    {
        Node best = null;
        int shortest = int.MaxValue;

        foreach (Node t in targets)
        {
            int length = CalculatePathLength(start, t);
            if (length < shortest && length > 0)
            {
                shortest = length;
                best = t;
            }
        }

        return best;
    }

    private int CalculatePathLength(Node start, Node target)
    {
        List<Node> path = AStar(start, target);
        return path?.Count ?? int.MaxValue;
    }

    private IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(1f);
        gameStarted = true;
        currentState = EnemyState.BreakDestructible;
        PlanPathToClosestDestructible();
    }
}