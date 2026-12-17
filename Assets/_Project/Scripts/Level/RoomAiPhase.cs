namespace Doppelganger.Level
{
    /// <summary>
    /// 방 하나가 AI에게 허용하는 행동. 번호로 고정하지 않는다.
    /// </summary>
    public enum RoomAiPhase
    {
        Absent,
        Ambush,
        Chase,
        Intercept
    }
}
