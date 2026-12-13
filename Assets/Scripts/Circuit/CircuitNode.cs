using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class CircuitNode : MonoBehaviour
    {
        [Header("Circuit")]
        [SerializeField] private bool isPowered;
        [SerializeField] private bool isSource;
        [SerializeField, Min(0f)] private float voltage = 12f;
        [SerializeField] private List<WireSegment> connectedWires = new List<WireSegment>();

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Material poweredNodeMaterial;
        [SerializeField] private Color poweredColor = Color.yellow;
        [SerializeField] private Color unpoweredColor = Color.gray;
        [SerializeField] private Color selectedColor = Color.white;
        [SerializeField, Min(0f)] private float glowPulseSpeed = 2f;
        [SerializeField, Range(0f, 1f)] private float glowStrength = 0.35f;
        [SerializeField] private Color emissionColor = Color.cyan;

        private static readonly int NodePoweredId = Shader.PropertyToID("_NodePowered");
        private static readonly int NodeSelectedId = Shader.PropertyToID("_NodeSelected");
        private static readonly int PulseSpeedId = Shader.PropertyToID("_PulseSpeed");
        private static readonly int PulseStrengthId = Shader.PropertyToID("_PulseStrength");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public bool IsPowered => isPowered;
        public bool IsSource => isSource;
        public float Voltage => voltage;
        public IReadOnlyList<WireSegment> ConnectedWires => connectedWires;
        public bool IsSelected => isSelected;

        private bool isSelected;
        private MaterialPropertyBlock visualProperties;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            visualProperties = new MaterialPropertyBlock();
            if (poweredNodeMaterial != null)
                spriteRenderer.sharedMaterial = poweredNodeMaterial;

            UpdateVisual();
        }

        private void Update()
        {
            if (poweredNodeMaterial == null && isPowered && !isSelected)
                UpdateVisual();
        }

        internal void ResetPower()
        {
            if (!isSource)
            {
                isPowered = false;
                voltage = 0f;
            }

            UpdateVisual();
        }

        internal void SetPowered(float propagatedVoltage)
        {
            isPowered = true;
            if (!isSource)
                voltage = propagatedVoltage;

            UpdateVisual();
        }

        internal void RegisterWire(WireSegment wire)
        {
            if (wire != null && !connectedWires.Contains(wire))
                connectedWires.Add(wire);
        }

        internal void UnregisterWire(WireSegment wire)
        {
            connectedWires.Remove(wire);
        }

        internal void SetSelected(bool selected)
        {
            isSelected = selected;
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (spriteRenderer != null)
            {
                Color visualColor = isSelected
                    ? selectedColor
                    : isPowered ? poweredColor : unpoweredColor;

                if (poweredNodeMaterial != null)
                {
                    if (spriteRenderer.sharedMaterial != poweredNodeMaterial)
                        spriteRenderer.sharedMaterial = poweredNodeMaterial;

                    spriteRenderer.color = visualColor;
                    spriteRenderer.GetPropertyBlock(visualProperties);
                    visualProperties.SetFloat(NodePoweredId, isPowered ? 1f : 0f);
                    visualProperties.SetFloat(NodeSelectedId, isSelected ? 1f : 0f);
                    visualProperties.SetFloat(PulseSpeedId, glowPulseSpeed);
                    visualProperties.SetFloat(PulseStrengthId, glowStrength);
                    visualProperties.SetColor(EmissionColorId, emissionColor);
                    spriteRenderer.SetPropertyBlock(visualProperties);
                    return;
                }

                if (isPowered && !isSelected)
                {
                    float pulse = 1f + Mathf.Sin(Time.time * glowPulseSpeed) * glowStrength;
                    visualColor = ApplyBrightness(visualColor, pulse);
                }

                spriteRenderer.color = visualColor;
            }
        }

        private static Color ApplyBrightness(Color color, float brightness)
        {
            float alpha = color.a;
            color *= brightness;
            color.a = alpha;
            return color;
        }
    }
}
