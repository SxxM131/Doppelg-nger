using System;
using System.Collections.Generic;
using Doppelganger.GameFlow;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Cleaning
{
    /// <summary>
    /// 방 진입마다 D, E, F에 배설물을 하나씩 만든다.
    /// </summary>
    public class FecesSpawner : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] Material fecesMaterial;

        readonly List<FecesPile> piles = new List<FecesPile>();
        RoomSequence sequence;
        RoomBuilder room;
        GameFlow.RunProgress progress;

        public IReadOnlyList<FecesPile> Piles => piles;
        public Transform Player => player;
        public event Action<int> PilesSpawned;

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            room = GetComponent<RoomBuilder>();
            progress = GetComponent<GameFlow.RunProgress>();
            sequence.RoomEntered += SpawnForRoom;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= SpawnForRoom;
        }

        void SpawnForRoom(int roomNumber)
        {
            Clear();
            RoomNodeId[] nodes = FecesNodes();
            for (int i = 0; i < nodes.Length; i++)
                Spawn(nodes[i]);

            PilesSpawned?.Invoke(roomNumber);
        }

        RoomNodeId[] FecesNodes()
        {
            if (progress != null && progress.TryCurrent(out Level.RoomDefinition definition)
                && definition.FecesNodes != null && definition.FecesNodes.Length > 0)
                return definition.FecesNodes;

            return new[] { RoomNodeId.D, RoomNodeId.E, RoomNodeId.F };
        }

        void Spawn(RoomNodeId node)
        {
            if (!room.Graph.TryGetPosition(node, out Vector3 position))
                return;

            var pileObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pileObject.name = "Feces_" + node;
            pileObject.transform.SetParent(transform, false);
            pileObject.transform.position = position + Vector3.up * 0.2f;
            pileObject.transform.localScale = Vector3.one * 0.35f;
            Collider body = pileObject.GetComponent<Collider>();
            if (body != null)
                Destroy(body);

            var renderer = pileObject.GetComponent<MeshRenderer>();
            if (fecesMaterial != null)
                renderer.sharedMaterial = fecesMaterial;

            piles.Add(pileObject.AddComponent<FecesPile>());
        }

        void Clear()
        {
            for (int i = 0; i < piles.Count; i++)
            {
                if (piles[i] != null)
                    Destroy(piles[i].gameObject);
            }

            piles.Clear();
        }
    }
}
