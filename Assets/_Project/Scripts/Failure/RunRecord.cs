namespace Doppelganger.Failure
{
    /// <summary>
    /// 한 판의 피격 횟수와 라운드 실패 횟수. 방 재시작으로 지우지 않는다.
    /// </summary>
    public sealed class RunRecord
    {
        public int AiHits { get; private set; }
        public int RoundFailures { get; private set; }

        public void AddAiHit()
        {
            AiHits++;
        }

        public void AddRoundFailure()
        {
            RoundFailures++;
        }

        public void Clear()
        {
            AiHits = 0;
            RoundFailures = 0;
        }
    }
}
