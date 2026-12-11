using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(LineRenderer))]
    public class WireSegment : MonoBehaviour
    {
        [Header("Connection")]
        [SerializeField] private CircuitNode nodeA;
        [SerializeField] private CircuitNode nodeB;
        [SerializeField] private float length;
        [SerializeField] private bool isLive;

        [Header("Visual")]
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private Color liveColor = Color.cyan;
        [SerializeField] private Color inactiveColor = Color.gray;

        public CircuitNode NodeA => nodeA;
        public CircuitNode NodeB => nodeB;
        public float Length => length;
        public bool IsLive => isLive;

        private void Awake()
        {
            if (lineRenderer == null)
                lineRenderer = GetComponent<LineRenderer>();

            lineRenderer.useWorldSpace = true;
            RegisterWithNodes();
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

        private void LateUpdate()
        {
            UpdateVisual();
        }

        public void Initialize(CircuitNode firstNode, CircuitNode secondNode)
        {
            if (nodeA != null)
                nodeA.UnregisterWire(this);
            if (nodeB != null)
                nodeB.UnregisterWire(this);

            nodeA = firstNode;
            nodeB = secondNode;
            RegisterWithNodes();
            UpdateVisual();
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

        private void UpdateVisual()
        {
            if (nodeA == null || nodeB == null)
                return;

            length = Vector2.Distance(nodeA.transform.position, nodeB.transform.position);

            if (lineRenderer == null)
                lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
                return;

            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, nodeA.transform.position);
            lineRenderer.SetPosition(1, nodeB.transform.position);

            Color color = isLive ? liveColor : inactiveColor;
            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
        }
    }
}
