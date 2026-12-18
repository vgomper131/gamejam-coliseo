using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState { Idle, Walk, Turn, Damage, Attack, Dead }

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    private static readonly int DamageHash = Animator.StringToHash("Damage");
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] CircleCollider2D attackArea;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer spriteRenderer;
    
    [SerializeField] EnemyState enemyState;
    [SerializeField] EnemyState [] script = 
    { 
        EnemyState.Walk,
        EnemyState.Attack,
        EnemyState.Turn
    };
    [SerializeField] int scriptIndex;
    [SerializeField] private float count;

    [SerializeField] private int idleTime = 2;
    [SerializeField] private int walkTime = 3;

    [SerializeField] private int direction = -1;
    [SerializeField] bool duel;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] public int attackDamage = 10;
    [SerializeField] public float health = 30f;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        attackArea = GetComponentInChildren<CircleCollider2D>();
    }

    void Start()
    {
        enemyState = EnemyState.Idle;
    }    

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && enemyState != EnemyState.Damage)
        {
            enemyState = EnemyState.Damage;
            animator.PlayInFixedTime(DamageHash, 0, 0f);
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        switch (enemyState)
        {
            case EnemyState.Idle:
                if (count > idleTime)
                {
                    count = 0;
                    DoNextAction();
                }
                else
                {
                    count += Time.deltaTime;          
                    rb2D.velocity = new(0, rb2D.velocity.y);
                }
            break;
            case EnemyState.Walk:
                if (count > walkTime)
                {
                    count = 0;
                    if (!duel)
                    {
                        spriteRenderer.flipX = !spriteRenderer.flipX;
                    }
                    rb2D.velocity *= Vector2.up;
                    DoNextAction();
                }
                else
                {
                    count += Time.deltaTime;
                    rb2D.velocity = new(walkSpeed * direction, rb2D.velocity.y);
                }
            break;
            case EnemyState.Turn:
                if (count > 0.5f)
                {
                    count = 0f;
                    DoNextAction();
                }
                else
                {
                    count += Time.deltaTime;
                }
            break;
            case EnemyState.Damage:
                if (stateInfo.normalizedTime >= 1)
                {
                    if (health <= 0)
                    {
                        enemyState = EnemyState.Dead;
                        animator.Play(DeathHash, 0, 0f);
                    }
                    else
                    {
                        enemyState = EnemyState.Idle;
                        rb2D.velocity = new(0, rb2D.velocity.y);
                        animator.Play(IdleHash, 0, 0f);                        
                    }
                }
            break;
            case EnemyState.Attack:
                if (stateInfo.normalizedTime >= 1)
                {
                    count = 0;
                    attackArea.enabled = false;
                    DoNextAction();
                }
                else if (stateInfo.normalizedTime > 0.3f)
                {
                    if (!attackArea.enabled) attackArea.enabled = true;
                }
            break;
            case EnemyState.Dead:
                stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
            break;
        }
    }

    /// <summary>
    /// Pasar al siguiente estado segun su patron de movimiento/ataque.
    /// </summary>
    private void DoNextAction()
    {
        enemyState = script[scriptIndex];
        scriptIndex = scriptIndex < script.Length-1 ? scriptIndex+1 : 0;

        switch (enemyState)
        {
            case EnemyState.Walk:
                animator.PlayInFixedTime(WalkHash, 0, 0f);
                break;
            case EnemyState.Idle:
                animator.PlayInFixedTime(IdleHash, 0, 0f);
                break;
            case EnemyState.Attack:
                attackArea.enabled = true;
                animator.PlayInFixedTime(AttackHash, 0, 0f);
                break;
            case EnemyState.Turn:
                animator.PlayInFixedTime(IdleHash, 0, 0f);
                direction *= -1;
            break;
        }
    }

    /// <summary>
    /// Obtener estado del enemigo.
    /// </summary>
    /// <returns>enemyState</returns>
    public EnemyState GetEnemyState()
    {
        return enemyState;
    }

    /// <summary>
    /// Cambiar al estado Damage.
    /// </summary>
    public void SetToDamageState()
    {
        animator.Play(DamageHash, 0, 0f);
        enemyState = EnemyState.Damage;
        rb2D.velocity *= Vector2.up;
    }
    
    /// <summary>
    /// Quitarle vida.
    /// </summary>
    /// <param name="amount">Cantidad de dano.</param>
    public void DecreaseHealth(float amount)
    {
        health -= amount;        
    }
}
