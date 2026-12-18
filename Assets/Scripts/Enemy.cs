using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    private static readonly int DamageHash = Animator.StringToHash("Damage");
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    [SerializeField] EnemySound enemySound;

    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] CircleCollider2D attackArea;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer spriteRenderer;
    
    public enum EnemyAction { Idle, Walk, Turn, Damage, Attack, Dead }
    [SerializeField] EnemyAction enemyAction;
    [SerializeField] EnemyAction [] script = 
    { 
        EnemyAction.Walk,
        EnemyAction.Attack,
        EnemyAction.Turn
    };
    [SerializeField] int scriptIndex;
    [SerializeField] private float count;

    [SerializeField] private int idleTime = 2;
    [SerializeField] private int walkTime = 3;

    [SerializeField] private int direction = -1;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] public int attackDamage = 10;
    [SerializeField] public float health = 30f;

    [SerializeField] Transform target;
    [SerializeField] bool dueling;


    void Awake()
    {
        enemySound = GetComponent<EnemySound>();
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        attackArea = GetComponentInChildren<CircleCollider2D>();

        target = GameObject.FindWithTag("Player").transform;
    }

    void Start()
    {
        enemyAction = EnemyAction.Idle;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && enemyAction != EnemyAction.Damage)
        {
            enemyAction = EnemyAction.Damage;
            animator.Play(DamageHash, 0, 0f);
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        switch (enemyAction)
        {
            case EnemyAction.Idle:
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
            case EnemyAction.Walk:
                if (count > walkTime)
                {
                    count = 0;
                    rb2D.velocity *= Vector2.up;
                    DoNextAction();
                }
                else
                {
                    count += Time.deltaTime;
                    rb2D.velocity = new(walkSpeed * direction, rb2D.velocity.y);
                }
            break;
            case EnemyAction.Turn:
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
            case EnemyAction.Damage:
                if (stateInfo.normalizedTime >= 1)
                {
                    if (health <= 0)
                    {
                        enemyAction = EnemyAction.Dead;
                        animator.Play(DeathHash, 0, 0f);
                    }
                    else
                    {
                        enemyAction = EnemyAction.Idle;
                        rb2D.velocity = new(0, rb2D.velocity.y);
                        animator.Play(IdleHash, 0, 0f);                        
                    }
                }
            break;
            case EnemyAction.Attack:
                if (stateInfo.normalizedTime >= 1f)
                {
                    count = 0;
                    attackArea.enabled = false;
                    DoNextAction();
                }
                else if (stateInfo.normalizedTime > 0.7f)
                {
                    if (!attackArea.enabled) attackArea.enabled = true;
                }
            break;
            case EnemyAction.Dead:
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
        enemyAction = script[scriptIndex];
        scriptIndex = scriptIndex < script.Length-1 ? scriptIndex+1 : 0;

        switch (enemyAction)
        {
            case EnemyAction.Walk:
                animator.Play(WalkHash, 0, 0f);
                break;
            case EnemyAction.Idle:
                animator.Play(IdleHash, 0, 0f);
                break;
            case EnemyAction.Attack:
                animator.Play(AttackHash, 0, 0f);
                enemySound.PlayAttackSound();
                break;
            case EnemyAction.Turn:
                animator.Play(IdleHash, 0, 0f);
                direction *= -1;
                spriteRenderer.flipX = !spriteRenderer.flipX;
                attackArea.transform.localPosition = new(attackArea.transform.localPosition.x * -1, attackArea.transform.localPosition.y);
            break;
        }
    }

    /// <summary>
    /// Obtener estado del enemigo.
    /// </summary>
    /// <returns>enemyState</returns>
    public EnemyAction GetEnemyState()
    {
        return enemyAction;
    }

    /// <summary>
    /// Cambiar al estado Damage.
    /// </summary>
    public void SetToDamageState()
    {
        Debug.Log("SetToDamageState");
        count = 0f;
        animator.Play(DamageHash, 0, 0f);
        enemyAction = EnemyAction.Damage;
        rb2D.velocity *= Vector2.up;

        enemySound.PlayDamageSound();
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
