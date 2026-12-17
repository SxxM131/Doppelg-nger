using System.Collections.Generic;
using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 교차점 하나를 떠난 출구 횟수.
    /// </summary>
    public sealed class JunctionStat
    {
        public float Total;
        public Dictionary<RoomNodeId, float> ExitCount = new Dictionary<RoomNodeId, float>();
        public Dictionary<RoomNodeId, float> SprintCount = new Dictionary<RoomNodeId, float>();

        public void Apply(RoomNodeId exit, MoveMode mode, float decay)
        {
            Total *= decay;
            Decay(ExitCount, decay);
            Decay(SprintCount, decay);
            Total += 1f;
            Add(ExitCount, exit, 1f);
            if (mode == MoveMode.Sprint)
                Add(SprintCount, exit, 1f);
        }

        public float CountOf(RoomNodeId exit)
        {
            return ExitCount.TryGetValue(exit, out float count) ? count : 0f;
        }

        public float SprintOf(RoomNodeId exit)
        {
            return SprintCount.TryGetValue(exit, out float count) ? count : 0f;
        }

        static void Decay(Dictionary<RoomNodeId, float> counts, float decay)
        {
            if (decay == 1f)
                return;

            var keys = new List<RoomNodeId>(counts.Keys);
            for (int i = 0; i < keys.Count; i++)
                counts[keys[i]] *= decay;
        }

        static void Add(Dictionary<RoomNodeId, float> counts, RoomNodeId exit, float amount)
        {
            if (counts.TryGetValue(exit, out float already))
                counts[exit] = already + amount;
            else
                counts.Add(exit, amount);
        }
    }
}
