using UnityEngine;
using UnityEngine.Serialization;

namespace Voltage
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class PoweredDoor : MonoBehaviour
    {
        [SerializeField] private CircuitNode targetNode;

        [Header("Visuals")]
        [SerializeField] private Color closedColor = Color.gray;
        [SerializeField] private Color openColor = Color.cyan;

        [Header("Door")]
        [SerializeField, FormerlySerializedAs("animateMovement")]
        private bool animateDoor = true;

        [SerializeField]
        private Vector2 openOffset = new Vector2(0f, 2f);

        [SerializeField, Min(0f), FormerlySerializedAs("animationSpeed")]
        private float openSpeed = 4f;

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

            visualProperties =
                new MaterialPropertyBlock();

            if (poweredDoorMaterial != null)
                doorRenderer.sharedMaterial =
                    poweredDoorMaterial;

            closedPosition =
                transform.position;

            openPosition =
                closedPosition +
                new Vector3(
                    openOffset.x,
                    openOffset.y,
                    0f);

            if (targetNode == null)
            {
                Debug.LogError(
                    "PoweredDoor requires a target CircuitNode.",
                    this);
            }

            ApplyPowerState(
                targetNode != null &&
                targetNode.IsPowered);
        }

        private void Update()
        {
            if (timed)
            {
                HandleTimedDoor();
            }
            else
            {
                HandleNormalDoor();
            }

            Vector3 destination =
                isOpen
                ? openPosition
                : closedPosition;

            if (animateDoor)
            {
                transform.position =
                    Vector3.MoveTowards(
                        transform.position,
                        destination,
                        openSpeed *
                        Time.deltaTime);
            }
            else
            {
                transform.position =
                    destination;
            }

            UpdateVisuals();
        }

        private void HandleNormalDoor()
        {
            if (targetNode != null &&
                targetNode.IsPowered != isOpen)
            {
                ApplyPowerState(
                    targetNode.IsPowered);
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

                ApplyPowerState(true);

                openTimer = openDuration;
            }

            if (!isOpen)
                return;

            openTimer -= Time.deltaTime;

            if (openTimer <= 0f)
            {
                ApplyPowerState(false);
            }
        }

        private void UpdateVisuals()
        {
            if (poweredDoorMaterial != null)
            {
                doorRenderer.color =
                    isOpen
                    ? openColor
                    : closedColor;
            }
            else if (isOpen)
            {
                doorRenderer.color =
                    ApplyBrightness(
                        openColor,
                        1f +
                        Mathf.Sin(
                            Time.time *
                            glowPulseSpeed)
                        * glowStrength);
            }
            else
            {
                doorRenderer.color =
                    closedColor;
            }
        }

        private void ApplyPowerState(
            bool shouldOpen)
        {
            bool justOpened =
                shouldOpen &&
                !isOpen;

            isOpen =
                shouldOpen;

            doorCollider.enabled =
                !isOpen;

            doorRenderer.color =
                isOpen
                ? openColor
                : closedColor;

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
            if (poweredDoorMaterial == null)
                return;

            doorRenderer.GetPropertyBlock(
                visualProperties);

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

            doorRenderer.SetPropertyBlock(
                visualProperties);
        }

        private static Color ApplyBrightness(
            Color color,
            float brightness)
        {
            float alpha =
                color.a;

            color *= brightness;

            color.a =
                alpha;

            return color;
        }

        private void OnValidate()
        {
            if (doorRenderer == null)
                doorRenderer =
                    GetComponent<SpriteRenderer>();

            if (doorCollider == null)
                doorCollider =
                    GetComponent<BoxCollider2D>();

            openPosition =
                transform.position +
                new Vector3(
                    openOffset.x,
                    openOffset.y,
                    0f);

            if (targetNode == null)
            {
                Debug.LogWarning(
                    "Assign a target CircuitNode to PoweredDoor.",
                    this);
            }
        }
    }
}