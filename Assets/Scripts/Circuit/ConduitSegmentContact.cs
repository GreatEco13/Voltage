using UnityEngine;

namespace Voltage
{
    [DisallowMultipleComponent]
    public class ConduitSegmentContact : MonoBehaviour
    {
        private WireSegment wireSegment;

        public WireSegment WireSegment => wireSegment;

        public void Initialize(WireSegment wire)
        {
            wireSegment = wire;
        }
    }
}
