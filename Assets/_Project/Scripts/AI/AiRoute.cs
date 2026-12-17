using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 목적지 노드까지 복도 노드만 잇는다. 플레이어 좌표는 경로에 넣지 않는다.
    /// </summary>
    public static class AiRoute
    {
        public static void Fill(RoomGraphDefinition graph, Vector3 from, RoomNodeId destination, List<Vector3> result)
        {
            result.Clear();
            if (graph == null || !graph.TryGetPosition(destination, out Vector3 endPosition))
                return;

            if (!TryNearest(graph, from, out RoomNodeId start))
            {
                result.Add(endPosition);
                return;
            }

            var chain = new List<RoomNodeId>();
            if (!TryPath(graph, start, destination, chain))
            {
                result.Add(endPosition);
                return;
            }

            for (int i = 0; i < chain.Count; i++)
            {
                if (graph.TryGetPosition(chain[i], out Vector3 position))
                    result.Add(position);
            }
        }

        static bool TryNearest(RoomGraphDefinition graph, Vector3 world, out RoomNodeId id)
        {
            id = default;
            if (graph.Nodes == null || graph.Nodes.Count == 0)
                return false;

            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                Vector3 node = graph.Nodes[i].Position;
                float dx = node.x - world.x;
                float dz = node.z - world.z;
                float sqr = dx * dx + dz * dz;
                if (sqr >= best)
                    continue;

                best = sqr;
                id = graph.Nodes[i].Id;
                found = true;
            }

            return found;
        }

        static bool TryPath(RoomGraphDefinition graph, RoomNodeId start, RoomNodeId end, List<RoomNodeId> chain)
        {
            if (graph.Links == null)
                return false;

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

                for (int i = 0; i < graph.Links.Count; i++)
                {
                    RoomLink link = graph.Links[i];
                    RoomNodeId other;
                    if (link.A == current)
                        other = link.B;
                    else if (link.B == current)
                        other = link.A;
                    else
                        continue;

                    if (previous.ContainsKey(other))
                        continue;

                    previous.Add(other, current);
                    queue.Enqueue(other);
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
    }
}
