using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{
    [SerializeField] private int _damage;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name != "Player")
        {
            Destroy(gameObject);
        }

        else
        {
            Destroy(gameObject);

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            playerHealth.TakeDamage(_damage);
        }
        
    }
}
