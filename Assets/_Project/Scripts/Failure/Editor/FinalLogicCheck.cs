using Doppelganger.Ai;
using Doppelganger.Cleaning;
using Doppelganger.Level;
using Doppelganger.Player;
using Doppelganger.Risk;
using Doppelganger.Staff;
using Doppelganger.Timer;
using UnityEditor;
using UnityEngine;

namespace Doppelganger.Failure.Editor
{
    /// <summary>
    /// 플레이 없이 확인할 수 있는 규칙만 한 번에 검사한다.
    /// </summary>
    public static class FinalLogicCheck
    {
        public static void Run()
        {
            string error = FirstError();
            if (error != null)
            {
                Debug.LogError("FINAL_CHECK_FAIL " + error);
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("FINAL_CHECK_OK");
            EditorApplication.Exit(0);
        }

        static string FirstError()
        {
            string timer = CheckTimer();
            if (timer != null)
                return timer;

            string smell = CheckSmell();
            if (smell != null)
                return smell;

            string risk = CheckRisk();
            if (risk != null)
                return risk;

            string staff = CheckStaff();
            if (staff != null)
                return staff;

            string learning = CheckLearning();
            if (learning != null)
                return learning;

            string ending = CheckEnding();
            if (ending != null)
                return ending;

            string rooms = CheckRooms();
            if (rooms != null)
                return rooms;

            string audio = CheckAudio();
            if (audio != null)
                return audio;

            return CheckMovementSettings();
        }

        static string CheckTimer()
        {
            var clock = new CountdownClock();
            if (!clock.TryStart(1, 20f))
                return "timer-start";

            clock.Tick(1f);
            if (clock.TryStart(1, 20f) || Mathf.Abs(clock.Remaining - 19f) > 0.001f)
                return "timer-duplicate";

            if (clock.Reduce(5f) || Mathf.Abs(clock.Remaining - 14f) > 0.001f)
                return "timer-alarm";

            bool expired = false;
            for (int i = 0; i < 14; i++)
                expired = clock.Tick(1f);

            if (!expired || clock.IsRunning || clock.Remaining > 0f)
                return "timer-expire";

            if (!clock.TryStart(2, 20f) || Mathf.Abs(clock.Remaining - 20f) > 0.001f)
                return "timer-next-room";

            return null;
        }

        static string CheckSmell()
        {
            bool passed = SmellCue.DirectionFromSignedAngle(0f) == SmellDirection.Front
                && SmellCue.DirectionFromSignedAngle(180f) == SmellDirection.Back
                && SmellCue.DistanceBand(3.9f, 4f, 9f) == SmellDistance.Beside
                && SmellCue.DistanceBand(8.9f, 4f, 9f) == SmellDistance.Close
                && SmellCue.DistanceBand(9f, 4f, 9f) == SmellDistance.Far
                && !string.IsNullOrEmpty(SmellCue.Line(SmellDirection.Front, SmellDistance.Close, 0));

            return passed ? null : "smell";
        }

        static string CheckRisk()
        {
            var meter = new DiscoveryRiskMeter();
            bool under = meter.Add(1f, 4f) || meter.Add(1f, 4f) || meter.Add(1f, 4f);
            bool discovered = meter.Add(1f, 4f);
            if (under || !discovered || meter.Current < 4f)
                return "risk-threshold";

            var settings = AssetDatabase.LoadAssetAtPath<DogDiscoveryRiskSettings>(
                "Assets/_Project/ScriptableObjects/GameSettings/DogDiscoveryRiskSettings.asset");
            var cleaning = AssetDatabase.LoadAssetAtPath<CleaningSettings>(
                "Assets/_Project/ScriptableObjects/GameSettings/CleaningSettings.asset");
            if (settings == null || cleaning == null)
                return "risk-assets";

            if (cleaning.CleanSeconds < 0.99f || cleaning.CleanDistance < 1.49f)
                return "clean-settings";

            return null;
        }

        static string CheckStaff()
        {
            bool cone = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 9f), 10f, 90f);
            bool tooFar = StaffSenses.IsInsideViewCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 11f), 10f, 90f);
            bool heard = StaffSenses.IsWithinHearing(Vector3.zero, new Vector3(8f, 0f, 0f), 8f);
            bool unheard = StaffSenses.IsWithinHearing(Vector3.zero, new Vector3(8.1f, 0f, 0f), 8f);
            if (!cone || tooFar || !heard || unheard)
                return "staff-sense";

            return null;
        }

        static string CheckLearning()
        {
            var graph = AssetDatabase.LoadAssetAtPath<RoomGraphDefinition>(
                "Assets/_Project/ScriptableObjects/Level/SharedRoomGraph.asset");
            if (graph == null)
                return "graph-missing";

            var memory = new DataStorage();
            memory.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            memory.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            float kept = memory.RouteOf(RoomNodeId.A).CountOf(RoomNodeId.B);
            RoutePrediction predicted = BehaviorPredictor.Predict(
                memory, graph, RoomNodeId.Entrance, false, false, 2f, 0.5f, 4f, 7.2f);
            if (kept < 2f || !predicted.Found || predicted.Node != RoomNodeId.B)
                return "learning-predict";

            graph.TryGetPosition(RoomNodeId.C, out Vector3 atC);
            var tuning = new DecisionTuning
            {
                HearingSeconds = 3f,
                LostSeconds = 2f,
                AiSpeed = 5.4f,
                WalkSpeed = 4f,
                SprintSpeed = 7.2f,
                MinPassages = 2f,
                BlockThreshold = 0.5f
            };
            var maker = new AIDecisionMaker();
            maker.ResetForRoom();
            AiDecision ambush = maker.Tick(
                RoomAiPhase.Ambush, false, AiSnapshot.Vision(RoomNodeId.D), 0.2f, memory, graph, atC, tuning);
            maker.ResetForRoom();
            AiDecision chase = maker.Tick(
                RoomAiPhase.Chase, false, AiSnapshot.Vision(RoomNodeId.D), 0.2f, memory, graph, atC, tuning);
            if (ambush.State != AiState.Ambush || chase.State != AiState.Chase || chase.Destination != RoomNodeId.D)
                return "ai-chase";

            memory.Clear();
            if (memory.RouteOf(RoomNodeId.A).CountOf(RoomNodeId.B) > 0.01f)
                return "learning-clear";

            return null;
        }

        static string CheckEnding()
        {
            if (EndingJudge.AfterAiHit(2, 3) != EndingKind.None)
                return "ending-hit-under";

            if (EndingJudge.AfterAiHit(3, 3) != EndingKind.Replacement)
                return "ending-replacement";

            if (EndingJudge.AfterRoundFailure(3, 3) != EndingKind.Subject)
                return "ending-subject";

            if (EndingJudge.AfterRoundFailure(2, 3) != EndingKind.None)
                return "ending-round-under";

            var record = new RunRecord();
            record.AddAiHit();
            record.AddRoundFailure();
            if (record.AiHits != 1 || record.RoundFailures != 1)
                return "ending-counts";

            return null;
        }

        static string CheckRooms()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(
                "Assets/_Project/ScriptableObjects/Level/RoomCatalog.asset");
            if (catalog == null || catalog.Count < 8 || catalog.Count > 12)
                return "room-count";

            if (!catalog.TryGet(1, out RoomDefinition opening) || opening.AiPhase != RoomAiPhase.Absent)
                return "room-one";

            bool chase = false;
            for (int room = 1; room <= catalog.Count; room++)
            {
                if (catalog.TryGet(room, out RoomDefinition definition)
                    && (definition.AiPhase == RoomAiPhase.Chase || definition.AiPhase == RoomAiPhase.Intercept))
                    chase = true;
            }

            return chase ? null : "room-ai-phase";
        }

        static string CheckAudio()
        {
            if (Resources.Load<AudioClip>("alarm") == null)
                return "audio-alarm";

            if (Resources.Load<AudioClip>("ai_machine") == null || Resources.Load<AudioClip>("ai_step") == null)
                return "audio-ai";

            if (Resources.Load<AudioClip>("staff_step") == null)
                return "audio-staff";

            if (Resources.Load<AudioClip>("smell") == null)
                return "audio-smell";

            if (Resources.Load<AudioClip>("clean_start") == null || Resources.Load<AudioClip>("clean_done") == null)
                return "audio-clean";

            for (int i = 0; i < 10; i++)
            {
                if (Resources.Load<AudioClip>("amb_" + i) == null)
                    return "audio-ambient-" + i;
            }

            return null;
        }

        static string CheckMovementSettings()
        {
            var movement = AssetDatabase.LoadAssetAtPath<PlayerMovementSettings>(
                "Assets/_Project/ScriptableObjects/GameSettings/PlayerMovementSettings.asset");
            if (movement == null)
                return "movement-asset";

            if (Mathf.Abs(movement.WalkSpeed - 4f) > 0.01f || Mathf.Abs(movement.SprintSpeed - 7.2f) > 0.01f)
                return "movement-speed";

            return null;
        }
    }
}
