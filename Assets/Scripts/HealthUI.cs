using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public TMP_Text healthText;      // For standard UI Text
    public PlayerHealth playerHealth; // Reference to the player's health script

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }

        // Initialize health text
        UpdateHealthText();
    }

    public void UpdateHealthText()
    {
        // Update the text with current lives
        healthText.text = "Health: " + playerHealth.lives;
    }
}