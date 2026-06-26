using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBarrierBehavior : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        HealthSystem possibleHealthSystem = collision.gameObject.GetComponent<HealthSystem>();

        // If the object has a health system, destroy it through that. If not, just destroy the game
        if(possibleHealthSystem != null)
        {
            possibleHealthSystem.TakeDamage(99999);
        } else
        {
            Destroy(collision.gameObject);
        }
    }
}
