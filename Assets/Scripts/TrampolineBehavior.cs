using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrampolineBehavior : MonoBehaviour
{
    //GAMEPLAY VARAIBLES
    [SerializeField] float launchDelaySeconds;
    [SerializeField] float launchStrength;
    [SerializeField] Transform directionVector;

    //SFX VARIABLES
    [SerializeField] AudioClip launchSFX;


    

    //If any sort of rigidbody collides with the trampoline, launch them towards the direction of the trampoline
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Rigidbody2D possibleRigidbody = collision.GetComponent<Rigidbody2D>();

        if(possibleRigidbody != null)
        {
            possibleRigidbody.velocity = (directionVector.position - transform.position).normalized * launchStrength;
            References.soundEffectManager.PlaySoundEffect(launchSFX, transform.position);
        }
    }


}
