using Doppelganger.Timer;
using UnityEngine;
using UnityEngine.UI;

namespace Doppelganger.UI
{
    /// <summary>
    /// 화면 위쪽에 남은 시간을 초로 표시한다.
    /// </summary>
    public class RemainingTimeView : MonoBehaviour
    {
        RoomTimer timer;
        Text label;
        Canvas canvas;
        bool alert;

        void Awake()
        {
            timer = GetComponent<RoomTimer>();
            CreateLabel();
        }

        void Update()
        {
            if (timer == null || label == null)
                return;

            int seconds = Mathf.CeilToInt(Mathf.Max(0f, timer.Remaining));
            label.text = seconds.ToString();
            label.color = alert ? new Color(1f, 0.25f, 0.22f, 1f) : Color.white;
        }

        public void SetAlert(bool on)
        {
            alert = on;
        }

        public void SetVisible(bool visible)
        {
            if (canvas != null)
                canvas.enabled = visible;
        }

        void CreateLabel()
        {
            var canvasObject = new GameObject("RemainingTimeCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();

            var textObject = new GameObject("RemainingTime");
            textObject.transform.SetParent(canvasObject.transform, false);
            label = textObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 36;
            label.alignment = TextAnchor.UpperCenter;
            label.color = Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -28f);
            rect.sizeDelta = new Vector2(160f, 48f);
        }
    }
}
