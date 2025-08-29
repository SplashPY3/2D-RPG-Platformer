using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyAIScript : MonoBehaviour
{
    [SerializeField] private GameObject _player;

    private PlayerHealth _playerHealth;

    [SerializeField] private float _speed;
    [SerializeField] private GameObject _startPatrolPoint;
    [SerializeField] private GameObject _endPatrolPoint;

    [SerializeField] private int _attackDamage;

    private bool _isAttacking = false;
    private bool _returning = false;
    private bool _playerVisible = false;
    //[SerializeField] private bool _isFlipped;
    public bool _isFlipped;

    public int health;

    void Start()
    {
        _player = GameObject.Find("Player");

        if (_player != null)
        {
            _playerHealth = _player.GetComponent<PlayerHealth>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        HandleFlipping();

        if (health > 0)
        {
            Move();
        } else
        {
            Die();
        }

        if (_isAttacking.Equals(true))
        {
            return;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    public void PlayerVisibilityStatus(bool status)
    {
        _playerVisible = status;
    }

    void Patrol()
    {
        if (_returning == false)
        {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(_endPatrolPoint.transform.position.x, transform.position.y), (_speed / 2.5f) * Time.deltaTime);
        }

        else
        {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(_startPatrolPoint.transform.position.x, transform.position.y), (_speed / 2.5f) * Time.deltaTime);
        }

        if (transform.position.x == _endPatrolPoint.transform.position.x)
        {
            _returning = true;
            _isFlipped = true;
        }

        else if (transform.position.x == _startPatrolPoint.transform.position.x)
        {
            _returning = false;
            _isFlipped = false;
        }
    }
    void Die()
    {
        Destroy(gameObject);
    }

    void Move()
    {
        if (_player != null)
        {
            float distance = Vector2.Distance(_player.transform.position, transform.position);

            if (distance <= 5f && distance >= 2.5f)
            {
                transform.position = Vector2.MoveTowards(transform.position, _player.transform.position, _speed * Time.deltaTime);
            }

            else if (distance < 2.5f && _isAttacking.Equals(false))
            {
                StartCoroutine(Attack(_attackDamage));
            }

            else
            {
                Patrol();
            }
        }
    }

    void HandleFlipping()
    {
        if (_player != null && _playerVisible.Equals(true)) // !!! _playerVisible may have broken this
        {
            if (_player.transform.position.x <= transform.position.x)
            {
                _isFlipped = true;
            }
            else if (_player.transform.position.x >= transform.position.x)
            {
                _isFlipped = false;
            }
        }

        if (_isFlipped.Equals(true))
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, 0, transform.rotation.z);
        }
        else
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, 180, transform.rotation.z);
        }
    }

    IEnumerator Attack(int damage)
    {
        _playerHealth.TakeDamage(damage);
        _isAttacking = true;
        yield return new WaitForSeconds(2f);
        _isAttacking = false;
    }
}
