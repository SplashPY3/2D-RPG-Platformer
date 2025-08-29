using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class EnemySpriteControl : MonoBehaviour
{
    private float _ogPivotY;
    private float _newPivotY;

    [SerializeField] private GameObject armPivot;
    [SerializeField] private GameObject _player;
    //[SerializeField] private bool _isFlipped = false;
    public bool _isFlipped = false;
    private bool _playerVisible = false;
    private GameObject _parentObject;

    // Start is called before the first frame update
    void Start()
    {
        _ogPivotY = armPivot.transform.localScale.y;
        _newPivotY = armPivot.transform.localScale.y * -1;
        _parentObject = transform.parent.gameObject;

        _player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        HandleFlipping();
    }

    public void PlayerVisibilityStatus(bool status)
    {
        _playerVisible = status;
    }


    void HandleFlipping()
    {
        if (_player != null && _playerVisible.Equals(true))
        {
            if (_player.transform.position.x <= transform.position.x) // speed <= -1 || 
            {
                _isFlipped = true; // setting the variable _isFlipped to true to signal a change in rotation
            }

            else if (_player.transform.position.x >= transform.position.x) // speed >= 1 || 
            {
                _isFlipped = false; // changing the variable value if the player is moving to the right to return to the original rotation
            }

        }

        if (_isFlipped.Equals(true))
        {
            _parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, -180, _parentObject.transform.rotation.z);

            if (_player != null)
            {
                //_parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, -180, _parentObject.transform.rotation.z);// -----
                armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _ogPivotY, armPivot.transform.localScale.z);
            }
            else
            {
                //_parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, 0, _parentObject.transform.rotation.z); // ---------
                armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _newPivotY, 0);
            }

            if (_playerVisible.Equals(true))
            {
                armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _newPivotY, armPivot.transform.localScale.z);
            }
        }
        else
        {
            _parentObject.transform.rotation = Quaternion.Euler(_parentObject.transform.rotation.x, 0, _parentObject.transform.rotation.z);
            if (_player != null)
            {
                armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _ogPivotY, armPivot.transform.localScale.z);
            }
            else
            {
                armPivot.transform.localScale = new Vector3(armPivot.transform.localScale.x, _newPivotY, 0);
                //armPivot.transform.rotation = Quaternion.Euler(armPivot.transform.rotation.x, 0, armPivot.transform.rotation.z);
            }
        }
    }

    public void Flip()
   {
        _isFlipped = !_isFlipped;
   }
}
