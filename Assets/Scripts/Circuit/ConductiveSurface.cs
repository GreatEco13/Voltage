using UnityEngine;

namespace Voltage
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Collider2D))]
    public class ConductiveSurface : MonoBehaviour
    {
        [SerializeField] private bool isConductive = true;
        [SerializeField] private bool isEnergized;
        [SerializeField, Min(0f)] private float conductivityMultiplier = 1f;
        [SerializeField] private CircuitNode connectedNode;
        [SerializeField, Min(0f)] private float stunDuration = 1.5f;
        [SerializeField, Min(0f)] private float knockbackForce = 6f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer surfaceRenderer;
        [SerializeField] private Material energizedMaterial;
        [SerializeField] private Color energizedColor = Color.cyan;
        [SerializeField, Range(0f, 1f)] private float energizedTintStrength = 0.55f;
        [SerializeField, Min(0f)] private float glowPulseSpeed = 2f;
        [SerializeField, Range(0f, 1f)] private float glowStrength = 0.55f;

        private static readonly int EnergizedId = Shader.PropertyToID("_Energized");
        private static readonly int SurfaceEnergyColorId = Shader.PropertyToID("_EnergizedColor");
        private static readonly int SurfacePulseSpeedId = Shader.PropertyToID("_PulseSpeed");
        private static readonly int SurfaceGlowStrengthId = Shader.PropertyToID("_GlowStrength");

        private Color normalColor;
        private bool hasAppliedInitialState;
        private bool hasWarnedMissingNode;
        private MaterialPropertyBlock visualProperties;

        public bool IsConductive => isConductive;
        public bool IsEnergized => isEnergized;
        public float ConductivityMultiplier => conductivityMultiplier;
        public CircuitNode ConnectedNode => connectedNode;
        public float StunDuration => stunDuration;
        public float KnockbackForce => knockbackForce;

        private void Awake()
        {
            ResolveConnectedNode();
            WarnIfMissingNode();

            if (surfaceRenderer == null)
                surfaceRenderer = GetComponent<SpriteRenderer>();

            EnsureVisualProperties();
            if (energizedMaterial != null)
                surfaceRenderer.sharedMaterial = energizedMaterial;

            normalColor = surfaceRenderer.color;
            RefreshPowerState();
        }

        private void LateUpdate()
        {
            RefreshPowerState();
        }

        private void RefreshPowerState()
        {
            bool shouldBeEnergized =
                isConductive && connectedNode != null && connectedNode.IsPowered;
            bool becameEnergized = shouldBeEnergized &&
                (!hasAppliedInitialState || !isEnergized);
            if (!hasAppliedInitialState || isEnergized != shouldBeEnergized)
            {
                isEnergized = shouldBeEnergized;
                hasAppliedInitialState = true;
            }

            if (becameEnergized)
                Voltage.ElectricalSparkEmitter.EmitAt(transform.position, surfaceRenderer);

            bool nodeSelected = connectedNode != null && connectedNode.IsSelected;
            if (energizedMaterial != null)
            {
                EnsureVisualProperties();
                if (!nodeSelected)
                    surfaceRenderer.color = normalColor;

                surfaceRenderer.GetPropertyBlock(visualProperties);
                visualProperties.SetFloat(
                    EnergizedId,
                    isEnergized && !nodeSelected ? 1f : 0f);
                visualProperties.SetColor(SurfaceEnergyColorId, energizedColor);
                visualProperties.SetFloat(SurfacePulseSpeedId, glowPulseSpeed);
                visualProperties.SetFloat(SurfaceGlowStrengthId, glowStrength);
                surfaceRenderer.SetPropertyBlock(visualProperties);
                return;
            }

            if (nodeSelected)
                return;

            Color visualColor = isEnergized
                ? Color.Lerp(normalColor, energizedColor, energizedTintStrength)
                : normalColor;
            if (isEnergized)
            {
                float pulse = 1f + Mathf.Sin(Time.time * glowPulseSpeed) * glowStrength;
                float alpha = visualColor.a;
                visualColor *= pulse;
                visualColor.a = alpha;
            }

            surfaceRenderer.color = visualColor;
        }

        private void EnsureVisualProperties()
        {
            if (visualProperties == null)
                visualProperties = new MaterialPropertyBlock();
        }

        private void OnValidate()
        {
            if (surfaceRenderer == null)
                surfaceRenderer = GetComponent<SpriteRenderer>();

            ResolveConnectedNode();
            WarnIfMissingNode();
        }

        private void ResolveConnectedNode()
        {
            if (connectedNode == null)
                connectedNode = GetComponent<CircuitNode>();
        }

        private void WarnIfMissingNode()
        {
            if (connectedNode != null)
            {
                hasWarnedMissingNode = false;
                return;
            }

            if (hasWarnedMissingNode)
                return;

            Debug.LogWarning(
                "ConductiveSurface requires a CircuitNode on this GameObject or an assigned connectedNode.",
                this);
            hasWarnedMissingNode = true;
        }
    }
}
