using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBehavior : MonoBehaviour
{
    //GAMEPLAY VARAIBLES
    [SerializeField] float launchStrength;
    [SerializeField] float launchDurationSeconds;

    //SFX VARIABLES
    [SerializeField] AudioClip enterSFX;
    [SerializeField] AudioClip launchSFX;

    //OTHER OBJECT VARIABLES
    LineRenderer cannonLineRenderer;
    Rigidbody2D playerRB;
    Coroutine launching;
    bool playerInCannon = false;


    //Referencing
    private void Start()
    {
        cannonLineRenderer = GetComponent<LineRenderer>();
    }


    // Update is used only for when the player is inside the cannon. If not, update DOESN'T DO ANYTHING
    private void Update()
    {
        //DONT DO ANYTHING IF THE PLAYER ISN'T EVEN IN THE CANNON
        if (!playerInCannon)
        {
            return;
        }


        //Rotate the cannon towards the cursor
        Vector3 cannonDirection = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        float rotZ = Mathf.Atan2(cannonDirection.y, cannonDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ);


        // CLICK - launch player towards the cursor
        if (Input.GetMouseButtonDown(0))
        {
            References.thePlayer.enabled = true;
            References.thePlayer.GetComponent<SpriteRenderer>().enabled = true;
            References.thePlayer.transform.rotation = Quaternion.Euler(0, 0, rotZ - 90);
            playerRB.bodyType = RigidbodyType2D.Dynamic;
            launching = StartCoroutine(References.thePlayer.Launch(new Vector2(cannonDirection.x, cannonDirection.y).normalized * launchStrength, launchDurationSeconds));


            References.soundEffectManager.PlaySoundEffect(launchSFX, transform.position);
            cannonLineRenderer.enabled = false;
            playerInCannon = false;
            StartCoroutine(EnableCannon());
        }
    }


    // If the player collides with the cannon, put them in the cannon and let them start aiming it
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerBehavior player = collision.GetComponent<PlayerBehavior>();

        if (player != null && !playerInCannon)
        {
            //Prevents bugs from happening
            References.thePlayer.StopSliding();
            if(launching != null)
            {
                StopCoroutine(launching);
                launching = null;
            }


            //Remove all player movement abilities
            playerRB = References.thePlayer.GetComponent<Rigidbody2D>();
            References.thePlayer.transform.position = transform.position;
            playerRB.velocity = Vector2.zero;
            playerRB.bodyType = RigidbodyType2D.Kinematic;
            
           
            References.thePlayer.GetComponent<SpriteRenderer>().enabled = false;
            References.thePlayer.enabled = false;

            References.soundEffectManager.PlaySoundEffect(enterSFX, transform.position);
            cannonLineRenderer.enabled = true;
            playerInCannon = true;
        }
    }


    // Used only by CannonBehavior to enable its collider after usage
    IEnumerator EnableCannon()
    {
        yield return new WaitForSeconds(launchDurationSeconds);
        GetComponent<CircleCollider2D>().enabled = true;
    }
}
