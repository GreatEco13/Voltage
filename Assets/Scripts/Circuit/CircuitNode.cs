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
        [SerializeField] private Color poweredColor = Color.yellow;
        [SerializeField] private Color unpoweredColor = Color.gray;
        [SerializeField] private Color selectedColor = Color.white;

        public bool IsPowered => isPowered;
        public bool IsSource => isSource;
        public float Voltage => voltage;
        public IReadOnlyList<WireSegment> ConnectedWires => connectedWires;
        public bool IsSelected => isSelected;

        private bool isSelected;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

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
                spriteRenderer.color = isSelected
                    ? selectedColor
                    : isPowered ? poweredColor : unpoweredColor;
        }
    }
}
