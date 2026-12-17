using Doppelganger.Level;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 출구 빈도, 반복, 달리기 비율, 가지 회피를 표에서 읽는다.
    /// </summary>
    public static class PatternAnalyzer
    {
        public static float Raw(JunctionStat stat, RoomNodeId exit)
        {
            if (stat == null || stat.Total <= 0f)
                return 0f;

            return stat.CountOf(exit) / stat.Total;
        }

        public static float BlockConfidence(JunctionStat stat, RoomNodeId exit, float minPassages)
        {
            if (stat == null || stat.Total < minPassages || stat.CountOf(exit) <= 0f)
                return 0f;

            return Raw(stat, exit);
        }

        public static float AssumedSpeed(JunctionStat stat, RoomNodeId exit, float walkSpeed, float sprintSpeed)
        {
            if (stat == null || stat.CountOf(exit) < 2f)
                return walkSpeed;

            float sprint = stat.SprintOf(exit) / stat.CountOf(exit);
            return sprint >= 0.5f ? sprintSpeed : walkSpeed;
        }

        public static bool TryMostUsed(JunctionStat stat, out RoomNodeId exit, out float count)
        {
            exit = default;
            count = 0f;
            if (stat == null)
                return false;

            bool found = false;
            foreach (var pair in stat.ExitCount)
            {
                if (pair.Value <= count)
                    continue;

                count = pair.Value;
                exit = pair.Key;
                found = true;
            }

            return found;
        }

        public static float BranchCount(JunctionStat stat)
        {
            if (stat == null)
                return 0f;

            return stat.CountOf(RoomNodeId.D) + stat.CountOf(RoomNodeId.E) + stat.CountOf(RoomNodeId.F);
        }

        public static bool IsBranch(RoomNodeId node)
        {
            return node == RoomNodeId.D || node == RoomNodeId.E || node == RoomNodeId.F;
        }

        public static bool IsTurn(UnityEngine.Vector3 previousDirection, UnityEngine.Vector3 nextDirection)
        {
            if (previousDirection.sqrMagnitude < 0.0001f || nextDirection.sqrMagnitude < 0.0001f)
                return false;

            return UnityEngine.Vector3.Dot(previousDirection.normalized, nextDirection.normalized) < 0.5f;
        }
    }
}
