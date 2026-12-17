using UnityEditor;
using UnityEngine;

namespace Doppelganger.Timer.Editor
{
    /// <summary>
    /// 타이머가 20초에서 줄고, 같은 방에서는 두 번 시작되지 않는지 확인한다.
    /// </summary>
    public static class CountdownCheck
    {
        public static void Run()
        {
            var clock = new CountdownClock();
            bool first = clock.TryStart(1, 20f);
            clock.Tick(1f);
            bool duplicate = clock.TryStart(1, 20f);
            bool resetByDuplicate = Mathf.Abs(clock.Remaining - 19f) > 0.001f;
            bool expired = false;
            for (int i = 0; i < 19; i++)
                expired = clock.Tick(1f);

            bool expiredAgain = clock.Tick(1f);
            bool stopped = !clock.IsRunning && clock.Remaining <= 0f;
            bool nextRoom = clock.TryStart(2, 20f);

            bool passed = first
                && !duplicate
                && !resetByDuplicate
                && expired
                && !expiredAgain
                && stopped
                && nextRoom
                && clock.IsRunning
                && Mathf.Abs(clock.Remaining - 20f) < 0.001f;

            if (!passed)
            {
                Debug.LogError("COUNTDOWN_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("COUNTDOWN_CHECK_OK");
            EditorApplication.Exit(0);
        }
    }
}
