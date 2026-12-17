using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 노드 판정 구체. 플레이어가 들어오면 추적기에 알린다.
    /// </summary>
    public class NodeVolume : MonoBehaviour
    {
        public RoomNodeId Node;
        public PlayerTracker Tracker;

        void OnTriggerEnter(Collider other)
        {
            if (Tracker == null)
                return;

            if (other.GetComponentInParent<CharacterController>() == null)
                return;

            Tracker.NotifyEnter(Node);
        }
    }
}
