using Doppelganger.GameFlow;
using Doppelganger.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Doppelganger.Cleaning
{
    /// <summary>
    /// E를 1.5m 안에서 1초 유지하면 그 배설물을 치운다. 출구 조건은 보지 않는다.
    /// </summary>
    public class CleanInteraction : MonoBehaviour
    {
        [SerializeField] CleaningSettings settings;

        FecesSpawner spawner;
        PlayerMovement movement;
        FecesPile target;
        float progress;
        bool cleaning;

        public bool IsCleaning => cleaning;
        public float Progress01 => settings.CleanSeconds <= 0f ? 0f : progress / settings.CleanSeconds;
        public bool InCleanRange => FindInRange() != null;

        void Awake()
        {
            spawner = GetComponent<FecesSpawner>();
            movement = spawner.Player.GetComponent<PlayerMovement>();
            GetComponent<RoomSequence>().RoomEntered += HandleRoomEntered;
        }

        void OnDestroy()
        {
            RoomSequence sequence = GetComponent<RoomSequence>();
            if (sequence != null)
                sequence.RoomEntered -= HandleRoomEntered;
        }

        void Update()
        {
            bool held = Keyboard.current != null && Keyboard.current.eKey.isPressed;
            if (!cleaning)
            {
                if (!held)
                    return;

                target = FindInRange();
                if (target == null)
                    return;

                cleaning = true;
                progress = 0f;
                movement.IsMovementLocked = true;
            }

            if (!held || target == null || target.IsCleaned
                || SmellGuide.HorizontalDistance(spawner.Player.position, target.transform.position) > settings.CleanDistance)
            {
                Cancel();
                return;
            }

            progress += Time.deltaTime;
            if (progress < settings.CleanSeconds)
                return;

            target.MarkCleaned();
            Cancel();
        }

        void HandleRoomEntered(int roomNumber)
        {
            Cancel();
        }

        void Cancel()
        {
            cleaning = false;
            progress = 0f;
            target = null;
            if (movement != null)
                movement.IsMovementLocked = false;
        }

        FecesPile FindInRange()
        {
            FecesPile nearest = null;
            float best = settings.CleanDistance;
            var piles = spawner.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                FecesPile pile = piles[i];
                if (pile == null || pile.IsCleaned)
                    continue;

                float meters = SmellGuide.HorizontalDistance(spawner.Player.position, pile.transform.position);
                if (meters > best)
                    continue;

                best = meters;
                nearest = pile;
            }

            return nearest;
        }
    }
}
