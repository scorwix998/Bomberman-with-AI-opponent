using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject enemy;
    [SerializeField] Text text;
    private float remainingTime = 120f;

    void Update()
    {
        text.text = remainingTime.ToString("F2");
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime; 
        }
        else
        {
            if (player.GetComponent<BombController>().numberOfPickups > enemy.GetComponent<EnemyBombController>().numberOfPickups)
            {
                enemy.GetComponent<EnemyMovement>().DeathSequence();
            }
            else if (player.GetComponent<BombController>().numberOfPickups < enemy.GetComponent<EnemyBombController>().numberOfPickups)
            {
                player.GetComponent<PlayerMovement>().DeathSequence();
            }
            else if(player.GetComponent<BombController>().numberOfPickups == enemy.GetComponent<EnemyBombController>().numberOfPickups)
            {
                remainingTime += 20;
            }
        }
    }
}
