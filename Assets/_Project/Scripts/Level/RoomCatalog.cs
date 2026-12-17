using System.Collections.Generic;
using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 한 판의 방 목록. 개수는 이 목록 길이다. 8에서 12 사이를 예정으로 둔다.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomCatalog", menuName = "Doppelganger/Room Catalog")]
    public class RoomCatalog : ScriptableObject
    {
        [SerializeField] List<RoomDefinition> rooms = new List<RoomDefinition>();

        public int Count => rooms != null ? rooms.Count : 0;

        public bool TryGet(int roomNumber, out RoomDefinition room)
        {
            room = null;
            int index = roomNumber - 1;
            if (rooms == null || index < 0 || index >= rooms.Count)
                return false;

            room = rooms[index];
            return room != null;
        }
    }
}
