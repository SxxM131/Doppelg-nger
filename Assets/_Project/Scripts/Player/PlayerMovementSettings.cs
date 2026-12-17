using UnityEngine;

namespace Doppelganger.Player
{
    /// <summary>
    /// 1인칭 이동과 시야에 쓰는 값.
    /// 걷기, 달리기, 상하 각도는 개발 계획서 M1이다.
    /// 그 외 필드는 기획서에 없는 임시값이다.
    /// </summary>
    [CreateAssetMenu(
        fileName = "PlayerMovementSettings",
        menuName = "Doppelganger/Player Movement Settings")]
    public class PlayerMovementSettings : ScriptableObject
    {
        [Header("개발 계획서 M1")]
        [SerializeField] float walkSpeed = 4f;
        [SerializeField] float sprintSpeed = 7.2f;
        [SerializeField] float maxPitchDegrees = 80f;

        [Header("임시값")]
        [Tooltip("임시값. 기획서에 없다. 마우스 델타 1픽셀당 회전 각도.")]
        [SerializeField] float lookSensitivity = 0.08f;

        [Tooltip("임시값. 기획서에 없다. 캡슐을 바닥에 붙이기 위한 중력.")]
        [SerializeField] float gravity = -9.81f;

        [Tooltip("임시값. 기획서에 없다. 접지 중 바닥에 붙이는 속도.")]
        [SerializeField] float groundStickSpeed = 2f;

        public float WalkSpeed => walkSpeed;
        public float SprintSpeed => sprintSpeed;
        public float MaxPitchDegrees => maxPitchDegrees;
        public float LookSensitivity => lookSensitivity;
        public float Gravity => gravity;
        public float GroundStickSpeed => groundStickSpeed;
    }
}
