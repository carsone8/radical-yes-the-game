using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelCompletionManager : MonoBehaviour
{
    //HIGH SCORE VARIABLES
    [SerializeField] GameObject highScoreText;
    bool highScoreAchieved;


    // STATS TEXT VARIABLES
    [SerializeField] TMP_Text levelTimeText;
    [SerializeField] TMP_Text enemiesDefeatedText;
    [SerializeField] TMP_Text healthRemainingText;


    // THE BOTTOM BUTTON VARIABLES
    [SerializeField] GameObject nextLevelBTN;
    [SerializeField] GameObject restartBTN;
    [SerializeField] GameObject mainMenuBTN;


    // FINAL RANK VARIABLES (lists are lowest rank to highest rank)
    [SerializeField] Image finalRankImage;
    [SerializeField] List<Sprite> finalRankSpritesLowestToHighest = new List<Sprite>();
    [SerializeField] List<float> finalRankLevelsLowestToHighest = new List<float>();
    [SerializeField] List<AudioClip> finalRankSoundEffectsLowestToHighest = new List<AudioClip>();

    bool isFinalRank = false;
    Sprite currentFinalRank;
    AudioClip currentSoundEffect;


    // Used to delay the bottom buttons, so we can play the full final rank SFX AND THEN show it. Let the player bask in the glory of their rank
    TweenScale finalRankTweenScript;
    float timeUntilTheButtonsShowUp;
    
    
    
    // Set each of the text to display accurate stats, and also calculate the final rank using stats
    private void Start()
    {
        //Referencing to make code more readable and to prevent several GetComponent references
        HealthSystem playerHealthSystem = References.thePlayer.GetComponent<HealthSystem>();
        finalRankTweenScript = finalRankImage.GetComponent<TweenScale>();


        // LEVEL STATS TEXT!!!!!!!!!!!

        //Update final time text
        levelTimeText.text = "<b>Level Time: </b>" + References.levelTimer.GetFinalTime().ToString("F2");

        //Update enemies defeated text
        enemiesDefeatedText.text = "<b>Enemies Defeated: </b>" + References.levelManager.GetEnemiesDefeated()
        + "/" + References.levelManager.GetTotalEnemies();

        //SUpdate health remaining text
        healthRemainingText.text = "<b>Health Remaining: </b>" + playerHealthSystem.GetCurrentHealth();




        //// FINAL SCORE CALCULATION!!!!!!!!!!!!
        
        // Time calculation
        float timePercentage = References.levelManager.GetLevelTimeRequirement() / References.levelTimer.GetFinalTime();
        if (timePercentage >= 1)
        {
            timePercentage = 1; // Reset it back to 1 if player finished the level too fast like a true smabber does!!!!!!!!!
        }


        // Enemy calculation (checks to see if there are even any enemies in the level, if there aren't the player gets an 100% anyways)
        float enemyPercentage;
        if(References.levelManager.GetTotalEnemies() == 0)
        {
            enemyPercentage = 1;
        } else
        {
            //I HAVE TO TURN THE INTS INTO FLOATS, BECAUSE WHEN YOU DIVIDE TWO INTS TOGETHER IT WILL RETURN ANOTHER INT!!!!! (AKA 0 OR 1!!!!!!)
            float enemiesDefeated = References.levelManager.GetEnemiesDefeated();
            float totalEnemies = References.levelManager.GetTotalEnemies();
            enemyPercentage = enemiesDefeated / totalEnemies;
        }


        // Health calculation
        float healthPercentage = playerHealthSystem.GetCurrentHealth() / playerHealthSystem.GetMaxHealth();
        
        if(playerHealthSystem.GetCurrentHealth() == 1)
        {
            healthPercentage = 0; // We still gotta make the bozo rank possible to obtain, you know?
        }


        // FINAL PERCENTAGE
        float finalPercentage = (timePercentage + enemyPercentage + healthPercentage) / 3;
        float finalScore = 100 * finalPercentage;


        // GET THE FINAL RANK
        while (!isFinalRank)
        {
            //Sees if your rank is higher than the current level. If it is, remove that from the list and repeat the cycle until it finds ur rank
            //WARNING - this if statement will return an error and break the game if finalRankLevels is equal to 0
            if (finalScore >= finalRankLevelsLowestToHighest[0])
            {
                currentFinalRank = finalRankSpritesLowestToHighest[0];
                currentSoundEffect = finalRankSoundEffectsLowestToHighest[0];

                if (finalRankSpritesLowestToHighest[0] != null)
                {
                    finalRankSpritesLowestToHighest.RemoveAt(0);
                    finalRankLevelsLowestToHighest.RemoveAt(0);
                    finalRankSoundEffectsLowestToHighest.RemoveAt(0);
                }
            } else
            {
                isFinalRank = true;
            }


            // If the player ends up with a perfect score, just end the loop to prevent everything from breaking
            if(finalRankLevelsLowestToHighest.Count == 0)
            {
                isFinalRank = true;
            }
        }


        // SET THE FINAL RANK
        finalRankImage.sprite = currentFinalRank;
        finalRankImage.GetComponent<TweenScale>().tweenSFX = currentSoundEffect;

        timeUntilTheButtonsShowUp = currentSoundEffect.length - 0.5f;
        
        // HIGH SCORE SAVING -- highscore_rankortime_levelname
        string highscoreRankPercentage = "highscore_rank_" + SceneManager.GetActiveScene().name;
        string highScoreTime = "highscore_time_" + SceneManager.GetActiveScene().name;

        //If the save doesn't exist yet, or if the final score is higher than the saved highscore, then save that score & the level time with it
        if (PlayerPrefs.GetFloat(highscoreRankPercentage) == 0 || finalScore > PlayerPrefs.GetFloat(highscoreRankPercentage))
        {
            PlayerPrefs.SetFloat(highscoreRankPercentage, finalScore);
            PlayerPrefs.SetString(highScoreTime, References.levelTimer.GetFinalTime().ToString("F2"));
            PlayerPrefs.Save();

            highScoreAchieved = true;
        }

    }


    private void Update()
    {
        // If the final rank's tween script is disabled, that means the sprite is now fully visible
        if (!finalRankTweenScript.enabled)
        {
            timeUntilTheButtonsShowUp -= Time.deltaTime;


            //If the audio is finished playing, THEN we can show the buttons
            if(timeUntilTheButtonsShowUp <= 0)
            {
                nextLevelBTN.SetActive(true);
                restartBTN.SetActive(true);
                mainMenuBTN.SetActive(true);

                //SHOWS THE HIGH SCORE TEXT IF IT WAS ACHIEVED
                highScoreText.SetActive(highScoreAchieved);
            }

              
        }
    }
}
