using Doppelganger.Ai;
using Doppelganger.GameFlow;
using Doppelganger.Player;
using Doppelganger.Risk;
using Doppelganger.Staff;
using Doppelganger.Timer;
using UnityEngine;

namespace Doppelganger.Failure
{
    /// <summary>
    /// 실패를 세고, 기준 미만이면 같은 방을 다시 시작한다. 학습 저장소는 유지한다.
    /// </summary>
    public class FailureCoordinator : MonoBehaviour
    {
        [SerializeField] FailureSettings settings;

        readonly RunRecord record = new RunRecord();

        RoomSequence sequence;
        RoomTimer timer;
        AiDirector ai;
        StaffDirector staff;
        DogDiscoveryRisk risk;
        LearningManager learning;
        EndingView endingView;
        bool aiPending;
        bool roundPending;
        bool ended;

        public int AiHits => record.AiHits;
        public int RoundFailures => record.RoundFailures;
        public bool HasEnded => ended;
        public FailureSettings Rules => settings;

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            timer = GetComponent<RoomTimer>();
            ai = GetComponent<AiDirector>();
            staff = GetComponent<StaffDirector>();
            risk = GetComponent<DogDiscoveryRisk>();
            learning = GetComponent<LearningManager>();
            endingView = gameObject.AddComponent<EndingView>();

            if (ai != null)
                ai.PlayerCaptured += HandleAiCaptured;

            if (staff != null)
                staff.PlayerContacted += HandleRoundFailure;

            if (risk != null)
                risk.DogDiscovered += HandleDogDiscovered;

            if (timer != null)
                timer.Expired += HandleTimeExpired;
        }

        void OnDestroy()
        {
            if (ai != null)
                ai.PlayerCaptured -= HandleAiCaptured;

            if (staff != null)
                staff.PlayerContacted -= HandleRoundFailure;

            if (risk != null)
                risk.DogDiscovered -= HandleDogDiscovered;

            if (timer != null)
                timer.Expired -= HandleTimeExpired;
        }

        void LateUpdate()
        {
            if (ended || sequence == null)
                return;

            bool exitRequested = sequence.ExitRequested;
            bool failureFirst = settings == null || settings.FailuresBeforeEscape;
            if (failureFirst && EndingJudge.TryChoose(aiPending, roundPending, settings != null ? settings.Priority : null, out FailureKind failure))
            {
                aiPending = false;
                roundPending = false;
                sequence.ClearExitRequest();
                Apply(failure);
                return;
            }

            if (exitRequested)
            {
                sequence.ClearExitRequest();
                if (sequence.IsLastRoom)
                    BeginEnding(EndingKind.Escape);
                else
                    sequence.AdvanceRoom();
                return;
            }

            if (EndingJudge.TryChoose(aiPending, roundPending, settings != null ? settings.Priority : null, out FailureKind later))
            {
                aiPending = false;
                roundPending = false;
                Apply(later);
            }
        }

        void HandleAiCaptured(PlayerCapturedEvent captured)
        {
            if (!ended)
                aiPending = true;
        }

        void HandleRoundFailure()
        {
            if (!ended)
                roundPending = true;
        }

        void HandleDogDiscovered(DogDiscoveredEvent discovered)
        {
            HandleRoundFailure();
        }

        void HandleTimeExpired()
        {
            HandleRoundFailure();
        }

        void Apply(FailureKind kind)
        {
            if (kind == FailureKind.AiHit)
            {
                record.AddAiHit();
                Debug.Log($"AI 피격 {record.AiHits}회. 학습 데이터는 유지합니다.");
                EndingKind ending = EndingJudge.AfterAiHit(record.AiHits, settings != null ? settings.AiHitEndingCount : 0);
                if (ending == EndingKind.None)
                    sequence.RestartRoom();
                else
                    BeginEnding(ending);
                return;
            }

            record.AddRoundFailure();
            Debug.Log($"라운드 실패 {record.RoundFailures}회. 학습 데이터는 유지합니다.");
            EndingKind subject = EndingJudge.AfterRoundFailure(
                record.RoundFailures,
                settings != null ? settings.RoundFailureEndingCount : 0);
            if (subject == EndingKind.None)
                sequence.RestartRoom();
            else
                BeginEnding(subject);
        }

        void BeginEnding(EndingKind ending)
        {
            ended = true;
            aiPending = false;
            roundPending = false;
            sequence.EnterEnding();
            if (learning != null)
                learning.ClearForEnding();

            string sentence = Sentence(ending);
            Debug.Log(sentence);
            if (endingView != null)
                endingView.Show(ending, sentence);

            StopPlayer();
            StopStaff();
        }

        string Sentence(EndingKind ending)
        {
            if (settings == null)
                return ending.ToString();

            if (ending == EndingKind.Replacement)
                return settings.ReplacementSentence;

            if (ending == EndingKind.Subject)
                return settings.SubjectSentence;

            return settings.EscapeSentence;
        }

        static void StopPlayer()
        {
            PlayerMovement[] movement = Object.FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
            for (int i = 0; i < movement.Length; i++)
                movement[i].enabled = false;

            PlayerLook[] look = Object.FindObjectsByType<PlayerLook>(FindObjectsSortMode.None);
            for (int i = 0; i < look.Length; i++)
                look[i].enabled = false;
        }

        static void StopStaff()
        {
            StaffAgent[] agents = Object.FindObjectsByType<StaffAgent>(FindObjectsSortMode.None);
            for (int i = 0; i < agents.Length; i++)
                agents[i].enabled = false;
        }
    }
}
