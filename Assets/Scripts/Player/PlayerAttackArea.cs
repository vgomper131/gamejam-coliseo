using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackArea : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;

    void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy.GetEnemyState() == Enemy.EnemyState.Idle || enemy.GetEnemyState() == Enemy.EnemyState.Walk)
            {
                enemy.DecreaseHealth(playerController.attackDamage);
                enemy.SetToDamageState();
                playerController.PlayCutSound();
                enemy.GetPushed(playerController.direction, 10);
            }
            else if (enemy.GetEnemyState() == Enemy.EnemyState.Cover)
            {
                playerController.PlayShieldSound();
                enemy.GetPushed(playerController.direction, 5);
            }
        }
    }
}
