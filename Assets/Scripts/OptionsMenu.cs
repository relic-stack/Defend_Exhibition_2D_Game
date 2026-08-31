using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    public EnemySpawner enemySpawner;

    // Easy difficulty
    public void SetEasyMode()
    {
        enemySpawner.SetSpawnInterval(3f); // Slower rate
    }

    // Medium difficulty
    public void SetMediumMode()
    {
        enemySpawner.SetSpawnInterval(1f); // Default rate
    }

    // Hard difficulty
    public void SetHardMode()
    {
        enemySpawner.SetSpawnInterval(0.5f); // Faster rate
        Debug.Log("Hard mode selected. Spawn interval set to 1 second.");
    }
}
