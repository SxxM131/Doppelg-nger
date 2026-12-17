using System;
using Doppelganger.GameFlow;
using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 2번 방부터 도플갱어를 둔다. 직원과 학습 데이터를 주고받지 않는다.
    /// </summary>
    public class AiDirector : MonoBehaviour
    {
        [SerializeField] AiSettings settings;
        [SerializeField] Transform player;

        RoomSequence sequence;
        RoomBuilder builder;
        LearningManager learning;
        RunProgress progress;
        AIController controller;

        public event Action<PlayerCapturedEvent> PlayerCaptured;
        public AIController Controller => controller;

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            builder = GetComponent<RoomBuilder>();
            learning = GetComponent<LearningManager>();
            progress = GetComponent<RunProgress>();
            sequence.RoomEntered += HandleRoomEntered;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= HandleRoomEntered;

            UnbindActor();
        }

        void HandleRoomEntered(int roomNumber)
        {
            ClearActor();
            if (settings == null || player == null || builder == null || builder.Graph == null)
                return;

            if (roomNumber < settings.FirstActiveRoom)
                return;

            if (!builder.Graph.TryGetPosition(RoomNodeId.C, out Vector3 spawn))
                return;

            RoomAiPhase phase = RoomAiPhase.Ambush;
            bool preferC = false;
            if (progress != null && progress.TryCurrent(out RoomDefinition room))
            {
                phase = room.AiPhase;
                preferC = room.PreferExitFromC;
                if (phase == RoomAiPhase.Absent)
                    return;
            }
            else if (roomNumber < settings.FirstActiveRoom)
            {
                return;
            }

            var body = new GameObject("Doppelganger");
            body.transform.SetParent(transform, false);
            controller = body.AddComponent<AIController>();
            controller.Initialize(
                settings,
                learning != null ? learning.Settings : null,
                learning,
                builder.Graph,
                player,
                spawn,
                roomNumber,
                phase,
                preferC);
            if (controller.GetComponent<AiActor>() != null)
                controller.GetComponent<AiActor>().PlayerCaptured += HandleCaptured;
        }

        void HandleCaptured(PlayerCapturedEvent captured)
        {
            PlayerCaptured?.Invoke(captured);
        }

        void ClearActor()
        {
            UnbindActor();
            if (controller == null)
                return;

            controller.gameObject.SetActive(false);
            Destroy(controller.gameObject);
            controller = null;
        }

        void UnbindActor()
        {
            if (controller == null)
                return;

            var actor = controller.GetComponent<AiActor>();
            if (actor != null)
                actor.PlayerCaptured -= HandleCaptured;
        }
    }
}
