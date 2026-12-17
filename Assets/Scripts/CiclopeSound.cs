using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CiclopeSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] steps = new AudioClip[2];
    [SerializeField] private Enemy enemy;
    [SerializeField] private float stepDelay = 0.4f;
    private float counter;
    private int step;
    

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        enemy = GetComponent<Enemy>();
    }
    void Update()
    {
        if (enemy.GetEnemyState() == EnemyState.Walk)
        {
            if (counter > stepDelay)
            {
                counter = 0f;
                step = step == 0 ? 1 : 0;
                audioSource.clip = steps[step];
                audioSource.Play();
            }
            else
            {
                counter += Time.deltaTime;                
            }
        }
    }

    
}
