using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform player;

    public float offset;

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            transform.position = new Vector2(player.position.x - offset, transform.position.y);
        }
    }
}
