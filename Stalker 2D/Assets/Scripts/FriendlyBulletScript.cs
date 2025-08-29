using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyBulletScript : MonoBehaviour
{
    [SerializeField] private int _damage;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name);

        if (other.name != "Player")
        {
            Destroy(gameObject);
        }

        // Check if the object has an "Enemy" tag
        if (other.CompareTag("MeleeEnemy"))
        {
            BasicEnemyAIScript meleeAi = other.GetComponent<BasicEnemyAIScript>();

            meleeAi.TakeDamage(_damage);
        }
        else if (other.CompareTag("RangedEnemy"))
        {
            BasicEnemyHumanScript rangedAi = other.GetComponent<BasicEnemyHumanScript>();
            rangedAi.TakeDamage(_damage);
        }
    }
}
