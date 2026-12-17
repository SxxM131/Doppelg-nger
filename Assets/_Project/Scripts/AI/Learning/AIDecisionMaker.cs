using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 방 번호, 스냅샷, 기억, 마지막 인지 노드로 선점과 추격을 정한다.
    /// </summary>
    public sealed class AIDecisionMaker
    {
        public AiState State { get; private set; } = AiState.Ambush;
        public RoomNodeId LastKnown { get; private set; } = RoomNodeId.Entrance;
        public MoveMode LastMode { get; private set; }

        float lostTimer;

        public void ResetForRoom()
        {
            State = AiState.Ambush;
            LastKnown = RoomNodeId.Entrance;
            LastMode = MoveMode.Walk;
            lostTimer = 0f;
        }

        public void MarkCaught()
        {
            State = AiState.Caught;
        }

        public AiDecision Tick(
            RoomAiPhase phase,
            bool preferExitFromC,
            AiSnapshot snapshot,
            float deltaTime,
            DataStorage memory,
            RoomGraphDefinition graph,
            Vector3 aiPosition,
            DecisionTuning tuning)
        {
            if (phase == RoomAiPhase.Absent)
            {
                State = AiState.Inactive;
                return new AiDecision { State = State, HasDestination = false };
            }

            if (State == AiState.Caught)
                return new AiDecision { State = State, HasDestination = false };

            bool seenNode = snapshot.SeesPlayer && snapshot.HasVisibleNode;
            bool heard = snapshot.HeardSprint && snapshot.HasHeardNode && snapshot.HeardAge <= tuning.HearingSeconds;
            if (seenNode)
            {
                LastKnown = snapshot.VisibleNode;
                LastMode = snapshot.SeenMode;
            }
            else if (heard)
            {
                LastKnown = snapshot.HeardNode;
            }

            bool perceived = snapshot.SeesPlayer || heard;
            if (phase == RoomAiPhase.Ambush)
            {
                State = AiState.Ambush;
            }
            else if (perceived)
            {
                State = AiState.Chase;
                lostTimer = 0f;
            }
            else if (State == AiState.Chase)
            {
                lostTimer += deltaTime;
                if (lostTimer >= tuning.LostSeconds)
                    State = AiState.Ambush;
            }
            else if (State != AiState.Chase)
            {
                State = AiState.Ambush;
            }

            if (State == AiState.Chase && phase != RoomAiPhase.Intercept)
            {
                return Destination(LastKnown);
            }

            if (State == AiState.Chase)
            {
                RoutePrediction intercept = BehaviorPredictor.Predict(
                    memory, graph, LastKnown, preferExitFromC, true,
                    tuning.MinPassages, tuning.BlockThreshold, tuning.WalkSpeed, tuning.SprintSpeed);

                if (intercept.Found && graph != null && graph.TryGetPosition(LastKnown, out Vector3 known))
                {
                    float aiTime = BehaviorPredictor.TimeTo(graph, aiPosition, intercept.Node, tuning.AiSpeed);
                    float playerTime = BehaviorPredictor.TimeTo(graph, known, intercept.Node, intercept.AssumedSpeed);
                    if (aiTime < playerTime)
                        return Destination(intercept.Node);
                }

                return Destination(LastKnown);
            }

            RoutePrediction ambush = BehaviorPredictor.Predict(
                memory, graph, LastKnown, preferExitFromC, false,
                tuning.MinPassages, tuning.BlockThreshold, tuning.WalkSpeed, tuning.SprintSpeed);

            return Destination(ambush.Found ? ambush.Node : RoomNodeId.C);
        }

        AiDecision Destination(RoomNodeId node)
        {
            return new AiDecision
            {
                State = State,
                HasDestination = true,
                Destination = node
            };
        }
    }

    public struct DecisionTuning
    {
        public float HearingSeconds;
        public float LostSeconds;
        public float AiSpeed;
        public float WalkSpeed;
        public float SprintSpeed;
        public float MinPassages;
        public float BlockThreshold;
    }
}
