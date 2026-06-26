using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] protected float damage;

    // DEATH VARAIBLES
    [SerializeField] protected GameObject deathEffect;
    [SerializeField] protected AudioClip deathSFX;


    // Tell the level manager to increase total enemy count (this object is most indubitably an enemy, my good bruv bozo)
    protected virtual void Start()
    {
        References.levelManager.IncreaseTotalEnemyCount();
    }


    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerBehavior possiblePlayer = collision.gameObject.GetComponent<PlayerBehavior>();

        if(possiblePlayer != null)
        {
            possiblePlayer.GetComponent<HealthSystem>().TakeDamage(damage);
        }
    }


    // IF ENEMY IS DEFEATED - inform levelManager
    protected virtual void OnDestroy()
    {
        References.levelManager.IncreaseDefeatedEnemiesCount();
    }
}
