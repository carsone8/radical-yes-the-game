using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoneBehavior : BulletBehavior
{
    [SerializeField] float rotationSpeed;
    // THE BOUNCINESS OF THE BONE IS DONE THROUGH ITS MATERIAL


    //Go towards the player when created
    protected override void Start()
    {
        Rigidbody2D boneRB = GetComponent<Rigidbody2D>();

        Vector2 targetPosition = References.thePlayer.transform.position - transform.position;
        boneRB.velocity = targetPosition.normalized * bulletSpeed;
    }


    // Destroy the bone after some time like a regular bullet, but also make it rotate a lot
    protected override void Update()
    {
        base.Update();

        transform.Rotate(0, 0, rotationSpeed);
    }


    
    //BONES ONLY DEAL DAMAGE TO THE PLAYER -- AND ONLY WHEN THEY'RE NOT IN A CANNON
    protected virtual new void OnCollisionEnter2D(Collision2D collision)
    {
        HealthSystem theirHealthSystem = collision.gameObject.GetComponent<HealthSystem>();

        if (References.thePlayer.enabled && theirHealthSystem == References.thePlayer.GetComponent<HealthSystem>())
        {
            theirHealthSystem.TakeDamage(bulletDamage);
            Destroy(gameObject);
        }
    }
}
