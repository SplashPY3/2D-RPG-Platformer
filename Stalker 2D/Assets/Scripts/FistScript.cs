using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FistScript : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private Text _ammoText;
    private string _ammoString;

    void Start()
    {
        _ammoString = "";
        _ammoText.text = _ammoString;
    }

    // Update is called once per frame
    void Update()
    {
        _ammoString = "";
        _ammoText.text = _ammoString;
    }
}
