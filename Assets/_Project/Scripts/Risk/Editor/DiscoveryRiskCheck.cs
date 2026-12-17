using UnityEditor;
using UnityEngine;

namespace Doppelganger.Risk.Editor
{
    public static class DiscoveryRiskCheck
    {
        public static void Run()
        {
            var meter = new DiscoveryRiskMeter();
            bool early = meter.Add(1f, 4f);
            bool stillUnder = meter.Add(1f, 4f);
            bool third = meter.Add(1f, 4f);
            bool discovered = meter.Add(1f, 4f);
            float atThreshold = meter.Current;
            bool again = meter.Add(1f, 4f);
            meter.Remove(10f);

            bool passed = !early
                && !stillUnder
                && !third
                && atThreshold >= 4f
                && discovered
                && !again
                && meter.Current <= 0f
                && meter.IsDiscovered;

            meter.Reset();
            passed = passed && !meter.IsDiscovered && meter.Current <= 0f;

            if (!passed)
            {
                Debug.LogError("RISK_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("RISK_CHECK_OK");
            EditorApplication.Exit(0);
        }
    }
}
