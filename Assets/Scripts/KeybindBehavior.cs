using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeybindBehavior : MonoBehaviour
{
    public string saveName; //Used by KeybindButtonBehavior to update the keybind text
    public string defaultKeybind; //Used by KeybindButtonBehavior to update the keybind text

    
    [SerializeField] KeybindButtonBehavior buttonParent;
    [SerializeField] TMP_Text keybindText; // This is SerializeField because the button needs the reference in case this is the first time the game has ran


    // Change text
    private void OnEnable()
    {
        buttonParent.enabled = false;
        keybindText.text = "Input Key";
    }


    // Listens for any key pressed, and saves it
    private void Update()
    {
        //Checks if any key is pressed
        if (Input.anyKeyDown)
        {
            //This does... something. I found it after like an hour
            foreach (char c in Input.inputString)
            {
                string newKeybind = c.ToString().ToUpper();

                //Only assign the new keybind if its a key, not some stuff like enter / space (yes, ik its weird with the space button)
                if(newKeybind == "")
                {
                    newKeybind = defaultKeybind;
                }

                keybindText.text = newKeybind;

                PlayerPrefs.SetString(saveName, newKeybind);
                PlayerPrefs.Save();

                this.enabled = false;
                buttonParent.enabled = true;
            }
        }
    }


    // Resets the keybind back to its default value (used by the reset button UI)
    public void ResetKeybind()
    {
        if (this.enabled)
        {
            return;
        }

        keybindText.text = defaultKeybind;
        PlayerPrefs.SetString(saveName, defaultKeybind);
        PlayerPrefs.Save();
    }


    //If the player just leaves the screen without assigning a keybind, then revert to its default
    private void OnDisable()
    {
        if(keybindText.text == "Input Key")
        {
            keybindText.text = PlayerPrefs.GetString(saveName);

            this.enabled = false;
            buttonParent.enabled = true;
        }
    }


}
