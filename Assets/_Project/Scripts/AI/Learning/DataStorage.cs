using System.Collections.Generic;
using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 경로 표와 추격 중 표, 전이 표본. 방 재시작으로 지우지 않는다.
    /// </summary>
    public sealed class DataStorage
    {
        readonly Dictionary<RoomNodeId, JunctionStat> route = new Dictionary<RoomNodeId, JunctionStat>();
        readonly Dictionary<RoomNodeId, JunctionStat> chase = new Dictionary<RoomNodeId, JunctionStat>();
        readonly List<TransitionSample> samples = new List<TransitionSample>();

        public IReadOnlyList<TransitionSample> Samples => samples;

        public JunctionStat RouteOf(RoomNodeId junction)
        {
            return Get(route, junction);
        }

        public JunctionStat ChaseOf(RoomNodeId junction)
        {
            return Get(chase, junction);
        }

        public void AddSample(TransitionSample sample)
        {
            samples.Add(sample);
        }

        public void Clear()
        {
            route.Clear();
            chase.Clear();
            samples.Clear();
        }

        static JunctionStat Get(Dictionary<RoomNodeId, JunctionStat> table, RoomNodeId junction)
        {
            if (!table.TryGetValue(junction, out JunctionStat stat))
            {
                stat = new JunctionStat();
                table.Add(junction, stat);
            }

            return stat;
        }
    }
}
