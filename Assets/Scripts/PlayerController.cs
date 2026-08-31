using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;

    public float speedIncreaseAmount = -0.25f; // increase speed
    public float timeInterval = 5f; // Time interval for speed
    private float timer = 0f;  // total time passed

    private Rigidbody2D body;
    private Animator anim;
    private bool groundcheck;

    private void Awake() {
        //Get references for rigidbody and animator from object
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update() 
    {

        // Increment timer
        timer += Time.deltaTime;

        // Check interval timer 
        if (timer >= timeInterval && speed >=0.3)
        {
            // Increase speed
            speed += speedIncreaseAmount;
            Debug.Log("Player speed Decrease! New speed: " + speed);

            // Reset timer
            timer = 0f;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        //horizontal movement
        body.velocity = new Vector2(horizontalInput* speed, body.velocity.y);

        
        
        //rotating player on direction change
        if(horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if(horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1,1,1);

        //jump key
        if(Input.GetKey(KeyCode.W) && groundcheck)
            Jump();

        //animator parameters
        anim.SetBool("isRunning", horizontalInput !=0);
        anim.SetBool("groundcheck", groundcheck);
    }

    private void Jump(){
        body.velocity = new Vector2(body.velocity.x, speed);
        groundcheck = false;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "ground")
            groundcheck = true;
    }

    
}
