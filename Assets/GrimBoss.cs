using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrimBoss : MonoBehaviour
{
    public Transform player; // Reference to the player
    public Transform magicSpawnPoint; // Where the bullet/magic spawns
    public GameObject bulletPrefab; // Bullet or magic prefab
    public float moveSpeed = 2f; // Movement speed
    public float attackRange = 5f; // Range to attack player
    public float bulletSpeed = 10f; // Speed of the projectile
    public float attackCooldown = 2f; // Cooldown between attacks
    public int maxHealth = 100; // Grim's health

    private Animator animator; // Reference to the Animator
    private bool isAttacking = false; // Whether Grim is attacking
    private float attackTimer = 0f; // Timer for cooldown
    private int currentHealth; // Current health
    public bool isFacingRight = false; // Whether Grim is facing right

    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Check if we need to attack and whether the cooldown is complete
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            if (!isAttacking)
            {
                Attack();
            }
        }

        // Continue moving if not attacking
        if (!isAttacking)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange)
            {
                // Start attack if in range
                attackTimer = 0f; // Reset cooldown
                Attack();
            }
            else
            {
                MoveTowardsPlayer();
            }
        }
    }

    void Attack()
    {
        isAttacking = true;
        animator.SetBool("isAttacking", true);
        animator.SetBool("isWalking", false);

        // Fire bullet after short delay to sync with the attack animation
        Invoke(nameof(FireBullet), 0.5f);
    }

    void FireBullet()
    {
        if (bulletPrefab != null && magicSpawnPoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, magicSpawnPoint.position, magicSpawnPoint.rotation);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = (player.position - magicSpawnPoint.position).normalized;
                rb.velocity = direction * bulletSpeed;
            }
        }

        // After attacking, reset the attack state and cooldown timer
        isAttacking = false;
        animator.SetBool("isAttacking", false);
    }

    void MoveTowardsPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        if (direction.x > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (direction.x < 0 && isFacingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x = -localScale.x;
        transform.localScale = localScale;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Grim takes damage: " + damage + " | Current Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Grim has been defeated!");
        animator.SetBool("isIdle", true);
        Destroy(gameObject);
    }
}
