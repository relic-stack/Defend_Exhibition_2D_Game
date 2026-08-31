using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 1;
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(gameObject.name + " took " + damage + " damage. Health left: " + health);

        if (health <= 0)
        {
            Debug.Log(gameObject.name + " died!");
            Destroy(gameObject);
        }
    }
}
