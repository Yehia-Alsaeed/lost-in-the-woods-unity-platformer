using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Villain : MonoBehaviour
{
    public Animator animator;
    public Transform player;
    public float speed;
    public float detectionRange;
    public float attackRange;
    public int MaxHitpoints = 5; // Villain's max health
    public int health; // Villain's current health

    public bool isFacingRight = false;
    private float adel;
    private bool IsAttacking = false;
    private bool playerIsDead = false;

    public HealtbarBehaviour Healthbar; // Reference to the Healthbar script

    void Start()
    {
        health = MaxHitpoints; // Initialize current health to max health
        Healthbar.SetHealth(health, MaxHitpoints); // Set the initial health bar value
    }

    void Update()
    {
        if (player == null || animator == null || playerIsDead) return;

        adel = Vector2.Distance(transform.position, player.position);
        animator.SetFloat("adel", adel);

        if (adel <= detectionRange)
        {
            if (adel <= attackRange)
            {
                IsAttacking = true;
            }
            else
            {
                IsAttacking = false;
                MoveTowardsPlayer();
            }
        }
        else
        {
            IsAttacking = false;
        }

        animator.SetBool("IsAttacking", IsAttacking);
    }

    void MoveTowardsPlayer()
    {
        if (player != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

            if (direction.x > 0 && !isFacingRight)
            {
                Flip();
            }
            else if (direction.x < 0 && isFacingRight)
            {
                Flip();
            }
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
        health -= damage;
        animator.SetTrigger("Hit"); // Trigger a hit animation

        // Update health bar
        Healthbar.SetHealth(health, MaxHitpoints);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Villain defeated!");
        Destroy(gameObject); // Destroy the villain object
    }

    public void PlayerKilled()
    {
        playerIsDead = true;
    }
}
