using UnityEngine;

namespace Doppelganger.Ai
{
    /// <summary>
    /// 통계 학습에 쓰는 확정 상수. 신경망 가중치는 없다.
    /// </summary>
    [CreateAssetMenu(fileName = "LearningSettings", menuName = "Doppelganger/Learning Settings")]
    public class LearningSettings : ScriptableObject
    {
        [SerializeField] float recencyDecay = 1f;
        [SerializeField] float minPassages = 2f;
        [SerializeField] float blockThreshold = 0.5f;
        [SerializeField] float walkSpeed = 4f;
        [SerializeField] float sprintSpeed = 7.2f;
        [SerializeField] float decisionInterval = 0.2f;

        public float RecencyDecay => recencyDecay;
        public float MinPassages => minPassages;
        public float BlockThreshold => blockThreshold;
        public float WalkSpeed => walkSpeed;
        public float SprintSpeed => sprintSpeed;
        public float DecisionInterval => decisionInterval;
    }
}
