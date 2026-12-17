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

        [Header("Wall Detection")]
        [SerializeField]
        private bool requireLineOfSight = true;

        [SerializeField]
        private LayerMask blockingLayers;

        [SerializeField]
        private Transform interactionOrigin;

        [Header("Debug")]
        [SerializeField]
        private bool showDebugLines = false;

        private readonly List<CircuitNode> nodes =
            new List<CircuitNode>();

        private readonly List<WireSegment> placedWires =
            new List<WireSegment>();

        private CircuitNode selectedNode;

        private bool removalMode;
        private float wireLengthUsed;

        public CircuitNode SelectedNode => selectedNode;

        public float WireLengthUsed => wireLengthUsed;

        public IReadOnlyList<WireSegment> PlacedWires =>
            placedWires;

        public bool IsRemovalMode => removalMode;

        public int WireCount
        {
            get
            {
                CleanupDestroyedWires();
                return placedWires.Count;
            }
        }

        private void Awake()
        {
            nodes.Clear();

            nodes.AddRange(FindObjectsByType<CircuitNode>());

            if (interactionOrigin == null)
                interactionOrigin = transform;

            if (requireLineOfSight &&
                blockingLayers.value == 0)
            {
                Debug.LogWarning(
                    "WirePlacementController: No blocking layers assigned. " +
                    "Wall detection will not block interactions.",
                    this);
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                HandleNodeInput(false);
            }

            if (keyboard.leftShiftKey.wasPressedThisFrame)
            {
                HandleNodeInput(true);
            }
        }

        private void HandleNodeInput(
            bool requestedRemovalMode)
        {
            if (selectedNode != null &&
                removalMode != requestedRemovalMode)
            {
                ClearSelection();
            }

            if (selectedNode == null)
            {
                CircuitNode selectionCandidate =
                    FindNearbyNode();

                if (selectionCandidate != null)
                {
                    SelectNode(
                        selectionCandidate,
                        requestedRemovalMode);
                }

                return;
            }

            CircuitNode connectionCandidate =
                FindNearbyNode();

            if (connectionCandidate == null ||
                connectionCandidate == selectedNode)
            {
                CancelSelection();
                return;
            }

            CircuitNode firstNode = selectedNode;

            if (requestedRemovalMode)
            {
                RemoveWire(
                    firstNode,
                    connectionCandidate);
            }
            else
            {
                if (HasConnection(
                    firstNode,
                    connectionCandidate))
                {
                    Debug.Log(
                        $"A wire already connects " +
                        $"{firstNode.name} to " +
                        $"{connectionCandidate.name}.",
                        this);

                    return;
                }

                PlaceWire(
                    firstNode,
                    connectionCandidate);
            }
        }

        private CircuitNode FindNearbyNode()
        {
            CircuitNode closestNode = null;

            float closestDistanceSquared =
                interactionDistance * interactionDistance;

            Vector2 origin = interactionOrigin != null
                ? (Vector2)interactionOrigin.position
                : (Vector2)transform.position;

            foreach (CircuitNode node in nodes)
            {
                if (node == null ||
                    node == selectedNode ||
                    !node.gameObject.activeInHierarchy)
                {
                    continue;
                }

                Vector2 targetPosition =
                    node.transform.position;

                float distanceSquared =
                    (targetPosition - origin).sqrMagnitude;

                if (distanceSquared > closestDistanceSquared)
                    continue;

                if (IsBlockedByWall(origin, targetPosition))
                    continue;

                closestDistanceSquared = distanceSquared;
                closestNode = node;
            }

            return closestNode;
        }

        private bool IsBlockedByWall(
            Vector2 origin,
            Vector2 target)
        {
            if (!requireLineOfSight ||
                blockingLayers.value == 0)
            {
                return false;
            }

            RaycastHit2D hit =
                Physics2D.Linecast(
                    origin,
                    target,
                    blockingLayers);

            bool blocked = hit.collider != null;

            if (showDebugLines)
            {
                Debug.DrawLine(
                    origin,
                    target,
                    blocked ? Color.red : Color.green,
                    0.5f);
            }

            return blocked;
        }

        private void SelectNode(
            CircuitNode node,
            bool selectForRemoval)
        {
            ClearSelection();

            selectedNode = node;
            removalMode = selectForRemoval;

            selectedNode.SetSelected(
                true,
                removalMode);

            Debug.Log(
                removalMode
                    ? $"Selected {node.name} for wire removal."
                    : $"Selected {node.name} for wire placement.",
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
                    "WirePlacementController requires a wire prefab, " +
                    "ConduitGrid, and CircuitSolver.",
                    this);

                ClearSelection();
                return;
            }

            if (LevelManager.Instance != null &&
                !LevelManager.Instance.CanPlaceWire())
            {
                Debug.Log(
                    $"Wire limit reached " +
                    $"({LevelManager.Instance.WireLimit}).",
                    this);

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
                firstNode.UnregisterWire(wire);
                secondNode.UnregisterWire(wire);

                Destroy(wire.gameObject);

                Debug.LogWarning(
                    $"Unable to route wire between " +
                    $"{firstNode.name} and {secondNode.name}.",
                    this);

                ClearSelection();
                return;
            }

            placedWires.Add(wire);

            wireLengthUsed += wire.Length;

            LevelManager.Instance?.RegisterWire();

            circuitSolver.Recalculate();

            ClearSelection();

            Debug.Log(
                $"Placed wire from " +
                $"{firstNode.name} to " +
                $"{secondNode.name}; " +
                $"length={wire.Length}.",
                this);
        }

        private void RemoveWire(
            CircuitNode firstNode,
            CircuitNode secondNode)
        {
            WireSegment wireToRemove =
                FindConnection(
                    firstNode,
                    secondNode);

            if (wireToRemove == null)
            {
                Debug.Log(
                    $"No wire connects " +
                    $"{firstNode.name} and " +
                    $"{secondNode.name}.",
                    this);

                ClearSelection();
                return;
            }

            if (!placedWires.Contains(wireToRemove))
            {
                Debug.LogWarning(
                    "This wire is not managed by the player.",
                    this);

                ClearSelection();
                return;
            }

            float removedLength = wireToRemove.Length;

            firstNode.UnregisterWire(wireToRemove);
            secondNode.UnregisterWire(wireToRemove);

            placedWires.Remove(wireToRemove);

            wireLengthUsed = Mathf.Max(
                0f,
                wireLengthUsed - removedLength);

            LevelManager.Instance?.UnregisterWire();

            wireToRemove.gameObject.SetActive(false);

            Destroy(wireToRemove.gameObject);

            if (circuitSolver != null)
                circuitSolver.Recalculate();

            ClearSelection();

            Debug.Log(
                $"Removed connection between " +
                $"{firstNode.name} and " +
                $"{secondNode.name}.",
                this);
        }

        private bool HasConnection(
            CircuitNode firstNode,
            CircuitNode secondNode)
        {
            return FindConnection(
                firstNode,
                secondNode) != null;
        }

        private WireSegment FindConnection(
            CircuitNode firstNode,
            CircuitNode secondNode)
        {
            if (firstNode == null ||
                secondNode == null)
            {
                return null;
            }

            foreach (WireSegment wire in
                     firstNode.ConnectedWires)
            {
                if (wire != null &&
                    wire.ConnectsTo(firstNode) &&
                    wire.ConnectsTo(secondNode))
                {
                    return wire;
                }
            }

            return null;
        }

        private void ClearSelection()
        {
            if (selectedNode != null)
                selectedNode.SetSelected(false);

            selectedNode = null;
            removalMode = false;
        }

        private void CancelSelection()
        {
            CircuitNode cancelledNode = selectedNode;

            ClearSelection();

            if (cancelledNode != null)
            {
                Debug.Log(
                    $"Selection cancelled for " +
                    $"{cancelledNode.name}.",
                    this);
            }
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