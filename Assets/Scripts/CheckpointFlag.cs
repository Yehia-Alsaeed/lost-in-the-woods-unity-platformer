using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointFlag : MonoBehaviour
{
    void Start()
    {
    }

    void Update()
    {
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            // Set the checkpoint for the player
            FindObjectOfType<levelmanager>().CurrentCheckpoint = this.gameObject;
        }
    }
}
