using UnityEngine;
using UnityEngine.InputSystem;

namespace Doppelganger.Player
{
    /// <summary>
    /// 마우스 시선. 몸통은 좌우만 돌리고, 카메라는 상하만 돌린다.
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] PlayerMovementSettings settings;
        [SerializeField] PlayerInputReader input;
        [SerializeField] Transform cameraTransform;

        float pitch;
        float yaw;

        void Awake()
        {
            yaw = transform.localEulerAngles.y;
            pitch = cameraTransform.localEulerAngles.x;
            if (pitch > 180f)
                pitch -= 360f;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            UpdateCursorLock();

            if (Cursor.lockState != CursorLockMode.Locked)
                return;

            Vector2 look = input.Look;
            float sensitivity = settings.LookSensitivity;
            yaw += look.x * sensitivity;
            pitch = Mathf.Clamp(
                pitch - look.y * sensitivity,
                -settings.MaxPitchDegrees,
                settings.MaxPitchDegrees);

            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        // 일시정지가 아니다. 마우스를 에디터로 되돌리기 위한 잠금 해제다.
        static void UpdateCursorLock()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (Mouse.current != null
                && Mouse.current.leftButton.wasPressedThisFrame
                && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
