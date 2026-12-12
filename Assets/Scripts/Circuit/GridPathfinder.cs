using System;
using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    public static class GridPathfinder
    {
        private struct OpenEntry
        {
            public int Index;
            public int FCost;
            public int HCost;
        }

        private struct SearchNode
        {
            public int GCost;
            public int HCost;
            public int ParentIndex;
            public byte State;
        }

        private const byte Unvisited = 0;
        private const byte InOpenSet = 1;
        private const byte InClosedSet = 2;

        public static bool TryFindPath(
            Vector2Int start,
            Vector2Int goal,
            int width,
            int height,
            Func<Vector2Int, bool> isBlocked,
            List<Vector2Int> result)
        {
            result.Clear();

            if (width <= 0 || height <= 0 || isBlocked == null)
                return false;

            if (!IsInBounds(start, width, height) || !IsInBounds(goal, width, height))
                return false;

            if (start == goal)
            {
                result.Add(start);
                return true;
            }

            int cellCount = width * height;
            var nodes = new SearchNode[cellCount];
            var openHeap = new OpenEntry[cellCount];
            int openCount = 0;

            int startIndex = ToIndex(start, width);
            int goalIndex = ToIndex(goal, width);
            nodes[startIndex].GCost = 0;
            nodes[startIndex].HCost = GetHeuristic(start, goal);
            nodes[startIndex].ParentIndex = -1;
            nodes[startIndex].State = InOpenSet;
            Push(openHeap, ref openCount, startIndex, nodes[startIndex].HCost, nodes[startIndex].HCost);

            while (openCount > 0)
            {
                OpenEntry entry = Pop(openHeap, ref openCount);
                SearchNode currentNode = nodes[entry.Index];

                if (currentNode.State != InOpenSet || entry.FCost != currentNode.GCost + currentNode.HCost)
                    continue;

                currentNode.State = InClosedSet;
                nodes[entry.Index] = currentNode;

                if (entry.Index == goalIndex)
                {
                    ReconstructPath(nodes, width, startIndex, goalIndex, result);
                    return true;
                }

                Vector2Int current = ToCell(entry.Index, width);
                TryVisitNeighbor(entry.Index, current, currentNode.GCost, goal, width, height,
                    isBlocked, nodes, openHeap, ref openCount);
            }

            return false;
        }

        private static void TryVisitNeighbor(
            int currentIndex,
            Vector2Int current,
            int currentCost,
            Vector2Int goal,
            int width,
            int height,
            Func<Vector2Int, bool> isBlocked,
            SearchNode[] nodes,
            OpenEntry[] openHeap,
            ref int openCount)
        {
            TryVisit(currentIndex, current.x + 1, current.y, currentCost, goal, width, height,
                isBlocked, nodes, openHeap, ref openCount);
            TryVisit(currentIndex, current.x - 1, current.y, currentCost, goal, width, height,
                isBlocked, nodes, openHeap, ref openCount);
            TryVisit(currentIndex, current.x, current.y + 1, currentCost, goal, width, height,
                isBlocked, nodes, openHeap, ref openCount);
            TryVisit(currentIndex, current.x, current.y - 1, currentCost, goal, width, height,
                isBlocked, nodes, openHeap, ref openCount);
        }

        private static void TryVisit(
            int currentIndex,
            int x,
            int y,
            int currentCost,
            Vector2Int goal,
            int width,
            int height,
            Func<Vector2Int, bool> isBlocked,
            SearchNode[] nodes,
            OpenEntry[] openHeap,
            ref int openCount)
        {
            var neighbor = new Vector2Int(x, y);
            if (!IsInBounds(neighbor, width, height) || isBlocked(neighbor))
                return;

            int neighborIndex = ToIndex(neighbor, width);
            SearchNode neighborNode = nodes[neighborIndex];
            if (neighborNode.State == InClosedSet)
                return;

            int tentativeCost = currentCost + 1;
            if (neighborNode.State == InOpenSet && tentativeCost >= neighborNode.GCost)
                return;

            neighborNode.GCost = tentativeCost;
            neighborNode.HCost = GetHeuristic(neighbor, goal);
            neighborNode.ParentIndex = currentIndex;
            neighborNode.State = InOpenSet;
            nodes[neighborIndex] = neighborNode;

            Push(openHeap, ref openCount, neighborIndex,
                neighborNode.GCost + neighborNode.HCost, neighborNode.HCost);
        }

        private static void ReconstructPath(
            SearchNode[] nodes,
            int width,
            int startIndex,
            int goalIndex,
            List<Vector2Int> result)
        {
            int current = goalIndex;
            while (current >= 0)
            {
                result.Add(ToCell(current, width));
                if (current == startIndex)
                    break;

                current = nodes[current].ParentIndex;
            }

            result.Reverse();
        }

        private static void Push(OpenEntry[] heap, ref int count, int index, int fCost, int hCost)
        {
            int current = count++;
            heap[current] = new OpenEntry { Index = index, FCost = fCost, HCost = hCost };

            while (current > 0)
            {
                int parent = (current - 1) / 2;
                if (!IsHigherPriority(heap[current], heap[parent]))
                    break;

                OpenEntry swap = heap[current];
                heap[current] = heap[parent];
                heap[parent] = swap;
                current = parent;
            }
        }

        private static OpenEntry Pop(OpenEntry[] heap, ref int count)
        {
            OpenEntry result = heap[0];
            heap[0] = heap[--count];
            int current = 0;

            while (true)
            {
                int left = current * 2 + 1;
                if (left >= count)
                    break;

                int right = left + 1;
                int best = right < count && IsHigherPriority(heap[right], heap[left]) ? right : left;
                if (!IsHigherPriority(heap[best], heap[current]))
                    break;

                OpenEntry swap = heap[current];
                heap[current] = heap[best];
                heap[best] = swap;
                current = best;
            }

            return result;
        }

        private static bool IsHigherPriority(OpenEntry first, OpenEntry second)
        {
            return first.FCost < second.FCost ||
                   first.FCost == second.FCost && first.HCost < second.HCost;
        }

        private static int GetHeuristic(Vector2Int from, Vector2Int to)
        {
            return Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y);
        }

        private static bool IsInBounds(Vector2Int cell, int width, int height)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < width && cell.y < height;
        }

        private static int ToIndex(Vector2Int cell, int width)
        {
            return cell.y * width + cell.x;
        }

        private static Vector2Int ToCell(int index, int width)
        {
            return new Vector2Int(index % width, index / width);
        }
    }
}
