using UnityEngine;
using UnityEngine.InputSystem;

namespace Voltage
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.15f;
        [SerializeField] private LayerMask groundLayer = ~0;

        private Rigidbody2D body;
        private float horizontalInput;
        private bool grounded;
        private bool jumpRequested;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            grounded = groundCheck != null &&
                       Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                horizontalInput = 0f;
                jumpRequested = false;
                return;
            }

            horizontalInput = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                horizontalInput -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                horizontalInput += 1f;

            bool jumpPressed = keyboard.spaceKey.wasPressedThisFrame ||
                               keyboard.wKey.wasPressedThisFrame ||
                               keyboard.upArrowKey.wasPressedThisFrame;

            if (jumpPressed && grounded)
            {
                jumpRequested = true;
            }
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            velocity.x = horizontalInput * moveSpeed;

            if (jumpRequested)
            {
                velocity.y = jumpForce;
                jumpRequested = false;
            }

            body.linearVelocity = velocity;
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}