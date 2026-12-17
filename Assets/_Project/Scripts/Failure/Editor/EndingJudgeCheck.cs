using UnityEditor;
using UnityEngine;

namespace Doppelganger.Failure.Editor
{
    public static class EndingJudgeCheck
    {
        public static void Run()
        {
            bool underHit = EndingJudge.AfterAiHit(2, 3) == EndingKind.None;
            bool hitEnding = EndingJudge.AfterAiHit(3, 3) == EndingKind.Replacement;
            bool underRound = EndingJudge.AfterRoundFailure(2, 3) == EndingKind.None;
            bool roundEnding = EndingJudge.AfterRoundFailure(3, 3) == EndingKind.Subject;

            var aiFirst = new[] { FailureKind.AiHit, FailureKind.RoundFailure };
            var roundFirst = new[] { FailureKind.RoundFailure, FailureKind.AiHit };
            bool choseAi = EndingJudge.TryChoose(true, true, aiFirst, out FailureKind ai)
                && ai == FailureKind.AiHit;
            bool choseRound = EndingJudge.TryChoose(true, true, roundFirst, out FailureKind round)
                && round == FailureKind.RoundFailure;
            bool none = !EndingJudge.TryChoose(false, false, aiFirst, out _);

            var record = new RunRecord();
            record.AddAiHit();
            record.AddRoundFailure();
            record.AddRoundFailure();
            bool counted = record.AiHits == 1 && record.RoundFailures == 2;

            bool passed = underHit && hitEnding && underRound && roundEnding
                && choseAi && choseRound && none && counted;

            if (!passed)
            {
                Debug.LogError("ENDING_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("ENDING_CHECK_OK");
            EditorApplication.Exit(0);
        }
    }
}
