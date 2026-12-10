using UnityEngine;

namespace Voltage
{
    public class CircuitNode : MonoBehaviour
    {
        [SerializeField] private bool isPowerSource;
        [SerializeField, Min(0f)] private float sourcePower = 1f;
        [SerializeField, Range(0f, 1f)] private float shockConductivity = 1f;

        public bool IsPowerSource => isPowerSource;
        public float SourcePower => sourcePower;
        public float PowerLevel { get; private set; }
        public bool IsPowered => PowerLevel > 0f;
        public float ShockStrength => PowerLevel * shockConductivity;

        internal void SetPowerLevel(float powerLevel)
        {
            PowerLevel = powerLevel;
        }
    }
}
