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

    // Start is called before the first frame update
    void Awake()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float targetPositionX = Mathf.Clamp(target.position.x, cameraLimitLeft.position.x, cameraLimitRight.position.x);
        transform.position = new(targetPositionX, 0, -10);
    }
}
