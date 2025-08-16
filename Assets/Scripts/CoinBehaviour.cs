using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinBehaviour : MonoBehaviour
{
    [SerializeField] AudioClip coinPickup;
    GameSession gameSession;

    bool ispickedup = false;    // To solve double pickup

    private void Start()
    {
        gameSession = FindObjectOfType<GameSession>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && !ispickedup)
        {
            ispickedup = true;      
            AudioSource.PlayClipAtPoint(coinPickup, Camera.main.transform.position);
            gameSession.setScore(100);
            Destroy(gameObject);
        }
    }
}
