using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EndGoalBehavior : MonoBehaviour
{
    //END GOAL VARIABLES
    [SerializeField] TMP_Text endGoalSmabText;
    [SerializeField] float endGoalRotationSpeed;

    //OTHER OBJECT VARIABLES
    [SerializeField] GameObject collectEffect;
    [SerializeField] AudioClip collectSFX;
    [SerializeField] GameObject levelCompleteMenu;


    //Rotates the end goal every frame because it looks cool
    private void Update()
    {
        transform.Rotate(0, endGoalRotationSpeed, 0);
    }


    // If the player touches the end goal, hide all UI, make the camera zoom in on the player, and also disable player controls / other stuff
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerBehavior player = collision.GetComponent<PlayerBehavior>();

        if(player != null)
        {
            //Make sure the player doesn't get murdered at the same time of finishing the level
            References.thePlayer.GetComponent<CapsuleCollider2D>().enabled = false;

            //Hide UI
            References.levelTimer.StopTimer();
            References.weaponUI.DisableWeaponUI();
            References.playerHealthUI.DisableHealthUI();

            //Change crosshair UI back to default
            References.crosshairManager.SwitchCrosshair(null);

            //Make camera zoom in on player
            References.cameraManager.ActivateCameraCompleteMode();
            References.canvasManager.ShowMenu(levelCompleteMenu);
            References.soundEffectManager.ChangeBackgroundMusic(null, 0);

            //Disable behaviors
            References.thePlayer.DisablePlayerControls();

            // Destroy end goal, and throw in some particles cause why not
            References.soundEffectManager.PlaySoundEffect(collectSFX, transform.position);
            Instantiate(collectEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
