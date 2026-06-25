using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spike : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            // Handle player taking damage from the spike
            other.GetComponent<PlayerStats>().TakeDamage(6); // Assuming 1 damage for each spike hit
        }
    }
}
