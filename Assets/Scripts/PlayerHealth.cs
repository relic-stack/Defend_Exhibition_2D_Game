using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 3; // lives for player
    private HealthUI healthUI;
    void Start()
    {
        // Find the HealthUI script
        healthUI = FindObjectOfType<HealthUI>();
    }
    
    
    // reduce player lives
    public void TakeLife()
    {
        lives--;
        // Update the health text
        if (healthUI != null)
        {
            healthUI.UpdateHealthText();
        }
        // game over
        if (lives <= 0)
        {
            Debug.Log("Game Over!");
            // load game over scene
            SceneManager.LoadScene("GameOver");
        }
    }
}

