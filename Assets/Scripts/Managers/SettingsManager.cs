using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    // These are the objects that keep track of what section is open
    [SerializeField] ButtonBehavior currentActiveSectionButton;
    [SerializeField] GameObject currentSettingsMenu;


    //Disables the button when you click it, so it keeps the hovered look. It enables the button that was active before.
    public void SwitchSectionButton(ButtonBehavior newSectionButton)
    {
        if(currentActiveSectionButton != null)
        {
            currentActiveSectionButton.enabled = true;
        }

        currentActiveSectionButton = newSectionButton;
        currentActiveSectionButton.enabled = false;
    }


    // Disables the current menu, and enables the new one given
    public void SwitchSettingsMenu(GameObject newSettingsMenu)
    {
        if(currentSettingsMenu != null)
        {
            currentSettingsMenu.SetActive(false);
        }

        currentSettingsMenu = newSettingsMenu;
        currentSettingsMenu.SetActive(true);
    }

    
}
