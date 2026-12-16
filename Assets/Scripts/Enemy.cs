using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] Animator animator;
    public enum EnemyState { Idle, Walk, Damage }
    [SerializeField] EnemyState enemyState;
    private float count;
    [SerializeField] private int idleTime = 2;
    [SerializeField] private int walkTime = 4;

    [SerializeField] private int direction = -1;
    [SerializeField] private float walkSpeed = 3f;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        enemyState = EnemyState.Idle;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && enemyState != EnemyState.Damage)
        {
            enemyState = EnemyState.Damage;
            animator.PlayInFixedTime("Damage", 0, 0f);
        }
        switch (enemyState)
        {
            case EnemyState.Idle:
                if (count > idleTime)
                {
                    count = 0;
                    enemyState = EnemyState.Walk;
                    animator.SetBool("Walking", true);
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
                    enemyState = EnemyState.Idle;
                    direction *= -1;
                    rb2D.velocity = Vector2.zero;
                    animator.SetBool("Walking", false);
                }
                else
                {
                    count += Time.deltaTime;
                    rb2D.velocity = new(walkSpeed * direction, rb2D.velocity.y);
                }
            break;
            case EnemyState.Damage:
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.normalizedTime >= 1)
                {
                    enemyState = EnemyState.Idle;
                    rb2D.velocity = new(0, rb2D.velocity.y);
                    animator.SetBool("Walking", false);
                    animator.PlayInFixedTime("Idle", 0, 0f);
                }
            break;
        }
    }
}
