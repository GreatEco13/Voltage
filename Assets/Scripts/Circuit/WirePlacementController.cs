using UnityEngine;
using UnityEngine.InputSystem;

namespace Voltage
{
    public class WirePlacementController : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private WireSegment wirePrefab;
        [SerializeField] private CircuitSolver circuitSolver;
        [SerializeField, Min(0f)] private float wireLengthBudget = 20f;

        private CircuitNode firstNode;

        public float RemainingWireLength { get; private set; }

        private void Awake()
        {
            RemainingWireLength = wireLengthBudget;

            if (worldCamera == null)
                worldCamera = Camera.main;
        }

        private void Update()
        {
            if (Mouse.current == null)
                return;

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                firstNode = null;
                return;
            }

            if (!Mouse.current.leftButton.wasPressedThisFrame)
                return;

            CircuitNode clickedNode = GetNodeUnderPointer();
            if (clickedNode == null)
                return;

            if (firstNode == null)
            {
                firstNode = clickedNode;
                return;
            }

            if (clickedNode != firstNode)
                TryPlaceWire(clickedNode);
            else
                firstNode = null;
        }

        private CircuitNode GetNodeUnderPointer()
        {
            if (worldCamera == null)
                return null;

            Vector3 screenPosition = Mouse.current.position.ReadValue();
            Vector3 worldPosition = worldCamera.ScreenToWorldPoint(screenPosition);
            Collider2D hit = Physics2D.OverlapPoint(worldPosition);
            return hit != null ? hit.GetComponentInParent<CircuitNode>() : null;
        }

        private void TryPlaceWire(CircuitNode secondNode)
        {
            if (wirePrefab == null || circuitSolver == null)
            {
                Debug.LogError("Wire placement requires a wire prefab and circuit solver.", this);
                firstNode = null;
                return;
            }

            float length = Vector2.Distance(firstNode.transform.position, secondNode.transform.position);
            if (length > RemainingWireLength)
            {
                Debug.LogWarning("Not enough wire length remaining to connect these nodes.", this);
                firstNode = null;
                return;
            }

            WireSegment wire = Instantiate(wirePrefab);
            wire.Initialize(firstNode, secondNode);
            circuitSolver.RegisterWire(wire);
            RemainingWireLength -= length;
            firstNode = null;
            circuitSolver.Recalculate();
        }
    }
}
