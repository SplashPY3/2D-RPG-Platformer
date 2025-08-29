using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public Transform playerSprite;
    public Rigidbody2D rb;
    private float horizontal;
    public float speed = 10f;
    private float _ogSpeed;
    public float force = 50f;
    public bool isSprinting;
    public bool isJumping;
    [SerializeField] private bool _isGrounded = true;
    [SerializeField] private bool _canSprint;
    [SerializeField] private bool _canJump;
    [SerializeField] private BoxCollider2D _collider;
    [SerializeField] private Transform _armPivot;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius;
    [SerializeField] private LayerMask groundLayer;

    private float _originalX = 1f;
    private float _originalY = 2.49f;

    private Vector3 _playerSpritePosition;

    public PlayerHealth PlayerHealthScript;

    void Start()
    {
        _ogSpeed = speed;

        PlayerHealth PlayerHealthScript = GetComponent<PlayerHealth>();

        _playerSpritePosition = playerSprite.localPosition;

    }

    // Update is called once per frame
    void Update()
    {
        playerSprite.localPosition = _playerSpritePosition;
        _canSprint = PlayerHealthScript.canSprint;
        _canJump = PlayerHealthScript.canJump;

        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer) && rb.velocity.y <= 0f;

        bool _shiftHeldDuringLockout = PlayerHealthScript.shiftHeldDuringLockout;

        horizontal = Input.GetAxisRaw("Horizontal"); // getting horizontal input

        if (Input.GetKey(KeyCode.Space) && _isGrounded.Equals(true) && _canJump.Equals(true)) // Input.GetButtonDown("Jump") // if the player jumps and isGrounded is true then
        {
            rb.velocity = new Vector2(rb.velocity.x, force); // make the player jump
            // _isGrounded = false; // and restrict jumping while in mid air
            isJumping = true;
        }

        if (Input.GetKey(KeyCode.Space) && rb.gravityScale > 2) // if the player jumps and the gravity scale is bigger than 2
        {
            isJumping = true;

            while (rb.gravityScale > 2) // this is the part for variable jump height
            {
                rb.gravityScale -= 1; // then reduce the gravity scale
            }
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            Crouch();
        }
        else
        {
            Uncrouch();
        }

        if (Input.GetKey(KeyCode.LeftShift) && _canSprint.Equals(true) && _shiftHeldDuringLockout.Equals(false))
        {
            Sprint();

        }
        else
        {
            Unsprint();
        }

        if (rb.velocity.y < 0 || Input.GetButtonUp("Jump")) // if the player is falling or releases the jump button then
        {
            isJumping = false;
            rb.gravityScale = 5f; // bring the gravity scale back to normal
        }

        // if Jump is pressed and is held for less than half a second or less just jump g-scale not affected // great note for how to get features done. Write things down first, then get to coding
        // but if jump held longer than n time and g-scale is more or equal to 2 then decrease g-scale

        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y); // moving the player
    }

    //void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.layer.Equals(LayerMask.NameToLayer("Ground"))) // if the player collides with anyting but a goomba or a turtle then
    //    {
    //        _isGrounded = true; // isGrounded remains true
    //        isJumping = false;
    //    }
    //}

    void Crouch()
    {
        _collider.size = new Vector2(_originalX, 1.5f);
        _collider.offset = new Vector2(0f, -0.5f);
        playerSprite.localScale = new Vector3(playerSprite.localScale.x, 0.6f, playerSprite.localScale.z);
        _playerSpritePosition.y = -0.47f;
        _armPivot.transform.localPosition = new Vector3(_armPivot.transform.localPosition.x, -0.42f, _armPivot.transform.localPosition.z);
    }

    void Uncrouch()
    {
        _collider.size = new Vector2(_originalX, _originalY);
        _collider.offset = new Vector2(0f, 0f);
        playerSprite.localScale = new Vector3(1,1,1);

        _playerSpritePosition.y = 0.07f;

        _armPivot.transform.localPosition = new Vector3(_armPivot.transform.localPosition.x, 0.3f, _armPivot.transform.localPosition.z);
    }

    void Sprint()
    {
        float new_speed = 7;
        speed = new_speed;

        isSprinting = true;
    }

    void Unsprint()
    {
        speed = _ogSpeed;
        isSprinting = false;
    }

}
