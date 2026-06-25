using UnityEngine;

public class PowerUpCrystal : MonoBehaviour
{
    [SerializeField] private float speedBoostMultiplier = 1.5f;
    [SerializeField] private float jumpBoostMultiplier = 1.5f;
    private float powerUpDuration = 5f; // Fixed duration set to 5 seconds
    private float powerUpTimeCounter = 0f;
    private bool isPowerUpActive = false;
    private PlayerController playerController;
    private SpriteRenderer Sr;
    public AudioClip crystalSound; // Assign the crystal sound in the Unity Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPowerUpActive)
        {
            playerController = collision.GetComponent<PlayerController>();

            if (playerController != null)
            {
                ActivatePowerUp();
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySingle(crystalSound);
                }
                Sr.enabled = false;
                Destroy(gameObject, 5f); // Remove the crystal after activation
            }
        }
    }
    private void Start()
    {
        Sr = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        if (isPowerUpActive)
        {
            powerUpTimeCounter += Time.deltaTime;
            if (powerUpTimeCounter >= powerUpDuration)
            {
                ResetPowerUp();
            }
        }
    }

    private void ActivatePowerUp()
    {
        isPowerUpActive = true;
        powerUpTimeCounter = 0f;

        // Apply the power-up effect
        playerController.moveSpeed *= speedBoostMultiplier;
        playerController.jumpHeight *= jumpBoostMultiplier;
    }


    private void ResetPowerUp()
    {
        isPowerUpActive = false;

        // Reset to default values
        if (playerController != null)
        {
            playerController.moveSpeed = 6f;
            playerController.jumpHeight = 18f;
        }

        playerController = null; // Clear reference to the player
    }
}