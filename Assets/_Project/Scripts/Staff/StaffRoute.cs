using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 복도 연결을 따라 노드까지 가는 경로. 벽 밖 직선 이동은 만들지 않는다.
    /// </summary>
    public static class StaffRoute
    {
        public static void Fill(RoomGraphDefinition graph, Vector3 from, Vector3 to, List<Vector3> result)
        {
            result.Clear();
            if (graph == null || graph.Nodes == null || graph.Nodes.Count == 0)
            {
                result.Add(to);
                return;
            }

            if (!TryNearest(graph, from, out RoomNodeId start, out _) ||
                !TryNearest(graph, to, out RoomNodeId end, out _))
            {
                result.Add(to);
                return;
            }

            var chain = new List<RoomNodeId>();
            if (!TryPath(graph, start, end, chain))
            {
                if (graph.TryGetPosition(end, out Vector3 endOnly))
                    result.Add(endOnly);
                return;
            }

            for (int i = 0; i < chain.Count; i++)
            {
                if (graph.TryGetPosition(chain[i], out Vector3 position))
                    result.Add(position);
            }

            if (result.Count == 0)
            {
                result.Add(to);
                return;
            }

            Vector3 last = result[result.Count - 1];
            Vector3 flatTo = to;
            flatTo.y = last.y;
            if ((flatTo - last).sqrMagnitude > 0.01f)
                result.Add(flatTo);
        }

        static bool TryNearest(RoomGraphDefinition graph, Vector3 world, out RoomNodeId id, out Vector3 position)
        {
            id = default;
            position = default;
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
                position = node;
                found = true;
            }

            return found;
        }

        static bool TryPath(RoomGraphDefinition graph, RoomNodeId start, RoomNodeId end, List<RoomNodeId> chain)
        {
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
