using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkingEnemyBehavior : EnemyBehavior
{
    //GAMEPLAY VARIABLES
    [SerializeField] float speed;

    // PLAYER JUMPING ON ENEMY VARIABLES
    [SerializeField] Transform playerFeetCheck;
    [SerializeField] float playerFeetCheckRadius;
    LayerMask playerLayerMask;

    // OBSTACLE CHECKING VARIABLES
    [SerializeField] Transform obstacleCheck;
    [SerializeField] float obstacleCheckRadius;
    LayerMask groundLayerMask;
    LayerMask enemyLayerMask;

    Vector2 directionVector; // Used to keep track of which direction the enemy should move

    // COMPONENT VARIABLES
    Rigidbody2D enemyRB;
    SpriteRenderer enemySprite;


    //Referencing
    private void Awake()
    {
        enemyRB = GetComponent<Rigidbody2D>();
        enemySprite = GetComponent<SpriteRenderer>();

        playerLayerMask = LayerMask.GetMask("Player");
        groundLayerMask = LayerMask.GetMask("Ground");
        enemyLayerMask = LayerMask.GetMask("Enemy");
    }


    //Continue to add the enemy to the list (base.Start()) --- but also set the direction for where the enemy is going depending on the sprite
    new private void Start()
    {
        base.Start();

        //Set the direction vector to what direction the rat is facing at the start
        if (enemySprite.flipX)
        {
            directionVector = Vector2.right; // Facing right
            obstacleCheck.position = new Vector2(transform.position.x + 1.15f, obstacleCheck.position.y);
        }
        else
        {
            directionVector = Vector2.left; // Facing left
            obstacleCheck.position = new Vector2(transform.position.x - 1.15f, obstacleCheck.position.y);
        }
    }


    // Makes the enemy move forward, and also change directions if the enemy collides with either a wall or another enemy
    protected void Update()
    {
        //THIS MOVES THE ENEMY!!!!!!!!!!!!!
        enemyRB.velocity = directionVector * speed;

        //Checks to see if the enemy is colliding with any obstacle or any other nearby enemies (specifically more walking enemies)
        bool obstacleCollision = Physics2D.OverlapCircleAll(obstacleCheck.position, obstacleCheckRadius, groundLayerMask).Length > 0;
        bool enemyCollision = Physics2D.OverlapCircleAll(obstacleCheck.position, obstacleCheckRadius, enemyLayerMask).Length > 0;

        // If the enemy collides with a wall or another enemy, turn the enemy around (both sprite and velocity).
        if (obstacleCollision || enemyCollision)
        {
            if (enemySprite.flipX)
            {
                // Look to the left
                enemySprite.flipX = false;
                obstacleCheck.position = new Vector2(transform.position.x - 1.15f, obstacleCheck.position.y);
            } else
            {
                // Look to the right
                enemySprite.flipX = true; 
                obstacleCheck.position = new Vector2(transform.position.x + 1.15f, obstacleCheck.position.y);
            }

            directionVector = new Vector2(-directionVector.x, enemyRB.velocity.y); // Reverse direction -- this does not change velocity
            
        }
    }


    // IF THE PLAYER COLLIDES WITH THE ENEMY - deal damage to them, or destroy enemy if the player jumps on top of the enemy
    new private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerBehavior possiblePlayer = collision.gameObject.GetComponent<PlayerBehavior>();

        if(possiblePlayer != null && Physics2D.OverlapCircleAll(playerFeetCheck.position, playerFeetCheckRadius, playerLayerMask).Length > 0)
        {
            //THE PLAYER HAS JUMPED AND KILLED THE RAT
            possiblePlayer.Jump(1.2f);
            References.soundEffectManager.PlaySoundEffect(deathSFX, transform.position);

            GameObject deathParticles = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(deathParticles, 5);

            Destroy(gameObject);
        } else
        {
            HealthSystem playerHealthSystem = collision.gameObject.GetComponent<HealthSystem>();

            if(playerHealthSystem != null)
            {
                //THE PLAYER HAS RAN INTO THE RAT -- TAKING DAMAGE
                playerHealthSystem.TakeDamage(damage);
                StartCoroutine(References.thePlayer.KnockPlayerBack(transform.position, 1));
            }

        }
    }
}
