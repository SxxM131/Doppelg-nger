using UnityEngine;
using UnityEngine.InputSystem;

namespace Doppelganger.Player
{
    /// <summary>
    /// 이동과 시선에 쓰는 입력만 연다. 점프와 공격은 읽지 않는다.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;

        InputAction move;
        InputAction look;
        InputAction sprint;

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => look.ReadValue<Vector2>();
        public bool Sprint => sprint.IsPressed();

        void Awake()
        {
            InputActionMap map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            sprint = map.FindAction("Sprint", true);
        }

        void OnEnable()
        {
            move.Enable();
            look.Enable();
            sprint.Enable();
        }

        void OnDisable()
        {
            move.Disable();
            look.Disable();
            sprint.Disable();
        }
    }
}
