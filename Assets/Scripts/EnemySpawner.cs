using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//reference for enemy spawner: https://youtu.be/0qKSWPnuCnE 

public class NewBehaviourScript : MonoBehaviour
{
  public GameObject enemyPrefab; // The enemy prefab
  public float spawnInterval = 2f; // Time between spawns
  public Transform[] spawnPoints; // Array of spawn points

  private void Start()
  {
    // Start spawning enemies
    StartSpawning();
  }
  public void StartSpawning()
  {
      // Cancel any existing invokes to avoid duplicates
      CancelInvoke("SpawnEnemy");
        
      // Start invoking the SpawnEnemy method repeatedly
      InvokeRepeating("SpawnEnemy", 0f, spawnInterval);
  }

  public void SetSpawnInterval(float newInterval)
  {
      spawnInterval = newInterval;
      Debug.Log("Spawn Interval Updated: " + spawnInterval + " seconds");

        // Restart the spawning process with the new interval
          StartSpawning();
  }

  void SpawnEnemy()
  {
    if (spawnPoints.Length == 0) return; // No spawn points available

    // choose a random spawn point
    Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
    // Instantiate the enemy prefab at the spawn point
    Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

  }
  private void OnDrawGizmos()
  {
    // Draw spawn points in the scene view
    Gizmos.color = Color.red;
    foreach (Transform spawnPoint in spawnPoints)
    {
      if (spawnPoint != null)
      {
        Gizmos.DrawSphere(spawnPoint.position, 0.5f);
      }
    }
  }
}
