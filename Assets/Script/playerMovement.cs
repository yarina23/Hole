using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    private Rigidbody rb;

    private float movementX;
    private float movementY;
    public float speed = 10f;
    public float crouchMoveSpeed = 5f;
    public bool isCrouching;

    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = speed;
    }

    void Update()
    {
        currentSpeed = isCrouching ? crouchMoveSpeed : speed;
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movementX * currentSpeed, rb.linearVelocity.y, movementY * currentSpeed);
    }
}