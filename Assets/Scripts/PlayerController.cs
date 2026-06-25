using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;
    public KeyCode spacebar;
    public KeyCode leftKey; // Arrow left key
    public KeyCode rightKey; // Arrow right key
    public KeyCode interactKey; // The key to climb (e.g., E)
    public KeyCode leftAltKey = KeyCode.A; // Alternative key for moving left (A key)
    public KeyCode rightAltKey = KeyCode.D; // Alternative key for moving right (D key)
    public KeyCode upArrowKey = KeyCode.UpArrow; // Key for climbing (Up Arrow)
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask whatIsGround;
    private bool grounded;
    private Animator anim;
    public KeyCode returnKey;
    public Transform firePoint;
    public GameObject bullet;
    public bool isFacingRight = true;

    private bool isClimbing = false;
    private float climbSpeed = 3f; // Speed for climbing

    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        if (groundCheck == null || firePoint == null || bullet == null)
        {
            Debug.LogError("Please assign all required fields in the Inspector.");
        }
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
    }

    void Update()
    {
        if (isClimbing)
        {
            // Handle climbing up or down with up/down arrow keys
            float verticalMove = 0f;

            if (Input.GetKey(upArrowKey) || Input.GetKey(interactKey))  // Climb up with Up Arrow key or Interact Key
            {
                verticalMove = climbSpeed;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))  // Optional: Allow climbing down with Down Arrow
            {
                verticalMove = -climbSpeed;
            }

            rb.velocity = new Vector2(0f, verticalMove);
            anim.SetFloat("boody", Mathf.Abs(rb.velocity.y));

            // Allow stopping the climb if the player releases the interact key or up arrow key
            if (!Input.GetKey(interactKey) && !Input.GetKey(upArrowKey))
            {
                isClimbing = false;
                rb.gravityScale = 2; // Enable gravity again when not climbing
            }
        }
        else
        {
            HandleMovement();  // Handle normal movement when not climbing
        }

        anim.SetBool("grounded", grounded);

        if (Input.GetKeyDown(returnKey))
        {
            Shoot();
        }
    }

    void HandleMovement()
    {
        // Only allow normal movement and jumping if not climbing
        if (rb != null)
        {
            anim.SetFloat("boody", Mathf.Abs(rb.velocity.x));

            // Handle left movement using both Arrow Left and A key
            if (Input.GetKey(leftKey) || Input.GetKey(leftAltKey))
            {
                rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.flipX = true;
                    isFacingRight = false;
                }
            }

            // Handle right movement using both Arrow Right and D key
            if (Input.GetKey(rightKey) || Input.GetKey(rightAltKey))
            {
                rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.flipX = false;
                    isFacingRight = true;
                }
            }

            // Jumping
            if (Input.GetKeyDown(spacebar) && grounded)
            {
                Jump();
            }
        }
    }

    void Jump()
    {
        if (grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ladder") && (Input.GetKey(interactKey) || Input.GetKey(upArrowKey)))
        {
            // If player is near a ladder and presses either interact key or Up Arrow key, start climbing
            isClimbing = true;
            rb.gravityScale = 0; // Disable gravity while climbing
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            // If the player leaves the ladder, stop climbing
            isClimbing = false;
            rb.gravityScale = 2; // Enable gravity again when not climbing
        }
    }

    public void Shoot()
    {
        if (bullet != null)
        {
            Instantiate(bullet, firePoint.position, firePoint.rotation);
        }
        else
        {
            Debug.LogError("Bullet prefab is not assigned.");
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("ThornGuardianHead"))
        {
            Debug.Log("Player jumped on Thorn Guardian's head! Instant death!");
            GameObject thornGuardian = other.transform.root.gameObject; // This accesses the root parent of the hitbox
            Destroy(thornGuardian);  // Destroy the entire Thorn Guardian
        }
    }


}