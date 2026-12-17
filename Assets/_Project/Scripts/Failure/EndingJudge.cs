namespace Doppelganger.Failure
{
    /// <summary>
    /// 횟수와 설정 기준으로 엔딩을 고른다. 방 재시작은 하지 않는다.
    /// </summary>
    public static class EndingJudge
    {
        public static EndingKind AfterAiHit(int hits, int endingCount)
        {
            if (endingCount > 0 && hits >= endingCount)
                return EndingKind.Replacement;

            return EndingKind.None;
        }

        public static EndingKind AfterRoundFailure(int failures, int endingCount)
        {
            if (endingCount > 0 && failures >= endingCount)
                return EndingKind.Subject;

            return EndingKind.None;
        }

        public static bool TryChoose(bool aiHit, bool roundFailure, FailureKind[] priority, out FailureKind chosen)
        {
            if (priority != null)
            {
                for (int i = 0; i < priority.Length; i++)
                {
                    if (priority[i] == FailureKind.AiHit && aiHit)
                    {
                        chosen = FailureKind.AiHit;
                        return true;
                    }

                    if (priority[i] == FailureKind.RoundFailure && roundFailure)
                    {
                        chosen = FailureKind.RoundFailure;
                        return true;
                    }
                }
            }

            if (aiHit)
            {
                chosen = FailureKind.AiHit;
                return true;
            }

            if (roundFailure)
            {
                chosen = FailureKind.RoundFailure;
                return true;
            }

            chosen = default;
            return false;
        }
    }
}
