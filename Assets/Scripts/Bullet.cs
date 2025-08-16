using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float BulletSpeed = 100f;
    PlayerMovement player;
    float xSpeed;
    Rigidbody2D rb;
    CapsuleCollider2D bulletCollider;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerMovement>();
        xSpeed = player.transform.localScale.x * BulletSpeed; // Finds the player facing on x axis and multiply it to the bullet speed 
        transform.localScale = new Vector2(Mathf.Sign(xSpeed), 1f);
        bulletCollider = GetComponent<CapsuleCollider2D>();
    }

     void Update()
    {    
        rb.velocity = new Vector2(xSpeed * Time.deltaTime, 0f); //Adds veloctiy to the bullet on x axis example -20 or +20
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Enemy") 
        { 
            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }

}
