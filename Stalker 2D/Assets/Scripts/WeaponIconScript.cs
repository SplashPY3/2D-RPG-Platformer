using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponIconScript : MonoBehaviour
{
    [SerializeField] private List<Sprite> _sprites;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.GetComponent<Image>().sprite = _sprites[0];
    }

    public void ChooseIcon(int index)
    {
        gameObject.GetComponent<Image>().sprite = _sprites[index];
    }
}
