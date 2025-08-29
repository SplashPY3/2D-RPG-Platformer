using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RifleScript : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private int _currentAmmo;
    [SerializeField] private int _remainingAmmo;
    [SerializeField] private int _magSize;

    [SerializeField] private Text _ammoText;
    [SerializeField] private Rigidbody2D projectile;
    [SerializeField] private bool _isReloading;
    [SerializeField] private float _fireRate;
    private float _nextTimeToFire = 0f;
    private string _ammoString;

    void Start()
    {
        _magSize = _currentAmmo;

        _ammoString = _currentAmmo.ToString() + "/" + _remainingAmmo.ToString();
        _ammoText.text = _ammoString;
    }

    // Update is called once per frame
    void Update()
    {
        _ammoString = _currentAmmo.ToString() + "/" + _remainingAmmo.ToString();
        _ammoText.text = _ammoString;

        if (_isReloading)
        {
            return;
        }

        if (Input.GetMouseButton(0) && Time.time > _nextTimeToFire && _currentAmmo > 0)
        {
            _nextTimeToFire = Time.time + 1f / _fireRate;
            Fire();
        }

        if (((Input.GetKeyDown("r") && _currentAmmo != _magSize) || (_currentAmmo <= 0)) && _remainingAmmo > 0)
        {
            StartCoroutine(Reload());
        }
    }

    public void Fire()
    {
        // Instantiate the projectile at the position and rotation of this transform
        Rigidbody2D clone;
        clone = Instantiate(projectile, new Vector2(transform.position.x, transform.position.y), transform.rotation); //transform.rotation

        // Give the cloned object an initial velocity along the current
        // object's Z axis
        clone.velocity = transform.right * 20f;

        _currentAmmo -= 1;

        _ammoString = _currentAmmo.ToString() + "/" + _remainingAmmo.ToString();
        _ammoText.text = _ammoString;
    }

    IEnumerator Reload()
    {
        _isReloading = true;

        yield return new WaitForSeconds(2f);


        if (_currentAmmo == 0)
        {
            _currentAmmo = _magSize;
            _remainingAmmo -= _magSize;
        }

        else if (_currentAmmo > 0)
        {
            _remainingAmmo -= (_magSize - _currentAmmo);

            _currentAmmo = _magSize;

            if ((_currentAmmo + _remainingAmmo) < _magSize)
            {
                _currentAmmo += _remainingAmmo;
                _remainingAmmo = 0;
            }
        }

        _ammoString = _currentAmmo.ToString() + "/" + _remainingAmmo.ToString();
        _ammoText.text = _ammoString;

        _isReloading = false;
    }
}
