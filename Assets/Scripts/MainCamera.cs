using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float speed;
    [SerializeField] Transform cameraLimitLeft;
    [SerializeField] Transform cameraLimitRight;
    [SerializeField] Vector3 targetPosition;
    [SerializeField] Vector3 offset = new(0, -3.11f, 0);

    private float lastX;
    [SerializeField] private int cameraDirection = 0;

    void Awake()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float targetPositionX = Mathf.Clamp(target.position.x, cameraLimitLeft.position.x, cameraLimitRight.position.x);
        transform.position = new Vector3(targetPositionX, 0, -10) + offset;
        
        cameraDirection = transform.position.x >= lastX ? 1 : -1;

        //Debug.Log("LastX: " + lastX + ", X: " + transform.position.x);
    }
    void LateUpdate()
    {
        lastX = transform.position.x;
    }

    /// <summary>
    /// Ultima direccion a la que se movio la camara. (todavia no funciona)
    /// </summary>
    /// <returns>1 = derecha, -1 = izquierda</returns>
    private int Direction2D()
    {
        return cameraDirection;
    }
}
