using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PlayerBehavior : MonoBehaviour
{
    // GAMEPLAY VARIABLES
    public float speed;
    public float jumpStrength;
    public float groundPoundStrength;

    
    // DASHING VARIABLES 
    public float dashStrength;
    public float dashDurationSeconds;
    bool isDashing;
    TrailRenderer dashTrail;


    //SLIDING VARIABLES
    [SerializeField] float maxSlideSpeed;
    [SerializeField] float slideDurationSeconds;
    [SerializeField] float slideCooldownSeconds;
    float timeLeftToSlide;
    float currentSlideSpeedMultiplier;
    float timeUntilSlideAvailable;
    bool firstTimeSliding;
    bool canSlide;
    bool isSliding;


    //CANNON VARIABLES
    bool isGettingLaunched;


    // GROUND CHECK VARIABLES
    [SerializeField] float groundCheckRadius;
    [SerializeField] Transform groundCheck;


    // WALL JUMP VARIABLES
    [SerializeField] float wallJumpStrength;
    [SerializeField] float wallCheckRadius;
    [SerializeField] Transform wallCheck;
    Coroutine wallJumping;


    // WEAPON VARIABLES
    public WeaponBehavior currentWeapon;
    [SerializeField] Transform weaponPositionRight;
    [SerializeField] Transform weaponPositionLeft;
    Transform currentWeaponTransform;


    // OBJECT VARIABLES
    Rigidbody2D playerRB;
    SpriteRenderer playerSprite;
    Animator playerAnimator;
    LayerMask groundLayer;
    CapsuleCollider2D mainCollider;
    BoxCollider2D slideCollider;


    // SOUND EFFECT VARIABLES
    [SerializeField] AudioClip jumpSFX;
    [SerializeField] AudioClip dashSFX;


    // SPRITE VARIABLES
    public Sprite deathSprite; //accessed by canvasBehavior to make game over funnier


    //KEYBIND VARIABLES
    KeyCode jumpKeybind;
    KeyCode dashKeybind;
    KeyCode slideKeybind;
    KeyCode groundPoundKeybind;


    //Referencing
    private void Awake()
    {
        References.thePlayer = this;
    }


    //Referencing + Keybinds
    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        playerAnimator = GetComponent<Animator>();
        dashTrail = GetComponent<TrailRenderer>();
        mainCollider = GetComponent<CapsuleCollider2D>();
        slideCollider = GetComponent<BoxCollider2D>();

        groundLayer = LayerMask.GetMask("Ground");

        currentWeaponTransform = weaponPositionRight;
        timeUntilSlideAvailable = slideCooldownSeconds;


        //KEYBINDS - make the code more goddamn readable and to already have a reference of it beforehand
        jumpKeybind = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("jumpKeybind"));
        dashKeybind = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("dashKeybind"));
        slideKeybind = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("slideKeybind"));
        groundPoundKeybind = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("groundPoundKeybind"));

    }


    //Makes the player move by doing approximatey 555,555 checks every frame (5????? is that a tadc episode 5 reference?????? no way???? help)
    private void Update()
    {
        float horizontalMovement = Input.GetAxisRaw("Horizontal") * speed;


        //Flip the player sprite to face where the direction the player is moving
        if (horizontalMovement > 0)
        {
            playerSprite.flipX = false; // Facing right
            wallCheck.position = new Vector2(transform.position.x + 0.6f, wallCheck.position.y);
        } else if(horizontalMovement < 0)
        {
            playerSprite.flipX = true; // Facing left
            wallCheck.position = new Vector2(transform.position.x - 0.6f, wallCheck.position.y);
        }


        // PAUSE GAME
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            References.canvasManager.TogglePauseMenu();
        }


        // JUMP & WALL JUMP - if currently grounded or next to a wall
        if (Input.GetKeyDown(jumpKeybind) && CheckGround())
        {
            Jump(1);
        } else if(Input.GetKeyDown(jumpKeybind) && CheckWall())
        {
            if(wallJumping != null)
            {
                StopCoroutine(wallJumping);
                wallJumping = null;
            }

            //Make the player jump in the air and go backwards for a second
            Jump(1);
            Vector2 wallJumpVector = new Vector2((transform.position.x - wallCheck.position.x) * wallJumpStrength, playerRB.velocity.y);

            //Flip the player to make them face the correct direction
            if(wallJumpVector.x < 0)
            {
                playerSprite.flipX = true; // Is jumping to the left
                wallCheck.position = new Vector2(transform.position.x - 0.6f, wallCheck.position.y);
            } else
            {
                playerSprite.flipX = false; // Is jumping to the right
                wallCheck.position = new Vector2(transform.position.x + 0.6f, wallCheck.position.y);
            }

            wallJumping = StartCoroutine(Launch(wallJumpVector, 0.5f));
        }




        // DASH - if dash cooldown allows
        if (Input.GetKeyDown(dashKeybind) && !isDashing && !isGettingLaunched)
        {
            StartCoroutine(Dash());
        }


        // SLIDE - if slide cooldown allows
        if (Input.GetKey(slideKeybind) && canSlide && CheckGround())
        {
            isSliding = true;

            // Make sure timeLeftToSlide is reset back to its default at the first frame
            if (firstTimeSliding)
            {
                mainCollider.enabled = false;
                slideCollider.enabled = true;
                References.playerSlideUI.gameObject.SetActive(true);

                timeLeftToSlide = slideDurationSeconds;
                firstTimeSliding = false;
            }

            //Get the new slide speed
            currentSlideSpeedMultiplier = timeLeftToSlide / slideDurationSeconds;
            float currentSlideSpeed = maxSlideSpeed * currentSlideSpeedMultiplier;

            //UPDATE SLIDE BAR UI
            References.playerSlideUI.UpdateSlideUI(currentSlideSpeedMultiplier);

            //Assign the right direction depending on what way the player is facing
            if (playerSprite.flipX)
            {
                horizontalMovement = -currentSlideSpeed; //Player is looking left
            }
            else
            {
                horizontalMovement = currentSlideSpeed; //Player is looking right
            }


            // Slow down / reset variables
            timeLeftToSlide -= Time.deltaTime;
            timeUntilSlideAvailable = 0;
            
            //  STOP SLIDING IF THE TIMER RUNS OUT 
            if(timeLeftToSlide <= 0)
            {
                return;
            }  
        } else
        {
            StopSliding();
        }


        // GROUND POUND - if currently not grounded
        if (!CheckGround() && Input.GetKeyDown(groundPoundKeybind))
        {
            playerRB.velocity = new Vector2(playerRB.velocity.x, -jumpStrength * groundPoundStrength);
        }


        // THIS MOVES THE PLAYER!!!!!!!!!!!!
        if (!isDashing && !isGettingLaunched)
        {
            Vector2 movementVector = new Vector2(horizontalMovement, playerRB.velocity.y);
            playerRB.velocity = movementVector;
        }


        // FIRE WEAPON - if player has a weapon
        if (Input.GetMouseButtonDown(0) && currentWeapon != null)
        {
            currentWeapon.Fire();
        }


        // THROW WEAPON - if player has a weapon
        if(Input.GetMouseButtonDown(1) && currentWeapon != null)
        {
            currentWeapon.ThrowWeapon();
            currentWeapon = null;
        }





        //Animation variable stuff
        playerAnimator.SetFloat("speed", Mathf.Abs(playerRB.velocity.x));
        playerAnimator.SetBool("isGrounded", CheckGround());
        playerAnimator.SetBool("isDashing", isDashing);
        playerAnimator.SetBool("isSliding", isSliding);
    }


    //Returns a bool saying if the player is touching the ground
    bool CheckGround()
    {
        if(Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius, groundLayer).Length > 0)
        {
            return true;
        } else
        {
            return false;
        }
    }


    //Returns a bool saying if the player is currently touching a wall
    bool CheckWall()
    {
        if (Physics2D.OverlapCircleAll(wallCheck.position, wallCheckRadius, groundLayer).Length > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    // Makes the player jump in the air (this functoin is public because scripts like WalkingEnemyBehavior use it to make the player jump)
    public void Jump(float jumpMultiplier)
    {
        playerRB.velocity = new Vector2(playerRB.velocity.x, jumpStrength * jumpMultiplier);

        References.soundEffectManager.PlaySoundEffect(jumpSFX, transform.position);
    }


    // Moves the player in the direction they're facing really fast for a tiny bit
    IEnumerator Dash()
    {
        Vector2 dashVector = new Vector2(playerRB.velocity.x * dashStrength, 1.1f);

        //Dash in the direction the player is facing if they're standing still
        if(dashVector.x == 0)
        {
            if(playerSprite.flipX == false)
            {
                dashVector.x = speed * dashStrength;
            } else
            {
                dashVector.x = -speed * dashStrength;
            }
        }

        //DASH + SFX
        playerRB.velocity = dashVector;
        References.soundEffectManager.PlaySoundEffect(dashSFX, transform.position);

        dashTrail.emitting = true;
        isDashing = true;

        yield return new WaitForSeconds(dashDurationSeconds);

        //DASH IS COMPLETE
        isDashing = false;
        dashTrail.emitting = false;
    }


    //Used to stop sliding, by CannonBehavior (because if you slide into a cannon, it causes a bug where it doesn't shoot you out the first time)
    public void StopSliding()
    {
        mainCollider.enabled = true;
        slideCollider.enabled = false;
        References.playerSlideUI.gameObject.SetActive(false);

        isSliding = false;
        firstTimeSliding = true;
        timeUntilSlideAvailable += Time.deltaTime;

        //Enable sliding once the cooldown is over
        if (timeUntilSlideAvailable >= slideCooldownSeconds)
        {
            canSlide = true;
        }
        else
        {
            canSlide = false;
        }
    }


    // Launch the player in the direction of the cannon for a short bit. This is the best I can do for now.
    public IEnumerator Launch(Vector2 launchDirection, float launchDurationSeconds)
    {
        isGettingLaunched = true;
        playerRB.velocity = launchDirection;
        dashTrail.emitting = true;

        yield return new WaitForSeconds(launchDurationSeconds);

        transform.rotation = Quaternion.identity;
        isGettingLaunched = false;
        dashTrail.emitting = false;
    }


    // Knocks the player back in the opposite direction (used by enemies)
    public IEnumerator KnockPlayerBack(Vector3 enemyPosition, float knockbackJumpMultiplier)
    {
        isGettingLaunched = true;

        //Make the player jump in the air and go backwards for a second
        Vector2 knockbackDirection = -(enemyPosition - transform.position).normalized;
        playerRB.velocity = knockbackDirection * 5;
        Jump(knockbackJumpMultiplier);

        yield return new WaitForSeconds(1);

        isGettingLaunched = false; // The player no longer gets launched backwards
    }


    // The player will pick up a weapon when collided with one, as long as the player isn't currently carrying a weapon
    private void OnTriggerEnter2D(Collider2D collision)
    {
        WeaponBehavior weapon = collision.GetComponent<WeaponBehavior>();

        //Assign the weapon to the player
        if (weapon != null && currentWeapon == null)
        {
            weapon.GetComponent<CircleCollider2D>().enabled = false;
            weapon.enabled = true;

            weapon.transform.parent = currentWeaponTransform;
            weapon.transform.position = currentWeaponTransform.position;
            currentWeapon = weapon;
        }
    }


    //Swaps the weapon position left to right, controlled by WeaponBehavior (spaghetti code alert)
    public void SwapWeaponPosition(string side)
    {
        if(side == "left")
        {
            currentWeaponTransform = weaponPositionLeft;
        } else
        {
            currentWeaponTransform = weaponPositionRight;
        }

        currentWeapon.transform.parent = currentWeaponTransform;
        currentWeapon.transform.position = currentWeaponTransform.position;
    }

    //Disables player movement and the script
    public void DisablePlayerControls()
    {
        playerRB.bodyType = RigidbodyType2D.Static;

        playerAnimator.enabled = false;
        this.enabled = false;
    }

}
