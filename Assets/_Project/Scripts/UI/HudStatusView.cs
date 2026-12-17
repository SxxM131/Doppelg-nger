using Doppelganger.Cleaning;
using Doppelganger.Failure;
using Doppelganger.GameFlow;
using Doppelganger.Level;
using Doppelganger.Staff;
using UnityEngine;
using UnityEngine.UI;

namespace Doppelganger.UI
{
    /// <summary>
    /// 방 번호, 청소 수, 피격과 실패 칸, 경보 표시.
    /// </summary>
    public class HudStatusView : MonoBehaviour
    {
        const float AlarmSeconds = 2f;

        RunProgress progress;
        FecesSpawner feces;
        FailureCoordinator failures;
        FailureSettings failureSettings;
        StaffDirector staff;
        RoomBuilder room;
        RemainingTimeView timeView;
        CleaningFeedbackView cleaningView;
        CleanInteraction cleaning;
        Canvas canvas;
        Text roomLabel;
        Text cleanLabel;
        Text markLabel;
        Text alarmLabel;
        Text exitLabel;
        Image vignette;
        float alarmUntil;

        void Awake()
        {
            progress = GetComponent<RunProgress>();
            feces = GetComponent<FecesSpawner>();
            failures = GetComponent<FailureCoordinator>();
            failureSettings = failures != null ? failures.Rules : null;
            staff = GetComponent<StaffDirector>();
            room = GetComponent<RoomBuilder>();
            timeView = GetComponent<RemainingTimeView>();
            cleaningView = GetComponent<CleaningFeedbackView>();
            cleaning = GetComponent<CleanInteraction>();
            if (staff != null)
                staff.PlayerSpotted += HandleAlarm;

            CreateUi();
        }

        void OnDestroy()
        {
            if (staff != null)
                staff.PlayerSpotted -= HandleAlarm;
        }

        void HandleAlarm(StaffSpottedEvent spotted)
        {
            alarmUntil = Time.time + AlarmSeconds;
        }

        void Update()
        {
            bool ended = failures != null && failures.HasEnded;
            if (canvas != null)
                canvas.enabled = !ended;

            if (timeView != null)
                timeView.SetVisible(!ended);

            if (cleaningView != null)
                cleaningView.SetVisible(!ended);

            if (ended)
                return;

            bool alarm = Time.time < alarmUntil;
            if (timeView != null)
                timeView.SetAlert(alarm);

            if (roomLabel != null)
            {
                int count = progress != null ? progress.RoomCount : 0;
                int number = progress != null ? progress.RoomNumber : 1;
                roomLabel.text = count > 0 ? "방 " + number + " / " + count : "방 " + number;
            }

            if (cleanLabel != null)
                cleanLabel.text = "청소 " + CleanedCount() + "/" + TotalPiles();

            if (markLabel != null)
                markLabel.text = "피격 " + Marks(failures != null ? failures.AiHits : 0, HitSlots())
                    + "   실패 " + Marks(failures != null ? failures.RoundFailures : 0, FailureSlots());

            if (alarmLabel != null)
                alarmLabel.text = alarm ? "경보" : string.Empty;

            if (vignette != null)
            {
                float remain = Mathf.Clamp01((alarmUntil - Time.time) / AlarmSeconds);
                vignette.color = new Color(0.7f, 0.05f, 0.04f, remain * 0.35f);
                vignette.enabled = remain > 0f;
            }

            if (exitLabel != null)
            {
                bool showExit = room != null && room.Exit != null && room.Exit.IsPlayerInside
                    && (cleaning == null || !cleaning.InCleanRange);
                exitLabel.text = showExit ? "출구" : string.Empty;
            }
        }

        int CleanedCount()
        {
            if (feces == null)
                return 0;

            int cleaned = 0;
            var piles = feces.Piles;
            for (int i = 0; i < piles.Count; i++)
            {
                if (piles[i] != null && piles[i].IsCleaned)
                    cleaned++;
            }

            return cleaned;
        }

        int TotalPiles()
        {
            return feces != null ? feces.Piles.Count : 0;
        }

        int HitSlots()
        {
            return failureSettings != null ? Mathf.Max(1, failureSettings.AiHitEndingCount) : 3;
        }

        int FailureSlots()
        {
            return failureSettings != null ? Mathf.Max(1, failureSettings.RoundFailureEndingCount) : 3;
        }

        static string Marks(int value, int slots)
        {
            var text = string.Empty;
            for (int i = 0; i < slots; i++)
                text += i < value ? "●" : "○";

            return text;
        }

        void CreateUi()
        {
            var canvasObject = new GameObject("StatusCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 2;
            canvasObject.AddComponent<CanvasScaler>();

            roomLabel = CreateText(canvasObject.transform, "RoomNumber", 22, TextAnchor.UpperLeft, new Vector2(24f, -24f), new Vector2(0f, 1f));
            cleanLabel = CreateText(canvasObject.transform, "CleanCount", 22, TextAnchor.LowerRight, new Vector2(-24f, 24f), new Vector2(1f, 0f));
            markLabel = CreateText(canvasObject.transform, "FailureMarks", 20, TextAnchor.LowerLeft, new Vector2(24f, 24f), new Vector2(0f, 0f));
            alarmLabel = CreateText(canvasObject.transform, "Alarm", 28, TextAnchor.UpperCenter, new Vector2(0f, -72f), new Vector2(0.5f, 1f));
            alarmLabel.color = new Color(1f, 0.3f, 0.25f, 1f);
            exitLabel = CreateText(canvasObject.transform, "ExitHint", 28, TextAnchor.MiddleCenter, new Vector2(0f, 36f), new Vector2(0.5f, 0.5f));

            var shade = new GameObject("AlarmVignette");
            shade.transform.SetParent(canvasObject.transform, false);
            vignette = shade.AddComponent<Image>();
            vignette.raycastTarget = false;
            vignette.enabled = false;
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            vignette.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
            RectTransform rect = vignette.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            shade.transform.SetAsFirstSibling();
        }

        static Text CreateText(Transform parent, string name, int size, TextAnchor anchor, Vector2 position, Vector2 screenAnchor)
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
            rect.anchorMin = screenAnchor;
            rect.anchorMax = screenAnchor;
            rect.pivot = screenAnchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(420f, 36f);
            return text;
        }
    }
}
