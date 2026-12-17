using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 노드 전이를 표와 표본에 남긴다. 접촉 뒤에는 표본을 되돌리지 않는다.
    /// </summary>
    public class DataCollector : MonoBehaviour
    {
        DataStorage storage;
        RoomGraphDefinition graph;
        LearningSettings settings;
        PlayerTracker tracker;
        LearningManager learning;
        Vector3 previousDirection;

        public void Initialize(
            DataStorage data,
            RoomGraphDefinition roomGraph,
            LearningSettings learningSettings,
            PlayerTracker playerTracker,
            LearningManager manager)
        {
            storage = data;
            graph = roomGraph;
            settings = learningSettings;
            learning = manager;
            if (tracker != null)
                tracker.Transitioned -= HandleTransition;

            tracker = playerTracker;
            if (tracker != null)
                tracker.Transitioned += HandleTransition;
        }

        void OnDestroy()
        {
            if (tracker != null)
                tracker.Transitioned -= HandleTransition;
        }

        void HandleTransition(RoomNodeId from, RoomNodeId to)
        {
            Commit(storage, graph, settings, learning, from, to, ReadSpeed(), ReadMode(), ref previousDirection);
        }

        public static TransitionSample Commit(
            DataStorage storage,
            RoomGraphDefinition graph,
            LearningSettings settings,
            LearningManager learning,
            RoomNodeId from,
            RoomNodeId to,
            float speed,
            MoveMode mode,
            ref Vector3 previousDirection)
        {
            Vector3 fromPosition = NodePosition(graph, from);
            Vector3 toPosition = NodePosition(graph, to);
            Vector3 direction = toPosition - fromPosition;
            direction.y = 0f;

            bool junction = RouteGraph.IsJunction(graph, from);
            bool backtrack = IsBacktrack(storage, from, to);
            bool branch = PatternAnalyzer.IsBranch(to);
            bool chased = learning != null && learning.AiState == AiState.Chase;
            bool avoided = learning != null
                && learning.HasDestination
                && to != learning.Destination
                && (learning.AiState == AiState.Chase || learning.AiState == AiState.Ambush);

            var sample = new TransitionSample
            {
                From = from,
                To = to,
                Position = toPosition,
                Direction = direction,
                Speed = speed,
                Mode = mode,
                Turned = PatternAnalyzer.IsTurn(previousDirection, direction),
                Backtrack = backtrack,
                Branch = branch,
                AvoidedAi = avoided,
                WhileChased = chased
            };

            if (direction.sqrMagnitude > 0.0001f)
                previousDirection = direction;

            if (storage == null)
                return sample;

            storage.AddSample(sample);
            if (!junction)
                return sample;

            float decay = settings != null ? settings.RecencyDecay : 1f;
            storage.RouteOf(from).Apply(to, mode, decay);
            if (chased)
                storage.ChaseOf(from).Apply(to, mode, decay);

            JunctionStat stat = storage.RouteOf(from);
            Debug.Log($"학습: {from}에서 {to}로 이동. 누적 {stat.CountOf(to):0}, 신뢰도 {PatternAnalyzer.BlockConfidence(stat, to, settings != null ? settings.MinPassages : 2f):0.00}.");
            return sample;
        }

        static bool IsBacktrack(DataStorage storage, RoomNodeId from, RoomNodeId to)
        {
            if (storage == null || storage.Samples.Count == 0)
                return false;

            TransitionSample last = storage.Samples[storage.Samples.Count - 1];
            return last.To == from && last.From == to;
        }

        static Vector3 NodePosition(RoomGraphDefinition graph, RoomNodeId node)
        {
            if (graph != null && graph.TryGetPosition(node, out Vector3 position))
                return position;

            return Vector3.zero;
        }

        float ReadSpeed()
        {
            if (tracker == null || tracker.Player == null)
                return 0f;

            var controller = tracker.Player.GetComponent<CharacterController>();
            if (controller == null)
                return 0f;

            Vector3 velocity = controller.velocity;
            velocity.y = 0f;
            return velocity.magnitude;
        }

        MoveMode ReadMode()
        {
            if (tracker == null || tracker.Player == null)
                return MoveMode.Walk;

            var input = tracker.Player.GetComponent<Player.PlayerInputReader>();
            return input != null && input.Sprint ? MoveMode.Sprint : MoveMode.Walk;
        }
    }
}
