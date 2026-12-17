using Doppelganger.Timer;
using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 경보 이벤트를 받아 남은 시간을 줄인다. 감소량은 설정값이다.
    /// </summary>
    public class AlarmTimePenalty : MonoBehaviour
    {
        [SerializeField] StaffSettings settings;

        StaffDirector director;
        RoomTimer timer;

        void Awake()
        {
            director = GetComponent<StaffDirector>();
            timer = GetComponent<RoomTimer>();
        }

        void OnEnable()
        {
            if (director != null)
                director.PlayerSpotted += HandleSpotted;
        }

        void OnDisable()
        {
            if (director != null)
                director.PlayerSpotted -= HandleSpotted;
        }

        void HandleSpotted(StaffSpottedEvent spotted)
        {
            if (timer == null || settings == null)
                return;

            float penalty = settings.AlarmPenaltySeconds;
            timer.Reduce(penalty);
            Debug.Log($"임시: 경보로 남은 시간을 {penalty}초 줄입니다. 현재 {timer.Remaining:0.0}초.");
        }
    }
}
