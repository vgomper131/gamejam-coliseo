using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] steps = new AudioClip[2];
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip attackSound;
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
        if (enemy.GetEnemyState() == Enemy.EnemyAction.Walk)
        {
            if (counter > stepDelay)
            {
                counter = 0f;
                step = step == 0 ? 1 : 0;
                audioSource.clip = steps[step];
                audioSource.pitch = 1f;
                audioSource.Play();
            }
            else
            {
                counter += Time.deltaTime;                
            }
        }
    }

    /// <summary>
    /// Reproducir sonido de dano.
    /// </summary>
    public void PlayDamageSound()
    {
        audioSource.clip = damageSound;
        audioSource.pitch = 0.5f;
        audioSource.Play();
    }
    
    /// <summary>
    /// Reproducir sonido de ataque.
    /// </summary>
    public void PlayAttackSound()
    {
        audioSource.clip = attackSound;
        audioSource.pitch = 0.5f;
        audioSource.PlayDelayed(0.4f);
    }
}
