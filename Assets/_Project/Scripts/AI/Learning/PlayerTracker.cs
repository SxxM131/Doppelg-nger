using System;
using System.Collections.Generic;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 노드 반경 안에 새로 들어가면 전이를 알린다. 시선 회전은 기록하지 않는다.
    /// </summary>
    public class PlayerTracker : MonoBehaviour
    {
        readonly List<GameObject> volumes = new List<GameObject>();

        RoomGraphDefinition graph;
        Transform player;

        public Transform Player => player;
        public RoomNodeId Current { get; private set; }
        public bool HasCurrent { get; private set; }
        public event Action<RoomNodeId, RoomNodeId> Transitioned;

        public void Initialize(RoomGraphDefinition roomGraph, Transform playerBody)
        {
            graph = roomGraph;
            player = playerBody;
        }

        public void RebuildVolumes()
        {
            ClearVolumes();
            HasCurrent = false;
            if (graph == null || graph.Nodes == null)
                return;

            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                RoomNode node = graph.Nodes[i];
                var volume = new GameObject($"NodeVolume_{node.Id}");
                volume.transform.SetParent(transform, false);
                volume.transform.position = node.Position;
                var sphere = volume.AddComponent<SphereCollider>();
                sphere.isTrigger = true;
                sphere.radius = graph.NodeRadius;
                var marker = volume.AddComponent<NodeVolume>();
                marker.Node = node.Id;
                marker.Tracker = this;
                volumes.Add(volume);
            }

            SeedCurrent();
        }

        public void NotifyEnter(RoomNodeId node)
        {
            if (!HasCurrent)
            {
                Current = node;
                HasCurrent = true;
                return;
            }

            if (node == Current)
                return;

            RoomNodeId from = Current;
            Current = node;
            Transitioned?.Invoke(from, node);
        }

        void SeedCurrent()
        {
            if (player == null)
                return;

            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                RoomNode node = graph.Nodes[i];
                if (RouteGraph.Horizontal(node.Position, player.position) > graph.NodeRadius)
                    continue;

                Current = node.Id;
                HasCurrent = true;
                return;
            }
        }

        void ClearVolumes()
        {
            for (int i = 0; i < volumes.Count; i++)
            {
                if (volumes[i] != null)
                    Destroy(volumes[i]);
            }

            volumes.Clear();
        }

        void OnDestroy()
        {
            ClearVolumes();
        }
    }
}
