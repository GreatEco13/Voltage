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

        [SerializeField]
        private List<WireSegment> connectedWires = new();

        [Header("Sprites")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite unpoweredSprite;
        [SerializeField] private Sprite poweredSprite;

        private bool isSelected;
        private bool isRemovalSelected;

        public bool IsPowered => isPowered;
        public bool IsSource => isSource;
        public float Voltage => voltage;

        public IReadOnlyList<WireSegment> ConnectedWires =>
            connectedWires;

        public bool IsSelected => isSelected;
        public bool IsRemovalSelected => isRemovalSelected;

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
            if (wire != null &&
                !connectedWires.Contains(wire))
            {
                connectedWires.Add(wire);
            }
        }

        internal void UnregisterWire(WireSegment wire)
        {
            connectedWires.Remove(wire);
        }

        internal void SetSelected(bool selected)
        {
            SetSelected(selected, false);
        }

        internal void SetSelected(
            bool selected,
            bool removalMode)
        {
            isSelected = selected;

            isRemovalSelected =
                selected && removalMode;

            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (spriteRenderer == null)
                return;

            Sprite targetSprite =
                isPowered
                    ? poweredSprite
                    : unpoweredSprite;

            if (targetSprite != null)
                spriteRenderer.sprite = targetSprite;
        }
    }
}