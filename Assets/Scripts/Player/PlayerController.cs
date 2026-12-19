using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum PlayerState { Idle, Walking, Jumping, Attack, Cover, Damage, Dead };
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int CoverHash = Animator.StringToHash("Cover");
    private static readonly int DamageHash = Animator.StringToHash("Damage");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    [Header("Componentes")]
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] CapsuleCollider2D capsuleCollider;
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] CircleCollider2D attackArea;

    [Header("Sonido")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip shieldSound;
    [SerializeField] AudioClip[] damageSound = new AudioClip[2];
    [SerializeField] AudioClip landingSound;
    [SerializeField] AudioClip swordSwing;
    [SerializeField] AudioClip swordCut;
    private int damageSoundAlt;
    
    [Header("STATS")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 10f;
    [SerializeField] public int attackDamage = 10;

    [Header("Estados")]
    [SerializeField] public PlayerState playerState;
    [SerializeField] private LayerMask mask;
    [SerializeField] private LayerMask wall;
    private const float jumpDelay = 0.1f;
    [SerializeField] private float counter;
    [SerializeField] private float damageTime = 0.5f;
    [SerializeField] private float attackTime = 0.5f;

    [SerializeField] private Vector2 velocity;
    public int direction = 1;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        rb2D = GetComponent<Rigidbody2D>();
        attackArea = GetComponentInChildren<CircleCollider2D>();
    }

    void Start()
    {
        spriteRenderer.flipX = direction <= 0;
    }

    void Update()
    {
        // Definir direccion a la que mira.
        int horizontal = (int)Input.GetAxisRaw("Horizontal");
        if (horizontal != 0 && horizontal != direction)
        {
            direction = horizontal;
            spriteRenderer.flipX = direction <= 0;
        }

        // Sincronizar area de ataque con la direccion.
        float absX = Mathf.Abs(attackArea.transform.localPosition.x);
        if (attackArea.transform.localPosition.x > 0 && direction < 0)
        {
            attackArea.transform.localPosition = new(absX - absX*2, attackArea.transform.localPosition.y);            
        }
        if (attackArea.transform.localPosition.x < 0 && direction > 0)
        {
            attackArea.transform.localPosition = new(absX, attackArea.transform.localPosition.y);
        }

        // Velocidad horizontal del personaje.
        float velocityX = Input.GetAxisRaw("Horizontal") * moveSpeed;

        // MAQUINA DE ESTADOS
        switch (playerState)
        {
            case PlayerState.Idle:
                if (IsGrounded())
                {
                    if (Input.GetButtonDown("Jump"))
                    {
                        playerState = PlayerState.Jumping;
                        velocity = new(rb2D.velocity.x, jumpSpeed);
                        animator.Play(JumpHash, 0, 0f);
                    }
                    else if (Input.GetButtonDown("Fire1"))
                    {
                        playerState = PlayerState.Attack;
                        animator.Play(AttackHash, 0, 0f);
                        PlaySwordSound();
                    }
                    else if (Input.GetButton("Fire2"))
                    {
                        playerState = PlayerState.Cover;
                        animator.Play(CoverHash, 0, 0f);
                        velocity = new(0, rb2D.velocity.y);
                    }
                    else if (Input.GetAxisRaw("Horizontal") != 0)
                    {
                        playerState = PlayerState.Walking;
                        animator.Play(WalkHash, 0, 0f);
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
                    }
                    else if (Input.GetButtonDown("Fire1"))
                    {
                        playerState = PlayerState.Attack;
                        animator.Play(AttackHash, 0, 0f);
                        PlaySwordSound();
                    }
                    else if (Input.GetButton("Fire2"))
                    {
                        playerState = PlayerState.Cover;
                        animator.Play(CoverHash, 0, 0f);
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
                        animator.Play(IdleHash, 0, 0f);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                    animator.Play(JumpHash, 0, 0f);
                }
            break;
            case PlayerState.Jumping:
                if (IsGrounded())
                {
                    if (counter >= jumpDelay)
                    {
                        playerState = PlayerState.Idle;
                        animator.Play(IdleHash, 0, 0f);
                        audioSource.clip = landingSound;
                        audioSource.PlayDelayed(0.2f);
                        counter = 0;
                    }
                }
                else
                {
                    if (Input.GetButtonDown("Fire1"))
                    {
                        playerState = PlayerState.Attack;
                        animator.Play(AttackHash, 0, 0f);
                        PlaySwordSound();
                        counter = 0;
                    }
                    else
                    {
                        counter += Time.deltaTime;
                        velocity = new(velocityX, rb2D.velocity.y);                
                    }
                }
            break;
            case PlayerState.Attack:
                if (counter > attackTime)
                {
                    counter = 0f;
                    attackArea.enabled = false;
                    playerState = PlayerState.Idle;
                    animator.Play(IdleHash, 0, 0f);
                }
                else
                {
                    if (counter > attackTime * 0.5f && !attackArea.enabled)
                    {
                        attackArea.enabled = true;
                        attackArea.transform.localPosition = new Vector3(attackArea.transform.localPosition.x * direction, attackArea.transform.localPosition.y, 0f);
                    }
                    counter += Time.deltaTime;
                    velocity = new(velocityX, rb2D.velocity.y);
                }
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
                    animator.Play(IdleHash, 0, 0f);
                }
                else
                {
                    counter += Time.deltaTime;
                }
            break;
            case PlayerState.Dead:
            break;
        }

        // Aplicar velocidad al rigidbody.
        rb2D.velocity = velocity;
    }

    /// <summary>
    /// Si esta tocando el suelo.
    /// </summary>
    /// <returns>Physics2D.OverlapCircle(transform.position, capsuleCollider.size.x)</returns>
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y - 0.01f), capsuleCollider.size.x * 0.5f, mask);
    }

    /// <summary>
    /// Danar al jugador.
    /// </summary>
    /// <param name="amount">Cantidad de dano.</param>
    public void DamagePlayer(float amount)
    {
        counter = 0f;
        playerState = PlayerState.Damage;
        animator.Play(DamageHash, 0, 0f);
        playerHealth.DecreaseHealth(amount);

        // aplicar audio
        PlayDamageSound();
    }

    /// <summary>
    /// Reproducir efecto del escudo.
    /// </summary>
    public void PlayShieldSound()
    {
        audioSource.pitch = 1.0f;
        audioSource.clip = shieldSound;
        audioSource.Play();
    }

    /// <summary>
    /// Reproducir sonido de dano.
    /// </summary>
    private void PlayDamageSound()
    {
        audioSource.pitch = 1.1f;
        audioSource.clip = damageSound[damageSoundAlt];
        damageSoundAlt = damageSoundAlt == 0 ? 1 : 0;
        audioSource.Play();
    }

    /// <summary>
    /// Reproducir sonido de espada en el aire.
    /// </summary>
    public void PlaySwordSound()
    {
        audioSource.pitch = 1f;
        audioSource.clip = swordSwing;
        audioSource.Play();
    }

    /// <summary>
    /// Reproducir sonido de espada cortando.
    /// </summary>
    public void PlayCutSound()
    {
        audioSource.pitch = 1f;
        audioSource.clip = swordCut;
        audioSource.Play();
    }

    /// <summary>
    /// Recibir empujon.
    /// </summary>
    /// <param name="direction">Direccion hacia atras en relacion con el enemigo.</param>
    /// <param name="force">Cantidad de fuerza.</param>
    public void GetPushed(int direction, int force)
    {
        rb2D.AddForce(new Vector2(direction, 1) * force, ForceMode2D.Impulse);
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


