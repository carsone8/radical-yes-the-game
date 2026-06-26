using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCompleteBehavior : MonoBehaviour
{
    [SerializeField] Vector3 cameraOffsetToPlayer;

    [SerializeField] float finalCameraSize;
    [SerializeField] float cameraScaleMultiplier;
    float currentCameraScale;

    [SerializeField] float cameraMoveSpeed;

    
    Vector3 finalCameraVector;


    private void Start()
    {
        Vector2 cameraVector = References.thePlayer.transform.position + cameraOffsetToPlayer;
        finalCameraVector = new Vector3(cameraVector.x, cameraVector.y, -10);

        currentCameraScale = Camera.main.orthographicSize;
    }


    private void Update()
    {
        
        if (currentCameraScale <= finalCameraSize)
        {
            Camera.main.orthographicSize = finalCameraSize;
        }
        else
        {
            currentCameraScale -= Time.deltaTime * cameraScaleMultiplier;
            Camera.main.orthographicSize = currentCameraScale;
        }




        transform.position = Vector3.MoveTowards(transform.position, finalCameraVector, cameraMoveSpeed);
    }


}
