using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public PlayerHealth PlayerHealthScript;
    public GameObject Player;

    private PistolScript _PistolScript;
    [SerializeField] private GameObject _Pistol;

    void Start()
    {
        if (PlayerHealthScript != null)
        {
            PlayerHealthScript = GameObject.Find("Player").GetComponent<PlayerHealth>();
            Player = GameObject.Find("Player");
        }

        if (_PistolScript != null )
        {
            _PistolScript = GameObject.Find("pistol").GetComponent<PistolScript>();
            _Pistol = GameObject.Find("pistol");
        }
    }

    public void OnButtonClick()
    {
        //if (Player != null)
        //{
        //    PlayerHealthScript.TakeDamage(10);
        //}

        _PistolScript.Fire();
    }
}
