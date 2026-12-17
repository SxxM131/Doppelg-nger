using Doppelganger.Level;
using UnityEngine;

namespace Doppelganger.GameFlow
{
    /// <summary>
    /// 같은 복도에 방 번호의 색, 조명, 안개를 입힌다.
    /// </summary>
    public class RoomAtmosphere : MonoBehaviour
    {
        RoomSequence sequence;
        RunProgress progress;
        Light sun;

        void Awake()
        {
            sequence = GetComponent<RoomSequence>();
            progress = GetComponent<RunProgress>();
            sun = FindDirectionalLight();
            if (sequence != null)
                sequence.RoomEntered += Apply;
        }

        void OnDestroy()
        {
            if (sequence != null)
                sequence.RoomEntered -= Apply;
        }

        void Apply(int roomNumber)
        {
            if (progress == null || !progress.TryCurrent(out RoomDefinition room))
                return;

            TintChildren(room);
            if (sun != null)
            {
                sun.color = room.LightColor;
                sun.intensity = room.LightIntensity;
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = room.FogColor;
            RenderSettings.fogDensity = room.FogDensity;
        }

        void TintChildren(RoomDefinition room)
        {
            var block = new MaterialPropertyBlock();
            var renderers = GetComponentsInChildren<MeshRenderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                MeshRenderer renderer = renderers[i];
                if (renderer == null)
                    continue;

                string objectName = renderer.gameObject.name;
                if (objectName != "Floor" && objectName != "Wall")
                    continue;

                Color color = objectName == "Floor" ? room.FloorColor : room.WallColor;
                renderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                renderer.SetPropertyBlock(block);
            }
        }

        static Light FindDirectionalLight()
        {
            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null && lights[i].type == LightType.Directional)
                    return lights[i];
            }

            return null;
        }
    }
}
