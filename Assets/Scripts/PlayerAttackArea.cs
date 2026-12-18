using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackArea : MonoBehaviour
{
    [SerializeField] private int attackDamage = 10;


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy.GetEnemyState() != EnemyState.Damage)
            {
                enemy.DecreaseHealth(attackDamage);
                enemy.SetToDamageState();
            }
        }
    }
}
