using UnityEngine;

namespace Voltage
{
    public class WireSegment : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField, Range(0f, 1f)] private float shockConductivity = 1f;

        public CircuitNode EndpointA { get; private set; }
        public CircuitNode EndpointB { get; private set; }
        public float PowerLevel { get; private set; }
        public bool IsLive => PowerLevel > 0f;
        public float ShockStrength => PowerLevel * shockConductivity;

        private void Awake()
        {
            if (lineRenderer == null)
                lineRenderer = GetComponent<LineRenderer>();
        }

        public void Initialize(CircuitNode endpointA, CircuitNode endpointB)
        {
            EndpointA = endpointA;
            EndpointB = endpointB;
            RefreshVisual();
        }

        internal CircuitNode GetOtherEndpoint(CircuitNode endpoint)
        {
            if (endpoint == EndpointA)
                return EndpointB;
            if (endpoint == EndpointB)
                return EndpointA;
            return null;
        }

        internal void SetPowerLevel(float powerLevel)
        {
            PowerLevel = powerLevel;
        }

        private void LateUpdate()
        {
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            if (lineRenderer == null || EndpointA == null || EndpointB == null)
                return;

            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, EndpointA.transform.position);
            lineRenderer.SetPosition(1, EndpointB.transform.position);
        }
    }
}
