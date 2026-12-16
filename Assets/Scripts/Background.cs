using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] float offsetY;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(0, Camera.main.transform.position.y + offsetY, 0);
    }
}
