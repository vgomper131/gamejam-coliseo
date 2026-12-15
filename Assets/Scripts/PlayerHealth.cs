using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private LifeBar lifebar;
    [SerializeField] private float health = 100f;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            DecreaseHealth(10f);
            lifebar.UpdateHealthBar(health);
        }
        else if (Input.GetKeyDown(KeyCode.G))
        {
            IncreaseHealth(10f);
            lifebar.UpdateHealthBar(health);
        }
    }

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
    }
}
