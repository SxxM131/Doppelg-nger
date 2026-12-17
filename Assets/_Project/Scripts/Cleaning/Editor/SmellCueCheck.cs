using UnityEditor;
using UnityEngine;

namespace Doppelganger.Cleaning.Editor
{
    public static class SmellCueCheck
    {
        public static void Run()
        {
            bool passed = SmellCue.DirectionFromSignedAngle(0f) == SmellDirection.Front
                && SmellCue.DirectionFromSignedAngle(45f) == SmellDirection.FrontRight
                && SmellCue.DirectionFromSignedAngle(90f) == SmellDirection.Right
                && SmellCue.DirectionFromSignedAngle(135f) == SmellDirection.BackRight
                && SmellCue.DirectionFromSignedAngle(180f) == SmellDirection.Back
                && SmellCue.DirectionFromSignedAngle(-180f) == SmellDirection.Back
                && SmellCue.DirectionFromSignedAngle(-135f) == SmellDirection.BackLeft
                && SmellCue.DirectionFromSignedAngle(-90f) == SmellDirection.Left
                && SmellCue.DirectionFromSignedAngle(-45f) == SmellDirection.FrontLeft
                && SmellCue.DistanceBand(3.9f, 4f, 9f) == SmellDistance.Beside
                && SmellCue.DistanceBand(4f, 4f, 9f) == SmellDistance.Close
                && SmellCue.DistanceBand(8.9f, 4f, 9f) == SmellDistance.Close
                && SmellCue.DistanceBand(9f, 4f, 9f) == SmellDistance.Far;

            if (!passed)
            {
                Debug.LogError("SMELL_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("SMELL_CHECK_OK");
            EditorApplication.Exit(0);
        }
    }
}
