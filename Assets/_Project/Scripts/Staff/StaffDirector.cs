using System;
using System.Collections.Generic;
using Doppelganger.Cleaning;
using Doppelganger.Level;
using Doppelganger.Risk;
using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 방의 직원을 만들고 경보와 강아지 발견 알림을 받는다.
    /// 도플갱어 학습 데이터는 읽거나 쓰지 않는다. 직원끼리 좌표를 넘기지 않는다.
    /// </summary>
    public class StaffDirector : MonoBehaviour
    {
        [SerializeField] StaffSettings settings;

        readonly List<StaffAgent> agents = new List<StaffAgent>();
        readonly Dictionary<FecesPile, StaffAgent> claims = new Dictionary<FecesPile, StaffAgent>();
        readonly HashSet<FecesPile> completed = new HashSet<FecesPile>();

        FecesSpawner spawner;
        RoomBuilder builder;
        DogDiscoveryRisk risk;
        GameFlow.RunProgress progress;
        int roomNumber = 1;

        public event Action<StaffSpottedEvent> PlayerSpotted;
        public event Action PlayerContacted;
        public event Action<DogDiscoveredEvent> DogDiscoveryReceived;
        public bool HasReceivedDogDiscovery { get; private set; }

        void Awake()
        {
            spawner = GetComponent<FecesSpawner>();
            builder = GetComponent<RoomBuilder>();
            risk = GetComponent<DogDiscoveryRisk>();
            progress = GetComponent<GameFlow.RunProgress>();
            spawner.PilesSpawned += HandlePilesSpawned;
            risk.DogDiscovered += HandleDogDiscovered;
        }

        void OnDestroy()
        {
            if (spawner != null)
                spawner.PilesSpawned -= HandlePilesSpawned;

            if (risk != null)
                risk.DogDiscovered -= HandleDogDiscovered;
        }

        public void NotifyPlayerContacted(StaffAgent agent)
        {
            Debug.Log("직원과 접촉했습니다.");
            PlayerContacted?.Invoke();
        }

        public void NotifyPlayerSpotted(StaffAgent agent)
        {
            Debug.Log("직원이 플레이어를 시야에서 새로 발견했습니다.");
            PlayerSpotted?.Invoke(new StaffSpottedEvent
            {
                RoomNumber = roomNumber,
                Staff = agent
            });
        }

        public FecesPile FindInvestigationTarget(Vector3 from, float distance, StaffAgent asker)
        {
            if (spawner == null)
                return null;

            FecesPile best = null;
            float bestDistance = distance;
            var piles = spawner.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                FecesPile pile = piles[i];
                if (pile == null || pile.IsCleaned || completed.Contains(pile))
                    continue;

                if (claims.TryGetValue(pile, out StaffAgent owner) && owner != asker)
                    continue;

                float gap = HorizontalDistance(from, pile.transform.position);
                if (gap > bestDistance)
                    continue;

                bestDistance = gap;
                best = pile;
            }

            return best;
        }

        public bool TryClaim(FecesPile pile, StaffAgent agent)
        {
            if (pile == null || completed.Contains(pile))
                return false;

            if (claims.TryGetValue(pile, out StaffAgent owner))
                return owner == agent;

            claims.Add(pile, agent);
            return true;
        }

        public void ReleaseClaim(FecesPile pile, StaffAgent agent)
        {
            if (pile == null)
                return;

            if (claims.TryGetValue(pile, out StaffAgent owner) && owner == agent)
                claims.Remove(pile);
        }

        public bool CompleteInvestigation(FecesPile pile, StaffAgent agent)
        {
            if (pile == null || pile.IsCleaned || completed.Contains(pile))
                return false;

            if (claims.TryGetValue(pile, out StaffAgent owner) && owner != agent)
                return false;

            claims.Remove(pile);
            completed.Add(pile);
            return true;
        }

        public void ReportInvestigation(FecesPile pile)
        {
            if (risk == null || settings == null)
                return;

            risk.AddRisk(pile, settings.InvestigationRisk);
        }

        void HandleDogDiscovered(DogDiscoveredEvent discovered)
        {
            HasReceivedDogDiscovery = true;
            Debug.Log("직원이 강아지 발견 이벤트를 받았습니다. 게임 오버는 처리하지 않습니다.");
            DogDiscoveryReceived?.Invoke(discovered);
        }

        void HandlePilesSpawned(int enteredRoom)
        {
            roomNumber = enteredRoom;
            ClearAgents();
            claims.Clear();
            completed.Clear();
            if (settings == null || builder == null || builder.Graph == null || spawner.Player == null)
                return;

            int count = settings.CountForRoom(enteredRoom);
            float moveSpeed = settings.SpeedForRoom(enteredRoom);
            if (progress != null && progress.TryCurrent(out Level.RoomDefinition definition))
            {
                count = definition.StaffCount;
                moveSpeed = definition.StaffSpeed;
            }
            if (count >= 1)
                Spawn(RoomNodeId.A, 0, 1, moveSpeed);

            if (count >= 2)
                Spawn(RoomNodeId.C, 2, -1, moveSpeed);
        }

        void Spawn(RoomNodeId startNode, int startIndex, int direction, float moveSpeed)
        {
            if (!builder.Graph.TryGetPosition(startNode, out Vector3 position))
                return;

            var staffObject = new GameObject($"Staff_{startNode}");
            staffObject.transform.SetParent(transform, false);
            var agent = staffObject.AddComponent<StaffAgent>();
            agent.Initialize(settings, builder.Graph, spawner.Player, this, position, startIndex, direction, moveSpeed);
            agents.Add(agent);
        }

        void ClearAgents()
        {
            for (int i = 0; i < agents.Count; i++)
            {
                if (agents[i] == null)
                    continue;

                agents[i].gameObject.SetActive(false);
                Destroy(agents[i].gameObject);
            }

            agents.Clear();
        }

        static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
