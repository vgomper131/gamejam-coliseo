using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private bool detectPlayer;
    [SerializeField] public GameObject player;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player = collision.gameObject;
            detectPlayer = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player = null;
            detectPlayer = false;
        }
    }

    /// <summary>
    /// Si detecta al jugador con el BoxCollider trigger.
    /// </summary>
    /// <returns>true/false</returns>
    public bool DetectPlayer()
    {
        return detectPlayer;
    }
}
