using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Walls : MonoBehaviour
{
    [SerializeField] private Transform wallLeft, wallRight;
    [SerializeField] private Background background;
    BoxCollider2D colliderLeft;
    BoxCollider2D colliderRight;    

    void Awake()
    {
        colliderLeft = wallLeft.GetComponent<BoxCollider2D>();
        colliderRight = wallRight.GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // Colocar las paredes dependiendo del limite del fondo.
        colliderLeft.size = new (colliderLeft.size.x, background.sprite.bounds.extents.y * 2);
        wallLeft.position = new (background.limitLeft - colliderLeft.size.x * 0.5f, background.transform.position.y);

        colliderRight.size = new (colliderRight.size.x, background.sprite.bounds.extents.y * 2);
        wallRight.position = new (background.limitRight + colliderLeft.size.x * 0.5f, background.transform.position.y);
    }
}
