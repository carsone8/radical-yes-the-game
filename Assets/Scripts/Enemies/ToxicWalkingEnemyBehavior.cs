using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToxicWalkingEnemyBehavior : WalkingEnemyBehavior
{
    //GAMEPLAY VARIABLES
    [SerializeField] GameObject toxicObject;
    [SerializeField] float secondsBetweenToxicSpawning;
    float secondsUntilSpawning;


    //Does everything the walking enemy does, except it spawns toxic every second to make it more annoying
    new void Update()
    {
        base.Update();

        secondsUntilSpawning += Time.deltaTime;

        if (secondsUntilSpawning >= secondsBetweenToxicSpawning)
        {
            Instantiate(toxicObject, transform.position, Quaternion.identity);
            secondsUntilSpawning = 0;
        }
    }
}
