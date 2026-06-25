using UnityEngine;

public class Wall : MonoBehaviour
{
    public string playerTag = "Player";  // Tag for the player

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            // Block the player from passing through the wall (if needed)
            // You can implement behavior like applying force or stopping movement here.
        }
    }
}
