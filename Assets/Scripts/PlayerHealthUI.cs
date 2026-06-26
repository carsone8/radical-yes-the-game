using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    // LISTS (HEALTHIEST TO WORST)
    [SerializeField] List<Sprite> heartSprites = new List<Sprite>();
    [SerializeField] List<float> healthLevels = new List<float>();


    // OBJECT VARIABLES
    [SerializeField] Image heartImage;
    [SerializeField] Image healthBar;
    [SerializeField] TMP_Text healthBarText;


    // GAME OVER VARIABLES
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] Texture2D bozoCrosshair;


    //Referencing
    private void Awake()
    {
        References.playerHealthUI = this;
    }


    //Set the heart image to display the first sprite
    private void Start()
    {
        heartImage.sprite = heartSprites[0];
    }


    // Used by HealthSystem to update the UI whenever the player is damaged
    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        // HEALTH BAR 
        float healthFraction = currentHealth / maxHealth;

        // GAME OVER - if health is less than or equal to 0, disable the health UI entirely (CanvasManager does the rest)
        if(currentHealth <= 0)
        {
            References.canvasManager.GameOver();
            References.crosshairManager.SwitchCrosshair(bozoCrosshair);
            gameObject.SetActive(false);
            return;
        }


        //Shrink health bar
        healthBar.transform.localScale = new Vector3(healthFraction, healthBar.transform.localScale.y, healthBar.transform.localScale.z);

        //Make health bar a darker red
        healthBar.color = Color.Lerp(Color.black, Color.red, healthFraction);

        //Change text inside of health bar
        healthBarText.text = currentHealth.ToString();


        //HEART SPRITE - Change heart sprite once the health drops below the current health level
        if(heartSprites.Count >= 2 && currentHealth < healthLevels[0])
        {
            //Remove the current health level and sprite from the list (this changes the health level btw)
            healthLevels.RemoveAt(0);
            heartSprites.RemoveAt(0);


            //Change the heart image to the new sprite (well, if there is one...)
            if (heartSprites[0] != null)
            {
                heartImage.sprite = heartSprites[0];
            }
        }
    }


    // Used by scripts like EndGoalBehavior to hide the UI
    public void DisableHealthUI()
    {
        LeanTween.scale(gameObject, Vector2.zero, 1);
    } 
}
