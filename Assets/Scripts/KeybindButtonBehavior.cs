using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class KeybindButtonBehavior : MonoBehaviour
{
    [SerializeField] UnityEvent eventToTrigger;

    [SerializeField] AudioClip hoverSFX;

    [SerializeField] KeybindBehavior keybindChild;
    [SerializeField] MenuBehavior entireMenu;


    RectTransform buttonRect;
    Image buttonImage;

    Color originalButtonColor;

    bool hasPlayedHoverSFX = false;

    //Referencing
    private void Awake()
    {
        buttonRect = GetComponent<RectTransform>();
        buttonImage = GetComponent<Image>();

        originalButtonColor = buttonImage.color;

        // If this is the first time the player has played the game, set keybinds to their default value
        if (PlayerPrefs.GetString(keybindChild.saveName) == "")
        {
            keybindChild.ResetKeybind();
        }
    }


    //UPDATE KEYBIND TEXT
    private void Start()
    {
        keybindChild.GetComponent<TMP_Text>().text = PlayerPrefs.GetString(keybindChild.saveName);
        References.keybindsManager.AddToKeybindList(keybindChild);
    }


    //Change button appearance when hovered over, and activate an event when clicked on
    private void Update()
    {
        //Only activates code if button is being hovered over
        if (RectTransformUtility.RectangleContainsScreenPoint(buttonRect, Input.mousePosition))
        {
            buttonImage.color = Color.Lerp(originalButtonColor, Color.black, 0.1f);


            //Play a sound effect ONCE when hovered over
            if (!hasPlayedHoverSFX && hoverSFX != null)
            {
                References.soundEffectManager.PlaySoundEffect(hoverSFX, Camera.main.ScreenToWorldPoint(transform.position));
                hasPlayedHoverSFX = true;
            }


            //Trigger an event if the player clicks!!!!!!!!!
            if (Input.GetMouseButtonDown(0) && !entireMenu.GetIsTweening())
            {
                eventToTrigger.Invoke();
            }

        }
        else
        {
            //Reset the button back to normal
            buttonImage.color = Color.Lerp(originalButtonColor, Color.black, 0);

            hasPlayedHoverSFX = false;
        }
    }



}
