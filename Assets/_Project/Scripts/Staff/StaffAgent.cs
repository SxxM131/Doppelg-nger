using System.Collections.Generic;
using Doppelganger.Level;
using Doppelganger.Player;
using UnityEngine;

namespace Doppelganger.Staff
{
    /// <summary>
    /// 직원 한 명. 순찰, 시야, 소리 위치, 배설물 조사만 한다.
    /// 플레이어 좌표는 시야 판정과 소리가 난 순간에만 읽고, 그 뒤엔 저장한 노드로 간다.
    /// </summary>
    public class StaffAgent : MonoBehaviour
    {
        const float BodyRadius = 0.3f;
        const float BodyHeight = 1.8f;

        readonly List<Vector3> patrol = new List<Vector3>();
        readonly List<Vector3> route = new List<Vector3>();

        StaffSettings settings;
        RoomGraphDefinition graph;
        Transform player;
        PlayerInputReader input;
        PlayerMovement movement;
        StaffDirector director;
        CapsuleCollider body;
        int patrolIndex;
        int patrolDirection = 1;
        float speed;
        float stateTimer;
        Vector3 goal;
        bool hasGoal;
        Vector3 lastSeenNode;
        bool hasLastSeen;
        bool seeing;
        bool contacted;
        int routeIndex;
        Cleaning.FecesPile investigating;

        public StaffState State { get; private set; } = StaffState.Patrol;

        public void Initialize(
            StaffSettings staffSettings,
            RoomGraphDefinition roomGraph,
            Transform playerBody,
            StaffDirector staffDirector,
            Vector3 worldPosition,
            int startIndex,
            int direction,
            float moveSpeed)
        {
            settings = staffSettings;
            graph = roomGraph;
            player = playerBody;
            director = staffDirector;
            speed = moveSpeed;
            patrolDirection = direction >= 0 ? 1 : -1;

            if (playerBody != null)
            {
                input = playerBody.GetComponent<PlayerInputReader>();
                movement = playerBody.GetComponent<PlayerMovement>();
            }

            body = gameObject.AddComponent<CapsuleCollider>();
            body.height = BodyHeight;
            body.radius = BodyRadius;
            body.center = new Vector3(0f, BodyHeight * 0.5f, 0f);

            Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;

            CreateVisual();
            transform.position = worldPosition;
            BuildPatrol(startIndex);
            FaceNextPatrolNode();
        }

        void Update()
        {
            if (settings == null || player == null || director == null)
                return;

            bool seesNow = CanSeePlayer();
            if (seesNow && !seeing)
                director.NotifyPlayerSpotted(this);

            seeing = seesNow;
            if (seeing)
                RememberVisibleNode();

            Decide();
            Act();
            TryContact();
        }

        void TryContact()
        {
            if (contacted || settings.ContactDistance <= 0f)
                return;

            float dx = player.position.x - transform.position.x;
            float dz = player.position.z - transform.position.z;
            float limit = settings.ContactDistance;
            if (dx * dx + dz * dz > limit * limit)
                return;

            contacted = true;
            director.NotifyPlayerContacted(this);
        }

        bool CanSeePlayer()
        {
            Vector3 eye = transform.position + Vector3.up * settings.EyeHeight;
            Vector3 target = player.position + Vector3.up * settings.SightTargetHeight;
            if (!StaffSenses.IsInsideViewCone(eye, transform.forward, target, settings.ViewDistance, settings.ViewAngleDegrees))
                return false;

            return StaffSenses.HasClearView(eye, target, player, transform);
        }

        void RememberVisibleNode()
        {
            if (!StaffSenses.TryGetOccupiedNode(graph, player.position, out _, out Vector3 node))
                return;

            lastSeenNode = node;
            hasLastSeen = true;
        }

        void Decide()
        {
            if (seeing)
            {
                EnterChase();
                return;
            }

            if (KeepInvestigating())
                return;

            if (State == StaffState.Chase)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer > 0f)
                    return;

                EnterLook();
                return;
            }

