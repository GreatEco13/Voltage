using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Voltage
{
    public class WirePlacementController : MonoBehaviour
    {
        [Header("Placement")]
        [SerializeField, Min(0f)]
        private float interactionDistance = 2f;

        [SerializeField]
        private WireSegment wirePrefab;

        [SerializeField]
        private ConduitGrid conduitGrid;

        [SerializeField]
        private CircuitSolver circuitSolver;

        [Header("Limits")]
        [SerializeField, Min(1)]
        private int wireLimit = 5;

        private readonly List<CircuitNode> nodes =
            new List<CircuitNode>();

        private readonly List<WireSegment> placedWires =
            new List<WireSegment>();

        private CircuitNode selectedNode;
        private float wireLengthUsed;

        public CircuitNode SelectedNode => selectedNode;
        public float WireLengthUsed => wireLengthUsed;

        public IReadOnlyList<WireSegment> PlacedWires =>
            placedWires;

        public int WireLimit => wireLimit;

        public int WireCount
        {
            get
            {
                CleanupDestroyedWires();
                return placedWires.Count;
            }
        }

        public int WiresRemaining =>
            Mathf.Max(0, wireLimit - WireCount);

        private void Awake()
        {
            nodes.AddRange(FindObjectsByType<CircuitNode>());
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                if (selectedNode != null)
                {
                    CircuitNode connectionCandidate =
                        FindNearbyNode();

                    if (connectionCandidate == null ||
                        connectionCandidate == selectedNode)
                    {
                        CancelSelection();
                        return;
                    }

                    if (HasConnection(
                        selectedNode,
                        connectionCandidate))
                    {
                        Debug.Log(
                            $"A wire already connects " +
                            $"{selectedNode.name} to " +
                            $"{connectionCandidate.name}.",
                            this);

                        return;
                    }

                    PlaceWire(
                        selectedNode,
                        connectionCandidate);

                    return;
                }

                CircuitNode selectionCandidate =
                    FindNearbyNode();

                if (selectionCandidate != null)
                    SelectNode(selectionCandidate);

                return;
            }
        }

        private CircuitNode FindNearbyNode()
        {
            CircuitNode closestNode = null;

            float closestDistanceSquared =
                interactionDistance *
                interactionDistance;

            foreach (CircuitNode node in nodes)
            {
                if (node == null ||
                    node == selectedNode)
                {
                    continue;
                }

                float distanceSquared =
                    (node.transform.position -
                     transform.position)
                    .sqrMagnitude;

                if (distanceSquared <=
                    closestDistanceSquared)
                {
                    closestDistanceSquared =
                        distanceSquared;

                    closestNode = node;
                }
            }

            return closestNode;
        }

        private void SelectNode(
            CircuitNode node)
        {
            selectedNode = node;

            selectedNode.SetSelected(true);

            Debug.Log(
                $"Selected circuit node " +
                $"{node.name}.",
                this);
        }

        private void PlaceWire(
            CircuitNode firstNode,
            CircuitNode secondNode)
        {
            if (wirePrefab == null ||
                conduitGrid == null ||
                circuitSolver == null)
            {
                Debug.LogError(
                    "WirePlacementController requires " +
                    "a wire prefab, ConduitGrid, and " +
                    "CircuitSolver.",
                    this);

                return;
            }

            CleanupDestroyedWires();

            if (LevelManager.Instance != null &&
                !LevelManager.Instance.CanPlaceWire())
            {
                Debug.Log("Wire limit reached.", this);

                ClearSelection();
                return;
            }
            WireSegment wire =
                Instantiate(wirePrefab);

            wire.Initialize(
                firstNode,
                secondNode,
                conduitGrid);

            if (!wire.IsRouted)
            {
                Destroy(wire.gameObject);
                return;
            }

            placedWires.Add(wire);

            wireLengthUsed += wire.Length;

            circuitSolver.Recalculate();

            ClearSelection();

            Debug.Log(
                $"Placed wire from " +
                $"{firstNode.name} to " +
                $"{secondNode.name}; " +
                $"length={wire.Length}.",
                this);
        }

        private bool HasConnection(
            CircuitNode firstNode,
            CircuitNode secondNode)
        {
            foreach (WireSegment wire in
                     firstNode.ConnectedWires)
            {
                if (wire != null &&
                    wire.ConnectsTo(firstNode) &&
                    wire.ConnectsTo(secondNode))
                {
                    return true;
                }
            }

            return false;
        }

        private void ClearSelection()
        {
            if (selectedNode != null)
                selectedNode.SetSelected(false);

            selectedNode = null;
        }

        private void CancelSelection()
        {
            CircuitNode cancelledNode =
                selectedNode;

            ClearSelection();

            Debug.Log(
                $"Selection cancelled for " +
                $"{cancelledNode.name}.",
                this);
        }

        private void CleanupDestroyedWires()
        {
            placedWires.RemoveAll(
                wire => wire == null);
        }

        private void OnDisable()
        {
            ClearSelection();
        }
    }
}