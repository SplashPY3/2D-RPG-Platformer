using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int health;
    public int maxHealth = 100;
    public Slider staminaSlider;
    public Text healthText;
    [SerializeField] private bool _isSprinting;
    [SerializeField] private bool _isJumping;
    [SerializeField] private float _limit;

    public bool shiftHeldDuringLockout;
    [SerializeField] private bool _drained = false;

    public bool canSprint = true;
    public bool canJump = true;
    public PlayerMovement PlayerMovementScript;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;

        staminaSlider.maxValue = 100;
        staminaSlider.value = staminaSlider.maxValue;

        healthText.text = health.ToString();

        PlayerMovement PlayerMovementScript = GetComponent<PlayerMovement>();

        canSprint = true;

        canJump = true;

        shiftHeldDuringLockout = false;

        _limit = 5;

    }

    void Update()
    {
        _isSprinting = PlayerMovementScript.isSprinting;

        _isJumping = PlayerMovementScript.isJumping;

        CanSprintCheck();

        IsJumpingCheck();

        CheckStates();

        CanJump();

    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthText.text = health.ToString();

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void DrainStamina(float perSecond)
    {
        if (staminaSlider.value > 0)
        {

            float amount = Time.deltaTime * perSecond;

            staminaSlider.value -= amount;
        }
    }

    public void RechargeStamina(float perSecond)
    {
        if (staminaSlider.value < staminaSlider.maxValue)
        {
            float amount = Time.deltaTime * perSecond;

            staminaSlider.value += amount;
        }
    }

    void CanSprintCheck()
    {
        if (_isSprinting && staminaSlider.value > 0)
        {
            DrainStamina(20);
        }

        else if (_isSprinting && staminaSlider.value == 0)
        {
            canSprint = false;
            shiftHeldDuringLockout = true;
        }

        else
        {
            RechargeStamina(10);
            if (staminaSlider.value > _limit && shiftHeldDuringLockout.Equals(false))
            {
                canSprint = true;
            }
        }
    }

    void IsJumpingCheck()
    {
        if (_isJumping.Equals(true) && canJump.Equals(true))
        {
            TakeStamina(0.1f); // 0.2 for when fully loaded with weapons (overweight)
        }
    }

    void CanJump()
    {
        if (staminaSlider.value > 1 && _drained.Equals(false))
        {
            canJump = true;
        } else if (staminaSlider.value < 1) 
        {   
            _drained = true;
            canJump = false;
        }

        if (_drained.Equals(true) && staminaSlider.value > 20)
        {
            canJump = true;
            _drained = false;
        }

    }

    void TakeStamina(float amount)
    {
        if (staminaSlider.value > 1)
        {
            staminaSlider.value -= amount;
        }
    }

    void CheckStates()
    {
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            shiftHeldDuringLockout = false;
        }
    }
}
