using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighScoreManager : MonoBehaviour
{
    public string buttonLevelName;
    public Image highScoreRankImage;
    public TMP_Text highScoreTimeText;

    bool isFinalRank;
    Sprite currentFinalRank;

    // Final Rank stuff (spaghetti code alert)
    [SerializeField] List<Sprite> finalRankSpritesLowestToHighest = new List<Sprite>();
    [SerializeField] List<float> finalRankLevelsLowestToHighest = new List<float>();

    List<Sprite> finalRankSprites;
    List<float> finalRankLevels;


    //Referencing & saving the original contents of the lists
    private void Awake()
    {
        References.highScoreManagers.Add(this);

        finalRankSprites = finalRankSpritesLowestToHighest;
        finalRankLevels = finalRankLevelsLowestToHighest;
    }


    //Set the high scores when the player first enters the level select screen
    private void Start()
    {
        SetHighScores();
    }


    // This sets the high scores (*****SPAGHETTI CODE!!!!!!!!!!!!!!!!!!!!!*****)
    public void SetHighScores()
    {
        //Revert the lists back to their original contents
        finalRankSpritesLowestToHighest = finalRankSprites;
        finalRankLevelsLowestToHighest = finalRankLevels;


        string highScoreRankPercentage = "highscore_rank_" + buttonLevelName;
        string highScoreTime = "highscore_time_" + buttonLevelName;

        //THIS MEANS THE PLAYER HAS BOZO RANK, ELSE IF DO THE ACTUAL RANK (MAJOR SPAGHETTI CODE ALERT)
        if (PlayerPrefs.GetFloat(highScoreRankPercentage) == 0 && PlayerPrefs.GetString(highScoreTime) != "")
        {
            highScoreRankImage.sprite = finalRankSpritesLowestToHighest[0];
            highScoreTimeText.text = PlayerPrefs.GetString(highScoreTime);

            gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetFloat(highScoreRankPercentage) != 0 && PlayerPrefs.GetString(highScoreTime) != "")
        {
            // GET THE FINAL RANK
            while (!isFinalRank)
            {
                //Sees if your rank is higher than the current level. If it is, remove that from the list and repeat the cycle until it finds ur rank
                //WARNING - this if statement will return an error and break the game if finalRankLevels is equal to 0
                if (PlayerPrefs.GetFloat(highScoreRankPercentage) >= finalRankLevelsLowestToHighest[0])
                {
                    currentFinalRank = finalRankSpritesLowestToHighest[0];

                    if (finalRankSpritesLowestToHighest[0] != null)
                    {
                        finalRankSpritesLowestToHighest.RemoveAt(0);
                        finalRankLevelsLowestToHighest.RemoveAt(0);
                    }
                }
                else
                {
                    isFinalRank = true;
                }


                // If the player ends up with a perfect score, just end the loop to prevent everything from breaking
                if (finalRankLevelsLowestToHighest.Count == 0)
                {
                    isFinalRank = true;
                }
            }

            highScoreRankImage.sprite = currentFinalRank;
            highScoreTimeText.text = PlayerPrefs.GetString(highScoreTime);
            gameObject.SetActive(true);
        }
    }


    //Resets highscore image & text -- used by CanvasManager when deleting all save data
    public void ResetHighScores()
    {
        highScoreRankImage.sprite = null;
        highScoreTimeText.text = "00:00";
    }
}
