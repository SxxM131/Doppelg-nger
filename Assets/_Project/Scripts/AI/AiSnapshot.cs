using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 이번 순간의 시야와 소리. 플레이어 좌표는 들어가지 않는다.
    /// </summary>
    public struct AiSnapshot
    {
        public bool SeesPlayer;
        public bool HasVisibleNode;
        public RoomNodeId VisibleNode;
        public MoveMode SeenMode;
        public bool HeardSprint;
        public bool HasHeardNode;
        public RoomNodeId HeardNode;
        public float HeardAge;

        public static AiSnapshot Vision(RoomNodeId node)
        {
            return new AiSnapshot
            {
                SeesPlayer = true,
                HasVisibleNode = true,
                VisibleNode = node
            };
        }

        public static AiSnapshot Sound(RoomNodeId node, float age)
        {
            return new AiSnapshot
            {
                HeardSprint = true,
                HasHeardNode = true,
                HeardNode = node,
                HeardAge = age
            };
        }
    }
}
