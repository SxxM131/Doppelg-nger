using UnityEngine;

namespace Doppelganger.Cleaning
{
    /// <summary>
    /// 배설물 청소와 냄새 독백에 쓰는 기획 수치.
    /// </summary>
    [CreateAssetMenu(fileName = "CleaningSettings", menuName = "Doppelganger/Cleaning Settings")]
    public class CleaningSettings : ScriptableObject
    {
        [SerializeField] float cleanSeconds = 1f;
        [SerializeField] float cleanDistance = 1.5f;
        [SerializeField] float besideDistance = 4f;
        [SerializeField] float closeDistance = 9f;
        [SerializeField] float monologueInterval = 2f;
        [SerializeField] float firstRoomInterval = 1f;
        [SerializeField] float subtitleSeconds = 2f;

        public float CleanSeconds => cleanSeconds;
        public float CleanDistance => cleanDistance;
        public float BesideDistance => besideDistance;
        public float CloseDistance => closeDistance;
        public float MonologueInterval => monologueInterval;
        public float FirstRoomInterval => firstRoomInterval;
        public float SubtitleSeconds => subtitleSeconds;
    }
}
