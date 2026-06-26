using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TweenScale : MonoBehaviour
{
    [SerializeField] float tweenSpeed;
    [SerializeField] float tweenDelayInSeconds;
    [SerializeField] LeanTweenType easeType;
    public AudioClip tweenSFX; //This is public so LevelCompletionManager can change the final rank's sound effect


    //Tween when the gameObject is enabled you bozo
    private void OnEnable()
    {
        StartCoroutine(Tween());
    }


    //Waits for the delay, then tweens the object to its full size. It will play a sound effect if available and then turn this script off
    IEnumerator Tween()
    {
        yield return new WaitForSeconds(tweenDelayInSeconds);
        LeanTween.scale(gameObject, Vector2.one, tweenSpeed).setEase(easeType).setOnComplete(ActivatePossibleButton);

        if(tweenSFX != null)
        {
            References.soundEffectManager.PlaySoundEffect(tweenSFX, Camera.main.ScreenToWorldPoint(transform.position));
        }

        this.enabled = false;
    }


    //The tween script will enable any ButtonBehavior if it finds one on the gameObject. Used after the gameObject is finished tweening
    void ActivatePossibleButton()
    {
        ButtonBehavior possibleButton = GetComponent<ButtonBehavior>();

        if(possibleButton != null)
        {
            possibleButton.enabled = true;
            
        }
    }



    //This is literally only used for the final rank calculation. That's it.
    public float GetTweenSpeed()
    {
        return tweenSpeed;
    }
}
