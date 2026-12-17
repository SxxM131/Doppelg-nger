namespace Doppelganger.Risk
{
    /// <summary>
    /// 위험도 합과 기준 비교. 기준을 넘는 순간 한 번만 발견으로 표시한다.
    /// </summary>
    public class DiscoveryRiskMeter
    {
        public float Current { get; private set; }
        public bool IsDiscovered { get; private set; }

        public bool Add(float amount, float threshold)
        {
            if (amount == 0f)
                return false;

            Current += amount;
            if (Current < 0f)
                Current = 0f;

            return MarkDiscovered(threshold);
        }

        public void Remove(float amount)
        {
            Current -= amount;
            if (Current < 0f)
                Current = 0f;
        }

        public bool MarkDiscovered(float threshold)
        {
            if (IsDiscovered || Current < threshold)
                return false;

            IsDiscovered = true;
            return true;
        }

        public void Reset()
        {
            Current = 0f;
            IsDiscovered = false;
        }
    }
}
