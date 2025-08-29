using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteControl : MonoBehaviour
{
    private SpriteRenderer sprite;

    private bool _isFlipped;
    private bool _armed;
    private WeaponManagerScript _weaponManager;

    [SerializeField] private Animator _animator;

    private GameObject _parentObject;

    private Vector3 _mousePos;

    private float _ogPivotY;
    private float _newPivotY;

    public GameObject armPivot;



    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        _parentObject = transform.parent.gameObject;

        armPivot = GameObject.Find("rifle arms pivot parent");

        _ogPivotY = armPivot.transform.localScale.y;
        _newPivotY = armPivot.transform.localScale.y * -1;

    }

    // Update is called once per frame
    void Update()
    {
        GameObject WeaponManager = GameObject.Find("WeaponManager");
        _weaponManager = WeaponManager.GetComponent<WeaponManagerScript>();

        _armed = _weaponManager.armed;

        Vector2 mousePosition = armPivot.GetComponent<MouseScript>().mousePos;
        _mousePos = mousePosition;

        GameObject player = GameObject.Find("Player");
        float speed = player.GetComponent<PlayerMovement>().rb.velocity.x; // getting the player speed to change the rotation of the sprite

        HandleFlipping(speed);

        HandleAnimations(speed);

    }

    void HandleAnimations(float speed)
    {
        if (speed != 0)
        {
            _animator.SetBool("isRunning", true);
        }
        else
        {
            _animator.SetBool("isRunning", false);
        }
    }

    void HandleFlipping(float speed)
    {
        if (_mousePos.x <= _parentObject.transform.position.x && _armed.Equals(true)) // speed <= -1 || 
        {
            _isFlipped = true; // setting the variable _isFlipped to true to signal a change in rotation
        }

        else if (_mousePos.x >= _parentObject.transform.position.x && _armed.Equals(true)) // speed >= 1 || 
        {
            _isFlipped = false; // changing the variable value if the player is moving to the right to return to the original rotation
        }

        CheckHolstered(speed);

        if (_isFlipped)
        {
            _parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, 180, _parentObject.transform.rotation.z);
            armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _newPivotY, armPivot.transform.localScale.z);

        }

        else
        {
            _parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, 0, _parentObject.transform.rotation.z);
            armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _ogPivotY, armPivot.transform.localScale.z);
        }
    }

    void CheckHolstered(float speed)
    {
        if (speed <= -1 && _armed.Equals(false))
        {
            _isFlipped = true;
        } else if (speed >= 1 && _armed.Equals(false))
        {
            _isFlipped = false;
        }
    }
}
