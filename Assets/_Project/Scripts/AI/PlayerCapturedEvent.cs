using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// AI와 접촉했을 때의 피격. 재시작과 엔딩은 포함하지 않는다.
    /// </summary>
    public struct PlayerCapturedEvent
    {
        public int RoomNumber;
        public RoomNodeId LastKnownNode;
    }
}
