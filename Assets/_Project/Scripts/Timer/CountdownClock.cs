namespace Doppelganger.Timer
{
    /// <summary>
    /// 방 하나의 카운트다운. 같은 방이 이미 흐르는 중이면 다시 시작하지 않는다.
    /// </summary>
    public class CountdownClock
    {
        public float Remaining { get; private set; }
        public bool IsRunning { get; private set; }
        public int RoomNumber { get; private set; } = -1;

        public bool TryStart(int roomNumber, float seconds)
        {
            if (IsRunning && RoomNumber == roomNumber)
                return false;

            RoomNumber = roomNumber;
            Remaining = seconds;
            IsRunning = true;
            return true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        /// <summary>
        /// 남은 시간을 줄인다. 이번 호출에서 0초에 닿았으면 true.
        /// </summary>
        public bool Reduce(float seconds)
        {
            if (!IsRunning || seconds <= 0f)
                return false;

            Remaining -= seconds;
            if (Remaining > 0f)
                return false;

            Remaining = 0f;
            IsRunning = false;
            return true;
        }

        /// <summary>
        /// 이번 프레임에 0초에 닿았으면 true. 그 뒤로는 false만 반환한다.
        /// </summary>
        public bool Tick(float deltaTime)
        {
            if (!IsRunning)
                return false;

            Remaining -= deltaTime;
            if (Remaining > 0f)
                return false;

            Remaining = 0f;
            IsRunning = false;
            return true;
        }
    }
}
