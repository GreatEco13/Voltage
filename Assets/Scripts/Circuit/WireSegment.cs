using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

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
        [SerializeField] private Material conduitEnergyMaterial;
        [SerializeField] private int conduitSortingOrder;
        [SerializeField] private Sprite deadWireSprite;
        [SerializeField] private Sprite liveWireSprite;
        [SerializeField, Min(0f)] private float flowSpeed = 0.75f;
        [SerializeField, Range(0f, 1f)] private float glowStrength = 0.55f;
        [SerializeField] private Color energyColor = new Color(0.05f, 0.85f, 1f, 1f);
        [SerializeField] private Color baseWireColor = Color.cyan;
        [SerializeField, Range(0f, 0.1f)] private float hueVariation = 0.035f;
        [SerializeField, Range(0f, 0.25f)] private float saturationVariation = 0.08f;
        [SerializeField, Range(0f, 0.25f)] private float valueVariation = 0.08f;

        [Header("Power Flow")]
        [SerializeField, Range(0f, 0.25f)] private float pulseBrightness = 0.15f;
        [SerializeField, Min(0f)]
        [FormerlySerializedAs("pulseSpeed")]
        private float pulseTravelSpeed = 0.35f;

        private readonly List<SpriteRenderer> segmentVisuals = new List<SpriteRenderer>();
        private MaterialPropertyBlock energyProperties;
        private Color wireTint;
        private float pulsePhase;
        private float flowDirection = 1f;

        private static readonly int FlowSpeedId = Shader.PropertyToID("_FlowSpeed");
        private static readonly int GlowStrengthId = Shader.PropertyToID("_GlowStrength");
        private static readonly int EnergyColorId = Shader.PropertyToID("_EnergyColor");
        private static readonly int FlowDirectionId = Shader.PropertyToID("_FlowDirection");
        private static readonly int FlowPositionId = Shader.PropertyToID("_FlowPosition");
        private static readonly int PoweredId = Shader.PropertyToID("_Powered");

        public CircuitNode NodeA => nodeA;
        public CircuitNode NodeB => nodeB;
        public float Length => length;
        public bool IsLive => isLive;
        public bool IsRouted => gridPath.Count > 1;
        public IReadOnlyList<Vector2Int> GridPath => gridPath;
        public int GridPathLength => Mathf.Max(0, gridPath.Count - 1);
        public Color WireTint => wireTint;

        private void Awake()
        {
            energyProperties = new MaterialPropertyBlock();
            GenerateWireTint();
            pulsePhase = Random.Range(0f, 1f);
            EnsureReferences();
            ValidateSpriteReferences();
            RegisterWithNodes();
            if (nodeA != null && nodeB != null)
                RecalculatePath();
            UpdateVisual();
        }

        private void Update()
        {
            if (isLive)
                AnimatePowerFlow();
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
            if (!isLive)
                flowDirection = 1f;
            UpdateVisual();
        }

        internal void SetLive(bool live, CircuitNode flowSource)
        {
            isLive = live;
            flowDirection = CalculateFlowDirection(flowSource);
            Debug.Log(
                $"Wire flow direction: wire={name}, nodeA={GetNodeName(nodeA)}, " +
                $"nodeB={GetNodeName(nodeB)}, propagationNode={GetNodeName(flowSource)}, " +
                $"flowDirection={flowDirection:+0;-0;0}",
                this);
            UpdateVisual();
        }

        private static string GetNodeName(CircuitNode node)
        {
            return node != null ? node.name : "<null>";
        }

        private float CalculateFlowDirection(CircuitNode flowSource)
        {
            if (flowSource == nodeA)
                return 1f;
            if (flowSource == nodeB)
                return -1f;
            return 1f;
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
                if (conduitEnergyMaterial != null)
                    segmentRenderer.sharedMaterial = conduitEnergyMaterial;
                segmentRenderer.sprite = isLive ? liveWireSprite : deadWireSprite;
                segmentRenderer.color = wireTint;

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
            for (int i = 0; i < segmentVisuals.Count; i++)
            {
                SpriteRenderer segmentRenderer = segmentVisuals[i];
                if (segmentRenderer != null)
                {
                    segmentRenderer.sprite = sprite;
                    segmentRenderer.color = wireTint;
                    UpdateEnergyProperties(segmentRenderer, i, segmentVisuals.Count);
                }
            }

            if (lineRenderer != null)
                lineRenderer.enabled = false;
        }

        private void UpdateEnergyProperties(
            SpriteRenderer segmentRenderer,
            int segmentIndex,
            int segmentCount)
        {
            if (conduitEnergyMaterial == null)
                return;

            if (energyProperties == null)
                energyProperties = new MaterialPropertyBlock();

            float routePosition = segmentCount > 1
                ? segmentIndex / (float)(segmentCount - 1)
                : 0.5f;
            if (flowDirection < 0f)
                routePosition = 1f - routePosition;

            segmentRenderer.GetPropertyBlock(energyProperties);
            energyProperties.SetFloat(FlowSpeedId, flowSpeed);
            energyProperties.SetFloat(GlowStrengthId, glowStrength);
            energyProperties.SetColor(EnergyColorId, energyColor * wireTint);
            energyProperties.SetFloat(FlowDirectionId, flowDirection);
            energyProperties.SetFloat(FlowPositionId, routePosition);
            energyProperties.SetFloat(PoweredId, isLive ? 1f : 0f);
            segmentRenderer.SetPropertyBlock(energyProperties);
        }

        private void AnimatePowerFlow()
        {
            int segmentCount = segmentVisuals.Count;
            if (segmentCount == 0)
                return;

            float phaseOffset = pulsePhase * Mathf.PI * 2f;
            float timeOffset = Time.time * pulseTravelSpeed;

            for (int i = 0; i < segmentCount; i++)
            {
                SpriteRenderer segmentRenderer = segmentVisuals[i];
                if (segmentRenderer == null)
                    continue;

                float normalizedIndex = segmentCount > 1
                    ? i / (float)(segmentCount - 1)
                    : 0.5f;
                float wavePhase =
                    normalizedIndex * Mathf.PI * 4f * flowDirection -
                    timeOffset +
                    phaseOffset;
                float brightness = 1f + pulseBrightness * Mathf.Sin(wavePhase);
                Color pulseColor = wireTint * brightness;
                pulseColor.a = wireTint.a;
                segmentRenderer.color = pulseColor;
            }
        }

        private void GenerateWireTint()
        {
            Color.RGBToHSV(baseWireColor, out float hue, out float saturation, out float value);
            float variedHue = Mathf.Repeat(
                hue + Random.Range(-hueVariation, hueVariation),
                1f);
            float variedSaturation = Mathf.Clamp01(
                saturation + Random.Range(-saturationVariation, saturationVariation));
            float variedValue = Mathf.Clamp01(
                value + Random.Range(-valueVariation, valueVariation));

            wireTint = Color.HSVToRGB(variedHue, variedSaturation, variedValue);
            wireTint.a = baseWireColor.a;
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
