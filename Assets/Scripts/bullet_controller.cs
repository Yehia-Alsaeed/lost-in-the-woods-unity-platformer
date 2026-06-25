using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet_controller : MonoBehaviour
{
    public float speed;
    public float timeRemaining;
    public int damage = 2; // Damage dealt by the bullet
    private Rigidbody2D rb;
    public AudioClip bulletSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component is missing.");
            return;
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null && !player.isFacingRight)
        {
            speed = -speed;
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    void Update()
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
        }

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Handle regular enemies
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);  // Destroy enemy
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySingle(bulletSound);
            }
            Destroy(gameObject);  // Destroy bullet
        }
        // Handle regular villains: Apply damage instead of destroying the villain
        else if (other.CompareTag("Villain"))
        {
            Villain villain = other.GetComponent<Villain>();  // Get the Villain script
            if (villain != null)
            {
                villain.TakeDamage(damage);  // Apply damage to the villain
            }
            Destroy(gameObject);  // Destroy the bullet
        }
        // Handle Thorn Guardian: Do nothing if hit (resistant to bullets)
        else if (other.CompareTag("ThornGuardian"))
        {
            Debug.Log("Thorn Guardian is bullet resistant!");
            Destroy(gameObject);  // Destroy bullet (no damage)
        }
    }
}
