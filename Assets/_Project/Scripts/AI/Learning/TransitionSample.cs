using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 노드에 들어간 한 번의 이동. 간선 위의 연속 좌표는 저장하지 않는다.
    /// </summary>
    public struct TransitionSample
    {
        public RoomNodeId From;
        public RoomNodeId To;
        public Vector3 Position;
        public Vector3 Direction;
        public float Speed;
        public MoveMode Mode;
        public bool Turned;
        public bool Backtrack;
        public bool Branch;
        public bool AvoidedAi;
        public bool WhileChased;
    }
}
