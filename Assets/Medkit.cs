using UnityEngine;

public class Medkit : MonoBehaviour
{
    public int healAmount = 2; // Amount of health restored
    public AudioClip Medkit_sound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats playerStats = collision.GetComponent<PlayerStats>();

            if (playerStats != null)
            {
                if (playerStats.health < playerStats.maxHealth)
                {
                    playerStats.Heal(healAmount); // Heal the player
                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.PlaySingle(Medkit_sound);
                    }
                    Destroy(gameObject); // Remove the medkit
                }
                else
                {
                    Debug.Log("Health is already full!"); // Debug message
                }
            }
        }
    }
}
