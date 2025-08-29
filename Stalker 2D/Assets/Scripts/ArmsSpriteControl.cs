using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmsSpriteControl : MonoBehaviour
{
    private SpriteRenderer sprite;

    private bool _isFlipped;

    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        GameObject player = GameObject.Find("Player");
        float speed = player.GetComponent<PlayerMovement>().rb.velocity.x; // getting the player speed to change the rotation of the sprite

        HandleFlipping(speed);
    }

    void HandleFlipping(float speed)
    {
        if (speed <= -1)
        {
            _isFlipped = true; // setting the variable _isFlipped to true to signal a change in rotation
        }

        else if (speed >= 1)
        {
            _isFlipped = false; // changing the variable value if the player is moving to the right to return to the original rotation
        }

        if (_isFlipped)
        {
            sprite.flipX = true; // changing the actual rotation to look to the left
        }

        else
        {
            sprite.flipX = false; // changing the value back to what it was
        }
    }
}
