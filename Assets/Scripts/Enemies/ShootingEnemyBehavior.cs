using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingEnemyBehavior : EnemyBehavior
{
    // PROJECTILE / SHOOTING VARIABLES
    [SerializeField] GameObject projectileToShoot;
    [SerializeField] float range;
    [SerializeField] float secondsBetweenShots;
    float secondsUntilNextShot;

    [SerializeField] float rotationSpeed;

    // EFFECT VARIABLES
    [SerializeField] AudioClip shootSFX;

    


    //Fires a new bullet when ready and also rotates the enemy around because why not
    private void Update()
    {
        transform.Rotate(0, 0, rotationSpeed);

        if (!References.thePlayer.enabled)
        {
            return;
        }

        float distanceFromPlayer = Vector2.Distance(transform.position, References.thePlayer.transform.position);


        //Shoot at the player if they are in range, and ready to fire another shot
        if (distanceFromPlayer <= range && secondsUntilNextShot >= secondsBetweenShots)
        {
            Instantiate(projectileToShoot, transform.position, Quaternion.identity);
            References.soundEffectManager.PlaySoundEffect(shootSFX, transform.position);
            secondsUntilNextShot = 0;
        } 
        else
        {
            secondsUntilNextShot += Time.deltaTime;
        }
    }


    // If ANYTHING but a bone collides with the enemy, destroy it. This enemy is meant to be really annoying but also really fragile
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<BoneBehavior>() == null)
        {
            References.soundEffectManager.PlaySoundEffect(deathSFX, transform.position);

            GameObject deathParticles = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(deathParticles, 5);

            Destroy(gameObject);
        }
    }
}
