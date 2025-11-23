using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player: MonoBehaviour
{
    // Define movement speed and Rigidbody2D reference
    public float moveSpeed;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var touchScreen = Touchscreen.current;

        if ( touchScreen != null && touchScreen.primaryTouch.press.isPressed)
        {
            // Get touch position and convert to world position
            Vector2 touchPosition = touchScreen.primaryTouch.position.ReadValue();
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(
                new Vector3(touchPosition.x, touchPosition.y, 0f)
            );

            // Move left or right based on touch position
            if (worldPosition.x < 0)
            {
                rb.AddForce(Vector2.left * moveSpeed);
            }
            else
            {
                rb.AddForce(Vector2.right * moveSpeed);
            }
        }

        // No input, set speed to zero
        else
        {
            rb.velocity = Vector2.zero;
        }
    } // end update

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Block")
        {
            SceneManager.LoadScene("Game");

        }

    }
}