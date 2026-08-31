using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 0.6f;     // Range of the attack
    public int attackDamage = 1;         // Damage dealt to the enemy
    public LayerMask enemyLayer;         // Layer to detect enemies

    private Animator animator;

    void Start()
        {
            // Get the Animator component attached to the player
            animator = GetComponent<Animator>();
        }


    void Update()
    {
        // Attack on space key 
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Attack()
    {
        animator.SetTrigger("Attack");

        // direction of player
        Vector2 attackDirection = Vector2.right;
        if (transform.localScale.x < 0)
        {
            attackDirection = Vector2.left;
        }


        // enemies within the attack range
        RaycastHit2D hit = Physics2D.Raycast(transform.position, attackDirection, attackRange, enemyLayer);

        if (hit.collider != null)
        {
            Debug.Log("Hit: " + hit.collider.name);
            
            // get the EnemyHealth script and apply damage
            EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }
}