using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 도플갱어의 감지와 이동. 학습 규칙은 들어 있지 않다.
    /// </summary>
    [CreateAssetMenu(fileName = "AiSettings", menuName = "Doppelganger/AI Settings")]
    public class AiSettings : ScriptableObject
    {
        [SerializeField] int firstActiveRoom = 2;
        [SerializeField] float moveSpeed = 5.4f;
        [SerializeField] float viewDistance = 10f;
        [SerializeField] float viewAngleDegrees = 90f;
        [SerializeField] float hearingDistance = 8f;
        [SerializeField] float hearingMemorySeconds = 3f;
        [SerializeField] float lostSearchSeconds = 2f;
        [SerializeField] float contactDistance = 0.8f;

        [Tooltip("임시값. 시야 판정의 눈 높이.")]
        [SerializeField] float eyeHeight = 1.6f;

        [Tooltip("임시값. 플레이어 몸통을 보는 높이.")]
        [SerializeField] float sightTargetHeight = 1f;

        [Tooltip("임시값. 경로 중간 노드를 통과했다고 보는 거리.")]
        [SerializeField] float waypointArriveDistance = 0.5f;

        public int FirstActiveRoom => firstActiveRoom;
        public float MoveSpeed => moveSpeed;
        public float ViewDistance => viewDistance;
        public float ViewAngleDegrees => viewAngleDegrees;
        public float HearingDistance => hearingDistance;
        public float HearingMemorySeconds => hearingMemorySeconds;
        public float LostSearchSeconds => lostSearchSeconds;
        public float ContactDistance => contactDistance;
        public float EyeHeight => eyeHeight;
        public float SightTargetHeight => sightTargetHeight;
        public float WaypointArriveDistance => waypointArriveDistance;
    }
}
