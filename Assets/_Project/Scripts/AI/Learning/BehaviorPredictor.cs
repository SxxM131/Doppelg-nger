using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    public struct RoutePrediction
    {
        public bool Found;
        public RoomNodeId Node;
        public float AssumedSpeed;
    }

    /// <summary>
    /// 기억과 마지막 인지 노드로 막을 출구를 고른다. 플레이어 좌표는 쓰지 않는다.
    /// </summary>
    public static class BehaviorPredictor
    {
        public static RoutePrediction Predict(
            DataStorage memory,
            RoomGraphDefinition graph,
            RoomNodeId origin,
            bool preferExitFromC,
            bool useChaseTable,
            float minPassages,
            float blockThreshold,
            float walkSpeed,
            float sprintSpeed)
        {
            var candidates = new List<RouteCandidate>();
            if (memory == null || graph == null)
                return default;

            int originDepth = RouteGraph.Depth(graph, origin);
            foreach (RoomNodeId junction in Junctions(graph))
            {
                int depth = RouteGraph.Depth(graph, junction);
                bool ahead = depth > originDepth || junction == origin;
                if (!ahead || !RouteGraph.IsJunction(graph, junction))
                    continue;

                JunctionStat stat = useChaseTable && memory.ChaseOf(junction).Total >= minPassages
                    ? memory.ChaseOf(junction)
                    : memory.RouteOf(junction);

                List<RoomNodeId> neighbors = RouteGraph.Neighbors(graph, junction);
                for (int i = 0; i < neighbors.Count; i++)
                {
                    RoomNodeId exit = neighbors[i];
                    float confidence = PatternAnalyzer.BlockConfidence(stat, exit, minPassages);
                    if (confidence < blockThreshold)
                        continue;

                    candidates.Add(new RouteCandidate
                    {
                        Exit = exit,
                        Junction = junction,
                        Confidence = confidence,
                        Depth = RouteGraph.Depth(graph, exit),
                        Rank = RouteGraph.FixedRank(exit),
                        FromC = preferExitFromC && junction == RoomNodeId.C,
                        Speed = PatternAnalyzer.AssumedSpeed(stat, exit, walkSpeed, sprintSpeed)
                    });
                }
            }

            if (candidates.Count == 0)
                return default;

            candidates.Sort(Compare);
            return new RoutePrediction
            {
                Found = true,
                Node = candidates[0].Exit,
                AssumedSpeed = candidates[0].Speed
            };
        }

        public static float TimeTo(RoomGraphDefinition graph, Vector3 from, RoomNodeId to, float speed)
        {
            if (speed <= 0f || !RouteGraph.TryPathLength(graph, from, to, out float length))
                return float.PositiveInfinity;

            return length / speed;
        }

        static int Compare(RouteCandidate a, RouteCandidate b)
        {
            if (a.FromC != b.FromC)
                return a.FromC ? -1 : 1;

            int confidence = b.Confidence.CompareTo(a.Confidence);
            if (confidence != 0)
                return confidence;

            int depth = a.Depth.CompareTo(b.Depth);
            if (depth != 0)
                return depth;

            return a.Rank.CompareTo(b.Rank);
        }

        static List<RoomNodeId> Junctions(RoomGraphDefinition graph)
        {
            var junctions = new List<RoomNodeId>();
            if (graph.Nodes == null)
                return junctions;

            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                RoomNodeId id = graph.Nodes[i].Id;
                if (RouteGraph.IsJunction(graph, id))
                    junctions.Add(id);
            }

            return junctions;
        }

        struct RouteCandidate
        {
            public RoomNodeId Exit;
            public RoomNodeId Junction;
            public float Confidence;
            public int Depth;
            public int Rank;
            public bool FromC;
            public float Speed;
        }
    }
}
