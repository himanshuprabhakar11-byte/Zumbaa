using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 6f;
    [SerializeField] float gravityMultiplier = 1f;
    [SerializeField] LayerMask groundLayer;
    // [SerializeField] float jumpCooldown = 0.15f;

    [SerializeField] float xClamp = 1f;
    [SerializeField] float zClamp = 1f;


    Rigidbody rb;
    bool jumpRequested;
    bool isGrounded;
    // float lastJumpTime = -10f;
    Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        HandleJump();
        HandleMovement();
        ApplyGravity();

        // Reset each step; OnCollisionStay sets it back to true while touching ground
        isGrounded = false;
    }


    void HandleMovement()
    {
        Vector3 vel = rb.linearVelocity;   
        vel.x = movement.x * moveSpeed;
        vel.z = movement.y * moveSpeed;

        Vector3 pos = rb.position;

        // Stop pushing outward when at the edge
        if ((pos.x <= -xClamp && vel.x < 0f) || (pos.x >= xClamp && vel.x > 0f)) vel.x = 0f;
        if ((pos.z <= -zClamp && vel.z < 0f) || (pos.z >= zClamp && vel.z > 0f)) vel.z = 0f;

        rb.linearVelocity = vel;

        // Snap back if the player went slightly past the limit
        pos.x = Mathf.Clamp(pos.x, -xClamp, xClamp);
        pos.z = Mathf.Clamp(pos.z, -zClamp, zClamp);
        rb.position = pos;
    }
    void HandleJump()
    {
       
        if (jumpRequested && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        jumpRequested = false; // presses made in the air are discarded
    }

    void ApplyGravity()
    {
        rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode.Acceleration);
    }

    void OnCollisionStay(Collision collision)
    {
        // Only count surfaces on the ground layer
        if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0) return;

        // Only count surfaces facing mostly upward (floors, not walls)
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();

    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed) jumpRequested = true;
    }
}