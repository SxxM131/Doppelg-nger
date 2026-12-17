using System;
using Doppelganger.GameFlow;
using UnityEngine;

namespace Doppelganger.Cleaning
{
    /// <summary>
    /// 가장 가까운 미청소 배설물의 방향과 거리를 독백으로 알린다.
    /// </summary>
    public class SmellGuide : MonoBehaviour
    {
        [SerializeField] CleaningSettings settings;

        FecesSpawner spawner;
        RoomSequence sequence;
        int roomNumber = 1;
        float intervalTimer;
        SmellDirection lastDirection;
        bool hasLastDirection;
        int variant;
        float hideAt;

        public string Line { get; private set; }
        public bool LineVisible => Line != null && Time.time < hideAt;
        public event Action<string> LineSpoken;

        void Awake()
        {
            spawner = GetComponent<FecesSpawner>();
            sequence = GetComponent<RoomSequence>();
            sequence.RoomEntered += HandleRoomEntered;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= HandleRoomEntered;
        }

        void HandleRoomEntered(int enteredRoom)
        {
            roomNumber = enteredRoom;
            intervalTimer = 0f;
            hasLastDirection = false;
            variant = 0;
            Line = null;
        }

        void Update()
        {
            if (!TryNearest(out FecesPile pile, out float distance))
            {
                Line = null;
                hasLastDirection = false;
                return;
            }

            Vector3 toPile = pile.transform.position - spawner.Player.position;
            toPile.y = 0f;
            Vector3 forward = spawner.Player.forward;
            forward.y = 0f;
            float signedAngle = Vector3.SignedAngle(forward, toPile, Vector3.up);
            SmellDirection direction = SmellCue.DirectionFromSignedAngle(signedAngle);
            SmellDistance band = SmellCue.DistanceBand(distance, settings.BesideDistance, settings.CloseDistance);

            intervalTimer += Time.deltaTime;
            bool directionChanged = !hasLastDirection || direction != lastDirection;
            float interval = roomNumber == 1 ? settings.FirstRoomInterval : settings.MonologueInterval;
            if (!directionChanged && intervalTimer < interval)
                return;

            if (directionChanged)
                variant = 0;
            else
                variant++;

            lastDirection = direction;
            hasLastDirection = true;
            intervalTimer = 0f;
            Line = SmellCue.Line(direction, band, variant);
            hideAt = Time.time + settings.SubtitleSeconds;
            LineSpoken?.Invoke(Line);
        }

        bool TryNearest(out FecesPile nearest, out float distance)
        {
            nearest = null;
            distance = 0f;
            float best = float.MaxValue;
            var piles = spawner.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                FecesPile pile = piles[i];
                if (pile == null || pile.IsCleaned)
                    continue;

                float meters = HorizontalDistance(spawner.Player.position, pile.transform.position);
                if (meters >= best)
                    continue;

                best = meters;
                nearest = pile;
                distance = meters;
            }

            return nearest != null;
        }

        public static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
