using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBG : MonoBehaviour
{
    [SerializeField] private Transform mainCamera;

    public float[] layerSpeed;
    public GameObject[] layerObject;
    [SerializeField] private float[] layerStartPosition;

    
    void Start()
    {
        for (int i = 0; i < layerObject.Length; i++)
        {
            layerStartPosition[i] = mainCamera.position.x;
        }

        Debug.Log("camera width: "+ mainCamera.GetComponent<Camera>().orthographicSize + ", layer width: " + layerObject[0].GetComponent<SpriteRenderer>().sprite.rect.width);
    }

    void Update()
    {
        for (int i = 0; i < layerObject.Length; i++)
        {
            float distance = mainCamera.position.x * layerSpeed[i];
            layerObject[i].transform.position = new Vector2 (layerStartPosition[i] - distance, layerObject[i].transform.position.y);

            ///-------------------------------------------
            float cameraHalfWidth = mainCamera.GetComponent<Camera>().orthographicSize * 0.5f;
            float layerHalfWidth = 15f;//layerObject[i].GetComponent<SpriteRenderer>().sprite.rect.width * 0.5f;

            if (mainCamera.position.x - cameraHalfWidth < layerObject[i].transform.position.x + layerHalfWidth)
            {
                layerObject[i].transform.position -= 2 * layerHalfWidth * Vector3.right;
            }
            else if (mainCamera.position.x + cameraHalfWidth > layerObject[i].transform.position.x + layerHalfWidth)
            {
                layerObject[i].transform.position += 2 * layerHalfWidth * Vector3.right;
            }
        }

    }
}
