using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    [SerializeField] float destructionTime = 1f;

    [Range(0f, 15f)]
    [SerializeField] float itemSpawnChance = 0.1f;
    [SerializeField] GameObject[] spawnableItems;

    private void Start()
    {
        Destroy(gameObject, destructionTime);
    }

    private void OnDestroy()
    {
        // Only spawn items based on chance
        if (spawnableItems != null && spawnableItems.Length > 0 && Random.value < itemSpawnChance)
        {
            int randomIndex = Random.Range(0, spawnableItems.Length);
            GameObject spawnedItem = Instantiate(spawnableItems[randomIndex], transform.position, Quaternion.identity);

            // Cache references (faster and safer)
            Grid grid = FindAnyObjectByType<Grid>();
            Pathfinding pathfinding = FindAnyObjectByType<Pathfinding>();

            if (grid == null || pathfinding == null)
            {
                Debug.LogWarning("[DESTRUCTIBLE] Grid or Pathfinding not found!");
                return;
            }

            // Get the node where the item was spawned
            int x = Mathf.RoundToInt(transform.position.x);
            int y = Mathf.RoundToInt(transform.position.y);

            if (x >= 0 && y >= 0 && x < 13 && y < 11) // 13 - gridSizeX, 11 - gridSizeY
            {
                Node node = grid.nodeArray[x, y];
                node.hasItem = true;

                if (!pathfinding.itemNodes.Contains(node))
                    pathfinding.itemNodes.Add(node);

                Debug.Log($"[DESTRUCTIBLE] Node ({x},{y}) now hasItem={node.hasItem} | Total pickups={pathfinding.itemNodes.Count}");
            }
            else
            {
                Debug.LogWarning($"[DESTRUCTIBLE] Node position out of grid bounds: ({x}, {y})");
            }
        }
    }
}