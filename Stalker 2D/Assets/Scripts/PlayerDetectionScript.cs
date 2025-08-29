using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetectionScript : MonoBehaviour
{
    [SerializeField] private float viewingDistance = 8.5f;
    [SerializeField] private LayerMask playerLayer;

    [SerializeField] private float _angleUp;
    [SerializeField] private float _angleDown;
    [SerializeField] private bool _playerVisible;

    private GameObject _bandit;
    private GameObject _enemySprite;
    private GameObject _enemyArm;
    EnemySpriteControl _spriteScript;
    BasicEnemyHumanScript _banditScript;
    EnemyAiming _enemyAimScript;


    // Start is called before the first frame update
    void Start()
    {
        _bandit = GameObject.Find("Bandit-1");
        _banditScript = _bandit.GetComponent<BasicEnemyHumanScript>();

        _enemySprite = GameObject.Find("EnemySprite");
        _spriteScript = _enemySprite.GetComponent<EnemySpriteControl>();

        _enemyArm = GameObject.Find("EnemyArmPivot");
        _enemyAimScript = _enemyArm.GetComponent<EnemyAiming>();
    }

    private void FixedUpdate()
    {
        PlayerDetection();

        _banditScript.PlayerVisibilityStatus(_playerVisible);
        _spriteScript.PlayerVisibilityStatus(_playerVisible);
        _enemyAimScript.PlayerVisibilityStatus(_playerVisible);
    }

    void PlayerDetection()
    {
        //float dir = Mathf.Sign(GetComponent<Rigidbody2D>().velocity.x);
        //if (dir == 0) dir = 1; // fallback so it still works when not moving

        GameObject enemySprite = GameObject.Find("EnemySprite");
        EnemySpriteControl enemySpriteScript = enemySprite.GetComponent<EnemySpriteControl>();

        bool _flipStatus = enemySpriteScript._isFlipped;

        float dir;

        if (_flipStatus.Equals(true))
        {
            dir = -1;
        }
        else
        {
            dir = 1;
        }

        if (dir == 0) dir = 1; // fallback so it still works when not moving

        Vector2 direction = new Vector2(dir, 0);
        Vector2 directionUp = Quaternion.Euler(0, 0, _angleUp) * direction;
        Vector2 directionDown = Quaternion.Euler(0, 0, _angleDown) * direction;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, viewingDistance, playerLayer);
        RaycastHit2D hitUp = Physics2D.Raycast(transform.position, directionUp, viewingDistance, playerLayer);
        RaycastHit2D hitDown = Physics2D.Raycast(transform.position, directionDown, viewingDistance, playerLayer);
        // Does the ray intersect any objects excluding the player layer
        Debug.DrawRay(transform.position, direction * hit.distance, Color.yellow);
        Debug.DrawRay(transform.position, directionUp * hitUp.distance, Color.yellow);
        Debug.DrawRay(transform.position, directionDown * hitDown.distance, Color.yellow);
        Debug.Log("Did Hit");

        if (hit.collider != null || hitUp.collider != null || hitDown.collider != null)
        {
            _playerVisible = true;
        } else
        {
            _playerVisible = false;
        }
    }
}
