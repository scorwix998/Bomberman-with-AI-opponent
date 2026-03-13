using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType
    {
        BlastRadius,
        ExtraBomb,
        SpeedIncrease,
        ShowWarning
    }

    [SerializeField] ItemType type;

    private void OnItemPickup(GameObject player)
    {
        switch (type)
        {
            case ItemType.BlastRadius:
                player.GetComponent<BombController>().AddExplosionRadius();
                player.GetComponent<BombController>().numberOfPickups++;
                break;
            case ItemType.ExtraBomb:
                player.GetComponent<BombController>().AddBomb();
                player.GetComponent<BombController>().numberOfPickups++;
                break;
            case ItemType.SpeedIncrease:
                player.GetComponent<PlayerMovement>().AddSpeed();
                player.GetComponent<BombController>().numberOfPickups++;
                break;
            case ItemType.ShowWarning:
                player.GetComponent<BombController>().ShowWarning();
                player.GetComponent<BombController>().numberOfPickups++;
                break;
        }

        foreach (Node node in FindAnyObjectByType<Pathfinding>().itemNodes)
        {
            if (Mathf.Round(node.position.x) == Mathf.Round(transform.position.x) &&
               Mathf.Round(node.position.y) == Mathf.Round(transform.position.y))
            {
                FindAnyObjectByType<Pathfinding>().itemNodes.Remove(node);
                break;
            }
        }
        Destroy(gameObject);
    }

    private void OnEnemyItemPickup(GameObject player)
    {
        switch (type)
        {
            case ItemType.BlastRadius:
                player.GetComponent<EnemyBombController>().AddExplosionRadius();
                player.GetComponent<EnemyBombController>().numberOfPickups++;
                break;
            case ItemType.ExtraBomb:
                player.GetComponent<EnemyBombController>().AddBomb();
                player.GetComponent<EnemyBombController>().numberOfPickups++;
                break;
            case ItemType.SpeedIncrease:
                player.GetComponent<EnemyMovement>().AddSpeed();
                player.GetComponent<EnemyBombController>().numberOfPickups++;
                break;
            case ItemType.ShowWarning:
                FindAnyObjectByType<BombController>().ShowWarning();
                player.GetComponent<EnemyBombController>().numberOfPickups++;
                break;
        }
        foreach (Node node in FindAnyObjectByType<Pathfinding>().itemNodes)
        {
            if (Mathf.Round(node.position.x) == Mathf.Round(transform.position.x) &&
               Mathf.Round(node.position.y) == Mathf.Round(transform.position.y))
            {
                FindAnyObjectByType<Pathfinding>().itemNodes.Remove(node);
                break;
            }
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnItemPickup(collision.gameObject);
        }
        if (collision.CompareTag("Enemy"))
        {
            OnEnemyItemPickup(collision.gameObject);
        }
    }
}
