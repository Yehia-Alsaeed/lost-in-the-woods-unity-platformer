using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrimBullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 10;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 5f); // Destroy the bullet after 5 seconds to avoid infinite bullets
    }

    void Update()
    {
        // The bullet already moves via Rigidbody velocity
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Handle damage to player
            PlayerStats playerStats = collision.gameObject.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(damage);
                Debug.Log("Damage dealt to player");
            }
            Destroy(gameObject); // Destroy the bullet after it hits the player
        }
    }
}
