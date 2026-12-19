using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// A shortcut beside the settings button. The story host confirms before ending the day.
    /// </summary>
    public sealed class SkipDayButtonView : MonoBehaviour
    {
        private GameObject _button;

        public event Action Clicked;

        public bool IsVisible => _button != null && _button.activeSelf;

        public static SkipDayButtonView Create(Transform parent, TMP_FontAsset font, SystemWindowSkin skin = null)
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
            view.Build(font, skin ?? new SystemWindowSkin());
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

        private void Build(TMP_FontAsset font, SystemWindowSkin skin)
        {
            RectTransform rect = SystemWindowView.Rect("SkipDay", transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-244f, -72f), new Vector2(236f, 80f));
            var image = skin.ButtonFace(rect, true);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(Click);
            TMP_Text label = SystemWindowView.Label("Text", rect, font, 30f, MinigameFrame.Navy, TextAlignmentOptions.Center);
            label.text = UiMessages.SkipDayButton;
            label.fontStyle = FontStyles.Bold;
            SystemWindowView.Stretch(label.rectTransform, 0f);

            _button = rect.gameObject;
            _button.SetActive(false);
        }
    }
}
