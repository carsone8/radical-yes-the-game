using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    //HEALTH VARAIBLES (WOW!!!!!!!)
    public float maxHealth;
    float currentHealth;

    [SerializeField] GameObject deathEffect;


    //Variabiling & Updating
    void Start()
    {
        currentHealth = maxHealth;

        //Update the health UI at the start of the game if this health system is attached to the player
        if(GetComponent<PlayerBehavior>() != null)
        {
            References.playerHealthUI.UpdateHealthUI(currentHealth, maxHealth);
        }
    }


    //Takes damage, and destroys the object if health is out. HOWEVER, if this is the player, update health UI and let PlayerHealthUI do the work
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        // This updates the player health UI if this health system is attached to the player. I couldn't figure out how to do it via inheritance :(
        PlayerBehavior possiblePlayer = GetComponent<PlayerBehavior>();
        if(possiblePlayer != null)
        {
            References.playerHealthUI.UpdateHealthUI(currentHealth, maxHealth);
        }

        // ONLY DESTROY THE GAMEOBJECT IF IT ISN'T THE PLAYER - THE PLAYER IS SUPPOSED TO PLAY A CUTSCENE AND DOES THINGS DIFFERENTLY
        if(currentHealth <= 0 && possiblePlayer == null)
        {
            GameObject deathParticles = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(deathParticles, 5);

            Destroy(gameObject);
        }
    }


    // Used by LevelCompletionManager to do some calculations
    public float GetCurrentHealth()
    {
        return currentHealth;
    }


    // Also used by LevelCompletionManager to do some calculations
    public float GetMaxHealth()
    {
        return maxHealth;
    }

    
}
