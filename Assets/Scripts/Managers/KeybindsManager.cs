using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeybindsManager : MonoBehaviour
{
    //Variables used at THE VERY FIRST PLAYTHROUGH of the game
    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject keybindsSection;
    


    List<KeybindBehavior> allKeybinds = new List<KeybindBehavior>();

    


    private void Awake()
    {
        References.keybindsManager = this;
       // PlayerPrefs.DeleteAll(); ONLY UNCOMMENT IF YOU WANT TO DELETE SAVE DATA
    }


    //ONLY RUNS AT THE FIRST PLAYTHROUGH
    private void Start()
    {
        if(PlayerPrefs.GetString("jumpKeybind") == "")
        {
            StartCoroutine(FirstPlaythroughProtocol());
        }
    }


    public void AddToKeybindList(KeybindBehavior keybind)
    {
        allKeybinds.Add(keybind);
    }


    // Enables a keybind to make it changeable IF THERE AREN'T ANY KEYBINDS CURRENTLY BEING CHANGED
    public void EnableKeybind(KeybindBehavior selectedKeybind)
    {
        // Check to see if there are any active keybinds being changed -- if there are, DO NOT run the function
        if (CheckEnabledKeybinds())
        {
            return;
        }

        selectedKeybind.enabled = true;
    }


    // Resets ALL keybinds to their default values IF THERE AREN'T ANY KEYBINDS CURRENTLY BEING CHANGED
    public void ResetAllKeybinds()
    {
        // Check to see if there are any active keybinds being changed -- if there are, DO NOT run the function
        if (CheckEnabledKeybinds())
        {
            return;
        }
        
        
        //Goes through each keybind and resets them
        foreach(KeybindBehavior keybind in allKeybinds)
        {
            keybind.ResetKeybind();
        }
    }


    //Goes through the list and returns whether or not a keybind is active (that means it's currently being binded)
    bool CheckEnabledKeybinds()
    {
        foreach (KeybindBehavior keybind in allKeybinds)
        {
            if (keybind.enabled)
            {
                return true;
            }
        }

        // Only happens if all keybinds are disabled
        return false;
    }


    //Used to save all default keybinds without the player knowing when they start up the game for the first time
    IEnumerator FirstPlaythroughProtocol()
    {
        settingsMenu.GetComponent<MenuBehavior>().enabled = false;
        settingsMenu.SetActive(true);

        keybindsSection.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        keybindsSection.SetActive(false);

        settingsMenu.SetActive(false);
        settingsMenu.GetComponent<MenuBehavior>().enabled = true;
    }
}
