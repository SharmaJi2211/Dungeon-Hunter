using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Vector2 moveInput;
    Rigidbody2D rb;
    Animator playerAnimator;
    CapsuleCollider2D playerCollider;
    BoxCollider2D playerFoots;

    float initialGravity;
    bool isAlive = true;

    [SerializeField] float Hspeed = 10f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 5f;
    [SerializeField] GameObject fireBall;
    [SerializeField] Transform Gun;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        playerAnimator = GetComponent<Animator>();
        playerFoots = GetComponent<BoxCollider2D>();
        initialGravity = rb.gravityScale;
    }
    void Update()
    {
        if (!isAlive) { return;}
        Run();
        Climb();
        faceDirection();
        Death();
    }

    void Run()
    {
        Vector2 playerMovement = new Vector2 (moveInput.x * Hspeed, rb.velocity.y); //To limit player movement on Y-axis
        rb.velocity = playerMovement; // Dont multiplay anything to this like Hspeed

        if (rb.velocity.x != 0)
        {
            playerAnimator.SetBool("IsRunning", true);
        }else
        {
            playerAnimator.SetBool("IsRunning", false);
        }

        /*bool playerHasHorizontalSpeed = Mathf.Abs(rb.velocity.x) > Mathf.Epsilon;
        playerAnimator.SetBool("IsRunning", playerHasHorizontalSpeed);*/
    }

    void faceDirection()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(rb.velocity.x) > Mathf.Epsilon; // Checks if player is moving along X axis or not
        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(rb.velocity.x), 1f); // Checks the value on the X-axis returns positive if value is positive and negative if value is negative
        }
    }
    void OnMove(InputValue inputValue)
    {
        if (!isAlive) { return; }
        moveInput = inputValue.Get<Vector2>();
    }

    void OnJump(InputValue input) 
    {
        if (!isAlive) { return; }
        if (input.isPressed) // Checks if the input is pressed as well as the player is touching the layer named GROUND
        {
            if (playerFoots.IsTouchingLayers(LayerMask.GetMask("Ground")))
            {
                rb.velocity += new Vector2(0f, jumpSpeed);
            }
        }
    }

    void OnFire(InputValue input)
    {
        if (!isAlive) { return; }
        if (input.isPressed)
        {
            Instantiate(fireBall, Gun.transform.position, Quaternion.identity);
        }
    }

    void Climb()
    {
        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("Climbing"))) 
        {
            bool IsplayerClimbing = Mathf.Abs(rb.velocity.y) > Mathf.Epsilon; // Checks if player is moving along Y asis or not
            Vector2 climbing = new Vector2(rb.velocity.x, moveInput.y * climbSpeed);
            rb.velocity = climbing;
            rb.gravityScale = 0f;
            playerAnimator.SetBool("IsClimbing", IsplayerClimbing); // If its moving itll play climb animation and if not even on the ladder, itll stop playing climb animation
        } 
        else
        {
            playerAnimator.SetBool("IsClimbing", false);
            rb.gravityScale = initialGravity;
        }
    }

    void Death()
    {
        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("Enemy", "Trap")) || playerFoots.IsTouchingLayers(LayerMask.GetMask("Enemy", "Trap")))
        {
            isAlive = false;
            playerAnimator.SetTrigger("Death");
            StartCoroutine(FindObjectOfType<GameSession>().PlayerDeathProcess());
        }
    }
}
