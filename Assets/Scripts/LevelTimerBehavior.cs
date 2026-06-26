using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelTimerBehavior : MonoBehaviour
{
    [SerializeField] TMP_Text timerText;

    float currentTime;
    float finalTime;

    bool levelCompleted = false;

    private void Awake()
    {
        References.levelTimer = this; 
    }


    private void Update()
    {
        if (levelCompleted)
        {
            return;
        }

        currentTime += Time.deltaTime;
        timerText.text = currentTime.ToString("F2");

        // Inform the player that they missed the level time requirement by changing the text color
        if(currentTime >= References.levelManager.GetLevelTimeRequirement())
        {
            timerText.color = Color.red;
        }
    }


    public void StopTimer()
    {
        levelCompleted = true;
        finalTime = currentTime;
        LeanTween.scale(gameObject, Vector2.zero, 1);
    }

    
    // wtf do you think this does ?????
    public float GetFinalTime()
    {
        return finalTime;
    }

}
