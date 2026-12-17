using System;
using System.Collections.Generic;
using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 방들이 공유하는 이동 구조. 재질과 크기는 들어 있지 않다.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomGraph", menuName = "Doppelganger/Room Graph")]
    public class RoomGraphDefinition : ScriptableObject
    {
        [SerializeField] RoomNode[] nodes;
        [SerializeField] RoomLink[] links;

        [Tooltip("기술 명세서의 노드 판정 반경.")]
        [SerializeField] float nodeRadius = 1.5f;

        public float NodeRadius => nodeRadius;
        public IReadOnlyList<RoomNode> Nodes => nodes;
        public IReadOnlyList<RoomLink> Links => links;

        public bool TryGetPosition(RoomNodeId id, out Vector3 position)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].Id != id)
                    continue;

                position = nodes[i].Position;
                return true;
            }

            position = default;
            return false;
        }
    }

    [Serializable]
    public struct RoomNode
    {
        [SerializeField] RoomNodeId id;
        [SerializeField] Vector3 position;

        public RoomNodeId Id => id;
        public Vector3 Position => position;
    }

    [Serializable]
    public struct RoomLink
    {
        [SerializeField] RoomNodeId a;
        [SerializeField] RoomNodeId b;

        public RoomNodeId A => a;
        public RoomNodeId B => b;
    }
}
