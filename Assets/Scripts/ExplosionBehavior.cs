using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ExplosionBehavior : MonoBehaviour
{
    // GAMEPLAY VARIABLES
    public float explosionDamage;
    public float explosionLifetimeInSeconds;
    public float maxExplosionSize;
    public float screenshakeAmount;

    // SFX
    [SerializeField] AudioClip explosionSFX;


    float currentExplosionLifetime = 0;

    private void Start()
    {
        References.cameraManager.screenshakePower += screenshakeAmount;
        References.soundEffectManager.PlaySoundEffect(explosionSFX, transform.position);
    }

    //Increases the size of the explosion as time goes on, and destroys the game object after the explosion is completed
    private void Update()
    {
        currentExplosionLifetime += Time.deltaTime;

        // increases explosion scale depending on explosion duration
        float explosionSizeFraction = currentExplosionLifetime / explosionLifetimeInSeconds;
        float explosionScale = maxExplosionSize * explosionSizeFraction;
        transform.localScale = new Vector3(explosionScale, explosionScale, explosionScale);


        if(currentExplosionLifetime >= explosionLifetimeInSeconds)
        {
            Destroy(gameObject);
        }
    }

    // If the explosion collides with a health system, deal damage to them
    private void OnTriggerEnter2D(Collider2D collision)
    {
        HealthSystem theirHealthSystem = collision.GetComponent<HealthSystem>();

        if (theirHealthSystem != null)
        {
            theirHealthSystem.TakeDamage(explosionDamage);
        }
    }

    // Used by WeaponBehavior to make the explosion more powerful depending on how many bullets are left when thrown
    public void BulletBonus(float extraDamage, float extraScale)
    {
        explosionDamage += extraDamage;
        maxExplosionSize += extraScale;
    }
}
