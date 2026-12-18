using UnityEngine;
using UnityEngine.Serialization;

namespace Voltage
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class PoweredDoor : MonoBehaviour
    {
        [Header("Circuit")]
        [SerializeField] private CircuitNode targetNode;

        [Header("Visuals")]
        [SerializeField] private Color closedColor = Color.gray;
        [SerializeField] private Color openColor = Color.cyan;

        [Header("Door Movement")]
        [SerializeField, FormerlySerializedAs("animateMovement")]
        private bool animateDoor = true;

        [SerializeField]
        private Vector2 openOffset = new Vector2(0f, 2f);

        [SerializeField, Min(0f), FormerlySerializedAs("animationSpeed")]
        private float openSpeed = 4f;

        [Header("Collision")]
        [Tooltip("Keep the door solid when powered and moved.")]
        [SerializeField]
        private bool staySolidWhenOpen = false;

        [Header("Timed Door")]
        [SerializeField]
        private bool timed = false;

        [SerializeField, Min(0.1f)]
        private float openDuration = 3f;

        [Header("Glow")]
        [SerializeField, Min(0f)]
        private float glowPulseSpeed = 2f;

        [SerializeField, Range(0f, 1f)]
        private float glowStrength = 0.4f;

        [SerializeField]
        private Material poweredDoorMaterial;

        [SerializeField]
        private Color emissionColor = Color.cyan;

        [SerializeField, FormerlySerializedAs("spriteRenderer")]
        private SpriteRenderer doorRenderer;

        [SerializeField]
        private BoxCollider2D doorCollider;

        private Vector3 closedPosition;
        private Vector3 openPosition;

        private bool isOpen;
        private float openTimer;
        private bool hasTriggeredTimedOpen;

        private MaterialPropertyBlock visualProperties;

        private static readonly int DoorPoweredId =
            Shader.PropertyToID("_DoorPowered");

        private static readonly int DoorPulseSpeedId =
            Shader.PropertyToID("_PulseSpeed");

        private static readonly int DoorPulseStrengthId =
            Shader.PropertyToID("_PulseStrength");

        private static readonly int DoorEmissionColorId =
            Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            if (doorRenderer == null)
                doorRenderer = GetComponent<SpriteRenderer>();

            if (doorCollider == null)
                doorCollider = GetComponent<BoxCollider2D>();

            visualProperties = new MaterialPropertyBlock();

            if (poweredDoorMaterial != null)
                doorRenderer.sharedMaterial = poweredDoorMaterial;

            closedPosition = transform.position;

            openPosition = closedPosition +
                new Vector3(openOffset.x, openOffset.y, 0f);

            if (targetNode == null)
            {
                Debug.LogError(
                    "PoweredDoor requires a target CircuitNode.",
                    this);
            }

            if (timed)
            {
                // Timed doors start closed and wait for activation.
                ApplyPowerState(false);
            }
            else
            {
                ApplyPowerState(
                    targetNode != null && targetNode.IsPowered);
            }
        }

        private void Update()
        {
            if (timed)
                HandleTimedDoor();
            else
                HandleNormalDoor();

            UpdateDoorMovement();
            UpdateVisuals();
            UpdateCollision();
        }

        private void HandleNormalDoor()
        {
            if (targetNode == null)
                return;

            if (targetNode.IsPowered != isOpen)
            {
                ApplyPowerState(targetNode.IsPowered);
            }
        }

        private void HandleTimedDoor()
        {
            if (targetNode == null)
                return;

            if (!targetNode.IsPowered)
            {
                hasTriggeredTimedOpen = false;
                return;
            }

            if (!hasTriggeredTimedOpen)
            {
                hasTriggeredTimedOpen = true;
                openTimer = openDuration;

                ApplyPowerState(true);
            }

            if (!isOpen)
                return;

            openTimer -= Time.deltaTime;

            if (openTimer <= 0f)
            {
                openTimer = 0f;
                ApplyPowerState(false);
            }
        }

        private void UpdateDoorMovement()
        {
            Vector3 destination =
                isOpen ? openPosition : closedPosition;

            if (animateDoor)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    destination,
                    openSpeed * Time.deltaTime);
            }
            else
            {
                transform.position = destination;
            }
        }

        private void UpdateCollision()
        {
            if (doorCollider == null)
                return;

            // Normal door: collider disabled when open.
            // Solid door: collider stays enabled in both states.
            doorCollider.enabled =
                staySolidWhenOpen || !isOpen;
        }

        private void UpdateVisuals()
        {
            if (doorRenderer == null)
                return;

            if (poweredDoorMaterial != null)
            {
                doorRenderer.color =
                    isOpen ? openColor : closedColor;
            }
            else if (isOpen)
            {
                float brightness =
                    1f +
                    Mathf.Sin(Time.time * glowPulseSpeed) *
                    glowStrength;

                doorRenderer.color =
                    ApplyBrightness(openColor, brightness);
            }
            else
            {
                doorRenderer.color = closedColor;
            }
        }

        private void ApplyPowerState(bool shouldOpen)
        {
            bool justOpened = shouldOpen && !isOpen;

            isOpen = shouldOpen;

            UpdateCollision();

            if (doorRenderer != null)
            {
                doorRenderer.color =
                    isOpen ? openColor : closedColor;
            }

            UpdateMaterialProperties();

            if (justOpened)
            {
                Voltage.ElectricalSparkEmitter.EmitAt(
                    transform.position,
                    doorRenderer);
            }
        }

        private void UpdateMaterialProperties()
        {
            if (poweredDoorMaterial == null ||
                doorRenderer == null)
                return;

            if (visualProperties == null)
                visualProperties = new MaterialPropertyBlock();

            doorRenderer.GetPropertyBlock(visualProperties);

            visualProperties.SetFloat(
                DoorPoweredId,
                isOpen ? 1f : 0f);

            visualProperties.SetFloat(
                DoorPulseSpeedId,
                glowPulseSpeed);

            visualProperties.SetFloat(
                DoorPulseStrengthId,
                glowStrength);

            visualProperties.SetColor(
                DoorEmissionColorId,
                emissionColor);

            doorRenderer.SetPropertyBlock(visualProperties);
        }

        private static Color ApplyBrightness(
            Color color,
            float brightness)
        {
            float alpha = color.a;

            color *= brightness;
            color.a = alpha;

            return color;
        }

        private void OnValidate()
        {
            if (doorRenderer == null)
                doorRenderer = GetComponent<SpriteRenderer>();

            if (doorCollider == null)
                doorCollider = GetComponent<BoxCollider2D>();

            openDuration = Mathf.Max(0.1f, openDuration);
            openSpeed = Mathf.Max(0f, openSpeed);

            // Avoid changing the door's position in Edit Mode.
            // Its opening position is calculated in Awake().
        }
    }
}