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
        [SerializeField] private LayerMask groundLayer;

        private Rigidbody2D body;
        private float horizontalInput;
        private float stunTimer;
        private bool grounded;
        private bool jumpRequested;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            stunTimer = Mathf.Max(0f, stunTimer - Time.deltaTime);
            grounded = groundCheck != null &&
                       Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (stunTimer > 0f || Keyboard.current == null)
            {
                horizontalInput = 0f;
                return;
            }

            horizontalInput = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontalInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontalInput += 1f;

            if (grounded &&
                (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame ||
                 Keyboard.current.upArrowKey.wasPressedThisFrame))
            {
                jumpRequested = true;
            }
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.velocity;
            velocity.x = stunTimer > 0f ? 0f : horizontalInput * moveSpeed;

            if (jumpRequested && grounded && stunTimer <= 0f)
                velocity.y = jumpForce;

            jumpRequested = false;
            body.velocity = velocity;
        }

        public void Stun(float duration)
        {
            if (duration <= stunTimer)
                return;

            stunTimer = duration;
            horizontalInput = 0f;
            jumpRequested = false;
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
