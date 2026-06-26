using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuBehavior : MonoBehaviour
{
    [SerializeField] float tweenEnableSpeed;
    [SerializeField] float tweenDisableSpeed;

    [SerializeField] LeanTweenType tweenEnableType;
    [SerializeField] LeanTweenType tweenDisableType;

    [SerializeField] AudioClip menuBackgroundMusic;
    [SerializeField] float backgroundMusicDelay;
    [SerializeField] AudioClip disableAudio;

    bool isTweening;


    //The menu tweens from nothing to its base size when enabled
    private void OnEnable()
    {
        isTweening = true;
        LeanTween.scale(gameObject, Vector2.one, tweenEnableSpeed).setEase(tweenEnableType).setOnComplete(DisableTweening);

        if(menuBackgroundMusic != null)
        {
            References.soundEffectManager.ChangeBackgroundMusic(menuBackgroundMusic, backgroundMusicDelay);
        }

    }

    //This tweens the menu down to nothing
    public void DisableMenu()
    {
        isTweening = true;
        if(disableAudio != null)
        {
            References.soundEffectManager.PlaySoundEffect(disableAudio, Camera.main.ScreenToWorldPoint(transform.position));
        }

        LeanTween.scale(gameObject, Vector2.zero, tweenDisableSpeed).setEase(tweenDisableType).setOnComplete(DisableEntireObject);
    }

    
    // Function used as the tween's callback for when the tween is finished. It hides the object.
    void DisableEntireObject()
    {
        gameObject.SetActive(false);
        DisableTweening();
    }


    //Sets isTweening to false and also disables an animator if it finds one
    void DisableTweening()
    {
        isTweening = false;

        if(GetComponent<Animator>() != null)
        {
            GetComponent<Animator>().enabled = false;
        }
    }


    //Buttons use this to check if the menu is currently being tweened
    public bool GetIsTweening()
    {
        return isTweening;
    }
}
