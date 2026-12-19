using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    [SerializeField] Background background;
    [SerializeField] Transform targetTransform;

    [SerializeField] float speed;
    [SerializeField] Vector3 offset;


    void Awake()
    {
        targetTransform = GameObject.FindWithTag("Player").transform;
    }

    void Start()
    {
        offset = new (offset.x, transform.position.y - targetTransform.position.y, offset.z);
        //Debug.Log("width: " + background.bounds.extents.x + ", height: " + background.bounds.extents.y);
    }

    void Update()
    {
        // Obtener dimensiones de la camara.
        float cameraHalfHeight = Camera.main.orthographicSize;
        float cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        // Hasta donde llega la camara.
        float limitLeft = background.limitLeft + cameraHalfWidth;
        float limitRight = background.limitRight - cameraHalfWidth;
        float limitTop = background.limitTop - cameraHalfHeight;
        float limitBottom = background.limitBottom + cameraHalfHeight;

        // Posicion del jugador sin salirse de los limites.
        float targetX = Mathf.Clamp(targetTransform.position.x, limitLeft, limitRight);
        float targetY = Mathf.Clamp(targetTransform.position.y + offset.y, limitBottom, limitTop);

        // Actualizar posicion.
        transform.position = new Vector3(targetX, targetY, -10);

    }
}
