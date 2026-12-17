using System;
using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 방 하나의 분위기, 배설물, 직원, AI 단계. 이동 그래프는 공유한다.
    /// </summary>
    [Serializable]
    public class RoomDefinition
    {
        [SerializeField] string roomName = "Room";
        [SerializeField] Color floorColor = new Color(0.35f, 0.38f, 0.42f, 1f);
        [SerializeField] Color wallColor = new Color(0.22f, 0.24f, 0.28f, 1f);
        [SerializeField] Color lightColor = new Color(0.85f, 0.9f, 1f, 1f);
        [SerializeField] float lightIntensity = 1f;
        [SerializeField] Color fogColor = new Color(0.05f, 0.06f, 0.08f, 1f);
        [SerializeField] float fogDensity = 0.03f;
        [SerializeField] RoomNodeId[] fecesNodes = { RoomNodeId.D, RoomNodeId.E, RoomNodeId.F };
        [SerializeField] int staffCount = 1;
        [SerializeField] float staffSpeed = 3.2f;
        [SerializeField] RoomAiPhase aiPhase = RoomAiPhase.Ambush;
        [SerializeField] bool preferExitFromC;

        public string RoomName => roomName;
        public Color FloorColor => floorColor;
        public Color WallColor => wallColor;
        public Color LightColor => lightColor;
        public float LightIntensity => lightIntensity;
        public Color FogColor => fogColor;
        public float FogDensity => fogDensity;
        public RoomNodeId[] FecesNodes => fecesNodes;
        public int StaffCount => staffCount;
        public float StaffSpeed => staffSpeed;
        public RoomAiPhase AiPhase => aiPhase;
        public bool PreferExitFromC => preferExitFromC;
    }
}
