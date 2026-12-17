using UnityEngine;

namespace Doppelganger.Player
{
    /// <summary>
    /// 걷기와 달리기. 점프와 전투는 없다.
    /// 수평 이동은 몸통의 앞뒤좌우 기준이다.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerMovementSettings settings;
        [SerializeField] PlayerInputReader input;

        CharacterController controller;
        float verticalSpeed;

        public bool IsMovementLocked { get; set; }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            Vector2 move = IsMovementLocked ? Vector2.zero : input.Move;
            Vector3 wish = transform.right * move.x + transform.forward * move.y;
            if (wish.sqrMagnitude > 1f)
                wish.Normalize();

            float speed = !IsMovementLocked && input.Sprint ? settings.SprintSpeed : settings.WalkSpeed;
            ApplyVerticalSpeed();

            Vector3 displacement = wish * speed;
            displacement.y = verticalSpeed;
            controller.Move(displacement * Time.deltaTime);
        }

        void ApplyVerticalSpeed()
        {
            if (controller.isGrounded && verticalSpeed < 0f)
            {
                verticalSpeed = -settings.GroundStickSpeed;
                return;
            }

            verticalSpeed += settings.Gravity * Time.deltaTime;
        }
    }
}
