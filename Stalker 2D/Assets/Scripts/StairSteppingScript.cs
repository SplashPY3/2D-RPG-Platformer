using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairSteppingScript : MonoBehaviour
{
    [SerializeField] private float minDistance = 0.2f;
    [SerializeField] private float maxHeight = 0.5f;
    [SerializeField] private LayerMask groundLayer;
    private GameObject _parentObject;

    // Start is called before the first frame update
    void Start()
    {
        _parentObject = transform.parent.gameObject;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Determine direction (-1 = left, +1 = right)
        float dir = Mathf.Sign(_parentObject.GetComponent<Rigidbody2D>().velocity.x);
        if (dir == 0) dir = 1; // fallback so it still works when not moving

        Vector2 direction = new Vector2(dir, 0);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, minDistance, groundLayer);
        RaycastHit2D hitAbove = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + maxHeight), direction, minDistance, groundLayer);

        // Does the ray intersect any objects excluding the player layer
        if (hit.collider != null && hitAbove.collider == null && _parentObject.GetComponent<Rigidbody2D>().velocity.x != 0) // && hit.rigidbody.velocity.x != 0
        {
            //Debug.DrawRay(transform.position, Vector2.right * hit.distance, Color.yellow);
            //Debug.Log("Did Hit");
            _parentObject.transform.position = new Vector2(_parentObject.transform.position.x, _parentObject.transform.position.y + maxHeight);
        }
        //else
        //{
        //    Debug.DrawRay(transform.position, Vector2.right * 1000, Color.white);
        //    Debug.Log("Did not Hit");
        //}
    }
}
