using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] AnimatedSpriteRenderer spriteRendererUp;
    [SerializeField] AnimatedSpriteRenderer spriteRendererDown;
    [SerializeField] AnimatedSpriteRenderer spriteRendererLeft;
    [SerializeField] AnimatedSpriteRenderer spriteRendererRight;
    [SerializeField] AnimatedSpriteRenderer spriteRendererDeath;
    [SerializeField] Transform enemy;
    public RevealWinnerMask winnerMask;

    private AnimatedSpriteRenderer activeSpriteRenderer;

    public AudioSource audioSource;
    public AudioClip sfxPickUp;

    private Vector2 direction = Vector2.down;
    private KeyCode inputUp = KeyCode.W;
    private KeyCode inputDown = KeyCode.S;
    private KeyCode inputLeft = KeyCode.A;
    private KeyCode inputRight = KeyCode.D;
    private KeyCode inputEscape = KeyCode.Escape;

    public Rigidbody2D rb { get; private set; }

    public bool isPaused = false;

  

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        activeSpriteRenderer = spriteRendererDown;
    }

    private void Update()
    {
        if (Input.GetKey(inputUp) && !isPaused)
        {
            SetDirection(Vector2.up, spriteRendererUp);
        }
        else if (Input.GetKey(inputDown)&&!isPaused)
        {
            SetDirection(Vector2.down, spriteRendererDown);
        }
        else if (Input.GetKey(inputLeft) && !isPaused)
        {
            SetDirection(Vector2.left, spriteRendererLeft);
        }
        else if (Input.GetKey(inputRight) && !isPaused)
        {
            SetDirection(Vector2.right, spriteRendererRight);
        }
        else
        {
            SetDirection(Vector2.zero, activeSpriteRenderer);
        }
        if (Input.GetKeyDown(inputEscape))
        {
            Debug.Log("pauziranooooo");
            isPaused = !isPaused;          
        }
        
    }

    private void FixedUpdate()
    {
        Vector2 position = rb.position;
        Vector2 translation = direction * speed * Time.fixedDeltaTime;

        rb.MovePosition(position + translation); //rb.position = position + translation;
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

    public void AddSpeed()
    {
        audioSource.clip = sfxPickUp;
        audioSource.Play();
        speed++;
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

        GetComponent<BombController>().enabled = false;
        FindObjectOfType<Pathfinding>().enabled = false;
        FindObjectOfType<EnemyBombController>().enabled = false;

        spriteRendererUp.enabled = false;
        spriteRendererDown.enabled = false;
        spriteRendererLeft.enabled = false;
        spriteRendererRight.enabled = false;
        spriteRendererDeath.enabled = true;

        winnerMask.winner = enemy;
        winnerMask.ActivateMask();
        Invoke(nameof(OnDeathSequenceEnded), 4f);
    }

    private void OnDeathSequenceEnded()
    {
        gameObject.SetActive(false);
        SceneManager.LoadScene(3);
    }
}
