using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// DL-569 (user 2026-12-11): the "Bỏ qua ngày" button, top right under the HUD chips, where the system window's old "Bỏ qua" button
    /// was (that one is gone). Shown only in free play; a click calls <see cref="Clicked"/> (the host asks first, then ends the day).
    /// Built in code like the system window, with the same outlined pill.
    /// </summary>
    public sealed class SkipDayButtonView : MonoBehaviour
    {
        private static readonly Color Cream = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color DimNavy = new Color32(0x1B, 0x1F, 0x48, 0xCC);
        private const float PillShadow = 18f; // shadow margin baked into the kit pill (fe-ui)

        private GameObject _button;

        public event Action Clicked;

        public bool IsVisible => _button != null && _button.activeSelf;

        public static SkipDayButtonView Create(Transform parent, TMP_FontAsset font, Sprite pillOutline)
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
            view.Build(font, pillOutline);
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

        private void Build(TMP_FontAsset font, Sprite pillOutline)
        {
            RectTransform rect = SystemWindowView.Rect("SkipDay", transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-150f, -170f), new Vector2(240f, 58f));
            RectTransform back = SystemWindowView.Rect("Back", rect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image image = back.gameObject.AddComponent<Image>();
            if (pillOutline != null)
            {
                SystemWindowView.Stretch(back, -PillShadow);
                image.sprite = pillOutline;
                image.type = Image.Type.Sliced;
                image.color = Color.white;
            }
            else
            {
                SystemWindowView.Stretch(back, 0f);
                image.color = DimNavy;
            }

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(Click);
            TMP_Text label = SystemWindowView.Label("Text", rect, font, 28f, Cream, TextAlignmentOptions.Center);
            label.text = UiMessages.SkipDayButton;
            label.fontStyle = FontStyles.Bold;
            SystemWindowView.Stretch(label.rectTransform, 0f);
            _button = rect.gameObject;
            _button.SetActive(false);
        }
    }
}
