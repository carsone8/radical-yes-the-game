using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    //GAMEPLAY VARIABLES
    [SerializeField] protected float bulletDamage;
    [SerializeField] protected float bulletSpeed;

    [SerializeField] float bulletLifetimeInSeconds; // How long the bullet lasts before it's destroyed
    float secondsUntilDestroyed;

    //OBJECT VARIABLES
    protected Rigidbody2D bulletRB;


    //Referencing
    protected virtual void Awake()
    {
        bulletRB = GetComponent<Rigidbody2D>();
        secondsUntilDestroyed = bulletLifetimeInSeconds;
    }


    //Moves the bullet towards the cursor, and also rotates it to face the cursor as well
    protected virtual void Start()
    {
        Vector3 bulletDirection = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        bulletRB.velocity = new Vector2(bulletDirection.x, bulletDirection.y).normalized * bulletSpeed;

        float rotZ = Mathf.Atan2(bulletDirection.y, bulletDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ);
    }


    //Destroys the bullet after it has existed for a certain amount of time
    protected virtual void Update()
    {
        secondsUntilDestroyed -= Time.deltaTime;

        if(secondsUntilDestroyed <= 0)
        {
            Destroy(gameObject);
        }

    }


    //If the bullet comes in contact with a health system, destroy the bullet and deal damage to them
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        HealthSystem theirHealthSystem = collision.gameObject.GetComponent<HealthSystem>();

        if(theirHealthSystem != null)
        {
            theirHealthSystem.TakeDamage(bulletDamage);
            Destroy(gameObject);
        }
    }
}
