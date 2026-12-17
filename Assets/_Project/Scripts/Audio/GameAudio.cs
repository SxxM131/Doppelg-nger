using System.Collections.Generic;
using Doppelganger.Ai;
using Doppelganger.Cleaning;
using Doppelganger.Failure;
using Doppelganger.GameFlow;
using Doppelganger.Level;
using Doppelganger.Staff;
using UnityEngine;

namespace Doppelganger.Audio
{
    /// <summary>
    /// 방 환경음, 발소리, 경보, 청소, 냄새 안내의 자리표시 소리.
    /// 녹음된 대사는 없고, 짧은 음으로 같은 시점에 울린다.
    /// </summary>
    public class GameAudio : MonoBehaviour
    {
        const int AmbientCount = 10;
        const float StepGap = 0.38f;
        const float HearDistance = 14f;

        RoomSequence sequence;
        RoomBuilder room;
        FailureCoordinator failures;
        StaffDirector staff;
        SmellGuide smell;
        CleanInteraction cleaning;
        FecesSpawner feces;
        PlayerTracker tracker;
        AudioSource ambient;
        AudioSource machine;
        AudioSource effects;
        AudioClip alarmClip;
        AudioClip cleanStartClip;
        AudioClip cleanDoneClip;
        AudioClip smellClip;
        AudioClip aiStepClip;
        AudioClip staffStepClip;
        AudioClip machineClip;
        readonly AudioClip[] ambientClips = new AudioClip[AmbientCount];
        readonly Dictionary<Component, Vector3> lastPosition = new Dictionary<Component, Vector3>();
        readonly Dictionary<Component, float> nextStep = new Dictionary<Component, float>();
        bool wasCleaning;
        int ambientRoom = -1;

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            room = GetComponent<RoomBuilder>();
            failures = GetComponent<FailureCoordinator>();
            staff = GetComponent<StaffDirector>();
            smell = GetComponent<SmellGuide>();
            cleaning = GetComponent<CleanInteraction>();
            feces = GetComponent<FecesSpawner>();
            tracker = GetComponent<PlayerTracker>();

            alarmClip = Resources.Load<AudioClip>("alarm");
            cleanStartClip = Resources.Load<AudioClip>("clean_start");
            cleanDoneClip = Resources.Load<AudioClip>("clean_done");
            smellClip = Resources.Load<AudioClip>("smell");
            aiStepClip = Resources.Load<AudioClip>("ai_step");
            staffStepClip = Resources.Load<AudioClip>("staff_step");
            machineClip = Resources.Load<AudioClip>("ai_machine");
            for (int i = 0; i < AmbientCount; i++)
                ambientClips[i] = Resources.Load<AudioClip>("amb_" + i);

            ambient = gameObject.AddComponent<AudioSource>();
            ambient.loop = true;
            ambient.spatialBlend = 0f;
            ambient.playOnAwake = false;
            ambient.volume = 0.16f;

            machine = gameObject.AddComponent<AudioSource>();
            machine.loop = true;
            machine.spatialBlend = 0f;
            machine.playOnAwake = false;
            machine.clip = machineClip;

            effects = gameObject.AddComponent<AudioSource>();
            effects.spatialBlend = 0f;
            effects.playOnAwake = false;

            if (sequence != null)
                sequence.RoomEntered += HandleRoom;
            if (staff != null)
                staff.PlayerSpotted += HandleAlarm;
            if (smell != null)
                smell.LineSpoken += HandleSmell;
            if (feces != null)
                feces.PilesSpawned += HandlePiles;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= HandleRoom;
            if (staff != null)
                staff.PlayerSpotted -= HandleAlarm;
            if (smell != null)
                smell.LineSpoken -= HandleSmell;
            if (feces != null)
                feces.PilesSpawned -= HandlePiles;
        }

        void Update()
        {
            if (failures != null && failures.HasEnded)
            {
                ambient.Stop();
                machine.Stop();
                return;
            }

            PlayCleanStart();
            PlaySteps<StaffAgent>(staffStepClip);
            PlaySteps<AiActor>(aiStepClip);
            UpdateMachine();
        }

