using Doppelganger.Cleaning;

namespace Doppelganger.Risk
{
    /// <summary>
    /// 위험도가 기준에 닿았을 때 다른 시스템이 받는 알림. 게임 오버를 포함하지 않는다.
    /// </summary>
    public struct DogDiscoveredEvent
    {
        public float Risk;
        public float Threshold;
        public int RoomNumber;
        public FecesPile Source;
    }
}
