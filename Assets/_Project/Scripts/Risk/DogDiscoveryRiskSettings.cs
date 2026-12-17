using UnityEngine;

namespace Doppelganger.Risk
{
    /// <summary>
    /// 강아지 발견 위험도의 임시 설정. 여기 값은 최종 규칙이 아니다.
    /// </summary>
    [CreateAssetMenu(fileName = "DogDiscoveryRiskSettings", menuName = "Doppelganger/Dog Discovery Risk Settings")]
    public class DogDiscoveryRiskSettings : ScriptableObject
    {
        [Header("임시값")]
        [Tooltip("임시값. 치우지 않은 배설물 하나가 더하는 위험도. 최종 증가량이 아니다.")]
        [SerializeField] float riskPerUncleanedFeces = 1f;

        [Tooltip("임시값. 이 값 이상이면 발견 이벤트가 난다. 최종 기준이 아니다.")]
        [SerializeField] float discoveryThreshold = 4f;

        [Tooltip("임시값. 켜면 위험도가 다음 방으로 넘어간다. 최종 규칙이 아니다.")]
        [SerializeField] bool carryAcrossRooms;

        [Tooltip("임시값. 켜면 청소한 배설물이 더했던 위험도를 뺀다. 최종 규칙이 아니다.")]
        [SerializeField] bool cleaningRemovesContribution;

        public float RiskPerUncleanedFeces => riskPerUncleanedFeces;
        public float DiscoveryThreshold => discoveryThreshold;
        public bool CarryAcrossRooms => carryAcrossRooms;
        public bool CleaningRemovesContribution => cleaningRemovesContribution;
    }
}
