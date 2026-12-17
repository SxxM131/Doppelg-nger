using System.Collections.Generic;
using Doppelganger.Level;
using Doppelganger.Timer;
using UnityEditor;
using UnityEngine;

namespace Doppelganger.Staff.Editor
{
    public static class StaffSenseCheck
    {
        public static void Run()
        {
            bool cone = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 9f), 10f, 90f);
            bool tooFar = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 11f), 10f, 90f);
            Vector3 outside = AnglePoint(50f, 5f);
            Vector3 inside = AnglePoint(40f, 5f);
            bool wide = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, outside, 10f, 90f);
            bool narrow = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, inside, 10f, 90f);
            bool heard = StaffSenses.IsWithinHearing(Vector3.zero, new Vector3(8f, 0f, 0f), 8f);
            bool unheard = StaffSenses.IsWithinHearing(Vector3.zero, new Vector3(8.1f, 0f, 0f), 8f);

            var clock = new CountdownClock();
            clock.TryStart(1, 20f);
            bool notEmpty = clock.Reduce(5f);
            bool stillRunning = clock.IsRunning && Mathf.Abs(clock.Remaining - 15f) < 0.001f;
            bool emptied = clock.Reduce(15f);
            bool stayedEmpty = !clock.Reduce(5f) && clock.Remaining <= 0f;

            var graph = AssetDatabase.LoadAssetAtPath<RoomGraphDefinition>(
                "Assets/_Project/ScriptableObjects/Level/SharedRoomGraph.asset");
            var route = new List<Vector3>();
            graph.TryGetPosition(RoomNodeId.A, out Vector3 from);
            graph.TryGetPosition(RoomNodeId.F, out Vector3 to);
            StaffRoute.Fill(graph, from, to, route);
            bool path = route.Count == 4;

            bool passed = cone && !tooFar && !wide && narrow && heard && !unheard
                && !notEmpty && stillRunning && emptied && stayedEmpty && path;

            if (!passed)
            {
                Debug.LogError("STAFF_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("STAFF_CHECK_OK");
            EditorApplication.Exit(0);
        }

        static Vector3 AnglePoint(float degrees, float distance)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians)) * distance;
        }
    }
}
