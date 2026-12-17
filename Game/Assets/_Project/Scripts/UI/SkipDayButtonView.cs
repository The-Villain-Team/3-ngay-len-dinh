using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// A ticket beside the settings gear. The story host confirms before ending the day.
    /// </summary>
    public sealed class SkipDayButtonView : MonoBehaviour
    {
        private static readonly Color Navy = new Color32(41, 52, 77, 255);

        private GameObject _button;

        public event Action Clicked;

        public bool IsVisible => _button != null && _button.activeSelf;

        public static SkipDayButtonView Create(Transform parent, TMP_FontAsset font)
        {
            var go = new GameObject("SkipDayCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 880; // above the game UI, below the dev panel (900) and the system window (940)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            SkipDayButtonView view = go.AddComponent<SkipDayButtonView>();
            view.Build(font);
            return view;
        }

        public void SetVisible(bool visible)
        {
            if (_button != null && _button.activeSelf != visible)
            {
                _button.SetActive(visible);
            }
        }

        /// <summary>Same as a click on the button (tests).</summary>
        public void Click() => Clicked?.Invoke();

        private void Build(TMP_FontAsset font)
        {
            RectTransform rect = SystemWindowView.Rect("SkipDay", transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-207f, -60f), new Vector2(244f, 60f));
            rect.localScale = Vector3.one * 0.82f;
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("SkipDayTicket");
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(Click);
            TMP_Text label = SystemWindowView.Label("Text", rect, font, 26f, Navy, TextAlignmentOptions.Center);
            label.text = UiMessages.SkipDayButton;
            label.fontStyle = FontStyles.Bold;
            SystemWindowView.Stretch(label.rectTransform, 0f);
            label.rectTransform.offsetMin = new Vector2(59f, 0f);
            _button = rect.gameObject;
            _button.SetActive(false);
        }
    }
}
