using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    public class CircuitSolver : MonoBehaviour
    {
        [SerializeField] private List<CircuitNode> nodes = new List<CircuitNode>();

        private void Start()
        {
            Recalculate();
        }

        public void Recalculate()
        {
            var wires = new HashSet<WireSegment>();
            foreach (CircuitNode node in nodes)
            {
                if (node == null)
                    continue;

                node.ResetPower();
                foreach (WireSegment wire in node.ConnectedWires)
                {
                    if (wire != null && wire.IsRouted)
                        wires.Add(wire);
                }
            }

            foreach (WireSegment wire in wires)
                wire.SetLive(false);

            var visited = new HashSet<CircuitNode>();
            var queue = new Queue<CircuitNode>();
            foreach (CircuitNode node in nodes)
            {
                if (node != null && node.IsSource && node.IsPowered && visited.Add(node))
                    queue.Enqueue(node);
            }

            while (queue.Count > 0)
            {
                CircuitNode current = queue.Dequeue();
                foreach (WireSegment wire in current.ConnectedWires)
                {
                    if (wire == null || !wire.IsRouted || !wire.ConnectsTo(current))
                        continue;

                    CircuitNode next = wire.GetOtherNode(current);
                    if (next == null)
                        continue;

                    wire.SetLive(true);
                    if (!visited.Add(next))
                        continue;

                    next.SetPowered(current.Voltage);
                    queue.Enqueue(next);
                }
            }
        }
    }
}
