using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 시야와 소리, 노드 점유. 플레이어 좌표는 호출한 쪽이 넘긴 순간의 값만 본다.
    /// </summary>
    public static class StaffSenses
    {
        public static bool IsInsideViewCone(Vector3 eye, Vector3 forward, Vector3 target, float distance, float fullAngleDegrees)
        {
            Vector3 to = target - eye;
            to.y = 0f;
            forward.y = 0f;
            float horizontal = to.magnitude;
            if (horizontal > distance || horizontal < 0.001f || forward.sqrMagnitude < 0.001f)
                return false;

            return Vector3.Angle(forward, to) <= fullAngleDegrees * 0.5f;
        }

        public static bool IsWithinHearing(Vector3 listener, Vector3 source, float distance)
        {
            listener.y = 0f;
            source.y = 0f;
            return (listener - source).sqrMagnitude <= distance * distance;
        }

        public static bool HasClearView(Vector3 eye, Vector3 target, Transform subject, Transform self)
        {
            Vector3 to = target - eye;
            float length = to.magnitude;
            if (length < 0.001f)
                return false;

            RaycastHit[] hits = Physics.RaycastAll(eye, to / length, length, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            for (int i = 0; i < hits.Length; i++)
            {
                Transform hit = hits[i].transform;
                if (hit == self || hit.IsChildOf(self))
                    continue;

                return hit == subject || hit.IsChildOf(subject);
            }

            return false;
        }

        public static bool TryGetOccupiedNode(RoomGraphDefinition graph, Vector3 world, out RoomNodeId id, out Vector3 position)
        {
            id = default;
            position = default;
            if (graph == null || graph.Nodes == null)
                return false;

            float radius = graph.NodeRadius;
            float best = radius * radius;
            bool found = false;
            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                Vector3 node = graph.Nodes[i].Position;
                float dx = node.x - world.x;
                float dz = node.z - world.z;
                float sqr = dx * dx + dz * dz;
                if (sqr > best)
                    continue;

                best = sqr;
                id = graph.Nodes[i].Id;
                position = node;
                found = true;
            }

            return found;
        }
    }
}
