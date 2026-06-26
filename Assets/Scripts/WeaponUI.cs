using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] Image weaponIcon;
    [SerializeField] TMP_Text ammoText;

    [SerializeField] Sprite noWeaponSprite;


    //Referencing
    private void Awake()
    {
        References.weaponUI = this;
    }


    //Updates the gun icon to display the passed in sprite
    public void UpdateGunIcon(Sprite weaponImage)
    {
        weaponIcon.sprite = weaponImage;
    }


    //Updates the ammo count to display the passed in integer
    public void UpdateAmmoCount(int currentAmmo)
    {
        ammoText.text = currentAmmo.ToString();
    }


    //Resets the weapon UI, used for when the player throws the weapon
    public void DiscardCurrentUI()
    {
        weaponIcon.sprite = noWeaponSprite;
        ammoText.text = "";
    }


    //Used by EndGoalBehavior to hide the UI when the player completes the level
    public void DisableWeaponUI()
    {
        LeanTween.scale(gameObject, Vector2.zero, 1);
        Destroy(gameObject, 1);
    }
    
}
