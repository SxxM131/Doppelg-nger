using UnityEngine;
using UnityEngine.UI;

namespace Doppelganger.Failure
{
    /// <summary>
    /// 엔딩 문장을 화면에 보여 준다. 타이틀 장면은 열지 않는다.
    /// </summary>
    public class EndingView : MonoBehaviour
    {
        Text label;

        public void Show(EndingKind kind, string sentence)
        {
            if (label == null)
                CreateLabel();

            string title = kind == EndingKind.Escape ? "GOOD ENDING" : "BAD ENDING";
            label.text = title + "\n\n" + sentence;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void CreateLabel()
        {
            var canvasObject = new GameObject("EndingCanvas");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            canvasObject.AddComponent<CanvasScaler>();

            var textObject = new GameObject("Ending");
            textObject.transform.SetParent(canvasObject.transform, false);
            label = textObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;

            var rect = label.rectTransform;
            rect.anchorMin = new Vector2(0.1f, 0.3f);
            rect.anchorMax = new Vector2(0.9f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
