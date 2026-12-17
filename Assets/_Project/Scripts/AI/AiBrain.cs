using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 학습 이전의 추격 판단. 실행 경로는 AIDecisionMaker를 쓴다.
    /// </summary>
    public sealed class AiBrain
    {
        public AiState State { get; private set; } = AiState.Wait;
        public RoomNodeId LastKnown { get; private set; } = RoomNodeId.Entrance;
        public bool HasPerceived { get; private set; }

        float searchTimer;

        public void ResetForRoom()
        {
            State = AiState.Wait;
            LastKnown = RoomNodeId.Entrance;
            HasPerceived = false;
            searchTimer = 0f;
        }

        public AiDecision Tick(int roomNumber, AiSnapshot snapshot, float deltaTime, float hearingSeconds, float searchSeconds)
        {
            if (roomNumber < 2)
            {
                State = AiState.Inactive;
                return new AiDecision { State = State, HasDestination = false };
            }

            if (State == AiState.Caught)
                return new AiDecision { State = State, HasDestination = false };

            bool seen = snapshot.SeesPlayer && snapshot.HasVisibleNode;
            bool heard = snapshot.HeardSprint
                && snapshot.HasHeardNode
                && snapshot.HeardAge <= hearingSeconds;

            if (seen)
            {
                LastKnown = snapshot.VisibleNode;
                HasPerceived = true;
            }
            else if (heard)
            {
                LastKnown = snapshot.HeardNode;
                HasPerceived = true;
            }

            bool perceived = seen || heard || (snapshot.SeesPlayer && HasPerceived);
            if (perceived)
            {
                State = AiState.Chase;
                searchTimer = 0f;
            }
            else if (State == AiState.Chase || State == AiState.Search)
            {
                State = AiState.Search;
                searchTimer += deltaTime;
                if (searchTimer >= searchSeconds)
                    State = AiState.Wait;
            }

            if (!HasPerceived)
            {
                return new AiDecision
                {
                    State = State,
                    HasDestination = true,
                    Destination = RoomNodeId.C
                };
            }

            return new AiDecision
            {
                State = State,
                HasDestination = true,
                Destination = LastKnown
            };
        }

        public void MarkCaught()
        {
            State = AiState.Caught;
        }
    }

    public struct AiDecision
    {
        public AiState State;
        public bool HasDestination;
        public RoomNodeId Destination;
    }
}
