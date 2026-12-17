using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.GameFlow
{
    /// <summary>
    /// 이번 판의 방 번호. 방 이동과 재시작 동안 유지하고, 디스크에는 쓰지 않는다.
    /// </summary>
    public class RunProgress : MonoBehaviour
    {
        [SerializeField] RoomCatalog catalog;

        public int RoomNumber { get; private set; } = 1;
        public int RoomCount => catalog != null ? catalog.Count : 0;
        public bool IsLast => RoomCount > 0 && RoomNumber >= RoomCount;

        public bool TryCurrent(out RoomDefinition room)
        {
            room = null;
            return catalog != null && catalog.TryGet(RoomNumber, out room);
        }

        public void Advance()
        {
            if (RoomNumber < RoomCount)
                RoomNumber++;
        }
    }
}
