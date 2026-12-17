using UnityEditor;
using UnityEngine;

namespace Doppelganger.Level.Editor
{
    /// <summary>
    /// 통로가 막히지 않고 출구 영역이 출구 노드를 포함하는지 확인한다.
    /// </summary>
    public static class RoomLayoutCheck
    {
        const string GraphPath = "Assets/_Project/ScriptableObjects/Level/SharedRoomGraph.asset";
        const string VisualPath = "Assets/_Project/ScriptableObjects/Level/TestRoomVisual.asset";

        public static void Run()
        {
            var graph = AssetDatabase.LoadAssetAtPath<RoomGraphDefinition>(GraphPath);
            var visual = AssetDatabase.LoadAssetAtPath<RoomVisualProfile>(VisualPath);
            if (graph == null || visual == null)
            {
                Debug.LogError("ROOM_CHECK_FAIL missing assets");
                EditorApplication.Exit(1);
                return;
            }

            var host = new GameObject("RoomCheck");
            var builder = host.AddComponent<RoomBuilder>();
            builder.Configure(graph, visual, null);
            builder.Build();
            Physics.SyncTransforms();

            bool passed = CheckLinkLengths(graph) && CheckCorridorsOpen(graph) && CheckSideWall(graph) && CheckExitZone(graph);
            Object.DestroyImmediate(host);

            if (passed)
            {
                Debug.Log("ROOM_CHECK_OK");
                EditorApplication.Exit(0);
                return;
            }

            Debug.LogError("ROOM_CHECK_FAIL");
            EditorApplication.Exit(1);
        }

        static bool CheckLinkLengths(RoomGraphDefinition graph)
        {
            bool passed = true;
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                graph.TryGetPosition(link.A, out Vector3 a);
                graph.TryGetPosition(link.B, out Vector3 b);
                float distance = Vector3.Distance(a, b);
                if (Mathf.Abs(distance - 8f) > 0.01f)
                {
                    Debug.LogError($"ROOM_CHECK_FAIL link {link.A}-{link.B} length {distance}");
                    passed = false;
                }
            }

            return passed;
        }

        static bool CheckCorridorsOpen(RoomGraphDefinition graph)
        {
            bool passed = true;
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                graph.TryGetPosition(link.A, out Vector3 a);
                graph.TryGetPosition(link.B, out Vector3 b);
                Vector3 direction = (b - a).normalized;
                Vector3 origin = a + Vector3.up * 0.9f;
                if (Physics.CapsuleCast(
                    origin,
                    origin,
                    0.3f,
                    direction,
                    out RaycastHit hit,
                    8f,
                    ~0,
                    QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError($"ROOM_CHECK_FAIL blocked {link.A}-{link.B} by {hit.collider.name} at {hit.distance}");
                    passed = false;
                }
            }

            return passed;
        }

        static bool CheckSideWall(RoomGraphDefinition graph)
        {
            graph.TryGetPosition(RoomNodeId.Entrance, out Vector3 entrance);
            graph.TryGetPosition(RoomNodeId.A, out Vector3 a);
            Vector3 midpoint = (entrance + a) * 0.5f + Vector3.up * 0.9f;
            bool hit = Physics.CapsuleCast(
                midpoint,
                midpoint,
                0.3f,
                Vector3.forward,
                out RaycastHit wallHit,
                2f,
                ~0,
                QueryTriggerInteraction.Ignore);

            if (!hit || wallHit.distance < 0.5f || wallHit.distance > 2f)
            {
                Debug.LogError($"ROOM_CHECK_FAIL side wall miss hit={hit} distance={(hit ? wallHit.distance : -1f)}");
                return false;
            }

            return true;
        }

        static bool CheckExitZone(RoomGraphDefinition graph)
        {
            graph.TryGetPosition(RoomNodeId.Exit, out Vector3 exit);
            Vector3 body = exit + Vector3.up * 0.9f;
            bool inside = Physics.CheckSphere(body, 0.2f, ~0, QueryTriggerInteraction.Collide);
            bool entranceInside = Physics.CheckSphere(
                Vector3.up * 0.9f,
                0.2f,
                ~0,
                QueryTriggerInteraction.Collide);

            if (!inside || entranceInside)
            {
                Debug.LogError($"ROOM_CHECK_FAIL exit zone inside={inside} entranceInside={entranceInside}");
                return false;
            }

            return true;
        }
    }
}
