using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 직원 감지와 이동. 시야각, 감지 거리, 경보 감소량은 여기서 바꾼다.
    /// </summary>
    [CreateAssetMenu(fileName = "StaffSettings", menuName = "Doppelganger/Staff Settings")]
    public class StaffSettings : ScriptableObject
    {
        [Tooltip("전방 시야 거리(m).")]
        [SerializeField] float viewDistance = 10f;

        [Tooltip("전방 시야각(도). 90이면 좌우 45도.")]
        [SerializeField] float viewAngleDegrees = 90f;

        [Tooltip("달리기 소리를 듣는 거리(m).")]
        [SerializeField] float hearingDistance = 8f;

        [Tooltip("배설물 조사를 시작하는 거리(m).")]
        [SerializeField] float investigateDistance = 2f;

        [Tooltip("배설물 옆에서 조사하는 시간(초).")]
        [SerializeField] float investigateSeconds = 2f;

        [Tooltip("소리를 조사하는 최대 시간(초).")]
        [SerializeField] float hearSeconds = 4f;

        [Tooltip("시야를 잃은 뒤 마지막 노드로 가는 최대 시간(초).")]
        [SerializeField] float chaseLostSeconds = 4f;

        [Tooltip("마지막 노드에서 둘러보는 시간(초).")]
        [SerializeField] float lookSeconds = 2f;

        [SerializeField] float speedRoom1 = 2.4f;
        [SerializeField] float speedUntilRoom7 = 3.2f;
        [SerializeField] float speedFromRoom8 = 4f;
        [SerializeField] int staffCountUntilRoom4 = 1;
        [SerializeField] int staffCountFromRoom5 = 2;

        [Tooltip("임시값. 경보 1회에 줄이는 남은 시간(초).")]
        [SerializeField] float alarmPenaltySeconds = 5f;

        [Tooltip("임시값. 배설물 조사를 끝냈을 때 위험도에 더하는 양.")]
        [SerializeField] float investigationRisk = 1f;

        [Tooltip("임시값. 시야 판정의 눈 높이.")]
        [SerializeField] float eyeHeight = 1.6f;

        [Tooltip("임시값. 플레이어 몸통을 보는 높이.")]
        [SerializeField] float sightTargetHeight = 1f;

        [Tooltip("임시값. 노드에 도착했다고 보는 거리.")]
        [SerializeField] float waypointArriveDistance = 0.4f;

        [Tooltip("플레이어와 이 거리 이하면 접촉이다.")]
        [SerializeField] float contactDistance = 0.8f;

        public float ViewDistance => viewDistance;
        public float ViewAngleDegrees => viewAngleDegrees;
        public float HearingDistance => hearingDistance;
        public float InvestigateDistance => investigateDistance;
        public float InvestigateSeconds => investigateSeconds;
        public float HearSeconds => hearSeconds;
        public float ChaseLostSeconds => chaseLostSeconds;
        public float LookSeconds => lookSeconds;
        public float AlarmPenaltySeconds => alarmPenaltySeconds;
        public float InvestigationRisk => investigationRisk;
        public float EyeHeight => eyeHeight;
        public float SightTargetHeight => sightTargetHeight;
        public float WaypointArriveDistance => waypointArriveDistance;
        public float ContactDistance => contactDistance;

        public float SpeedForRoom(int roomNumber)
        {
            if (roomNumber <= 1)
                return speedRoom1;

            if (roomNumber <= 7)
                return speedUntilRoom7;

            return speedFromRoom8;
        }

        public int CountForRoom(int roomNumber)
        {
            if (roomNumber >= 5)
                return staffCountFromRoom5;

            return staffCountUntilRoom4;
        }
    }
}
