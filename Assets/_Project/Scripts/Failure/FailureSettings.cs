using UnityEngine;

namespace Doppelganger.Failure
{
    /// <summary>
    /// 실패 허용 횟수와 같은 순간 우선순위. 수치는 임시값이다.
    /// </summary>
    [CreateAssetMenu(fileName = "FailureSettings", menuName = "Doppelganger/Failure Settings")]
    public class FailureSettings : ScriptableObject
    {
        [Tooltip("임시값. 이 횟수에 도달하면 대체 엔딩.")]
        [SerializeField] int aiHitEndingCount = 3;

        [Tooltip("임시값. 이 횟수에 도달하면 실험체 엔딩.")]
        [SerializeField] int roundFailureEndingCount = 3;

        [Tooltip("임시값. 같은 순간에 여러 실패가 있으면 앞에 있는 종류만 처리한다.")]
        [SerializeField] FailureKind[] priority = { FailureKind.AiHit, FailureKind.RoundFailure };

        [Tooltip("임시값. 실패와 출구가 같은 순간이면 실패를 먼저 처리한다.")]
        [SerializeField] bool failuresBeforeEscape = true;

        [SerializeField] string replacementSentence = "AI가 당신의 자리를 차지했다";
        [SerializeField] string subjectSentence = "당신과 강아지는 실험 대상이 되었다";
        [SerializeField] string escapeSentence = "강아지와 함께 시설을 벗어났다";

        public int AiHitEndingCount => aiHitEndingCount;
        public int RoundFailureEndingCount => roundFailureEndingCount;
        public FailureKind[] Priority => priority;
        public bool FailuresBeforeEscape => failuresBeforeEscape;
        public string ReplacementSentence => replacementSentence;
        public string SubjectSentence => subjectSentence;
        public string EscapeSentence => escapeSentence;
    }
}
