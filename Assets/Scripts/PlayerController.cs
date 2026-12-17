using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int CoverHash = Animator.StringToHash("Cover");
    private static readonly int DamageHash = Animator.StringToHash("Damage");
    private static readonly int LandHash = Animator.StringToHash("Land");

    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] CapsuleCollider2D capsuleCollider;
    [SerializeField] Rigidbody2D rb2D;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip shieldSound;
    [SerializeField] AudioClip[] damageSound = new AudioClip[2];
    [SerializeField] AudioClip landingSound;
    private int damageSoundAlt;

    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 10f;
    public enum PlayerState { Idle, Walking, Jumping, Landing, Attack, Cover, Damage };
    [SerializeField] public PlayerState playerState;
    [SerializeField] private LayerMask mask;
    [SerializeField] private LayerMask wall;
    private const float jumpDelay = 0.1f;
    private const float landDelay = 0.3f;
    [SerializeField] private float counter;
    [SerializeField] private float damageTime = 0.5f;
    [SerializeField] private Vector2 velocity;
    private int direction = 1;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0)
        {
            direction = (int)Input.GetAxisRaw("Horizontal");
        }

        float velocityX = Input.GetAxisRaw("Horizontal") * moveSpeed;

        switch (playerState)
        {
            case PlayerState.Idle:
                if (IsGrounded())
                {                    
                    if (Input.GetButtonDown("Jump"))
                    {
                        playerState = PlayerState.Jumping;
                        velocity = new(rb2D.velocity.x, jumpSpeed);
                        animator.PlayInFixedTime(JumpHash, 0, 0f);
                    }
                    else if (Input.GetButton("Fire2"))
                    {
                        playerState = PlayerState.Cover;
                        animator.PlayInFixedTime(CoverHash, 0, 0f);
                        velocity = new(0, rb2D.velocity.y);
                    }
                    else if (Input.GetAxisRaw("Horizontal") != 0)
                    {
                        playerState = PlayerState.Walking;
                        animator.PlayInFixedTime(WalkHash, 0, 0f);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                    animator.Play(JumpHash, 0, 0f);
                }
            break;
            case PlayerState.Walking:
                if (IsGrounded())
                {
                    if (Input.GetButtonDown("Jump"))
                    {
                        playerState = PlayerState.Jumping;
                        velocity = new(rb2D.velocity.x, jumpSpeed);
                        animator.Play(JumpHash, 0, 0f);
                        animator.PlayInFixedTime(JumpHash, 0, 0f);
                    }
                    else if (Input.GetButton("Fire2"))
                    {
                        playerState = PlayerState.Cover;
                        animator.PlayInFixedTime(CoverHash, 0, 0f);
                        velocity = new(0, rb2D.velocity.y);
                    }
                    else if (Input.GetAxisRaw("Horizontal") != 0)
                    {
                        velocity = new(velocityX, rb2D.velocity.y);
                    }
                    else
                    {
                        playerState = PlayerState.Idle;
                        velocity = new(0, rb2D.velocity.y);
                        animator.PlayInFixedTime(IdleHash, 0, 0f);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                    animator.Play(JumpHash, 0, 0f);
                    animator.PlayInFixedTime(JumpHash, 0, 0f);
                }
            break;
            case PlayerState.Jumping:
                if (IsGrounded())
                {
                    if (counter >= jumpDelay)
                    {
                        playerState = PlayerState.Landing;
                        animator.Play(LandHash, 0, 0f);
                        audioSource.clip = landingSound;
                        audioSource.PlayDelayed(0.4f);
                        counter = 0;
                    }
                }
                else
                {
                    counter += Time.deltaTime;
                    velocity = new(velocityX, rb2D.velocity.y);
                }
            break;
            case PlayerState.Landing:
                if (counter > landDelay)
                {
                    counter = 0f;
                    playerState = PlayerState.Idle;
                    animator.Play(IdleHash, 0, 0f);
                }
                else
                {
                    counter += Time.deltaTime;
                    velocity = new(velocityX * 0.5f, rb2D.velocity.y);
                }
            break;
            case PlayerState.Attack:
            break;
            case PlayerState.Cover:
                if (Input.GetButtonUp("Fire2"))
                {
                    playerState = PlayerState.Idle;
                    animator.Play(IdleHash, 0, 0f);
                }
            break;
            case PlayerState.Damage:
                if (counter > damageTime)
                {
                    counter = 0f;
                    playerState = PlayerState.Idle;
                    animator.PlayInFixedTime(IdleHash, 0, 0f);
                }
                else
                {
                    counter += Time.deltaTime;
                }
            break;
        }

        rb2D.velocity = velocity;

        spriteRenderer.flipX = direction < 0;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Damage"))
        {
            Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
            
            if (playerState != PlayerState.Cover)
            {
                counter = 0f;
                playerState = PlayerState.Damage;
                animator.PlayInFixedTime(DamageHash, 0, 0f);
                rb2D.AddForce(new Vector2(3f * -direction, 2f), ForceMode2D.Impulse);
                playerHealth.DecreaseHealth(enemy.attackDamage);

                audioSource.clip = damageSound[damageSoundAlt];
                damageSoundAlt = damageSoundAlt == 0 ? 1 : 0;
                audioSource.Play();
            }
            else
            {
                audioSource.clip = shieldSound;
                audioSource.Play();
            }
        }
    }

    /// <summary>
    /// Si esta tocando el suelo.
    /// </summary>
    /// <returns>Physics2D.OverlapCircle(transform.position, capsuleCollider.size.x)</returns>
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y - 0.1f), capsuleCollider.size.x * 0.5f, mask);
    }

    /*--------------------------------------------------
    [SerializeField] private Transform wallLeft;
    [SerializeField] private Transform wallRight;
    [SerializeField] float wallDetectOffset;

    void Start()
    {
        //wallDetectOffset = 1.51f;
    }

    void Update()
    {
        // Evitar que se quede pegado en las paredes al moverse contra ellas.
        if ((WallSide() == -1 && rb2D.velocity.x < 0) || (WallSide() == 1 && rb2D.velocity.x > 0))
        {
            velocity = new(0, velocity.y);
        }
        Debug.Log(WallSide());
    }

    void OnDrawGizmos()
    {
        if (Application.isPlaying == false) return;
        Gizmos.color = Color.red;
        Ray rayL = new(transform.position - Vector3.right * wallDetectOffset, Vector3.up);
        Ray rayR = new(transform.position + Vector3.right * wallDetectOffset, Vector3.up);
        Gizmos.DrawRay(rayL);
        Gizmos.DrawRay(rayR);
    }

    /// <summary>
    /// Detectar paredes.
    /// </summary>
    /// <returns>-1 = pared izquierda, 1 = pared derecha, 0 = nada</returns>
    int WallSide()
    {
        if (transform.position.x - wallDetectOffset < wallLeft.position.x) return -1;
        if (transform.position.x + wallDetectOffset > wallRight.position.x) return 1;
        return 0;
    }
    */
}


