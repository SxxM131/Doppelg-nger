using System;
using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 출구 노드에 플레이어가 들어왔는지 알린다.
    /// </summary>
    public class ExitZone : MonoBehaviour
    {
        public bool PlayerReached { get; private set; }
        public bool IsPlayerInside => inside > 0;
        public event Action PlayerEntered;

        int inside;

        void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other))
                return;

            inside++;
            if (PlayerReached)
                return;

            PlayerReached = true;
            Debug.Log("출구에 도달했습니다.");
            PlayerEntered?.Invoke();
        }

        void OnTriggerExit(Collider other)
        {
            if (!IsPlayer(other) || inside <= 0)
                return;

            inside--;
        }

        static bool IsPlayer(Collider other)
        {
            return other.GetComponentInParent<CharacterController>() != null;
        }
    }
}
