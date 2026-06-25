using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmmaFollow : MonoBehaviour
{
    public Transform player; // Assign Scott's Transform in the Inspector
    public Vector3 offset;   // Set the desired position offset for Emma relative to Scott
    public float followSpeed = 5f; // Adjust for smooth following
    private SpriteRenderer spriteRenderer; // For flipping Emma

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component is missing on Emma.");
        }
    }

    void Update()
    {
        if (player != null)
        {
            // Follow Scott
            Vector3 targetPosition = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

            // Sync Emma's direction with Scott
            SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
            if (playerSprite != null)
            {
                spriteRenderer.flipX = playerSprite.flipX;
            }
        }
    }
}