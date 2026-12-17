using System;
using System.Collections.Generic;
using Doppelganger.Cleaning;
using UnityEngine;

namespace Doppelganger.Risk
{
    /// <summary>
    /// 배설물별 위험도를 더하고, 기준에 닿으면 강아지 발견 이벤트를 보낸다.
    /// 출구와 게임 오버는 처리하지 않는다.
    /// </summary>
    public class DogDiscoveryRisk : MonoBehaviour
    {
        [SerializeField] DogDiscoveryRiskSettings settings;

        readonly DiscoveryRiskMeter meter = new DiscoveryRiskMeter();
        readonly Dictionary<FecesPile, float> contribution = new Dictionary<FecesPile, float>();

        FecesSpawner spawner;
        int roomNumber = 1;

        public event Action<DogDiscoveredEvent> DogDiscovered;
        public float CurrentRisk => meter.Current;
        public float Threshold => settings.DiscoveryThreshold;
        public bool IsDogDiscovered => meter.IsDiscovered;

        void Awake()
        {
            spawner = GetComponent<FecesSpawner>();
            spawner.PilesSpawned += HandlePilesSpawned;
        }

        void OnDestroy()
        {
            if (spawner != null)
                spawner.PilesSpawned -= HandlePilesSpawned;

            UnsubscribeAll();
        }

        public float RiskOf(FecesPile pile)
        {
            if (pile == null || !contribution.TryGetValue(pile, out float amount))
                return 0f;

            return amount;
        }

        public void AddRisk(FecesPile pile, float amount)
        {
            if (pile == null || amount == 0f)
                return;

            if (contribution.TryGetValue(pile, out float already))
                contribution[pile] = already + amount;
            else
            {
                contribution.Add(pile, amount);
                pile.Cleaned += HandleCleaned;
            }

            if (meter.Add(amount, settings.DiscoveryThreshold))
                RaiseDiscovered(pile);
        }

        void HandlePilesSpawned(int enteredRoom)
        {
            roomNumber = enteredRoom;
            if (!settings.CarryAcrossRooms)
            {
                UnsubscribeAll();
                contribution.Clear();
                meter.Reset();
            }

            var piles = spawner.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                FecesPile pile = piles[i];
                if (pile == null || pile.IsCleaned || contribution.ContainsKey(pile))
                    continue;

                AddRisk(pile, settings.RiskPerUncleanedFeces);
            }

            Debug.Log($"임시: 강아지 발견 위험도 {meter.Current} / 기준 {settings.DiscoveryThreshold}");
        }

        void HandleCleaned(FecesPile pile)
        {
            if (!settings.CleaningRemovesContribution)
                return;

            if (!contribution.TryGetValue(pile, out float amount))
                return;

            meter.Remove(amount);
            contribution.Remove(pile);
            pile.Cleaned -= HandleCleaned;
        }

        void RaiseDiscovered(FecesPile source)
        {
            Debug.Log("임시: 강아지 발견 위험도가 기준에 도달했습니다. 게임 오버는 처리하지 않습니다.");
            DogDiscovered?.Invoke(new DogDiscoveredEvent
            {
                Risk = meter.Current,
                Threshold = settings.DiscoveryThreshold,
                RoomNumber = roomNumber,
                Source = source
            });
        }

        void UnsubscribeAll()
        {
            foreach (var pair in contribution)
            {
                if (pair.Key != null)
                    pair.Key.Cleaned -= HandleCleaned;
            }
        }
    }
}
