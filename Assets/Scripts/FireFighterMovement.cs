using UnityEngine;
using UnityEngine.InputSystem;

public class WASDMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return; // no keyboard connected

        float x = 0f;
        float y = 0f;

        if (kb.aKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.sKey.isPressed) y -= 1f;
        if (kb.wKey.isPressed) y += 1f;

        // Normalize so diagonal movement isn't faster
        moveInput = new Vector2(x, y).normalized;

        // No Rigidbody2D? Move via Transform instead
        if (rb == null)
        {
            transform.Translate(moveInput * moveSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }
}