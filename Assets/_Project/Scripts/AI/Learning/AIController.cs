using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 인지, 판단, 이동, 접촉을 한 몸에서 돌린다. 학습 저장소는 지우지 않는다.
    /// </summary>
    public class AIController : MonoBehaviour
    {
        readonly AIDecisionMaker maker = new AIDecisionMaker();

        AiSettings settings;
        LearningSettings learningSettings;
        LearningManager learning;
        RoomGraphDefinition graph;
        AiActor actor;
        AiPerception perception;
        AiDecision decision;
        float decisionTimer;
        RoomAiPhase phase = RoomAiPhase.Ambush;
        bool preferExitFromC;

        public AiState State => maker.State;
        public RoomNodeId LastKnown => maker.LastKnown;

        public void Initialize(
            AiSettings aiSettings,
            LearningSettings learned,
            LearningManager manager,
            RoomGraphDefinition roomGraph,
            Transform playerBody,
            Vector3 worldPosition,
            int roomNumber,
            RoomAiPhase roomPhase,
            bool preferC)
        {
            phase = roomPhase;
            preferExitFromC = preferC;
            settings = aiSettings;
            learningSettings = learned;
            learning = manager;
            graph = roomGraph;
            maker.ResetForRoom();

            actor = gameObject.AddComponent<AiActor>();
            perception = gameObject.AddComponent<AiPerception>();
            actor.Initialize(aiSettings, roomGraph, playerBody, worldPosition, roomNumber);
            perception.Initialize(aiSettings, roomGraph, playerBody);
            decisionTimer = learned != null ? learned.DecisionInterval : 0.2f;
        }

        void Update()
        {
            if (actor == null || actor.IsCaptured || settings == null || perception == null)
                return;

            AiSnapshot snapshot = perception.Collect(Time.deltaTime);
            decisionTimer += Time.deltaTime;
            float interval = learningSettings != null ? learningSettings.DecisionInterval : 0.2f;
            if (decisionTimer >= interval)
            {
                decision = maker.Tick(
                    phase,
                    preferExitFromC,
                    snapshot,
                    decisionTimer,
                    learning != null ? learning.Storage : null,
                    graph,
                    transform.position,
                    Tuning());
                decisionTimer = 0f;
                if (learning != null)
                    learning.ReportAi(decision.State, decision.HasDestination, decision.Destination);
            }

            if (decision.HasDestination)
                actor.MoveToward(decision.Destination);

            actor.TickContact(maker.State, maker.LastKnown);
            if (actor.IsCaptured)
                maker.MarkCaught();
        }

        DecisionTuning Tuning()
        {
            return new DecisionTuning
            {
                HearingSeconds = settings.HearingMemorySeconds,
                LostSeconds = settings.LostSearchSeconds,
                AiSpeed = settings.MoveSpeed,
                WalkSpeed = learningSettings != null ? learningSettings.WalkSpeed : 4f,
                SprintSpeed = learningSettings != null ? learningSettings.SprintSpeed : 7.2f,
                MinPassages = learningSettings != null ? learningSettings.MinPassages : 2f,
                BlockThreshold = learningSettings != null ? learningSettings.BlockThreshold : 0.5f
            };
        }
    }
}
