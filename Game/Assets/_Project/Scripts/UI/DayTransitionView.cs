using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Day change screen (user 2026-11-28, DL-517; timings and wording PROPOSED): a black screen with "Ngày N" and a small line.
    /// <see cref="FadeIn"/> darkens the screen and then calls back (the host reloads the scene there); the new scene calls
    /// <see cref="ShowThenFadeOut"/>, which starts black, holds the title, then fades to the game. Unscaled time (works at any game
    /// speed). It blocks UI clicks while visible; the host also holds an input lock. Built in code on its own overlay canvas.
    /// </summary>
    public sealed class DayTransitionView : MonoBehaviour
    {
        private const float FadeSeconds = 0.8f;
        private const float HoldSeconds = 1.6f;

        private CanvasGroup _group;
        private TMP_Text _title;
        private TMP_Text _subtitle;
        private Phase _phase;
        private float _time;
        private Action _done;

        private enum Phase
        {
            Hidden,
            FadingIn,
            Holding,
            FadingOut,
        }

        public bool IsBusy => _phase != Phase.Hidden;

        public static DayTransitionView Create(Transform parent, TMP_FontAsset font)
        {
            var go = new GameObject("DayTransitionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster),
                typeof(CanvasGroup));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 950; // above the game UI and the dev panel (900)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            DayTransitionView view = go.AddComponent<DayTransitionView>();
            view.Build(font);
            return view;
        }

        /// <summary>Darkens the screen, shows the title, then calls <paramref name="done"/> (the screen stays black).</summary>
        public void FadeIn(string title, string subtitle, Action done)
        {
            SetText(title, subtitle);
            _done = done;
            Begin(Phase.FadingIn, 0f);
        }

        /// <summary>Starts black with the title, holds it, fades to the game, then calls <paramref name="done"/>.</summary>
        public void ShowThenFadeOut(string title, string subtitle, Action done)
        {
            SetText(title, subtitle);
            _done = done;
            Begin(Phase.Holding, 1f);
        }

        private void Begin(Phase phase, float alpha)
        {
            _phase = phase;
            _time = 0f;
            _group.alpha = alpha;
            _group.blocksRaycasts = true;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (_phase == Phase.Hidden)
            {
                return;
            }

            _time += Time.unscaledDeltaTime;
            switch (_phase)
            {
                case Phase.FadingIn:
                    _group.alpha = Mathf.Clamp01(_time / FadeSeconds);
                    if (_time >= FadeSeconds + 0.4f)
                    {
                        _phase = Phase.Hidden; // stays black; the scene reload replaces it
                        Invoke();
                    }

                    break;
                case Phase.Holding:
                    if (_time >= HoldSeconds)
                    {
                        _phase = Phase.FadingOut;
                        _time = 0f;
                    }

                    break;
                case Phase.FadingOut:
                    _group.alpha = 1f - Mathf.Clamp01(_time / FadeSeconds);
                    if (_time >= FadeSeconds)
                    {
                        _phase = Phase.Hidden;
                        _group.alpha = 0f;
                        _group.blocksRaycasts = false;
                        Invoke();
                    }

                    break;
            }
        }

        private void Invoke()
        {
            Action done = _done;
            _done = null;
            done?.Invoke();
        }

        private void SetText(string title, string subtitle)
        {
            _title.text = title ?? string.Empty;
            _subtitle.text = subtitle ?? string.Empty;
        }

        private void Build(TMP_FontAsset font)
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;

            // UI skin (DL-556): deep night indigo instead of pure black (art bible: no absolute black), off-white title, a short
            // warm amber rule and an amber subtitle.
            var black = new GameObject("Black", typeof(RectTransform));
            black.transform.SetParent(transform, false);
            var rect = (RectTransform)black.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            black.AddComponent<Image>().color = new Color32(0x1B, 0x1F, 0x48, 0xFF);

            var rule = new GameObject("Rule", typeof(RectTransform));
            rule.transform.SetParent(transform, false);
            var ruleRect = (RectTransform)rule.transform;
            ruleRect.anchorMin = ruleRect.anchorMax = new Vector2(0.5f, 0.5f);
            ruleRect.anchoredPosition = new Vector2(0f, -22f);
            ruleRect.sizeDelta = new Vector2(120f, 4f);
            Image ruleImage = rule.AddComponent<Image>();
            ruleImage.color = new Color32(0xF4, 0xBE, 0x8A, 0xFF);
            ruleImage.raycastTarget = false;

            _title = Text("Title", font, 110f, new Vector2(0f, 60f), new Color32(0xFF, 0xF1, 0xE6, 0xFF));
            _title.fontStyle = FontStyles.Bold;
            _subtitle = Text("Subtitle", font, 34f, new Vector2(0f, -76f), new Color32(0xF4, 0xBE, 0x8A, 0xFF));
        }

        private TMP_Text Text(string name, TMP_FontAsset font, float size, Vector2 position, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(1600f, size * 1.4f);
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            UiText.ShowLiterally(label);
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }
    }
}
