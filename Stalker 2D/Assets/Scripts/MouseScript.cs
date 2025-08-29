using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseScript : MonoBehaviour
{
    private float zRotation;

    public float mouseSensitivity;

    private float yRotation = 0f; // class-level variable to accumulate rotation

    public Camera mainCamera;

    public Vector3 mousePos;

    [SerializeField] private Transform muzzle;

    // Start is called before the first frame update
    void Start()
    {
        zRotation = 0;

        //Set Cursor to not be visible
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HisCode();
    }

    void HisCode()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Get mouse position in world space
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f; // We only care about X and Y in 2D

        // Get direction from gun to mouse
        Vector3 direction = mousePos - transform.position;

        // Calculate angle in radians, then convert to degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // Apply rotation around Z-axis
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}
