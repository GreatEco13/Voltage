using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    public class WireSegment : MonoBehaviour
    {
        [Header("Connection")]
        [SerializeField] private CircuitNode nodeA;
        [SerializeField] private CircuitNode nodeB;
        [SerializeField] private float length;
        [SerializeField] private bool isLive;
        [SerializeField] private List<Vector2Int> gridPath = new List<Vector2Int>();

        [Header("Visual")]
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private ConduitGrid conduitGrid;
        [SerializeField] private GameObject conduitSegmentPrefab;
        [SerializeField] private int conduitSortingOrder;
        [SerializeField] private Sprite deadWireSprite;
        [SerializeField] private Sprite liveWireSprite;

        private readonly List<SpriteRenderer> segmentVisuals = new List<SpriteRenderer>();

        public CircuitNode NodeA => nodeA;
        public CircuitNode NodeB => nodeB;
        public float Length => length;
        public bool IsLive => isLive;
        public bool IsRouted => gridPath.Count > 1;
        public IReadOnlyList<Vector2Int> GridPath => gridPath;
        public int GridPathLength => Mathf.Max(0, gridPath.Count - 1);

        private void Awake()
        {
            EnsureReferences();
            ValidateSpriteReferences();
            RegisterWithNodes();
            if (nodeA != null && nodeB != null)
                RecalculatePath();
            UpdateVisual();
        }

        private void OnEnable()
        {
            RegisterWithNodes();
        }

        private void OnDisable()
        {
            if (nodeA != null)
                nodeA.UnregisterWire(this);
            if (nodeB != null)
                nodeB.UnregisterWire(this);
        }

        public void Initialize(CircuitNode firstNode, CircuitNode secondNode)
        {
            if (nodeA != null)
                nodeA.UnregisterWire(this);
            if (nodeB != null)
                nodeB.UnregisterWire(this);

            nodeA = firstNode;
            nodeB = secondNode;
            EnsureReferences();
            RegisterWithNodes();
            RecalculatePath();
            UpdateVisual();
        }

        public void Initialize(
            CircuitNode firstNode,
            CircuitNode secondNode,
            ConduitGrid grid)
        {
            conduitGrid = grid;
            Initialize(firstNode, secondNode);
        }

        internal bool ConnectsTo(CircuitNode node)
        {
            return node == nodeA || node == nodeB;
        }

        internal CircuitNode GetOtherNode(CircuitNode node)
        {
            if (node == nodeA)
                return nodeB;
            if (node == nodeB)
                return nodeA;
            return null;
        }

        internal void SetLive(bool live)
        {
            isLive = live;
            UpdateVisual();
        }

        private void RegisterWithNodes()
        {
            if (nodeA != null)
                nodeA.RegisterWire(this);
            if (nodeB != null)
                nodeB.RegisterWire(this);
        }

        private void RecalculatePath()
        {
            ClearSegmentVisuals();
            gridPath.Clear();
            length = 0f;

            if (nodeA == null || nodeB == null)
            {
                Debug.LogError("A conduit wire requires both circuit nodes.", this);
                return;
            }

            if (conduitGrid == null)
            {
                Debug.LogError("A conduit wire requires a ConduitGrid.", this);
                return;
            }

            if (!conduitGrid.TryFindPath(nodeA.transform.position, nodeB.transform.position, gridPath))
            {
                Debug.LogError(
                    $"No valid conduit route exists between {nodeA.name} and {nodeB.name}.",
                    this);
                return;
            }

            if (gridPath.Count < 2)
            {
                Debug.LogError(
                    $"Conduit route between {nodeA.name} and {nodeB.name} must contain at least one step.",
                    this);
                gridPath.Clear();
                return;
            }

            length = GridPathLength;
            SpawnSegmentVisuals();
        }

        private void SpawnSegmentVisuals()
        {
            for (int i = 0; i < gridPath.Count; i++)
            {
                GameObject segmentObject;
                SpriteRenderer segmentRenderer;

                if (conduitSegmentPrefab != null)
                {
                    segmentObject = Instantiate(conduitSegmentPrefab, transform);
                    segmentRenderer = segmentObject.GetComponentInChildren<SpriteRenderer>();
                    if (segmentRenderer == null)
                    {
                        Debug.LogError(
                            "The conduit segment prefab requires a SpriteRenderer.",
                            conduitSegmentPrefab);
                        Destroy(segmentObject);
                        continue;
                    }
                }
                else
                {
                    segmentObject = new GameObject($"Conduit Segment {i}");
                    segmentObject.transform.SetParent(transform, false);
                    segmentRenderer = segmentObject.AddComponent<SpriteRenderer>();
                }

                segmentObject.name = $"Conduit Segment {i}";
                segmentObject.transform.position = conduitGrid.GetCellCenterWorld(gridPath[i]);
                segmentRenderer.sortingOrder = conduitSortingOrder;
                segmentRenderer.sprite = isLive ? liveWireSprite : deadWireSprite;
                segmentRenderer.color = Color.white;

                if (segmentObject.TryGetComponent(out BoxCollider2D segmentCollider))
                {
                    if (!segmentObject.TryGetComponent(out ConduitSegmentContact contact))
                        contact = segmentObject.AddComponent<ConduitSegmentContact>();
                    contact.Initialize(this);
                }
                segmentVisuals.Add(segmentRenderer);
            }
        }

        private void ClearSegmentVisuals()
        {
            foreach (SpriteRenderer segmentRenderer in segmentVisuals)
            {
                if (segmentRenderer != null)
                    Destroy(segmentRenderer.gameObject);
            }

            segmentVisuals.Clear();
        }

        private void UpdateVisual()
        {
            Sprite sprite = isLive ? liveWireSprite : deadWireSprite;
            foreach (SpriteRenderer segmentRenderer in segmentVisuals)
            {
                if (segmentRenderer != null)
                {
                    segmentRenderer.sprite = sprite;
                    segmentRenderer.color = Color.white;
                }
            }

            if (lineRenderer != null)
                lineRenderer.enabled = false;
        }

        private void EnsureReferences()
        {
            if (lineRenderer == null)
                lineRenderer = GetComponent<LineRenderer>();
            if (conduitGrid == null)
                conduitGrid = GetComponent<ConduitGrid>();
        }

        private void OnValidate()
        {
            ValidateSpriteReferences();
        }

        private void ValidateSpriteReferences()
        {
            if (deadWireSprite == null)
                Debug.LogWarning("WireSegment requires a deadWireSprite.", this);
            if (liveWireSprite == null)
                Debug.LogWarning("WireSegment requires a liveWireSprite.", this);
        }

        private void OnDestroy()
        {
            ClearSegmentVisuals();
        }
    }
}
