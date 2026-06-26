using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToxicBehavior : MonoBehaviour
{
    //GAMEPLAY VARIABLES
    [SerializeField] float damage;
    [SerializeField] float secondsBetweenDamage;
    [SerializeField] float toxicDurationSeconds;

    float secondsUntilDamage;
    float secondsUntilDestroyed;
    

    HealthSystem playerHealthSystem;

    
    //Referencing
    private void Start()
    {
        playerHealthSystem = References.thePlayer.GetComponent<HealthSystem>();
        secondsUntilDestroyed = toxicDurationSeconds;
    }


    //Destroys the toxic after a little while
    private void Update()
    {
        secondsUntilDestroyed -= Time.deltaTime;

        if(secondsUntilDestroyed <= 0)
        {
            Destroy(gameObject);
        }
    }


    //Damage the player rapidly when they stay in the toxic
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(secondsUntilDamage >= secondsBetweenDamage && collision.GetComponent<HealthSystem>() == playerHealthSystem)
        {
            playerHealthSystem.TakeDamage(damage);
            secondsUntilDamage = 0;
        }
        else
        {
            secondsUntilDamage += Time.deltaTime;
        }
    }


    // TOXIC ALSO DESTROYS ANY BULLETS THAT ENTER IT
    private void OnTriggerEnter2D(Collider2D collision)
    {
        BulletBehavior possibleBullet = collision.GetComponent<BulletBehavior>();

        if(possibleBullet != null && collision.GetComponent<BoneBehavior>() == null)
        {
            Destroy(possibleBullet.gameObject);
        }
    }
}
