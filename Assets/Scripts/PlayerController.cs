using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] CapsuleCollider2D capsuleCollider;
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] bool isGrounded;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 10f;
    public enum PlayerState { Normal, Jumping, Attack, Cover };
    [SerializeField] public PlayerState playerState;
    [SerializeField] private LayerMask mask;
    private const float jumpDelay = 0.1f;
    [SerializeField] private float counter;
    [SerializeField] private Vector2 velocity;

    void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        rb2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = IsGrounded();

        switch (playerState)
        {
            case PlayerState.Normal:
                if (IsGrounded())
                {
                    if (Input.GetButtonDown("Jump"))
                    {
                        playerState = PlayerState.Jumping;
                        velocity = new(rb2D.velocity.x, jumpSpeed);
                    }
                    else
                    {
                        velocity = new(moveSpeed * Input.GetAxisRaw("Horizontal"), rb2D.velocity.y);
                    }
                }
                else
                {
                    playerState = PlayerState.Jumping;
                }
            break;
            case PlayerState.Jumping:
                if (IsGrounded())
                {
                    if (counter >= jumpDelay)
                    {
                        counter = 0;
                        playerState = PlayerState.Normal;
                    }
                }
                else
                {
                    counter += Time.deltaTime;
                    velocity = new(moveSpeed * Input.GetAxisRaw("Horizontal"), rb2D.velocity.y);
                }
            break;
            case PlayerState.Attack:
            break;
            case PlayerState.Cover:
            break;
        }
    }

    void FixedUpdate()
    {
        rb2D.velocity = velocity;
    }

    /// <summary>
    /// Si esta tocando el suelo.
    /// </summary>
    /// <returns>Physics2D.OverlapCircle(transform.position, capsuleCollider.size.x)</returns>
    bool IsGrounded(){
        return Physics2D.OverlapCircle(transform.position + Vector3.up * capsuleCollider.size.x, capsuleCollider.size.x + 0.05f, mask);
    }
}
