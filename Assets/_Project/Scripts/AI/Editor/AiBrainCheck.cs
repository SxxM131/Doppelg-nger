using Doppelganger.Level;
using UnityEditor;
using UnityEngine;

namespace Doppelganger.Ai.Editor
{
    public static class AiBrainCheck
    {
        public static void Run()
        {
            var graph = AssetDatabase.LoadAssetAtPath<RoomGraphDefinition>(
                "Assets/_Project/ScriptableObjects/Level/SharedRoomGraph.asset");
            var memory = new DataStorage();
            memory.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            memory.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            memory.RouteOf(RoomNodeId.A).Apply(RoomNodeId.D, MoveMode.Walk, 1f);

            RoutePrediction predicted = BehaviorPredictor.Predict(
                memory, graph, RoomNodeId.Entrance, false, false, 2f, 0.5f, 4f, 7.2f);
            float confidence = PatternAnalyzer.BlockConfidence(memory.RouteOf(RoomNodeId.A), RoomNodeId.B, 2f);

            var tie = new DataStorage();
            tie.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            tie.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            tie.RouteOf(RoomNodeId.A).Apply(RoomNodeId.D, MoveMode.Walk, 1f);
            tie.RouteOf(RoomNodeId.A).Apply(RoomNodeId.D, MoveMode.Walk, 1f);
            RoutePrediction tied = BehaviorPredictor.Predict(
                tie, graph, RoomNodeId.Entrance, false, false, 2f, 0.5f, 4f, 7.2f);

            var once = new DataStorage();
            once.RouteOf(RoomNodeId.A).Apply(RoomNodeId.B, MoveMode.Walk, 1f);
            RoutePrediction tooSoon = BehaviorPredictor.Predict(
                once, graph, RoomNodeId.Entrance, false, false, 2f, 0.5f, 4f, 7.2f);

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
            AiDecision ambush = maker.Tick(RoomAiPhase.Ambush, false, default, 0.2f, memory, graph, atC, tuning);
            AiDecision seen = maker.Tick(RoomAiPhase.Ambush, false, AiSnapshot.Vision(RoomNodeId.D), 0.2f, memory, graph, atC, tuning);
            RoomNodeId knownAfterSeen = maker.LastKnown;

            maker.ResetForRoom();
            AiDecision chase = maker.Tick(RoomAiPhase.Chase, false, AiSnapshot.Vision(RoomNodeId.D), 0.2f, memory, graph, atC, tuning);
            AiDecision lost = maker.Tick(RoomAiPhase.Chase, false, default, 2.1f, memory, graph, atC, tuning);

            maker.ResetForRoom();
            AiDecision intercept = maker.Tick(RoomAiPhase.Intercept, false, AiSnapshot.Vision(RoomNodeId.Entrance), 0.2f, memory, graph, atC, tuning);

            var kept = new DataStorage();
            Vector3 direction = Vector3.zero;
            TransitionSample first = DataCollector.Commit(
                kept, graph, null, null, RoomNodeId.Entrance, RoomNodeId.A, 4f, MoveMode.Walk, ref direction);
            TransitionSample back = DataCollector.Commit(
                kept, graph, null, null, RoomNodeId.A, RoomNodeId.Entrance, 4f, MoveMode.Walk, ref direction);
            float remembered = kept.RouteOf(RoomNodeId.A).CountOf(RoomNodeId.Entrance);

            bool passed = predicted.Found
                && predicted.Node == RoomNodeId.B
                && confidence > 0.6f
                && confidence < 0.7f
                && tied.Found
                && tied.Node == RoomNodeId.B
                && !tooSoon.Found
                && ambush.State == AiState.Ambush
                && ambush.Destination == RoomNodeId.B
                && seen.State == AiState.Ambush
                && seen.Destination == RoomNodeId.C
                && knownAfterSeen == RoomNodeId.D
                && chase.State == AiState.Chase
                && chase.Destination == RoomNodeId.D
                && lost.State == AiState.Ambush
                && intercept.State == AiState.Chase
                && intercept.Destination == RoomNodeId.B
                && !first.Backtrack
                && back.Backtrack
                && remembered >= 1f
                && kept.Samples.Count == 2
                && PatternAnalyzer.IsTurn(Vector3.right, Vector3.forward)
                && !PatternAnalyzer.IsTurn(Vector3.right, Vector3.right);

            if (!passed)
            {
                Debug.LogError("AI_LEARNING_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("AI_LEARNING_CHECK_OK");
            EditorApplication.Exit(0);
        }
    }
}
