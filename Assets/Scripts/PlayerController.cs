using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int JumpingHash = Animator.StringToHash("Jump");
    private static readonly int WalkingHash = Animator.StringToHash("Walking");

    [SerializeField] Animator animator;
    [SerializeField] CapsuleCollider2D capsuleCollider;
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] bool isGrounded;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 10f;
    public enum PlayerState { Idle, Walking, Jumping, Attack, Cover };
    [SerializeField] public PlayerState playerState;
    [SerializeField] private LayerMask mask;
    [SerializeField] private LayerMask wall;
    private const float jumpDelay = 0.1f;
    [SerializeField] private float counter;
    [SerializeField] private Vector2 velocity;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = IsGrounded();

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
                    }
                    else if (Input.GetAxisRaw("Horizontal") != 0)
                    {
                        playerState = PlayerState.Walking;
                        animator.SetBool(WalkingHash, true);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                    animator.Play(JumpingHash, 0, 0f);
                }
            break;
            case PlayerState.Walking:
                if (IsGrounded())
                {
                    if (Input.GetButtonDown("Jump"))
                    {
                        playerState = PlayerState.Jumping;
                        animator.Play(JumpingHash, 0, 0f);
                        velocity = new(rb2D.velocity.x, jumpSpeed);
                    }
                    else if (Input.GetAxisRaw("Horizontal") != 0)
                    {
                        velocity = new(velocityX, rb2D.velocity.y);
                    }
                    else
                    {
                        playerState = PlayerState.Idle;
                        velocity = new(0, rb2D.velocity.y);
                        animator.SetBool(WalkingHash, false);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                    animator.Play(JumpingHash, 0, 0f);
                }
            break;
            case PlayerState.Jumping:
                if (IsGrounded())
                {
                    if (counter >= jumpDelay)
                    {
                        playerState = PlayerState.Idle;
                        animator.Play(IdleHash, 0, 0f);
                        counter = 0;
                    }
                }
                else
                {
                    counter += Time.deltaTime;
                    velocity = new(velocityX, rb2D.velocity.y);
                }
            break;
            case PlayerState.Attack:
            break;
            case PlayerState.Cover:
            break;
        }

        rb2D.velocity = velocity;
    }

    /// <summary>
    /// Si esta tocando el suelo.
    /// </summary>
    /// <returns>Physics2D.OverlapCircle(transform.position, capsuleCollider.size.x)</returns>
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(transform.position - Vector3.up * 0.1f, capsuleCollider.size.x * 0.5f, mask);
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


