using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraBehavior : MonoBehaviour
{
    public Vector2 joltVector;
    [SerializeField] float joltDecayFactor;

    public float screenshakePower;
    [SerializeField] float screenshakeDecayFactor;
    Vector2 screenshakeVector;

    public float cameraMoveSpeed;

    CameraCompleteBehavior cameraCompleteBehavior;


    //Referencing
    private void Awake()
    {
        References.cameraManager = this;
        cameraCompleteBehavior = GetComponent<CameraCompleteBehavior>();
    }


    //Move the camera according to different things like player position / 
    private void Update()
    {
        //Obtain all vector information needed
        Vector2 playerPosition = References.thePlayer.transform.position;
        screenshakeVector = new Vector2(ReturnRandomShakeAmount(), ReturnRandomShakeAmount());

 
        //Add vectors together and modify it so the z axis remains unchanged.
        Vector2 desiredPosition = playerPosition + joltVector + screenshakeVector;
        Vector3 finalPosition = new Vector3(desiredPosition.x, desiredPosition.y, -10);


        //Move the camera
        transform.position = Vector3.MoveTowards(transform.position, finalPosition, cameraMoveSpeed * Time.deltaTime);


        //Weaken jolt/shake vectors over time
        joltVector *= joltDecayFactor;
        screenshakePower *= screenshakeDecayFactor;
    }


    //This is used by THIS SCRIPT ONLY to make the code more readable
    float ReturnRandomShakeAmount()
    {
        return Random.Range(-screenshakePower, screenshakePower);
    }


    // Used by EndGoalBehavior to make the camera move slower towards the player at the end of a level
    public void ActivateCameraCompleteMode()
    {
        cameraCompleteBehavior.enabled = true;
        this.enabled = false;
    }
}
