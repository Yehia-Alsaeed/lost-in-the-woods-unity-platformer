using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int health = 6;
    public int maxHealth = 6; // Add max health
    public int lives = 3;

    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;

    private SpriteRenderer spriteRenderer;

    public bool isImmune = false;
    private float immunityTime = 0f;
    public float immunityDuration;

    public int coinsCollected = 0;

    [SerializeField] private HealthBar healthBar; // Reference to the HealthBar script

    void Start()
    {
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();

        // Initialize the health bar with the max health
        healthBar.SetMaxHealth(maxHealth);
        healthBar.SetHealth(health);
    }

    void SpriteFlicker()
    {
        if (this.flickerTime < this.flickerDuration)
        {
            this.flickerTime += Time.deltaTime;
        }
        else if (this.flickerTime >= this.flickerDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            this.flickerTime = 0;
        }
    }

    void PlayHitReaction()
    {
        this.isImmune = true;
        this.immunityTime = 0f;
    }

    public void TakeDamage(int damage)
    {
        //Debug.Log("TakeDamage called. Current Health: " + this.health + " Current Lives: " + this.lives);

        if (!this.isImmune)
        {
            this.health -= damage;
            if (this.health < 0) this.health = 0; // Prevent negative health

            healthBar.SetHealth(health); // Update health bar

            if (this.health == 0 && this.lives > 0)
            {
                FindObjectOfType<levelmanager>().RespawnPlayer();
                this.health = maxHealth; // Reset health to max
                this.lives--;
                healthBar.SetHealth(health); // Reset health bar
                Debug.Log("Player Health: " + this.health);
                Debug.Log("Lives Remaining: " + this.lives);
            }
            else if (this.lives == 0 && this.health == 0)
            {
                Debug.Log("Game Over");
                FindObjectOfType<UIManager>().GameOver(); // Call GameOver function from UIManager
                Time.timeScale = 0;
                Destroy(this.gameObject);
            }
        }
        PlayHitReaction();
    }

    public void Heal(int amount)
    {
        this.health += amount;
        if (this.health > maxHealth) this.health = maxHealth; // Prevent health exceeding max

        healthBar.SetHealth(health); // Update health bar
    }

    void Update()
    {
        if (this.isImmune)
        {
            SpriteFlicker();
            immunityTime += Time.deltaTime;
            if (immunityTime >= immunityDuration)
            {
                this.isImmune = false;
                this.spriteRenderer.enabled = true;
            }
        }
    }
}