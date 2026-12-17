using System;
using UnityEngine;

namespace Doppelganger.Timer
{
    /// <summary>
    /// 방 하나의 남은 시간. 0초가 되면 임시 이벤트만 보내고 게임 오버는 처리하지 않는다.
    /// </summary>
    public class RoomTimer : MonoBehaviour
    {
        readonly CountdownClock clock = new CountdownClock();

        public event Action Expired;
        public float Remaining => clock.Remaining;
        public bool IsRunning => clock.IsRunning;

        public bool TryStart(int roomNumber, float seconds)
        {
            return clock.TryStart(roomNumber, seconds);
        }

        public void Stop()
        {
            clock.Stop();
        }

        public void Reduce(float seconds)
        {
            if (!clock.Reduce(seconds))
                return;

            Expired?.Invoke();
        }

        void Update()
        {
            if (!clock.Tick(Time.deltaTime))
                return;

            Expired?.Invoke();
        }
    }
}
