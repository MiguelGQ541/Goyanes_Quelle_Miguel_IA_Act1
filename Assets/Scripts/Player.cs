using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float maxSpeed = 5f;

    private Rigidbody rb;
    private Vector2 movementInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Inputs();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Inputs()
    {
        movementInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            movementInput.x += 1;

        if (Keyboard.current.sKey.isPressed)
            movementInput.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            movementInput.y -= 1;

        if (Keyboard.current.aKey.isPressed)
            movementInput.y += 1;

        movementInput = movementInput.normalized;
    }

    private void Movement()
    {
        Vector3 movement = new Vector3(movementInput.x, 0f, movementInput.y);

        rb.AddForce(movement * moveForce, ForceMode.Force);

        Vector3 velocity = rb.linearVelocity;

        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
        }
    }
}
