using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Grid : MonoBehaviour
{
    private static int gridSizeX = 13;
    private static int gridSizeY = 11;

    public Node[,] nodeArray = new Node[gridSizeX, gridSizeY];
    public List<Node> path;
    public List<Node> bombList = new List<Node>();
    Node node;

    [SerializeField] private Pathfinding pathfinding;

    public List<Node> explosionNodes = new List<Node>();

    void Awake()
    {
        FillGrid();
    }

    void FillGrid()
    {
        // Column 1
        node = new Node(0, 0, true, false); nodeArray[0, 0] = node;
        node = new Node(0, 1, true, false); nodeArray[0, 1] = node;
        node = new Node(0, 2, true, false); nodeArray[0, 2] = node;
        node = new Node(0, 3, false, true); nodeArray[0, 3] = node;
        node = new Node(0, 4, false, true); nodeArray[0, 4] = node;
        node = new Node(0, 5, true, false); nodeArray[0, 5] = node;
        node = new Node(0, 6, false, true); nodeArray[0, 6] = node;
        node = new Node(0, 7, false, true); nodeArray[0, 7] = node;
        node = new Node(0, 8, true, false); nodeArray[0, 8] = node;
        node = new Node(0, 9, true, false); nodeArray[0, 9] = node;
        node = new Node(0, 10, true, false); nodeArray[0, 10] = node;

        // Column 2
        node = new Node(1, 0, true, false); nodeArray[1, 0] = node;
        node = new Node(1, 1, false, false); nodeArray[1, 1] = node;
        node = new Node(1, 2, false, true); nodeArray[1, 2] = node;
        node = new Node(1, 3, false, false); nodeArray[1, 3] = node;
        node = new Node(1, 4, false, true); nodeArray[1, 4] = node;
        node = new Node(1, 5, false, false); nodeArray[1, 5] = node;
        node = new Node(1, 6, false, true); nodeArray[1, 6] = node;
        node = new Node(1, 7, false, false); nodeArray[1, 7] = node;
        node = new Node(1, 8, false, true); nodeArray[1, 8] = node;
        node = new Node(1, 9, false, false); nodeArray[1, 9] = node;
        node = new Node(1, 10, true, false); nodeArray[1, 10] = node;

        // Column 3
        node = new Node(2, 0, true, false); nodeArray[2, 0] = node;
        node = new Node(2, 1, false, true); nodeArray[2, 1] = node;
        node = new Node(2, 2, false, true); nodeArray[2, 2] = node;
        node = new Node(2, 3, false, true); nodeArray[2, 3] = node;
        node = new Node(2, 4, false, true); nodeArray[2, 4] = node;
        node = new Node(2, 5, false, true); nodeArray[2, 5] = node;
        node = new Node(2, 6, false, true); nodeArray[2, 6] = node;
        node = new Node(2, 7, false, true); nodeArray[2, 7] = node;
        node = new Node(2, 8, false, true); nodeArray[2, 8] = node;
        node = new Node(2, 9, false, true); nodeArray[2, 9] = node;
        node = new Node(2, 10, true, false); nodeArray[2, 10] = node;

        // Column 4
        node = new Node(3, 0, false, true); nodeArray[3, 0] = node;
        node = new Node(3, 1, false, false); nodeArray[3, 1] = node;
        node = new Node(3, 2, false, true); nodeArray[3, 2] = node;
        node = new Node(3, 3, false, false); nodeArray[3, 3] = node;
        node = new Node(3, 4, false, true); nodeArray[3, 4] = node;
        node = new Node(3, 5, false, false); nodeArray[3, 5] = node;
        node = new Node(3, 6, false, true); nodeArray[3, 6] = node;
        node = new Node(3, 7, false, false); nodeArray[3, 7] = node;
        node = new Node(3, 8, false, true); nodeArray[3, 8] = node;
        node = new Node(3, 9, false, false); nodeArray[3, 9] = node;
        node = new Node(3, 10, false, true); nodeArray[3, 10] = node;

        // Column 5
        node = new Node(4, 0, false, true); nodeArray[4, 0] = node;
        node = new Node(4, 1, false, true); nodeArray[4, 1] = node;
        node = new Node(4, 2, false, true); nodeArray[4, 2] = node;
        node = new Node(4, 3, false, true); nodeArray[4, 3] = node;
        node = new Node(4, 4, false, true); nodeArray[4, 4] = node;
        node = new Node(4, 5, true, false); nodeArray[4, 5] = node;
        node = new Node(4, 6, false, true); nodeArray[4, 6] = node;
        node = new Node(4, 7, false, true); nodeArray[4, 7] = node;
        node = new Node(4, 8, false, true); nodeArray[4, 8] = node;
        node = new Node(4, 9, false, true); nodeArray[4, 9] = node;
        node = new Node(4, 10, true, false); nodeArray[4, 10] = node;

        // Column 6
        node = new Node(5, 0, true, false); nodeArray[5, 0] = node;
        node = new Node(5, 1, false, false); nodeArray[5, 1] = node;
        node = new Node(5, 2, false, true); nodeArray[5, 2] = node;
        node = new Node(5, 3, false, false); nodeArray[5, 3] = node;
        node = new Node(5, 4, false, true); nodeArray[5, 4] = node;
        node = new Node(5, 5, false, false); nodeArray[5, 5] = node;
        node = new Node(5, 6, false, true); nodeArray[5, 6] = node;
        node = new Node(5, 7, false, false); nodeArray[5, 7] = node;
        node = new Node(5, 8, false, true); nodeArray[5, 8] = node;
        node = new Node(5, 9, false, false); nodeArray[5, 9] = node;
        node = new Node(5, 10, false, true); nodeArray[5, 10] = node;

        // Column 7
        node = new Node(6, 0, false, true); nodeArray[6, 0] = node;
        node = new Node(6, 1, false, true); nodeArray[6, 1] = node;
        node = new Node(6, 2, false, true); nodeArray[6, 2] = node;
        node = new Node(6, 3, false, true); nodeArray[6, 3] = node;
        node = new Node(6, 4, false, true); nodeArray[6, 4] = node;
        node = new Node(6, 5, false, true); nodeArray[6, 5] = node;
        node = new Node(6, 6, false, true); nodeArray[6, 6] = node;
        node = new Node(6, 7, false, true); nodeArray[6, 7] = node;
        node = new Node(6, 8, false, true); nodeArray[6, 8] = node;
        node = new Node(6, 9, false, true); nodeArray[6, 9] = node;
        node = new Node(6, 10, true, false); nodeArray[6, 10] = node;

        // Column 8
        node = new Node(7, 0, true, false); nodeArray[7, 0] = node;
        node = new Node(7, 1, false, false); nodeArray[7, 1] = node;
        node = new Node(7, 2, false, true); nodeArray[7, 2] = node;
        node = new Node(7, 3, false, false); nodeArray[7, 3] = node;
        node = new Node(7, 4, true, false); nodeArray[7, 4] = node;
        node = new Node(7, 5, false, false); nodeArray[7, 5] = node;
        node = new Node(7, 6, false, true); nodeArray[7, 6] = node;
        node = new Node(7, 7, false, false); nodeArray[7, 7] = node;
        node = new Node(7, 8, false, true); nodeArray[7, 8] = node;
        node = new Node(7, 9, false, false); nodeArray[7, 9] = node;
        node = new Node(7, 10, false, true); nodeArray[7, 10] = node;

        // Column 9
        node = new Node(8, 0, false, true); nodeArray[8, 0] = node;
        node = new Node(8, 1, false, true); nodeArray[8, 1] = node;
        node = new Node(8, 2, false, true); nodeArray[8, 2] = node;
        node = new Node(8, 3, false, true); nodeArray[8, 3] = node;
        node = new Node(8, 4, false, true); nodeArray[8, 4] = node;
        node = new Node(8, 5, false, true); nodeArray[8, 5] = node;
        node = new Node(8, 6, false, true); nodeArray[8, 6] = node;
        node = new Node(8, 7, false, true); nodeArray[8, 7] = node;
        node = new Node(8, 8, false, true); nodeArray[8, 8] = node;
        node = new Node(8, 9, false, true); nodeArray[8, 9] = node;
        node = new Node(8, 10, false, true); nodeArray[8, 10] = node;

        // Column 10
        node = new Node(9, 0, false, true); nodeArray[9, 0] = node;
        node = new Node(9, 1, false, false); nodeArray[9, 1] = node;
        node = new Node(9, 2, false, true); nodeArray[9, 2] = node;
        node = new Node(9, 3, false, false); nodeArray[9, 3] = node;
        node = new Node(9, 4, true, false); nodeArray[9, 4] = node;
        node = new Node(9, 5, false, false); nodeArray[9, 5] = node;
        node = new Node(9, 6, true, false); nodeArray[9, 6] = node;
        node = new Node(9, 7, false, false); nodeArray[9, 7] = node;
        node = new Node(9, 8, true, false); nodeArray[9, 8] = node;
        node = new Node(9, 9, false, false); nodeArray[9, 9] = node;
        node = new Node(9, 10, false, true); nodeArray[9, 10] = node;

        // Column 11
        node = new Node(10, 0, true, false); nodeArray[10, 0] = node;
        node = new Node(10, 1, false, true); nodeArray[10, 1] = node;
        node = new Node(10, 2, true, false); nodeArray[10, 2] = node;
        node = new Node(10, 3, false, true); nodeArray[10, 3] = node;
        node = new Node(10, 4, false, true); nodeArray[10, 4] = node;
        node = new Node(10, 5, false, true); nodeArray[10, 5] = node;
        node = new Node(10, 6, false, true); nodeArray[10, 6] = node;
        node = new Node(10, 7, false, true); nodeArray[10, 7] = node;
        node = new Node(10, 8, false, true); nodeArray[10, 8] = node;
        node = new Node(10, 9, false, true); nodeArray[10, 9] = node;
        node = new Node(10, 10, true, false); nodeArray[10, 10] = node;

        // Column 12
        node = new Node(11, 0, true, false); nodeArray[11, 0] = node;
        node = new Node(11, 1, false, false); nodeArray[11, 1] = node;
        node = new Node(11, 2, false, true); nodeArray[11, 2] = node;
        node = new Node(11, 3, false, false); nodeArray[11, 3] = node;
        node = new Node(11, 4, false, true); nodeArray[11, 4] = node;
        node = new Node(11, 5, false, false); nodeArray[11, 5] = node;
        node = new Node(11, 6, false, true); nodeArray[11, 6] = node;
        node = new Node(11, 7, false, false); nodeArray[11, 7] = node;
        node = new Node(11, 8, false, true); nodeArray[11, 8] = node;
        node = new Node(11, 9, false, false); nodeArray[11, 9] = node;
        node = new Node(11, 10, true, false); nodeArray[11, 10] = node;

        // Column 13
        node = new Node(12, 0, true, false); nodeArray[12, 0] = node;
        node = new Node(12, 1, true, false); nodeArray[12, 1] = node;
        node = new Node(12, 2, true, false); nodeArray[12, 2] = node;
        node = new Node(12, 3, false, true); nodeArray[12, 3] = node;
        node = new Node(12, 4, false, true); nodeArray[12, 4] = node;
        node = new Node(12, 5, true, false); nodeArray[12, 5] = node;
        node = new Node(12, 6, false, true); nodeArray[12, 6] = node;
        node = new Node(12, 7, false, true); nodeArray[12, 7] = node;
        node = new Node(12, 8, true, false); nodeArray[12, 8] = node;
        node = new Node(12, 9, true, false); nodeArray[12, 9] = node;
        node = new Node(12, 10, true, false); nodeArray[12, 10] = node;
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        int[,] directions = new int[,]
        {
            { 0, 1 },
            { 1, 0 },
            { 0, -1 },
            { -1, 0 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int checkX = (int)node.position.x + directions[i, 0];
            int checkY = (int)node.position.y + directions[i, 1];

            if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
            {
                neighbours.Add(nodeArray[checkX, checkY]);
            }
        }

        return neighbours;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || nodeArray == null)
            return;

        // Path
        if (path != null && path.Count > 0)
        {
            foreach (Node c in path)
            {
                if (c == null) continue;
                Gizmos.color = Color.yellow;
                Gizmos.DrawCube(new Vector3(c.position.x, c.position.y, 0f), new Vector3(0.5f, 0.5f, 0.1f));
            }
        }

        // Live predicted explosion markers for pending bombs
        if (pathfinding != null)
        {
            HashSet<Node> drawn = new HashSet<Node>();

            foreach (var bomb in pathfinding.GetPendingBombs())
            {
                if (bomb == null || bomb.exploded || bomb.predictedNodes == null)
                    continue;

                foreach (Node n in bomb.predictedNodes)
                {
                    if (n == null || drawn.Contains(n))
                        continue;

                    drawn.Add(n);
                    Gizmos.color = new Color(1f, 0.85f, 0f, 1f);
                    Gizmos.DrawCube(new Vector3(n.position.x, n.position.y, 0f), new Vector3(0.5f, 0.5f, 0.1f));
                }
            }
        }

        // Current danger overlay + grid
        foreach (Node n in nodeArray)
        {
            if (n == null) continue;

            if (n.IsDangerous)
            {
                Gizmos.color = new Color(1f, 0.4f, 0f, 0.45f);
                Gizmos.DrawCube(new Vector3(n.position.x, n.position.y, 0f), new Vector3(0.9f, 0.9f, 0.05f));
            }

            Gizmos.color = n.walkable ? Color.white : Color.red;
            Gizmos.DrawWireCube(new Vector3(n.position.x, n.position.y, 0f), new Vector3(1f, 1f, 1f));
        }
    }
}