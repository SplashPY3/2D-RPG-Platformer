using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class EnemyAiming : MonoBehaviour
{
    public Camera mainCamera;
    [SerializeField] private GameObject _player;
    [SerializeField] private float _amount;
    private bool _playerVisible = false;

    // Start is called before the first frame update
    void Start()
    {
        _player = GameObject.Find("Player");
        _amount = Random.Range(-0.25f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        Aiming();
    }

    public void PlayerVisibilityStatus(bool status)
    {
        _playerVisible = status;
    }

    void Aiming()
    {
        if (_player != null && _playerVisible.Equals(true)) // && _playerVisible.Equals(true)
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            // Get direction from gun to mouse
            Vector3 direction = (_player.transform.position + new Vector3(0f, _amount, 0f)) - transform.position;

            // Calculate angle in radians, then convert to degrees
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            // Apply rotation around Z-axis
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        }
    }

    public void GenerateOffset()
    {
        _amount = Random.Range(-0.25f, 1f);
    }

    public void GenerateOffsetFrantic()
    {
        _amount = Random.Range(-3f, 3f);
    }
}
