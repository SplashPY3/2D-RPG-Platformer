using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Experimental.GraphView.GraphView;

public class BasicEnemyHumanScript : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private int _currentAmmo;
    [SerializeField] private int _remainingAmmo;
    [SerializeField] private int _magSize;

    [SerializeField] private Rigidbody2D projectile;
    [SerializeField] private bool _isReloading;
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _enemyArmPivot;
    [SerializeField] private GameObject _arm;
    [SerializeField] private GameObject _muzzle;
    [SerializeField] private float _speed;
    [SerializeField] private float _timeBetweenRounds;

    [SerializeField] private GameObject _startPatrolPoint;
    [SerializeField] private GameObject _endPatrolPoint;
    [SerializeField] private GameObject _sprite;

    private PlayerHealth _playerHealth;
    private EnemyAiming _enemyAiming;
    private EnemySpriteControl _enemySpriteControl;

    private bool _isAttacking = false;
    private bool _returning = false;
    [SerializeField] private bool _playerVisible;

    [SerializeField] private int _canRun;
    [SerializeField] private bool _isRunning;
    [SerializeField] private bool _bfRunning;

    public int health;
    private int _ogHealth;
    [SerializeField] private bool _canMove = true;

    void Start()
    {
        _magSize = _currentAmmo;

        _player = GameObject.Find("Player");
        _enemyArmPivot = GameObject.Find("EnemyArmPivot");
        _sprite = GameObject.Find("EnemySprite");

        _enemyAiming = _enemyArmPivot.GetComponent<EnemyAiming>();
        _enemySpriteControl = _sprite.GetComponent<EnemySpriteControl>();

        if (_player != null)
        {
            _playerHealth = _player.GetComponent<PlayerHealth>();
        }

        _canRun = 0;

        _ogHealth = health;
    }

    // Update is called once per frame
    void Update()
    {

        if (health > 0)
        {
            Move();

            if (_isReloading) //|| _isAttacking.Equals(true))
            {
                return;
            }

            if (_currentAmmo <= 0 && _remainingAmmo > 0)
            {
                StartCoroutine(EnemyReload());
            }
        }
        else
        {
            Die();
        }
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
            _enemySpriteControl.Flip();
        }

        else if (transform.position.x == _startPatrolPoint.transform.position.x)
        {
            _returning = false;
            _enemySpriteControl.Flip();
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    void Move()
    {
        if (_isReloading) return; // <-- prevent firing/movement while reloading

        if (_player != null && _playerVisible.Equals(true)) // --------------------------------------------------------------
        {
            float distance = Vector2.Distance(_player.transform.position, transform.position);

            if (!_bfRunning)
            {
                StartCoroutine(BackAndForth());
            }

            if (_isAttacking.Equals(false) && !_isRunning)
            {
                if (health > _ogHealth * 0.3)
                {
                    if (distance >= 7f)
                    {
                        if (_currentAmmo > 0)
                        {
                            StartCoroutine(BurstFire());
                        }
                    } else
                    {
                        if (_currentAmmo > 0)
                        {
                            StartCoroutine(EnemyFire());
                        }
                    }
                }

                else
                {
                    if (_canMove)
                    {
                        StartCoroutine(LerpMovement(8f, 1f));
                    }
                    if (_currentAmmo > 0) // ---------------------------------
                    {
                        StartCoroutine(EnemyFire());
                    }
                    
                }
            }
        }
        else
        {
            Patrol();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

   public void PlayerVisibilityStatus(bool status)
    {
        _playerVisible = status;
    }

    //IEnumerator LerpMovement(float addon, float duration)
    //{

    //    Vector2 startPos = transform.position;
    //    Vector2 newPos = new Vector2(transform.position.x + addon, transform.position.y);

    //    float elapsed = 0f;
    //    //float duration = 0.25f; // move takes 1 second

    //    while (elapsed < duration)
    //    {
    //        elapsed += Time.deltaTime;
    //        transform.position = Vector2.Lerp(startPos, newPos, elapsed / duration);
    //        yield return null; // wait a frame
    //    }

    //    transform.position = newPos; // snap at end

    //    if (duration >= 1f)
    //    {
    //        _canMove = false;
    //        yield return new WaitForSeconds(1f);
    //        _canMove = true;
    //    }
    //    else
    //    {
    //        yield return null;
    //    }
    //}

    IEnumerator LerpMovement(float addon, float duration)
    {
        if (!_canMove) yield break; // prevent overlapping movement

        _canMove = false; // lock movement

        Vector2 startPos = transform.position;
        Vector2 newPos = new Vector2(transform.position.x + addon, transform.position.y);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector2.Lerp(startPos, newPos, elapsed / duration);
            yield return null;
        }

        transform.position = newPos; // snap to final position
        yield return null;

        _canMove = true; // unlock movement
    }
    IEnumerator BackAndForth()
    {
        if (_bfRunning) yield break; // prevent overlapping BackAndForth

        _bfRunning = true;

        int vector = Random.Range(0, 2) == 0 ? -1 : 1;

        if (vector < 0)
        {
            StartCoroutine(LerpMovement(1f, 0.25f));
        }
        else
        {
            StartCoroutine(LerpMovement(-1f, 0.25f));
        }

        int time = Random.Range(1, 3);
        yield return new WaitForSeconds(time);

        _bfRunning = false;
    }

    IEnumerator EnemyFire()
    {
        if (_isReloading) yield break; // do not fire while reloading

        if (health >= _ogHealth * 0.5)
        {
            _enemyAiming.GenerateOffset();
        }
        else
        {
            _enemyAiming.GenerateOffsetFrantic();
        }

        _isAttacking = true;

        // Instantiate the projectile at the position and rotation of this transform
        Rigidbody2D clone;
        clone = Instantiate(projectile, new Vector2(_muzzle.transform.position.x, _muzzle.transform.position.y), _muzzle.transform.rotation); //transform.rotation

        // Give the cloned object an initial velocity along the current
        // object's Z axis
        clone.velocity = _muzzle.transform.right * 20f;

        _currentAmmo--;

        yield return new WaitForSeconds(_timeBetweenRounds);

        _isAttacking = false;
    }

    IEnumerator BurstFire()
    {
        int burstSize = Random.Range(2, 4);

        float downTime = Random.Range(1f, 3f);

        _isRunning = true;

        //Debug.Log($"Started at {Time.time}");

        //Debug.Log($"Starting burst of {burstSize} shots.");

        for (int i = 0; i < burstSize; i++) 
        {
            yield return StartCoroutine(EnemyFire());
        }
       //Debug.Log($"Burst done. Cooling down for {downTime} seconds.");

        yield return new WaitForSeconds(downTime); // downTime

        _isRunning = false;
    }

    IEnumerator EnemyReload()
    {
        if (_isReloading) yield break; // stop firing if reloading

        _isReloading = true;

        if (_currentAmmo == 0)
        {
            _currentAmmo = _magSize;
            _remainingAmmo -= _magSize;
        }
        yield return new WaitForSeconds(2f);

        _isReloading = false;
    }
}
