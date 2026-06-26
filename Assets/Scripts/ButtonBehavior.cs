using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class ButtonBehavior : MonoBehaviour
{
    // BUTTON VARIABLES
    [SerializeField] UnityEvent eventToTrigger;
    [SerializeField] TMP_Text buttonText;

    // HOVER VARIABLES 
    [SerializeField] Vector3 hoverScale;
    [SerializeField] float hoverTweenSpeed;
    [SerializeField] LeanTweenType hoverEaseType;

    // SFX VARIABLES
    [SerializeField] AudioClip hoverSFX;
    [SerializeField] AudioClip clickSFX;


    [SerializeField] MenuBehavior entireMenu;
    

    RectTransform buttonRect;
    Image buttonImage;

    string originalButtonText;
    Color originalButtonColor;

    bool hasPlayedHoverSFX = false;

    //Referencing
    private void Start()
    {
        buttonRect = GetComponent<RectTransform>();
        buttonImage = GetComponent<Image>();

        originalButtonText = buttonText.text;
        originalButtonColor = buttonImage.color;
    }


    //Change button appearance when hovered over, and activate an event when clicked on
    private void Update()
    {
        //Only activates code if button is being hovered over
        if (RectTransformUtility.RectangleContainsScreenPoint(buttonRect, Input.mousePosition))
        {
            
            buttonText.text = "<b>" + originalButtonText + "</b>";
            LeanTween.scale(gameObject, hoverScale, hoverTweenSpeed).setEase(hoverEaseType).setIgnoreTimeScale(true);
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

                if(clickSFX != null)
                {
                    References.soundEffectManager.PlaySoundEffect(clickSFX, Camera.main.ScreenToWorldPoint(transform.position));
                }
            }

        } else
        {
            //Reset the button back to normal
            buttonText.text = originalButtonText;
            LeanTween.scale(gameObject, Vector2.one, hoverTweenSpeed).setEase(hoverEaseType).setIgnoreTimeScale(true);
            buttonImage.color = Color.Lerp(originalButtonColor, Color.black, 0);

            hasPlayedHoverSFX = false;
        }
    }


    
}
