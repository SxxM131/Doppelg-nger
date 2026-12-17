using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 방의 보이는 것. 그래프와 분리해서 방마다 바꿀 수 있다.
    /// 길이와 폭 중 기획서에 없는 값은 임시값이다.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomVisualProfile", menuName = "Doppelganger/Room Visual Profile")]
    public class RoomVisualProfile : ScriptableObject
    {
        [SerializeField] Material floorMaterial;
        [SerializeField] Material wallMaterial;

        [Header("임시값")]
        [Tooltip("임시값. 기획서에 통로 폭이 없다.")]
        [SerializeField] float corridorWidth = 3f;

        [Tooltip("임시값. 기획서에 벽 높이가 없다.")]
        [SerializeField] float wallHeight = 3f;

        [Tooltip("임시값. 기획서에 벽 두께가 없다.")]
        [SerializeField] float wallThickness = 0.3f;

        [Tooltip("임시값. 기획서에 바닥 두께가 없다.")]
        [SerializeField] float floorThickness = 0.2f;

        public Material FloorMaterial => floorMaterial;
        public Material WallMaterial => wallMaterial;
        public float CorridorWidth => corridorWidth;
        public float WallHeight => wallHeight;
        public float WallThickness => wallThickness;
        public float FloorThickness => floorThickness;
    }
}
