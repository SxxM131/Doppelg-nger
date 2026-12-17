using UnityEditor;
using UnityEngine;

namespace Doppelganger.Level.Editor
{
    public static class RoomCatalogCheck
    {
        public static void Run()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(
                "Assets/_Project/ScriptableObjects/Level/RoomCatalog.asset");
            bool count = catalog != null && catalog.Count >= 8 && catalog.Count <= 12;
            bool first = catalog.TryGet(1, out RoomDefinition opening)
                && opening.AiPhase == RoomAiPhase.Absent
                && opening.FecesNodes != null
                && opening.FecesNodes.Length == 3;
            bool later = false;
            for (int room = 1; room <= catalog.Count; room++)
            {
                if (!catalog.TryGet(room, out RoomDefinition definition))
                    continue;

                if (definition.AiPhase == RoomAiPhase.Chase || definition.AiPhase == RoomAiPhase.Intercept)
                    later = true;
            }

            bool passed = count && first && later;
            if (!passed)
            {
                Debug.LogError("ROOM_CATALOG_CHECK_FAIL");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("ROOM_CATALOG_CHECK_OK " + catalog.Count);
            EditorApplication.Exit(0);
        }
    }
}
