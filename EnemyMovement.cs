using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] public AnimatedSpriteRenderer spriteRendererUp;
    [SerializeField] public AnimatedSpriteRenderer spriteRendererDown;
    [SerializeField] public AnimatedSpriteRenderer spriteRendererLeft;
    [SerializeField] public AnimatedSpriteRenderer spriteRendererRight;
    [SerializeField] public AnimatedSpriteRenderer spriteRendererDeath;
    [SerializeField] Transform player;
    [SerializeField] Pathfinding pathfinding;
    public RevealWinnerMask winnerMask;

    private AnimatedSpriteRenderer activeSpriteRenderer;
    private Rigidbody2D enemyRigidbody;

    public AudioSource audioSource;
    public AudioClip sfxPickUp;

    private Vector2 direction = Vector2.down;
    public Rigidbody2D rb { get; private set; }

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        activeSpriteRenderer = spriteRendererDown;
    }

    private void Update()
    {
        if (enemyRigidbody.velocity.y > 0.1)
        {
            SetDirection(Vector2.up, spriteRendererUp);
        }
        else if (enemyRigidbody.velocity.y < -0.1)
        {
            SetDirection(Vector2.down, spriteRendererDown);
        }
        else if (enemyRigidbody.velocity.x < -0.1)
        {
            SetDirection(Vector2.left, spriteRendererLeft);
        }
        else if (enemyRigidbody.velocity.x > 0.1)
        {
            SetDirection(Vector2.right, spriteRendererRight);
        }
        else
        {
            SetDirection(Vector2.zero, activeSpriteRenderer);
        }
    }

    private void SetDirection(Vector2 newDirection, AnimatedSpriteRenderer spriteRenderer)
    {
        direction = newDirection;

        spriteRendererUp.enabled = spriteRenderer == spriteRendererUp;
        spriteRendererDown.enabled = spriteRenderer == spriteRendererDown;
        spriteRendererLeft.enabled = spriteRenderer == spriteRendererLeft;
        spriteRendererRight.enabled = spriteRenderer == spriteRendererRight;

        activeSpriteRenderer = spriteRenderer;
        activeSpriteRenderer.idle = direction == Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Explosion"))
        {
            DeathSequence();
        }
    }

    public void DeathSequence()
    {
        enabled = false;

        GetComponent<EnemyBombController>().enabled = false;
        FindObjectOfType<BombController>().enabled = false;
        FindObjectOfType<Pathfinding>().enabled = false;

        spriteRendererUp.enabled = false;
        spriteRendererDown.enabled = false;
        spriteRendererLeft.enabled = false;
        spriteRendererRight.enabled = false;
        spriteRendererDeath.enabled = true;

        winnerMask.winner = player;
        winnerMask.ActivateMask();
        Invoke(nameof(OnDeathSequenceEnded), 4f);
    }

    private void OnDeathSequenceEnded()
    {
        gameObject.SetActive(false);
        SceneManager.LoadScene(2);
    }

    public void AddSpeed()
    {
        audioSource.clip = sfxPickUp;
        audioSource.Play();
        pathfinding.speed += 20;
    }
}