        void HandleRoom(int roomNumber)
        {
            int index = Mathf.Abs(roomNumber - 1) % AmbientCount;
            AudioClip clip = ambientClips[index];
            if (clip == null)
                return;

            if (ambientRoom == roomNumber && ambient.isPlaying && ambient.clip == clip)
                return;

            ambientRoom = roomNumber;
            ambient.clip = clip;
            ambient.Play();
            lastPosition.Clear();
            nextStep.Clear();
        }

        void HandleAlarm(StaffSpottedEvent spotted)
        {
            Play(alarmClip, 0.7f);
        }

        void HandleSmell(string line)
        {
            if (!string.IsNullOrEmpty(line))
                Play(smellClip, 0.35f);
        }

        void HandlePiles(int roomNumber)
        {
            if (feces == null)
                return;

            var piles = feces.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                if (piles[i] == null)
                    continue;

                piles[i].Cleaned -= HandleCleaned;
                piles[i].Cleaned += HandleCleaned;
            }
        }

        void HandleCleaned(FecesPile pile)
        {
            Play(cleanDoneClip, 0.55f);
        }

        void PlayCleanStart()
        {
            bool now = cleaning != null && cleaning.IsCleaning;
            if (now && !wasCleaning)
                Play(cleanStartClip, 0.45f);

            wasCleaning = now;
        }

        void PlaySteps<T>(AudioClip clip) where T : Component
        {
            if (clip == null)
                return;

            T[] bodies = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < bodies.Length; i++)
            {
                Transform body = bodies[i].transform;
                Component id = bodies[i];
                Vector3 now = body.position;
                if (!lastPosition.TryGetValue(id, out Vector3 previous))
                {
                    lastPosition[id] = now;
                    continue;
                }

                float moved = Horizontal(previous, now);
                lastPosition[id] = now;
                if (moved < 0.02f)
                    continue;

                if (nextStep.TryGetValue(id, out float ready) && Time.time < ready)
                    continue;

                nextStep[id] = Time.time + StepGap;
                Play(clip, Volume(now));
            }
        }

        void UpdateMachine()
        {
            if (machineClip == null || room == null || room.Graph == null || tracker == null || !tracker.HasCurrent)
            {
                machine.Stop();
                return;
            }

            AIController[] controllers = Object.FindObjectsByType<AIController>(FindObjectsSortMode.None);
            if (controllers.Length == 0)
            {
                machine.Stop();
                return;
            }

            if (!TryNearest(controllers[0].transform.position, out RoomNodeId aiNode))
            {
                machine.Stop();
                return;
            }

            bool same = aiNode == tracker.Current;
            bool neighbor = !same && SharesLink(tracker.Current, aiNode);
            if (!same && !neighbor)
            {
                machine.Stop();
                return;
            }

            machine.volume = same ? 0.42f : 0.2f;
            if (!machine.isPlaying)
                machine.Play();
        }

        bool TryNearest(Vector3 world, out RoomNodeId id)
        {
            id = default;
            var nodes = room.Graph.Nodes;
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < nodes.Count; i++)
            {
                float distance = Horizontal(nodes[i].Position, world);
                if (distance >= best)
                    continue;

                best = distance;
                id = nodes[i].Id;
                found = true;
            }

            return found;
        }

        bool SharesLink(RoomNodeId a, RoomNodeId b)
        {
            var links = room.Graph.Links;
            for (int i = 0; i < links.Count; i++)
            {
                RoomLink link = links[i];
                if ((link.A == a && link.B == b) || (link.A == b && link.B == a))
                    return true;
            }

            return false;
        }

        float Volume(Vector3 world)
        {
            if (tracker == null || tracker.Player == null)
                return 0.2f;

            float distance = Horizontal(tracker.Player.position, world);
            return Mathf.Clamp01(1f - distance / HearDistance) * 0.55f;
        }

        void Play(AudioClip clip, float volume)
        {
            if (clip == null || effects == null || volume <= 0.01f)
                return;

            effects.PlayOneShot(clip, volume);
        }

        static float Horizontal(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
