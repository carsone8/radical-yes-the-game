using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    // MENU VARIABLES
    [SerializeField] GameObject menuOpenToStartWith;

    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject gameOverMenu;



    GameObject currentMenu; //Keeps track of the current menu open -- inspector not required unless u want to start with it open



    //Referencing
    private void Awake()
    {
        References.canvasManager = this;
    }
    

    //Unfreeze time just in case, and then show a menu at the very start if set in the inspector
    private void Start()
    {
        Time.timeScale = 1;
        if(menuOpenToStartWith != null)
        {
            ShowMenu(menuOpenToStartWith);
        }
    }
    

    //Hides the current menu, and shows the menu passed in. Only one menu should remain active at a time.
    public void ShowMenu(GameObject menuToShow)
    {
        if(currentMenu != null)
        {
            HideCurrentMenu();
        }

        currentMenu = menuToShow;
        currentMenu.SetActive(true);
        References.crosshairManager.SwitchCrosshair(null); //Make cursor visible again
    }

    //Hides the current menu, leaving no menu to be shown on screen
    public void HideCurrentMenu()
    {
        currentMenu.GetComponent<MenuBehavior>().DisableMenu();
        currentMenu = null;
        References.crosshairManager.SetToDefaultCrosshair();
    }


    //Enables or disables the pause menu, freezes time, and does all of this if it isn't game over
    public void TogglePauseMenu()
    {
        if (currentMenu == null && gameOverMenu.activeInHierarchy == false)
        {
            ShowMenu(pauseMenu);
            Time.timeScale = 0;
        } else if(currentMenu = pauseMenu)
        {
            HideCurrentMenu();
            References.soundEffectManager.PlayMainBackgroundMusic();
            Time.timeScale = 1;
        }
    }


    //Loads a scene given by the name of it. This is typically used by buttons when they are clicked
    public void LoadNewScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        
    }


    // Initiates the game over process. It shows the game over menu/animation, and kills the player. That's right, no more player!
    public void GameOver()
    {
        gameOverMenu.SetActive(true);

        //Disable basically everything on the player except for the spriteRenderer, to make the player dead
        References.thePlayer.enabled = false;
        References.thePlayer.GetComponent<Animator>().enabled = false;
        References.thePlayer.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        References.thePlayer.GetComponent<SpriteRenderer>().sprite = References.thePlayer.deathSprite;
    }


    // Reloads the current scene
    public void RestartLevel()
    {
        LoadNewScene(SceneManager.GetActiveScene().name);
    }

    
    //This literally just quits the game. I really don't know what else to tell you, man
    public void QuitGame()
    {
        Application.Quit();
    }


    // DELETES ALL SAVE DATA, USED BY THE BUTTON IN SETTINGS. DO NOT REFERENCED THIS FUNCTION EVER! RAH!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    public void DeleteSaveData()
    {
        PlayerPrefs.DeleteAll();

        // With the way I programmed keybinds & high scores, yeah this stuff kinda needs to be done to prevent the game from breaking...
        References.keybindsManager.ResetAllKeybinds();
        
        for(int i = 0; i < References.highScoreManagers.Count; i++)
        {
            References.highScoreManagers[i].ResetHighScores();
        }
    }



    
}
