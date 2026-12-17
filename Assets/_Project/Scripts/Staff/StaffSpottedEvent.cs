namespace Doppelganger.Staff
{
    /// <summary>
    /// 직원이 시야로 플레이어를 새로 발견했을 때의 경보. 게임 오버를 포함하지 않는다.
    /// </summary>
    public struct StaffSpottedEvent
    {
        public int RoomNumber;
        public StaffAgent Staff;
    }
}
