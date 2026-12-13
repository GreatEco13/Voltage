using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Voltage
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Thrusters")]
        [SerializeField] private float horizontalThrust = 23f;
        [SerializeField] private float verticalThrust = 23f;
        [SerializeField] private float hoverBobStrength = 0.5f;
        [SerializeField] private float hoverBobSpeed = 1f;
        [SerializeField] private float maxSpeed = 7f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField, Min(0f)] private float groundCheckRadius = 0.12f;
        [SerializeField] private LayerMask groundLayers;

        [Header("Handling")]
        [SerializeField] private float brakingAcceleration = 10.5f;
        [SerializeField] private float maxTiltAngle = 20f;
        [SerializeField] private float tiltSpeed = 6.5f;
        [SerializeField] private float bounceForce = 1f;
        [SerializeField] private float minimumBounceSpeed = 0.5f;

        [Header("Stun")]
        [SerializeField] private float defaultStunDuration = 1.5f;
        [SerializeField] private float stunGravityScale = 1f;
        [SerializeField] private float defaultKnockbackForce = 2f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color stunFlashColor = Color.red;
        [SerializeField] private float stunFlashInterval = 0.1f;

        private Rigidbody2D body;
        private Vector2 thrustInput;
        private float normalGravityScale;
        private Color normalSpriteColor;
        private bool isStunned;
        private bool isIntentionallyDescending;
        private Coroutine stunCoroutine;
        private float activeStunDuration;

        public bool IsStunned => isStunned;
        public bool IsIntentionallyDescending => isIntentionallyDescending;
        public Vector2 MovementInput => thrustInput;
        public bool IsGrounded { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            normalGravityScale = body.gravityScale;
            body.linearDamping = 0f;

            if (groundCheck == null)
                groundCheck = transform.Find("GroundCheck");
            if (groundLayers.value == 0)
            {
                int floorLayer = LayerMask.NameToLayer("Floor");
                if (floorLayer >= 0)
                    groundLayers = 1 << floorLayer;
            }
            if (groundCheck == null)
                Debug.LogWarning("PlayerController2D could not find its GroundCheck transform.", this);
            if (groundLayers.value == 0)
                Debug.LogWarning("PlayerController2D has no ground layers configured.", this);

            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                normalSpriteColor = spriteRenderer.color;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                thrustInput = Vector2.zero;
                isIntentionallyDescending = false;
                return;
            }

            isIntentionallyDescending =
                keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;

            if (keyboard.kKey.wasPressedThisFrame)
                TriggerStun(1.5f, Vector2.up * 2f);

            if (IsStunned)
            {
                thrustInput = Vector2.zero;
                return;
            }

            thrustInput.x = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                thrustInput.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                thrustInput.x += 1f;

            thrustInput.y = 0f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                if (!isIntentionallyDescending)
                    thrustInput.y = 1f;
            }
        }

        private void FixedUpdate()
        {
            UpdateGroundedState();
            if (IsStunned)
                return;

            float hoverForce = isIntentionallyDescending
                ? 0f
                : -Physics2D.gravity.y * body.gravityScale * body.mass;
            float hoverBob = isIntentionallyDescending
                ? 0f
                : Mathf.Sin(Time.time * hoverBobSpeed) * hoverBobStrength;
            Vector2 thrust = new Vector2(
                thrustInput.x * horizontalThrust,
                hoverForce + hoverBob +
                (isIntentionallyDescending ? 0f : thrustInput.y * verticalThrust));
            body.AddForce(thrust);

            Vector2 velocity = body.linearVelocity;
            if (Mathf.Approximately(thrustInput.x, 0f))
                velocity.x = Mathf.MoveTowards(
                    velocity.x,
                    0f,
                    brakingAcceleration * Time.fixedDeltaTime);
            if (!isIntentionallyDescending && Mathf.Approximately(thrustInput.y, 0f))
                velocity.y = Mathf.MoveTowards(
                    velocity.y,
                    0f,
                    brakingAcceleration * Time.fixedDeltaTime);
            body.linearVelocity = velocity;

            if (body.linearVelocity.magnitude > maxSpeed)
                body.linearVelocity = body.linearVelocity.normalized * maxSpeed;

            float targetAngle = -thrustInput.x * maxTiltAngle;
            float angle = Mathf.LerpAngle(body.rotation, targetAngle, tiltSpeed * Time.fixedDeltaTime);
            body.MoveRotation(angle);
        }

        /// <summary>
        /// Disables hover control and lets gravity pull the drone down for the given duration.
        /// ShockReceiver.cs will call this after calculating the power-based stun and knockback.
        /// </summary>
        public void TriggerStun(float duration, Vector2 knockback)
        {
            if (duration <= 0f)
                return;

            if (IsStunned)
            {
                Debug.Log(
                    $"Stun trigger ignored - already stunned, duration={activeStunDuration:F2}s, " +
                    $"isStunned={isStunned}",
                    this);
                return;
            }

            if (stunCoroutine != null)
                StopCoroutine(stunCoroutine);

            isStunned = true;
            activeStunDuration = duration;
            thrustInput = Vector2.zero;
            body.gravityScale = stunGravityScale;

            Voltage.ElectricalSparkEmitter.EmitAt(transform.position, spriteRenderer);


            if (knockback.sqrMagnitude > 0f)
                body.AddForce(knockback, ForceMode2D.Impulse);

            Debug.Log(
                $"Stun Started - duration={duration:F2}s, isStunned={isStunned}, " +
                $"gravityScale={body.gravityScale:F2}",
                this);
            stunCoroutine = StartCoroutine(StunRoutine(duration));
        }

        public void TriggerStun()
        {
            TriggerStun(defaultStunDuration, Vector2.up * defaultKnockbackForce);
        }

        private IEnumerator StunRoutine(float duration)
        {
            float stunRemainingSeconds = duration;
            bool flashOn = false;

            while (stunRemainingSeconds > 0f)
            {
                float waitDuration = Mathf.Min(stunFlashInterval, stunRemainingSeconds);
                stunRemainingSeconds -= waitDuration;
                Debug.Log(
                    $"Stun duration remaining={stunRemainingSeconds:F2}s, " +
                    $"isStunned={isStunned}",
                    this);
                flashOn = !flashOn;
                if (spriteRenderer != null)
                    spriteRenderer.color = flashOn ? stunFlashColor : normalSpriteColor;

                yield return new WaitForSeconds(waitDuration);
            }

            Debug.Log(
                $"Stun coroutine completed - duration={duration:F2}s, " +
                $"isStunned={isStunned}",
                this);
            EndStun();
        }

        private void EndStun()
        {
            isStunned = false;
            thrustInput = Vector2.zero;
            body.gravityScale = normalGravityScale;
            if (spriteRenderer != null)
                spriteRenderer.color = normalSpriteColor;
            stunCoroutine = null;
            Debug.Log(
                $"Stun Ended - duration={activeStunDuration:F2}s, isStunned={isStunned}, " +
                $"gravityScale={body.gravityScale:F2}",
                this);
        }

        private void OnDisable()
        {
            if (IsStunned)
            {
                if (stunCoroutine != null)
                    StopCoroutine(stunCoroutine);
                EndStun();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.relativeVelocity.magnitude < minimumBounceSpeed)
                return;

            Vector2 bounceDirection = collision.GetContact(0).normal;
            body.AddForce(bounceDirection * bounceForce, ForceMode2D.Impulse);
        }

        private void UpdateGroundedState()
        {
            IsGrounded = groundCheck != null &&
                groundLayers.value != 0 &&
                Physics2D.OverlapCircle(
                    groundCheck.position,
                    groundCheckRadius,
                    groundLayers) != null;
        }
    }
}