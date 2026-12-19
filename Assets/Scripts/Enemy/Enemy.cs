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
    private static readonly int CoverHash = Animator.StringToHash("Cover");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    [Header("Components")]
    [SerializeField] EnemySound enemySound;
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] CircleCollider2D attackArea;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer spriteRenderer;
    
    public enum EnemyAction { Patrol, Chase, Attack }
    public enum EnemyState { Idle, Walk, Turn, Damage, Attack, Cover, Dead }
    [Header("States")]
    [SerializeField] EnemyAction enemyAction;
    [SerializeField] EnemyState enemyState;
    [SerializeField] EnemyState [] onPatrolScript = 
    { 
        EnemyState.Walk,
        EnemyState.Idle,
        EnemyState.Turn
    };
    [SerializeField] EnemyState [] attackingScript =
    {
        EnemyState.Attack,
        EnemyState.Idle,
        EnemyState.Cover
    };
    [SerializeField] int scriptIndex;
    [SerializeField] private float count;
    [SerializeField] private float stateLength;

    [Header("Duration")]
    [SerializeField] private int idleTime = 2;
    [SerializeField] private int walkTime = 3;

    [Header("STATS")]
    [SerializeField] public int direction = -1;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] public int attackDamage = 10;
    [SerializeField] public float health = 30f;

    [Header("Detection")]
    [SerializeField] EnemyDetection detectionArea;
    [SerializeField] Transform target;


    void Awake()
    {
        enemySound = GetComponent<EnemySound>();
        detectionArea = GetComponentInChildren<EnemyDetection>();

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
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        // Obtener referencia al player.
        if (detectionArea.DetectPlayer())
        {
            if (target == null)
            {
                target = detectionArea.player.transform;
            }
        }
        else
        {
            if (target != null)
            {
                target = null;
            }
        }

        // Sincronizar con la direccion.
        float attackAbsX = Mathf.Abs(attackArea.transform.localPosition.x);
        float detectAbsX = Mathf.Abs(detectionArea.transform.localPosition.x);
        if (!spriteRenderer.flipX && direction > 0)
        {
            spriteRenderer.flipX = true;
            attackArea.transform.localPosition = new(attackAbsX, attackArea.transform.localPosition.y);
            detectionArea.transform.localPosition = new(detectAbsX, detectionArea.transform.localPosition.y);
        }
        if (spriteRenderer.flipX && direction < 0)
        {
            spriteRenderer.flipX = false;
            attackArea.transform.localPosition = new(attackAbsX - attackAbsX*2, attackArea.transform.localPosition.y);
            detectionArea.transform.localPosition = new(detectAbsX - detectAbsX*2, detectionArea.transform.localPosition.y);
        }

        // QUE HACE EL PERSONAJE
        if (enemyState != EnemyState.Damage && enemyState != EnemyState.Dead && transform.position.y < 1f)
        {
            switch (enemyAction)
            {
                case EnemyAction.Patrol:
                    if (target == null)
                    {
                        OnPatrolStates();
                    }
                    else
                    {
                        enemyAction = EnemyAction.Chase;
                        SetEnemyState(EnemyState.Walk, WalkHash);
                    }
                break;
                case EnemyAction.Attack:
                    if (target != null)
                    {
                        if (Mathf.Abs(transform.position.x - target.position.x) < 1.2f)
                        {
                            AttackStates();
                        }
                        else
                        {
                            enemyAction = EnemyAction.Chase;
                            SetEnemyState(EnemyState.Walk, WalkHash);
                            attackArea.enabled = false;
                        }
                    }
                    else
                    {
                        enemyAction = EnemyAction.Patrol;
                        scriptIndex = 0;
                        attackArea.enabled = false;
                    }
                break;
                case EnemyAction.Chase:
                    if (target != null)
                    {
                        direction = transform.position.x - target.position.x > 0 ? -1 : 1;
                        if (Mathf.Abs(transform.position.x - target.position.x) < 1.2f)
                        {
                            enemyAction = EnemyAction.Attack;
                            scriptIndex = 0;
                        }
                    }
                    else
                    {
                        enemyAction = EnemyAction.Patrol;
                        scriptIndex = 0;
                    }
                break;
            }
        }

        // COMPORTAMIENTO SEGUN ESTADO
        switch (enemyState)
        {
            case EnemyState.Idle:
                rb2D.velocity = new(0, rb2D.velocity.y);
            break;
            case EnemyState.Walk:
                rb2D.velocity = new(walkSpeed * direction, rb2D.velocity.y);
            break;
            case EnemyState.Turn:
                rb2D.velocity = new(0, rb2D.velocity.y);
            break;
            case EnemyState.Damage:
                if (health <= 0)
                {
                    SetEnemyState(EnemyState.Dead, DeathHash);
                }
                else if (stateInfo.normalizedTime >= 1)
                {
                    SetEnemyState(EnemyState.Idle, IdleHash);
                }
                else
                {
                    rb2D.velocity = new(0, rb2D.velocity.y);
                }
            break;
            case EnemyState.Attack:
                if (stateInfo.normalizedTime > 0.7f)
                {
                    if (!attackArea.enabled) attackArea.enabled = true;
                }
                else
                {
                    rb2D.velocity = new(0, rb2D.velocity.y);
                }
            break;
            case EnemyState.Dead:
                if (stateInfo.normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
                else
                {
                    rb2D.velocity = new(0, rb2D.velocity.y);                    
                }
            break;
            case EnemyState.Cover:
                rb2D.velocity = new(0, rb2D.velocity.y);
            break;
        }

    }

    /// <summary>
    /// Pasar al siguiente estado segun su patron de normal.
    /// </summary>
    private void SetNextPatrollingState()
    {
        enemyState = onPatrolScript[scriptIndex];
        scriptIndex = scriptIndex < onPatrolScript.Length-1 ? scriptIndex+1 : 0;

        switch (enemyState)
        {
            case EnemyState.Walk:
                SetEnemyState(EnemyState.Walk, WalkHash, walkTime);
                break;
            case EnemyState.Idle:
                SetEnemyState(EnemyState.Idle, IdleHash, idleTime);
                break;
            case EnemyState.Turn:
                SetEnemyState(EnemyState.Turn, IdleHash, 0.5f);
                direction *= -1;
            break;
        }
    }

    /// <summary>
    /// Pasar al siguiente estado segun su patron de ataque.
    /// </summary>
    private void SetNextAttackingState()
    {
        enemyState = attackingScript[scriptIndex];
        scriptIndex = scriptIndex < attackingScript.Length-1 ? scriptIndex+1 : 0;

        switch (enemyState)
        {
            case EnemyState.Idle:
                SetEnemyState(EnemyState.Idle, IdleHash);
                attackArea.enabled = false;
                break;
            case EnemyState.Attack:
                SetEnemyState(EnemyState.Attack, AttackHash);
                enemySound.PlayAttackSound();
                break;
            case EnemyState.Cover:
                SetEnemyState(EnemyState.Cover, CoverHash);
                attackArea.enabled = false;
                break;
        }
    }

    /// <summary>
    /// Definir estado del enemigo.
    /// </summary>
    /// <param name="state">Estado.</param>
    /// /// <param name="animHash">Animacion.</param>
    private void SetEnemyState(EnemyState state, int animHash)
    {
        enemyState = state;
        animator.Play(animHash, 0, 0f);
        stateLength = 0;
    }
    /// <summary>
    /// Definir estado del enemigo con duracion.
    /// </summary>
    /// <param name="state">Estado.</param>
    /// /// <param name="animHash">Animacion.</param>
    /// <param name="time">Duracion del estado. Si es 0 no hay duracion.</param>
    private void SetEnemyState(EnemyState state, int animHash, float time)
    {
        enemyState = state;
        animator.Play(animHash, 0, 0f);
        stateLength = time;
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
        Debug.Log("SetToDamageState");
        count = 0f;
        animator.Play(DamageHash, 0, 0f);
        enemyState = EnemyState.Damage;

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

    /// <summary>
    /// Pasar al siguiente estado de patrullando cada vez que termina su duracion.
    /// </summary>
    private void OnPatrolStates()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateLength != 0)
        {
            // Cambiar al siguiente estado tras terminar la duracion.
            if (count > stateLength)
            {
                count = 0f;
                SetNextPatrollingState();
            }
            else
            {
                count += Time.deltaTime;
            }
        }
        else
        {
            // Cambiar al siguiente estado tras terminar la animacion.
            if (stateInfo.normalizedTime >= 1f)
            {
                SetNextPatrollingState();
            }
        }        
    }

    /// <summary>
    /// Pasar al siguiente estado de ataque cada vez que termina su duracion.
    /// </summary>
    private void AttackStates()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateLength != 0)
        {
            // Cambiar al siguiente estado tras terminar la duracion.
            if (count > stateLength)
            {
                count = 0f;
                SetNextAttackingState();
            }
            else
            {
                count += Time.deltaTime;
            }
        }
        else
        {
            // Cambiar al siguiente estado tras terminar la animacion.
            if (stateInfo.normalizedTime >= 1f)
            {
                SetNextAttackingState();
            }
        }
    }

    /// <summary>
    /// Recibir empujon.
    /// </summary>
    /// <param name="direction">Direccion hacia atras en relacion con el player.</param>
    /// <param name="force">Cantidad de fuerza.</param>
    public void GetPushed(int direction, int force)
    {
        rb2D.AddForce(new Vector2(direction, 1) * force, ForceMode2D.Impulse);
    }
}
