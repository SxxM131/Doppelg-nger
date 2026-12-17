using Doppelganger.Level;
using Doppelganger.Player;
using Doppelganger.Staff;
using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 시야와 달리기 소리만 읽어 스냅샷으로 만든다.
    /// 직원 목표나 학습 데이터는 쓰지 않는다.
    /// </summary>
    public class AiPerception : MonoBehaviour
    {
        AiSettings settings;
        RoomGraphDefinition graph;
        Transform player;
        PlayerInputReader input;
        PlayerMovement movement;
        RoomNodeId heardNode;
        float heardAge;
        bool hasHeard;

        public void Initialize(AiSettings aiSettings, RoomGraphDefinition roomGraph, Transform playerBody)
        {
            settings = aiSettings;
            graph = roomGraph;
            player = playerBody;
            hasHeard = false;
            heardAge = 0f;
            if (playerBody == null)
                return;

            input = playerBody.GetComponent<PlayerInputReader>();
            movement = playerBody.GetComponent<PlayerMovement>();
        }

        public AiSnapshot Collect(float deltaTime)
        {
            var snapshot = new AiSnapshot();
            if (settings == null || player == null)
                return snapshot;

            ReadVision(ref snapshot);
            ReadHearing(ref snapshot, deltaTime);
            return snapshot;
        }

        void ReadVision(ref AiSnapshot snapshot)
        {
            Vector3 eye = transform.position + Vector3.up * settings.EyeHeight;
            Vector3 target = player.position + Vector3.up * settings.SightTargetHeight;
            if (!StaffSenses.IsInsideViewCone(eye, transform.forward, target, settings.ViewDistance, settings.ViewAngleDegrees))
                return;

            if (!StaffSenses.HasClearView(eye, target, player, transform))
                return;

            snapshot.SeesPlayer = true;
            snapshot.SeenMode = input != null && input.Sprint ? MoveMode.Sprint : MoveMode.Walk;
            if (StaffSenses.TryGetOccupiedNode(graph, player.position, out RoomNodeId node, out _))
            {
                snapshot.HasVisibleNode = true;
                snapshot.VisibleNode = node;
            }
        }

        void ReadHearing(ref AiSnapshot snapshot, float deltaTime)
        {
            bool sprinting = input != null
                && input.Sprint
                && input.Move.sqrMagnitude > 0.01f
                && (movement == null || !movement.IsMovementLocked);
            bool inRange = sprinting
                && StaffSenses.IsWithinHearing(transform.position, player.position, settings.HearingDistance);

            if (inRange && StaffSenses.TryGetOccupiedNode(graph, player.position, out RoomNodeId node, out _))
            {
                heardNode = node;
                heardAge = 0f;
                hasHeard = true;
            }
            else if (hasHeard)
            {
                heardAge += deltaTime;
            }

            if (!hasHeard)
                return;

            snapshot.HasHeardNode = true;
            snapshot.HeardNode = heardNode;
            snapshot.HeardAge = heardAge;
            snapshot.HeardSprint = heardAge <= settings.HearingMemorySeconds;
        }
    }
}
