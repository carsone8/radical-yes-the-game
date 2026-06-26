using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] float timeToBeatMaxRank;

    int totalEnemies;
    int enemiesDefeated;


    //Referencing
    private void Awake()
    {
        References.levelManager = this;
    }


    // Used by level completion manager
    public float GetLevelTimeRequirement()
    {
        return timeToBeatMaxRank;
    }


    // All of the enemies reference this to help the level keep track of all of them
    public void IncreaseTotalEnemyCount()
    {
        totalEnemies++;
    }


    public void IncreaseDefeatedEnemiesCount()
    {
        enemiesDefeated++;
    }


    // Used by level completion manager
    public int GetTotalEnemies()
    {
        return totalEnemies;
    }


    // Used by level completion manager
    public int GetEnemiesDefeated()
    {
        return enemiesDefeated;
    }
}
