using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class WeaponManagerScript : MonoBehaviour
{
    private GameObject[] _weaponList;
    private GameObject[] _iconsList;
    [SerializeField] private GameObject _fists;
    [SerializeField] private GameObject _pistol;
    [SerializeField] private GameObject _ak;
    [SerializeField] private int _weaponIndex;

    //[SerializeField] private GameObject _fists;
    //[SerializeField] private GameObject _pistol;
    //[SerializeField] private GameObject _ak;
    //[SerializeField] private int _weaponIndex;

    private int _currentIndex;
    private int _previousIndex;
    [SerializeField] private int _lastIndex;
    private bool _visible = true;
    [SerializeField] private WeaponIconScript _weaponIcon;

    public bool armed;
    // Start is called before the first frame update
    void Start()
    {
        _weaponList = new GameObject[] { _fists, _pistol, _ak};
        // iconsList = new GameObject[1, 2];
        _weaponIndex = 0;
        _currentIndex = _weaponIndex;
        _previousIndex = 1;

        ActivateWeapons();
        armed = true;
    }

    // Update is called once per frame
    void Update()
    {
        //GameObject currentWeaponIcon = GameObject.Find("Canvas/CurrentWeaponIcon");
        //_weaponIcon = currentWeaponIcon.GetComponent<WeaponIconScript>();

        DetectScrollWheelMovement();

        HolsterWeapons();
    }

    void DetectScrollWheelMovement()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            _previousIndex = _currentIndex;

            if (scroll > 0f)
                _weaponIndex--;
            else
                _weaponIndex++;

            // Wrap _weaponIndex
            if (_weaponIndex < 0)
                _weaponIndex = _weaponList.Length - 1;
            else if (_weaponIndex >= _weaponList.Length)
                _weaponIndex = 0;

            _currentIndex = _weaponIndex;

            if (_visible == true)
            {
                ActivateWeapons();
            }
        }
    }

    void ActivateWeapons()
    {

        if (_weaponIndex != _previousIndex)
        {
            _weaponList[_currentIndex].SetActive(true);

            _weaponIcon.ChooseIcon(_currentIndex);

            //weaponList[_lastIndex].SetActive(true);

            _weaponList[_previousIndex].SetActive(false);
        }
        //weaponList[_lastIndex].SetActive(true);
    }

    void Show()
    {
        _weaponList[_lastIndex].SetActive(true);
    }

    void HolsterWeapons()
    {
        if (Input.GetKeyDown(KeyCode.H) && _visible)
        {
            _lastIndex = _weaponIndex;
            _weaponList[_currentIndex].SetActive(false);
            _visible = false;
            armed = false;
        }

        else if (Input.GetKeyDown(KeyCode.H) && !_visible)
        {
            _currentIndex = _lastIndex;
            _weaponList[_lastIndex].SetActive(true);
            _visible = true;
            armed = true;
        }
    }
}
