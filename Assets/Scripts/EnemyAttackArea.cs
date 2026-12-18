using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackArea : MonoBehaviour
{
    [SerializeField] private Enemy parent;

    void Awake()
    {
        parent = GetComponentInParent<Enemy>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player.playerState != PlayerController.PlayerState.Cover && player.playerState != PlayerController.PlayerState.Dead)
            {
                player.DamagePlayer(parent.attackDamage);                
            }
            else
            {
                player.PlayShieldSound();
            }
        }
    }
}
