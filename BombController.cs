using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BombController : MonoBehaviour
{
    [Header("Bomb Settings")]
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private float bombFuseTime = 3f;
    public int explosionRadius = 2;
    public int bombsRemaining = 1;

    [Header("Explosion Settings")]
    [SerializeField] private LayerMask explosionLayerMask;
    [SerializeField] private Explosion explosionPrefab;
    [SerializeField] private float explosionDuration = 1f;

    [Header("Destructible Settings")]
    [SerializeField] private Tilemap destructibleTiles;
    [SerializeField] private Destructible destructiblePrefab;

    [Header("References")]
    [SerializeField] private Grid grid;
    [SerializeField] private Pathfinding pathfinding;

    public AudioSource audioSource;
    public AudioClip sfxPutDownBomb, sfxExplosion, sfxPickUp;
    public bool showWarning = false;
    public int numberOfPickups = 0;
    public bool isPlacingBomb = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && bombsRemaining > 0 && !isPlacingBomb)
        {
            StartCoroutine(PlaceBomb());
        }
    }

    public IEnumerator PlaceBomb()
    {
        if (isPlacingBomb || bombsRemaining <= 0)
            yield break;

        isPlacingBomb = true;

        Vector2 position = transform.position;
        position.x = Mathf.Round(position.x);
        position.y = Mathf.Round(position.y);

        if (Physics2D.OverlapCircle(position, 0.1f, LayerMask.GetMask("Bomb")))
        {
            isPlacingBomb = false;
            yield break;
        }

        Pathfinding.PendingBomb pendingBomb = pathfinding.RegisterPendingBomb(position, explosionRadius);

        GameObject bomb = Instantiate(bombPrefab, position, Quaternion.identity);
        bombsRemaining--;

        Node bombNode = GetNodeAtPosition(position);
        if (bombNode != null)
        {
            bombNode.walkable = false;
            bombNode.hasBomb = true;
        }

        isPlacingBomb = false;

        yield return new WaitForSeconds(bombFuseTime);

        pathfinding.MarkPendingBombExploded(pendingBomb);

        CreateExplosion(position);

        if (bomb != null)
            Destroy(bomb);

        if (bombNode != null)
        {
            bombNode.walkable = true;
            bombNode.hasBomb = false;
        }

        // This bomb no longer blocks other pending bombs
        pathfinding.RefreshPendingBombDanger();

        yield return new WaitForSeconds(explosionDuration);

        pathfinding.UnregisterPendingBomb(pendingBomb);

        // Final refresh after removing this bomb from pending tracking
        pathfinding.RefreshPendingBombDanger();

        bombsRemaining++;
    }

    private void CreateExplosion(Vector2 position)
    {
        Explosion center = Instantiate(explosionPrefab, position, Quaternion.identity);
        center.SetActiveRenderer(center.start);
        center.DestroyAfter(explosionDuration);

        CreateDirectionExplosion(position, Vector2.up);
        CreateDirectionExplosion(position, Vector2.down);
        CreateDirectionExplosion(position, Vector2.left);
        CreateDirectionExplosion(position, Vector2.right);
    }

    private void CreateDirectionExplosion(Vector2 position, Vector2 direction)
    {
        for (int i = 1; i <= explosionRadius; i++)
        {
            Vector2 explosionPos = position + direction * i;

            if (Physics2D.OverlapBox(explosionPos, Vector2.one / 2f, 0f, explosionLayerMask))
            {
                ClearDestructible(explosionPos);
                break;
            }

            Explosion explosion = Instantiate(explosionPrefab, explosionPos, Quaternion.identity);

            if (i < explosionRadius)
                explosion.SetActiveRenderer(explosion.middle);
            else
                explosion.SetActiveRenderer(explosion.end);

            explosion.SetDirection(direction);
            explosion.DestroyAfter(explosionDuration);
        }
    }

    private void ClearDestructible(Vector2 position)
    {
        Vector3Int cell = destructibleTiles.WorldToCell(position);
        TileBase tile = destructibleTiles.GetTile(cell);

        if (tile != null)
        {
            Instantiate(destructiblePrefab, position, Quaternion.identity);
            destructibleTiles.SetTile(cell, null);
        }

        foreach (Node node in grid.nodeArray)
        {
            if (node != null && node.position == (Vector3)position && node.destructible)
            {
                node.walkable = true;
                node.destructible = false;
            }
        }

        // Recompute pending bomb predictions after map changes
        pathfinding.RefreshPendingBombDanger();
    }

    private Node GetNodeAtPosition(Vector2 position)
    {
        int x = Mathf.RoundToInt(position.x);
        int y = Mathf.RoundToInt(position.y);

        if (x < 0 || y < 0 || x >= grid.nodeArray.GetLength(0) || y >= grid.nodeArray.GetLength(1))
            return null;

        return grid.nodeArray[x, y];
    }

    public void AddBomb()
    {
        audioSource.clip = sfxPickUp;
        audioSource.Play();
        bombsRemaining++;
        numberOfPickups++;
    }

    public void ShowWarning()
    {
        audioSource.clip = sfxPickUp;
        audioSource.Play();
        showWarning = !showWarning;
    }

    public void AddExplosionRadius()
    {
        audioSource.clip = sfxPickUp;
        audioSource.Play();
        explosionRadius++;
    }
}