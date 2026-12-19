using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Background : MonoBehaviour
{
    public SpriteRenderer sprite;
    public float limitLeft;
    public float limitRight;
    public float limitTop;
    public float limitBottom;

    Vector3[] spherePosition = new Vector3[4];

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        limitLeft = transform.position.x - sprite.bounds.extents.x;
        limitRight = transform.position.x + sprite.bounds.extents.x;
        limitTop = transform.position.y + sprite.bounds.extents.y;
        limitBottom = transform.position.y - sprite.bounds.extents.y;
        
        // -----------------------------------------------
        spherePosition[0] = new(limitLeft, transform.position.y);
        spherePosition[1] = new(limitRight, transform.position.y);
        spherePosition[2] = new(transform.position.x, limitTop);
        spherePosition[3] = new(transform.position.x, limitBottom);
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(spherePosition[0], 1f);
        Gizmos.DrawSphere(spherePosition[1], 1f);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(spherePosition[2], 1f);
        Gizmos.DrawSphere(spherePosition[3], 1f);
    }
}
