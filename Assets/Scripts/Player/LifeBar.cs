using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeBar : MonoBehaviour
{
    RectTransform bar;
    // Start is called before the first frame update
    void Start()
    {
        bar = GetComponent<RectTransform>();
    }
    
    /// <summary>
    /// Actualizar barra de vida al valor de la vida del personaje.
    /// </summary>
    /// <param name="health">Valor de salud especifico (0-100f).</param>
    public void UpdateHealthBar(float health)
    {
        bar.localScale = new Vector3(health * 0.01f, bar.localScale.y, bar.localScale.z);
    }
}
