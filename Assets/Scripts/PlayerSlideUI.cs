using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSlideUI : MonoBehaviour
{
    public Color fullSpeedColor;
    public Color slowSpeedColor;

    Image slideProgressBar;


    //Referencing
    private void Awake()
    {
        References.playerSlideUI = this;
        slideProgressBar = GetComponent<Image>();
    }


    // HIDE THIS OBJECT AFTER ALL REFERENCING IS DONE
    private void Start()
    {
        gameObject.SetActive(false);
    }


    // Make sure the slide bar is above the player while active
    private void Update()
    {
        transform.position = Camera.main.WorldToScreenPoint(References.thePlayer.transform.position + Vector3.up);
    }


    // Shrinks / darkens the slide bar depending on how much time is left until the slide is useless (Used by PlayerBehavior)
    public void UpdateSlideUI(float slideFraction)
    {
        if(slideFraction <= 0)
        {
            slideFraction = 0;
        }

        transform.localScale = new Vector3(slideFraction, transform.localScale.y, transform.localScale.z);
        slideProgressBar.color = Color.Lerp(slowSpeedColor, fullSpeedColor, slideFraction);
    }
}
