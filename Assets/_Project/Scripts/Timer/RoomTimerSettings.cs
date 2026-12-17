using UnityEngine;

namespace Doppelganger.Timer
{
    /// <summary>
    /// 방 제한시간. 직원 발견으로 깎는 값은 넣지 않는다.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomTimerSettings", menuName = "Doppelganger/Room Timer Settings")]
    public class RoomTimerSettings : ScriptableObject
    {
        [Tooltip("기획서의 방 제한시간(초).")]
        [SerializeField] float timeLimitSeconds = 20f;

        [Tooltip("방 목록이 없을 때 쓰는 방 수. 방 목록이 있으면 그 길이를 쓴다.")]
        [SerializeField] int roomCount = 10;

        public float TimeLimitSeconds => timeLimitSeconds;
        public int RoomCount => roomCount;
    }
}