            if (State == StaffState.Hear)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer > 0f)
                    return;

                State = StaffState.Patrol;
            }

            if (TryStartHear())
                return;

            if (State == StaffState.Look)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer > 0f)
                    return;

                State = StaffState.Patrol;
            }

            if (TryBeginInvestigation())
                return;

            State = StaffState.Patrol;
        }

        void Act()
        {
            switch (State)
            {
                case StaffState.Patrol:
                    AdvancePatrol();
                    FollowRoute();
                    break;
                case StaffState.Hear:
                case StaffState.Chase:
                    FollowRoute();
                    break;
                case StaffState.Investigate:
                    FollowRoute();
                    TickInvestigation();
                    break;
            }
        }

        void EnterChase()
        {
            ReleaseInvestigation();
            State = StaffState.Chase;
            stateTimer = settings.ChaseLostSeconds;
            if (hasLastSeen)
                SetGoal(lastSeenNode);
        }

        void EnterLook()
        {
            State = StaffState.Look;
            stateTimer = settings.LookSeconds;
            if (hasLastSeen)
                SetGoal(lastSeenNode);
        }

        bool KeepInvestigating()
        {
            if (State != StaffState.Investigate)
                return false;

            if (investigating == null || investigating.IsCleaned)
            {
                ReleaseInvestigation();
                State = StaffState.Patrol;
                return false;
            }

            return true;
        }

        bool TryStartHear()
        {
            if (!TryReadSoundPosition(out Vector3 soundPosition))
                return false;

            State = StaffState.Hear;
            stateTimer = settings.HearSeconds;
            SetGoal(soundPosition);
            return true;
        }

        bool TryReadSoundPosition(out Vector3 soundPosition)
        {
            soundPosition = default;
            if (input == null || !input.Sprint || input.Move.sqrMagnitude <= 0.01f)
                return false;

            if (movement != null && movement.IsMovementLocked)
                return false;

            if (!StaffSenses.IsWithinHearing(transform.position, player.position, settings.HearingDistance))
                return false;

            if (StaffSenses.TryGetOccupiedNode(graph, player.position, out _, out Vector3 node))
                soundPosition = node;
            else
            {
                soundPosition = player.position;
                soundPosition.y = transform.position.y;
            }

            return true;
        }

        bool TryBeginInvestigation()
        {
            Cleaning.FecesPile pile = director.FindInvestigationTarget(transform.position, settings.InvestigateDistance, this);
            if (pile == null || !director.TryClaim(pile, this))
                return false;

            investigating = pile;
            State = StaffState.Investigate;
            stateTimer = settings.InvestigateSeconds;
            SetGoal(pile.transform.position);
            return true;
        }

        void TickInvestigation()
        {
            if (investigating == null)
                return;

            if (HorizontalDistance(investigating.transform.position) > settings.WaypointArriveDistance)
                return;

            stateTimer -= Time.deltaTime;
            if (stateTimer > 0f)
                return;

            Cleaning.FecesPile pile = investigating;
            investigating = null;
            if (director.CompleteInvestigation(pile, this))
                director.ReportInvestigation(pile);

            State = StaffState.Patrol;
        }

        void ReleaseInvestigation()
        {
            if (investigating == null)
                return;

            director.ReleaseClaim(investigating, this);
            investigating = null;
        }

        void AdvancePatrol()
        {
            if (patrol.Count == 0)
                return;

            if (HorizontalDistance(patrol[patrolIndex]) <= settings.WaypointArriveDistance)
            {
                int next = patrolIndex + patrolDirection;
                if (next < 0 || next >= patrol.Count)
                {
                    patrolDirection = -patrolDirection;
                    next = patrolIndex + patrolDirection;
                }

                if (next >= 0 && next < patrol.Count)
                    patrolIndex = next;
            }

            SetGoal(patrol[patrolIndex]);
        }

        void SetGoal(Vector3 world)
        {
            world.y = transform.position.y;
            if (hasGoal && (world - goal).sqrMagnitude < 0.0001f)
                return;

            goal = world;
            hasGoal = true;
            StaffRoute.Fill(graph, transform.position, goal, route);
            routeIndex = 0;
        }

        void FollowRoute()
        {
            if (route.Count == 0)
                return;

            Vector3 point = route[Mathf.Clamp(routeIndex, 0, route.Count - 1)];
            MoveToward(point);
            if (HorizontalDistance(point) > settings.WaypointArriveDistance)
                return;

            if (routeIndex < route.Count - 1)
                routeIndex++;
        }

        void MoveToward(Vector3 target)
        {
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.001f)
                return;

            Vector3 direction = delta / distance;
            float step = Mathf.Min(speed * Time.deltaTime, distance);
            if (body != null)
                body.enabled = false;

            Vector3 bottom = transform.position + Vector3.up * BodyRadius;
            Vector3 top = transform.position + Vector3.up * (BodyHeight - BodyRadius);
            RaycastHit[] hits = Physics.CapsuleCastAll(bottom, top, BodyRadius * 0.9f, direction, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float blocked = step;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].normal.y >= 0.5f)
                    continue;

                if (hits[i].distance < blocked)
                    blocked = hits[i].distance;
            }

            if (blocked < step)
                step = Mathf.Max(0f, blocked - 0.05f);

            if (body != null)
                body.enabled = true;

            transform.position += direction * step;
            transform.rotation = Quaternion.LookRotation(direction);
        }

        void BuildPatrol(int startIndex)
        {
            patrol.Clear();
            AddPatrolNode(RoomNodeId.A);
            AddPatrolNode(RoomNodeId.B);
            AddPatrolNode(RoomNodeId.C);
            if (patrol.Count == 0)
                return;

            patrolIndex = Mathf.Clamp(startIndex, 0, patrol.Count - 1);
        }

        void AddPatrolNode(RoomNodeId id)
        {
            if (graph != null && graph.TryGetPosition(id, out Vector3 position))
                patrol.Add(position);
        }

        void FaceNextPatrolNode()
        {
            if (patrol.Count == 0)
                return;

            int next = patrolIndex + patrolDirection;
            if (next < 0 || next >= patrol.Count)
                next = patrolIndex - patrolDirection;

            if (next < 0 || next >= patrol.Count)
                return;

            Vector3 direction = patrol[next] - patrol[patrolIndex];
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        void CreateVisual()
        {
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Body";
            Destroy(visual.GetComponent<Collider>());
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, BodyHeight * 0.5f, 0f);
            visual.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return;

            var material = new Material(shader);
            material.SetColor("_BaseColor", new Color(0.16f, 0.32f, 0.62f));
            visual.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        float HorizontalDistance(Vector3 world)
        {
            float dx = world.x - transform.position.x;
            float dz = world.z - transform.position.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        void OnDrawGizmosSelected()
        {
            if (settings == null)
                return;

            Vector3 eye = transform.position + Vector3.up * settings.EyeHeight;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
                return;

            forward.Normalize();
            Quaternion left = Quaternion.AngleAxis(-settings.ViewAngleDegrees * 0.5f, Vector3.up);
            Quaternion right = Quaternion.AngleAxis(settings.ViewAngleDegrees * 0.5f, Vector3.up);
            Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.9f);
            Gizmos.DrawLine(eye, eye + left * forward * settings.ViewDistance);
            Gizmos.DrawLine(eye, eye + right * forward * settings.ViewDistance);
        }
    }
}
