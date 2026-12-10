using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    public class CircuitSolver : MonoBehaviour
    {
        [SerializeField] private List<CircuitNode> nodes = new List<CircuitNode>();
        [SerializeField] private List<WireSegment> wires = new List<WireSegment>();

        public void RegisterWire(WireSegment wire)
        {
            if (wire != null && !wires.Contains(wire))
                wires.Add(wire);
        }

        public void Recalculate()
        {
            var allNodes = new List<CircuitNode>();
            var nodeSet = new HashSet<CircuitNode>();

            foreach (CircuitNode node in nodes)
                AddNode(node, allNodes, nodeSet);

            foreach (WireSegment wire in wires)
            {
                if (wire == null)
                    continue;

                AddNode(wire.EndpointA, allNodes, nodeSet);
                AddNode(wire.EndpointB, allNodes, nodeSet);
            }

            var connectedWires = new Dictionary<CircuitNode, List<WireSegment>>();
            foreach (CircuitNode node in allNodes)
            {
                node.SetPowerLevel(0f);
                connectedWires.Add(node, new List<WireSegment>());
            }

            foreach (WireSegment wire in wires)
            {
                if (wire == null)
                    continue;

                wire.SetPowerLevel(0f);
                if (wire.EndpointA == null || wire.EndpointB == null ||
                    !connectedWires.ContainsKey(wire.EndpointA) || !connectedWires.ContainsKey(wire.EndpointB))
                    continue;

                connectedWires[wire.EndpointA].Add(wire);
                connectedWires[wire.EndpointB].Add(wire);
            }

            var queue = new Queue<CircuitNode>();
            foreach (CircuitNode node in allNodes)
            {
                if (!node.IsPowerSource || node.SourcePower <= 0f)
                    continue;

                node.SetPowerLevel(node.SourcePower);
                queue.Enqueue(node);
            }

            while (queue.Count > 0)
            {
                CircuitNode current = queue.Dequeue();
                foreach (WireSegment wire in connectedWires[current])
                {
                    CircuitNode next = wire.GetOtherEndpoint(current);
                    if (next == null || current.PowerLevel <= next.PowerLevel)
                        continue;

                    next.SetPowerLevel(current.PowerLevel);
                    queue.Enqueue(next);
                }
            }

            foreach (WireSegment wire in wires)
            {
                if (wire == null || wire.EndpointA == null || wire.EndpointB == null)
                    continue;

                wire.SetPowerLevel(Mathf.Max(wire.EndpointA.PowerLevel, wire.EndpointB.PowerLevel));
            }
        }

        private static void AddNode(CircuitNode node, List<CircuitNode> allNodes, HashSet<CircuitNode> nodeSet)
        {
            if (node != null && nodeSet.Add(node))
                allNodes.Add(node);
        }
    }
}
