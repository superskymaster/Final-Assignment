using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    public float speedX = 0f;
    public float speedY = 0f;

    public Slider StaminaBar;

    public float currentStamina;
    public float maxStamina = 100f;
    public float speedCost = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //moveSpeed = 5;
        currentStamina = maxStamina;
        StaminaBar.maxValue = maxStamina;
        StaminaBar.value = currentStamina;
    }

    // Update is called once per frame
    void Update()
    {
        
        Movement();
        SpeedBost();

    }

    void Movement()
    {

        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
 
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
     
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;

        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;

        }
        else
        {
            speedY = 0;
        }


    }

    void SpeedBost()
    {
        if (Keyboard.current.shiftKey.isPressed && currentStamina > 0)
        {
            moveSpeed = 15;

            currentStamina -= speedCost * Time.deltaTime;

            if (currentStamina <= 0)
            {
                currentStamina = 0;
            }
        }
        else
        {
            moveSpeed = 5;

            if (!Keyboard.current.shiftKey.isPressed)
            {
                currentStamina += 5f * Time.deltaTime;

                if (currentStamina >= maxStamina)
                {
                    currentStamina = maxStamina;
                }
            }
        }

        StaminaBar.value = currentStamina;
    }
}
