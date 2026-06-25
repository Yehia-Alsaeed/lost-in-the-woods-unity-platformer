using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class levelmanager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;
    public Transform player;
    public UIManager uiManager; // Reference to UIManager script

    public void RespawnPlayer()
    {
        if (CurrentCheckpoint == null)
        {
            if (uiManager != null)
            {
                uiManager.GameOver(); // Trigger game over when no checkpoint is found
            }
            else
            {
                Debug.LogError("UIManager is not assigned to LevelManager.");
            }
        }
        else
        {
            FindObjectOfType<PlayerController>().transform.position = CurrentCheckpoint.transform.position;
        }
    }
}
