using Doppelganger.Cleaning;
using UnityEngine;
using UnityEngine.UI;

namespace Doppelganger.UI
{
    /// <summary>
    /// 냄새 독백, 청소 안내, 청소 진행만 표시한다.
    /// </summary>
    public class CleaningFeedbackView : MonoBehaviour
    {
        SmellGuide smell;
        CleanInteraction cleaning;
        Canvas canvas;
        Text subtitle;
        Text prompt;
        Image progressFill;

        void Awake()
        {
            smell = GetComponent<SmellGuide>();
            cleaning = GetComponent<CleanInteraction>();
            CreateUi();
        }

        void Update()
        {
            subtitle.text = smell.LineVisible ? smell.Line : string.Empty;
            if (cleaning.IsCleaning)
            {
                prompt.text = string.Empty;
                progressFill.enabled = true;
                progressFill.rectTransform.localScale = new Vector3(Mathf.Clamp01(cleaning.Progress01), 1f, 1f);
                return;
            }

            progressFill.enabled = false;
            prompt.text = cleaning.InCleanRange ? "E 청소" : string.Empty;
        }

        public void SetVisible(bool visible)
        {
            if (canvas != null)
                canvas.enabled = visible;
        }

        void CreateUi()
        {
            var canvasObject = new GameObject("CleaningCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1;
            canvasObject.AddComponent<CanvasScaler>();

            subtitle = CreateText(canvasObject.transform, "SmellSubtitle", 22, TextAnchor.LowerCenter, new Vector2(0f, 48f));
            prompt = CreateText(canvasObject.transform, "CleanPrompt", 28, TextAnchor.MiddleCenter, new Vector2(0f, -40f));

            var bar = new GameObject("CleanProgress");
            bar.transform.SetParent(canvasObject.transform, false);
            progressFill = bar.AddComponent<Image>();
            progressFill.color = new Color(0.85f, 0.8f, 0.55f, 1f);
            progressFill.enabled = false;
            RectTransform rect = progressFill.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(-60f, 0f);
            rect.sizeDelta = new Vector2(120f, 8f);
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            progressFill.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0f, 0.5f));
        }

        static Text CreateText(Transform parent, string name, int size, TextAnchor anchor, Vector2 position)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = text.rectTransform;
            rect.anchorMin = anchor == TextAnchor.LowerCenter ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, anchor == TextAnchor.LowerCenter ? 0f : 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(720f, 40f);
            return text;
        }
    }
}
