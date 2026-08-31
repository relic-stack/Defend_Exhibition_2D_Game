using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float targetX = -2.86f; // fixed coordinates of exhbition
    public float speed = 2f; // Speed at which the enemy moves
    public float stoppingDistance = 0.3f; // Distance at which the enemy stops moving
    public PlayerHealth playerHealth;   // players health script
    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer
    
    public float speedIncreaseAmount = 0.5f; // increase speed
    public float timeInterval = 5f;       // Time interval for speed
    private float timer = 0f;             // total time passed



    private void Start()
    {
        // Get the SpriteRenderer component
        spriteRenderer = GetComponent<SpriteRenderer>();

        // find player health
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }
    }

    private void Update()
    {
        // Increment timer
        timer += Time.deltaTime;

        // Check interval timer 
        if (timer >= timeInterval)
        {
            // Increase speed
            speed += speedIncreaseAmount;
            Debug.Log("Enemy speed increased! New speed: " + speed);

            // Reset timer
            timer = 0f;
        }

        // enemy is right of the target move left
        if (transform.position.x > targetX + stoppingDistance)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
        // enemy is left of the target move right
        else if (transform.position.x < targetX - stoppingDistance)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        else
        {
            // enemy reaches target
            Debug.Log("Enemy reached the target!");

            // player loses 1 life
            if (playerHealth != null){
            playerHealth.TakeLife();}

            //remove enemy 
            Destroy(gameObject);
        }

    }
}
