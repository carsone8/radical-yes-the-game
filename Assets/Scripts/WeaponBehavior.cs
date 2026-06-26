using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering;

public class WeaponBehavior : MonoBehaviour
{
    // GAMEPLAY VARIABLES
    public int maxAmmo;
    [SerializeField] int bulletsToShoot;
    [SerializeField] float secondsBetweenShots;
    [SerializeField] float joltAmount;


    // BULLETS
    [SerializeField] GameObject bulletObject;
    [SerializeField] Transform bulletSpawnTransform;


    //THROWING & EXPLOSIONS
    [SerializeField] float weaponThrowSpeed;
    [SerializeField] float spinSpeedWhenThrown;
    [SerializeField] GameObject weaponExplosion;

    // The # of bullets remaining will be added up using these values, making the explosion more powerful the more bullets you have 
    [SerializeField] float explosionDamageIncPB; // (IncPB = Increase Per Bullet)
    [SerializeField] float explosionScaleIncPB;
    [SerializeField] float explosionScreenshakeIncPB;


    // SOUND EFFECTS & UI
    [SerializeField] AudioClip shootSFX;
    [SerializeField] AudioClip outOfAmmoSFX;
    [SerializeField] AudioClip throwSFX;

    [SerializeField] Sprite weaponUISprite;
    [SerializeField] Texture2D weaponCrosshair;

    // OBJECT REFERENCE VARIABLES
    Animator weaponAnimator;
    SpriteRenderer weaponSprite;
    Rigidbody2D weaponRB;
    BoxCollider2D weaponCollider;

    // THE VARIABLES THAT KEEP TRACK OF STUFF VARIABLES
    int currentAmmo;
    float secondsSinceLastShot;
    bool isThrown;


    //Referencing that needs to be done when picked up (specifically gunAnimator)
    private void Awake()
    {
        weaponAnimator = GetComponent<Animator>();
        weaponSprite = GetComponent<SpriteRenderer>();
        weaponRB = GetComponent<Rigidbody2D>();
        weaponCollider = GetComponent<BoxCollider2D>();

        currentAmmo = maxAmmo;
        secondsSinceLastShot = secondsBetweenShots;
    }


    //Turns on weapon idle animation, and sets up the UI related to that weapon
    private void OnEnable()
    {
        // Change the weapon animation to not be spinning
        weaponAnimator.SetBool("isEquipped", true);

        //Update weapon UI to display the right gun image & ammo
        References.weaponUI.UpdateGunIcon(weaponUISprite);
        References.weaponUI.UpdateAmmoCount(currentAmmo);

        //Change crosshair to match the weapon
        References.crosshairManager.SwitchCrosshair(weaponCrosshair);
    }


    //Rotates the gun according to the cursor when in use. If the gun is thrown, spin it around
    private void Update()
    {
        //Don't do anything else if the gun is already unusable in the first place
        if (isThrown)
        {
            transform.Rotate(0, 0, spinSpeedWhenThrown);
            return;
        }

        secondsSinceLastShot += Time.deltaTime; // Keeps track of unload speed



        // This is the code that rotates & flips the gun to face the cursor
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector3 rotation = (mousePosition - transform.position).normalized;

        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        if(Mathf.Abs(rotZ) > References.thePlayer.transform.rotation.z + 90)
        {
            weaponSprite.flipY = true;
            References.thePlayer.SwapWeaponPosition("left");
        } else
        {
            weaponSprite.flipY = false;
            References.thePlayer.SwapWeaponPosition("right");
        }

        transform.rotation = Quaternion.Euler(0, 0, rotZ);
    }


    //Fires a prefab (bullet) towards the cursor, and keeps track of ammo and screen jolt afterwards.
    //Does not shoot if out of ammo, or if unloading ammo too quickly.
    public void Fire()
    {
        // Stops the function if out of ammo or if the player is shooting faster than the weapon's unload speed
        if(currentAmmo <= 0)
        {
            References.soundEffectManager.PlaySoundEffect(outOfAmmoSFX, transform.position);
            return;
        } 
        else if (secondsSinceLastShot < secondsBetweenShots)
        {
            return;
        }


        //Creates as many bullets to your heart's desire, and does all the updating so you don't have to worry about it
        for (int i = 0; i < bulletsToShoot; i++)
        {
            //Create a bullet and play a SFX
            GameObject newBullet = Instantiate(bulletObject, bulletSpawnTransform.position, Quaternion.identity);
            References.soundEffectManager.PlaySoundEffect(shootSFX, bulletSpawnTransform.position);

            //Update ammo count
            currentAmmo -= 1;
            References.weaponUI.UpdateAmmoCount(currentAmmo);

            //Screen Jolt
            if (weaponSprite.flipY)
            {
                References.cameraManager.joltVector = Vector2.right * joltAmount;
            }
            else
            {
                References.cameraManager.joltVector = Vector2.left * joltAmount;
            }
        }

        secondsSinceLastShot = 0; // Reset the timer after all bullets have been created
    }


    //Throws the weapon towards the cursor, disabling weapon functionality
    public void ThrowWeapon()
    {
        isThrown = true;
        References.weaponUI.DiscardCurrentUI();
        References.soundEffectManager.PlaySoundEffect(throwSFX, transform.position);
        

        //Gets direction to throw, and throws the gun there
        Vector3 directionToThrow = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        weaponRB.bodyType = RigidbodyType2D.Dynamic;
        weaponRB.velocity = new Vector2(directionToThrow.x, directionToThrow.y).normalized * weaponThrowSpeed;

        weaponCollider.enabled = true;
        References.crosshairManager.SetToDefaultCrosshair();
        
    }


    //Destroy the gun IF it did not hit the player (this function will only trigger AFTER thrown)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<PlayerBehavior>() == null)
        {
            GameObject explosion = Instantiate(weaponExplosion, transform.position, Quaternion.identity);

            ExplosionBehavior explosionBehavior = explosion.GetComponent<ExplosionBehavior>();
            explosionBehavior.BulletBonus(explosionDamageIncPB * currentAmmo, explosionScaleIncPB * currentAmmo);
            
            Destroy(gameObject);
        }
    }
}
