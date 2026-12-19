using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private LifeBar lifebar;
    [SerializeField] private float health = 100f;

    /// <summary>
    /// Aumentar barra de vida.
    /// </summary>
    /// <param name="value"></param>
    public void IncreaseHealth(float value)
    {
        if (health + value < 100)
        {
            health += 10f;
        }
        else
        {
            health = 100f;
        }
        lifebar.UpdateHealthBar(health);
    }

    /// <summary>
    /// Disminuir barra de vida.
    /// </summary>
    /// <param name="value"></param>
    public void DecreaseHealth(float value)
    {
        if (health - value >= 10f)
        {
            health -= 10f;
        }
        else if (health-value <= 5f && health-value >= 0f)
        {
            health = 5f;
        }
        else
        {
            health = 0f;
        }
        lifebar.UpdateHealthBar(health);
    }

    /// <summary>
    /// Obtener cantidad de vida.
    /// </summary>
    /// <returns>health</returns>
    public float GetHealth()
    {
        return health;
    }
}
