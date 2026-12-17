using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 공유 그래프에서 이웃, 깊이, 거리를 읽는다.
    /// </summary>
    public static class RouteGraph
    {
        static readonly RoomNodeId[] FixedOrder =
        {
            RoomNodeId.B,
            RoomNodeId.C,
            RoomNodeId.Exit,
            RoomNodeId.D,
            RoomNodeId.E,
            RoomNodeId.F,
            RoomNodeId.A,
            RoomNodeId.Entrance
        };

        public static int FixedRank(RoomNodeId node)
        {
            for (int i = 0; i < FixedOrder.Length; i++)
            {
                if (FixedOrder[i] == node)
                    return i;
            }

            return FixedOrder.Length;
        }

        public static List<RoomNodeId> Neighbors(RoomGraphDefinition graph, RoomNodeId node)
        {
            var neighbors = new List<RoomNodeId>();
            if (graph == null || graph.Links == null)
                return neighbors;

            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                if (link.A == node)
                    neighbors.Add(link.B);
                else if (link.B == node)
                    neighbors.Add(link.A);
            }

            return neighbors;
        }

        public static bool IsJunction(RoomGraphDefinition graph, RoomNodeId node)
        {
            return Neighbors(graph, node).Count >= 3;
        }

        public static int Depth(RoomGraphDefinition graph, RoomNodeId node)
        {
            if (graph == null || !TryDepths(graph, out Dictionary<RoomNodeId, int> depths))
                return 0;

            return depths.TryGetValue(node, out int depth) ? depth : 0;
        }

        public static bool TryPathLength(RoomGraphDefinition graph, Vector3 from, RoomNodeId to, out float length)
        {
            length = 0f;
            if (graph == null || !graph.TryGetPosition(to, out Vector3 end))
                return false;

            if (!TryNearest(graph, from, out RoomNodeId start, out Vector3 startPosition))
            {
                length = Horizontal(from, end);
                return true;
            }

            length = Horizontal(from, startPosition);
            if (start == to)
                return true;

            if (!TryPath(graph, start, to, out List<RoomNodeId> chain))
                return false;

            for (int i = 1; i < chain.Count; i++)
            {
                if (!graph.TryGetPosition(chain[i - 1], out Vector3 a) || !graph.TryGetPosition(chain[i], out Vector3 b))
                    return false;

                length += Horizontal(a, b);
            }

            return true;
        }

        static bool TryDepths(RoomGraphDefinition graph, out Dictionary<RoomNodeId, int> depths)
        {
            depths = new Dictionary<RoomNodeId, int>();
            if (graph.Nodes == null)
                return false;

            var queue = new Queue<RoomNodeId>();
            depths.Add(RoomNodeId.Entrance, 0);
            queue.Enqueue(RoomNodeId.Entrance);
            while (queue.Count > 0)
            {
                RoomNodeId current = queue.Dequeue();
                List<RoomNodeId> neighbors = Neighbors(graph, current);
                for (int i = 0; i < neighbors.Count; i++)
                {
                    if (depths.ContainsKey(neighbors[i]))
                        continue;

                    depths.Add(neighbors[i], depths[current] + 1);
                    queue.Enqueue(neighbors[i]);
                }
            }

            return true;
        }

        static bool TryNearest(RoomGraphDefinition graph, Vector3 world, out RoomNodeId id, out Vector3 position)
        {
            id = default;
            position = default;
            if (graph.Nodes == null)
                return false;

            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                Vector3 node = graph.Nodes[i].Position;
                float sqr = Horizontal(node, world);
                sqr *= sqr;
                if (sqr >= best)
                    continue;

                best = sqr;
                id = graph.Nodes[i].Id;
                position = node;
                found = true;
            }

            return found;
        }

        static bool TryPath(RoomGraphDefinition graph, RoomNodeId start, RoomNodeId end, out List<RoomNodeId> chain)
        {
            chain = new List<RoomNodeId>();
            var previous = new Dictionary<RoomNodeId, RoomNodeId>();
            var queue = new Queue<RoomNodeId>();
            previous.Add(start, start);
            queue.Enqueue(start);
            bool reached = false;
            while (queue.Count > 0)
            {
                RoomNodeId current = queue.Dequeue();
                if (current == end)
                {
                    reached = true;
                    break;
                }

                List<RoomNodeId> neighbors = Neighbors(graph, current);
                for (int i = 0; i < neighbors.Count; i++)
                {
                    if (previous.ContainsKey(neighbors[i]))
                        continue;

                    previous.Add(neighbors[i], current);
                    queue.Enqueue(neighbors[i]);
                }
            }

            if (!reached)
                return false;

            var reversed = new List<RoomNodeId>();
            RoomNodeId step = end;
            reversed.Add(step);
            while (step != start)
            {
                step = previous[step];
                reversed.Add(step);
            }

            for (int i = reversed.Count - 1; i >= 0; i--)
                chain.Add(reversed[i]);

            return true;
        }

        public static float Horizontal(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
