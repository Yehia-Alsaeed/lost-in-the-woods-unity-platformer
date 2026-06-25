using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack_HitBox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object is the player
        if (other.CompareTag("Player"))
        {
            // Get the PlayerStats component from the player and call TakeDamage
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(1);  // Adjust the damage amount as needed
            }
        }
    }

    // Optionally: You can add a method to activate the hitbox from the Villain class
    public void ActivateHitbox()
    {
        // Additional logic can be added here if needed
    }
}
