using Doppelganger.GameFlow;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 학습 저장소를 방에 걸쳐 유지한다. 직원 데이터와 섞지 않는다.
    /// </summary>
    public class LearningManager : MonoBehaviour
    {
        [SerializeField] LearningSettings settings;
        [SerializeField] Transform player;

        readonly DataStorage storage = new DataStorage();

        RoomSequence sequence;
        RoomBuilder builder;
        PlayerTracker tracker;
        DataCollector collector;

        public DataStorage Storage => storage;
        public LearningSettings Settings => settings;
        public AiState AiState { get; private set; } = AiState.Inactive;
        public RoomNodeId Destination { get; private set; }
        public bool HasDestination { get; private set; }

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            builder = GetComponent<RoomBuilder>();
            tracker = gameObject.AddComponent<PlayerTracker>();
            collector = gameObject.AddComponent<DataCollector>();
            tracker.Initialize(builder.Graph, player);
            collector.Initialize(storage, builder.Graph, settings, tracker, this);
            sequence.RoomEntered += HandleRoomEntered;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= HandleRoomEntered;
        }

        public void ReportAi(AiState state, bool hasDestination, RoomNodeId destination)
        {
            AiState = state;
            HasDestination = hasDestination;
            Destination = destination;
        }

        public void ClearForEnding()
        {
            storage.Clear();
        }

        void HandleRoomEntered(int roomNumber)
        {
            tracker.RebuildVolumes();
        }
    }
}
