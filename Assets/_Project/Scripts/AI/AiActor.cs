using System;
using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 뇌가 고른 노드까지 이동하고, 접촉하면 피격 이벤트를 한 번 보낸다.
    /// </summary>
    public class AiActor : MonoBehaviour
    {
        const float BodyRadius = 0.3f;
        const float BodyHeight = 1.8f;

        readonly List<Vector3> route = new List<Vector3>();

        AiSettings settings;
        RoomGraphDefinition graph;
        Transform player;
        int roomNumber;
        int routeIndex;
        RoomNodeId routeNode;
        bool hasRoute;
        bool captured;

        public int RoomNumber => roomNumber;
        public bool IsCaptured => captured;
        public event Action<PlayerCapturedEvent> PlayerCaptured;

        public void Initialize(AiSettings aiSettings, RoomGraphDefinition roomGraph, Transform playerBody, Vector3 worldPosition, int room)
        {
            settings = aiSettings;
            graph = roomGraph;
            player = playerBody;
            roomNumber = room;
            CreateVisual();
            transform.position = worldPosition;
            FaceToward(RoomNodeId.B);
        }

        public void MoveToward(RoomNodeId destination)
        {
            if (graph == null || !graph.TryGetPosition(destination, out Vector3 point))
                return;

            if (HorizontalDistance(point) <= settings.WaypointArriveDistance)
                return;

            if (!hasRoute || routeNode != destination)
            {
                AiRoute.Fill(graph, transform.position, destination, route);
                routeNode = destination;
                routeIndex = 0;
                hasRoute = true;
            }

            if (route.Count == 0)
                return;

            Vector3 waypoint = route[Mathf.Clamp(routeIndex, 0, route.Count - 1)];
            Step(waypoint);
            if (HorizontalDistance(waypoint) <= settings.WaypointArriveDistance && routeIndex < route.Count - 1)
                routeIndex++;
        }

        void Step(Vector3 target)
        {
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.001f)
                return;

            Vector3 direction = delta / distance;
            float step = Mathf.Min(settings.MoveSpeed * Time.deltaTime, distance);
            Vector3 bottom = transform.position + Vector3.up * BodyRadius;
            Vector3 top = transform.position + Vector3.up * (BodyHeight - BodyRadius);
            RaycastHit[] hits = Physics.CapsuleCastAll(
                bottom,
                top,
                BodyRadius * 0.9f,
                direction,
                step,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            float blocked = step;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].normal.y >= 0.5f)
                    continue;

                if (hits[i].distance < blocked)
                    blocked = hits[i].distance;
            }

            if (blocked < step)
                step = Mathf.Max(0f, blocked - 0.05f);

            transform.position += direction * step;
            transform.rotation = Quaternion.LookRotation(direction);
        }

        public void TickContact(AiState state, RoomNodeId lastKnown)
        {
            if (captured || player == null || state == AiState.Inactive)
                return;

            if (HorizontalDistance(player.position) > settings.ContactDistance)
                return;

            captured = true;
            var capturedEvent = new PlayerCapturedEvent
            {
                RoomNumber = roomNumber,
                LastKnownNode = lastKnown
            };
            Debug.Log("AI와 접촉했습니다. 피격 이벤트입니다. 재시작과 엔딩은 처리하지 않습니다.");
            PlayerCaptured?.Invoke(capturedEvent);
        }

        void FaceToward(RoomNodeId node)
        {
            if (graph == null || !graph.TryGetPosition(node, out Vector3 point))
                return;

            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        void CreateVisual()
        {
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Body";
            Destroy(visual.GetComponent<Collider>());
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, BodyHeight * 0.5f, 0f);
            visual.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return;

            var material = new Material(shader);
            material.SetColor("_BaseColor", new Color(0.55f, 0.08f, 0.1f));
            visual.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        float HorizontalDistance(Vector3 world)
        {
            float dx = world.x - transform.position.x;
            float dz = world.z - transform.position.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        void OnDrawGizmosSelected()
        {
            if (settings == null)
                return;

            Vector3 eye = transform.position + Vector3.up * settings.EyeHeight;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
                return;

            forward.Normalize();
            Quaternion left = Quaternion.AngleAxis(-settings.ViewAngleDegrees * 0.5f, Vector3.up);
            Quaternion right = Quaternion.AngleAxis(settings.ViewAngleDegrees * 0.5f, Vector3.up);
            Gizmos.color = new Color(0.8f, 0.15f, 0.15f, 0.9f);
            Gizmos.DrawLine(eye, eye + left * forward * settings.ViewDistance);
            Gizmos.DrawLine(eye, eye + right * forward * settings.ViewDistance);
        }
    }
}
