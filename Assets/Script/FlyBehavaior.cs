using UnityEngine;
using UnityEngine.InputSystem;

public class FlyBehavaior : MonoBehaviour
{
    private  float Velocity = 1.5f;
    private Rigidbody2D rb;
    private float rotationspeed = 10f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
            return;
        //input
        bool mousePressed = Mouse.current != null &&
                           Mouse.current.leftButton.wasPressedThisFrame;

        //moblie
        bool touchPressed = Touchscreen.current != null &&
                           Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        //bool touchPressed = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;

        // space
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if(mousePressed || touchPressed || spacePressed)
        {
            rb.linearVelocity = Vector2.up * Velocity;
        }


       
        
    }
    private void FixedUpdate()
    {
        float angle = Mathf.Clamp(rb.linearVelocity.y * rotationspeed, -90f, 45f);
        transform.rotation = Quaternion.Euler(0, 0, angle);
        //transform.rotation = Quaternion.Euler(0, 0, rb.linearVelocity.y * rotationspeed);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameManager.Instance.GameOver();
    }
}
