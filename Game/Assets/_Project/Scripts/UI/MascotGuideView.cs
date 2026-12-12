using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The Investigate guide as the mascot speaking (user 2026-12-11): instead of the big system window in the middle of the screen,
    /// "Lốp Trưởng" (DL-561 / DL-563) pops in at the vertical middle of the free column right of the portrait panel,
    /// with a speech bubble above it. Plays the same steps as <see cref="SystemWindowView"/>: a quick "Ting!" brings the mascot,
    /// each <see cref="OpeningSystemStepKind.Window"/> page types into the bubble (a click finishes the typing, the next click goes on),
    /// <see cref="OpeningSystemStepKind.CloseWindow"/> closes the bubble and the mascot vanishes with its burst. Other step kinds are skipped.
    /// Mouse only, unscaled time. Built in code on its own overlay canvas, skinned with the game's UI kit (layout PROPOSED).
    /// </summary>
    public sealed class MascotGuideView : MonoBehaviour, IOpeningSystemView
    {
        /// <summary>The mascot's name, shown on the bubble (DL-561; PROPOSED, ST-25).</summary>
        public const string MascotName = "LỐP TRƯỞNG";

        // Canvas units (reference 1920 × 1080, centre origin). The right column: x 492 … 928 (the portrait panel ends near x 455).
        /// <summary>Where the mascot hovers: the vertical middle of the right column, under the bubble (user 2026-12-11).</summary>
        public static readonly Vector2 MascotSpot = new Vector2(805f, -95f);
        public static readonly Vector2 MascotSwing = new Vector2(16f, 6f);
        public const float MascotScale = 1.1f;
        /// <summary>The bubble's visible box: right edge, bottom edge (canvas units from the centre) and width.</summary>
        public const float BubbleRight = 928f;
        public const float BubbleBottom = 0f;
        public const float BubbleWidth = 436f;
        /// <summary>
        /// Opacity of the bubble's background (text stays opaque); the same as the Investigate side cards
        /// (FocusView "Side Background Alpha", user 2026-12-11).
        /// </summary>
        public const float BackgroundAlpha = 0.7f;

        private const float CharsPerSecond = 38f;
        private const float PopSeconds = 0.3f;
        private const float CloseSeconds = 0.25f;
        private const float MascotLeadSeconds = 0.6f;
        private const float Padding = 26f;
        private const float PanelShadow = 28f;

        private static readonly Color Cream = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color Amber = new Color32(0xF8, 0xCD, 0x9E, 0xFF);
        private static readonly Color PanelNavy = new Color32(0x33, 0x3A, 0x73, 0xF0);

        private AudioSource _audio;
        private SystemMascotView _mascot;
        private RectTransform _bubble;
        private CanvasGroup _bubbleGroup;
        private TMP_Text _name;
        private TMP_Text _body;
        private CanvasGroup _hintGroup;

        private IReadOnlyList<OpeningSystemStep> _steps;
        private Action<bool> _finished;
        private int _index = -1;
        private float _time;
        private float _typed;
        private int _lastTick;
        private bool _bubbleOpen;
        private Stage _stage;

        private enum Stage
        {
            Idle,
            Summoning,
            Opening,
            Typing,
            WaitClick,
            Closing,
            Leaving,
        }

        public bool IsPlaying => _stage != Stage.Idle;

        /// <summary>The text of the bubble (tests).</summary>
        public string BubbleText => _bubbleOpen ? _body.text : string.Empty;

        public static MascotGuideView Create(Transform parent, TMP_FontAsset font, SystemMascotArt mascotArt = null, SystemWindowSkin skin = null)
        {
            var go = new GameObject("MascotGuideCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940; // like the system window: above the game UI, below the day screen (950)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            MascotGuideView view = go.AddComponent<MascotGuideView>();
            view.Build(font, mascotArt, skin);
            go.SetActive(false);
            return view;
        }

        public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
        {
            _steps = steps ?? Array.Empty<OpeningSystemStep>();
            _finished = finished;
            _index = -1;
            _bubbleOpen = false;
            gameObject.SetActive(true);
            _bubble.gameObject.SetActive(false);
            _mascot.Hide();
            NextStep();
        }

        public void Stop()
        {
            _stage = Stage.Idle;
            _finished = null;
            gameObject.SetActive(false);
        }

        /// <summary>A click anywhere: finishes the typing, or goes on when the page is fully shown.</summary>
        public void Advance()
        {
            switch (_stage)
            {
                case Stage.Typing:
                    _typed = _body.text.Length;
                    _body.maxVisibleCharacters = _body.text.Length;
                    break;
                case Stage.WaitClick:
                    PlaySound(SystemSound.Next);
                    NextStep();
                    break;
            }
        }

        private void Update()
        {
            if (_stage == Stage.Idle)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            if (_bubbleOpen && _stage != Stage.Opening && _stage != Stage.Closing)
            {
                _hintGroup.alpha = _stage == Stage.WaitClick ? 0.6f + 0.4f * Mathf.Sin(_time * 4f) : 0f;
            }

            switch (_stage)
            {
                case Stage.Summoning:
                    if (_time >= MascotLeadSeconds)
                    {
                        OpenBubble();
                    }

                    break;
                case Stage.Opening:
                {
                    float k = Mathf.Clamp01(_time / PopSeconds);
                    float t = k - 1f;
                    float pop = 1f + 2.6f * t * t * t + 1.6f * t * t;
                    _bubble.localScale = Vector3.one * Mathf.LerpUnclamped(0.8f, 1f, pop);
                    _bubbleGroup.alpha = Mathf.Clamp01(k * 2.5f);
                    if (k >= 1f)
                    {
                        _bubble.localScale = Vector3.one;
                        _bubbleGroup.alpha = 1f;
                        StartTyping();
                    }

                    break;
                }

                case Stage.Typing:
                    UpdateTyping(dt);
                    break;
                case Stage.Closing:
                {
                    float k = Mathf.Clamp01(_time / CloseSeconds);
                    _bubble.localScale = Vector3.one * Mathf.Lerp(1f, 0.85f, k);
                    _bubbleGroup.alpha = 1f - k;
                    if (k >= 1f)
                    {
                        _bubble.gameObject.SetActive(false);
                        _bubbleOpen = false;
                        NextStep();
                    }

                    break;
                }

                case Stage.Leaving:
                    if (_mascot.Current == SystemMascotView.State.Hidden || _time >= SystemMascotView.DisappearSeconds + 0.1f)
                    {
                        Finish(false);
                    }

                    break;
            }
        }

        private void NextStep()
        {
            _index++;
            if (_index >= _steps.Count)
            {
                _mascot.Disappear();
                Enter(Stage.Leaving);
                return;
            }

            OpeningSystemStep step = _steps[_index];
            switch (step.Kind)
            {
                case OpeningSystemStepKind.Chime:
                case OpeningSystemStepKind.QuickChime:
                case OpeningSystemStepKind.FastChime:
                    PlaySound(SystemSound.Ting);
                    if (!_mascot.IsShown)
                    {
                        _mascot.Appear(MascotSpot, MascotSwing);
                        _mascot.MoveTo(MascotSpot, MascotSwing, MascotScale);
                    }

                    NextStep();
                    break;
                case OpeningSystemStepKind.Window:
                case OpeningSystemStepKind.Activation:
                    _body.text = step.Text;
                    _body.maxVisibleCharacters = 0;
                    if (_bubbleOpen)
                    {
                        StartTyping();
                    }
                    else if (!_mascot.IsShown)
                    {
                        _mascot.Appear(MascotSpot, MascotSwing);
                        _mascot.MoveTo(MascotSpot, MascotSwing, MascotScale);
                        Enter(Stage.Summoning);
                    }
                    else
                    {
                        Enter(Stage.Summoning);
                    }

                    break;
                case OpeningSystemStepKind.CloseWindow:
                    if (_bubbleOpen)
                    {
                        PlaySound(SystemSound.Close);
                        Enter(Stage.Closing);
                    }
                    else
                    {
                        NextStep();
                    }

                    break;
                default:
                    NextStep(); // thoughts belong to the opening scene, not to the guide
                    break;
            }
        }

        private void OpenBubble()
        {
            LayoutBubble();
            _bubble.gameObject.SetActive(true);
            _bubbleOpen = true;
            _hintGroup.alpha = 0f;
            PlaySound(SystemSound.Ting);
            Enter(Stage.Opening);
        }

        private void StartTyping()
        {
            LayoutBubble();
            _body.maxVisibleCharacters = 0;
            _typed = 0f;
            _lastTick = 0;
            Enter(Stage.Typing);
        }

        private void UpdateTyping(float dt)
        {
            _typed += dt * CharsPerSecond;
            int visible = Mathf.Min(_body.text.Length, Mathf.FloorToInt(_typed));
            _body.maxVisibleCharacters = visible;
            if (visible / 2 != _lastTick / 2 && visible < _body.text.Length && !char.IsWhiteSpace(_body.text[visible]))
            {
                PlaySound(SystemSound.Type);
            }

            _lastTick = visible;
            if (visible >= _body.text.Length)
            {
                Enter(Stage.WaitClick);
            }
        }

        private void Enter(Stage stage)
        {
            _stage = stage;
            _time = 0f;
        }

        private void Finish(bool skipped)
        {
            Action<bool> finished = _finished;
            _finished = null;
            _stage = Stage.Idle;
            gameObject.SetActive(false);
            finished?.Invoke(skipped);
        }

        private void PlaySound(SystemSound sound)
        {
            if (_audio != null && Application.isPlaying)
            {
                _audio.PlayOneShot(SystemSounds.Clip(sound));
            }
        }

        // ----- building -----

        /// <summary>Sizes the bubble to its text: name line, body, then the "click" hint line.</summary>
        private void LayoutBubble()
        {
            float inner = BubbleWidth - 2f * Padding;
            float bodyHeight = Mathf.Ceil(_body.GetPreferredValues(_body.text, inner, 0f).y);
            const float nameHeight = 34f;
            const float hintHeight = 34f;
            float height = Padding + nameHeight + 6f + bodyHeight + 10f + hintHeight + Padding * 0.6f;
            _bubble.sizeDelta = new Vector2(BubbleWidth, height);
            _bubble.anchoredPosition = new Vector2(BubbleRight - BubbleWidth * 0.5f, BubbleBottom + height * 0.5f);
            _name.rectTransform.offsetMin = new Vector2(Padding, -Padding - nameHeight);
            _name.rectTransform.offsetMax = new Vector2(-Padding, -Padding);
            _body.rectTransform.offsetMin = new Vector2(Padding, -Padding - nameHeight - 6f - bodyHeight);
            _body.rectTransform.offsetMax = new Vector2(-Padding, -Padding - nameHeight - 6f);
        }

        private void Build(TMP_FontAsset font, SystemMascotArt mascotArt, SystemWindowSkin skin)
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.ignoreListenerPause = true;

            // A clear layer over the whole screen catches the clicks (the Investigate screen ignores its input meanwhile).
            RectTransform catcher = SystemWindowView.Rect("ClickCatcher", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image catcherImage = catcher.gameObject.AddComponent<Image>();
            catcherImage.color = Color.clear;
            catcher.gameObject.AddComponent<ClickCatcher>().Clicked = Advance;

            // The bubble: the navy kit panel with a tail pointing down at the mascot.
            _bubble = SystemWindowView.Rect("Bubble", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(BubbleWidth, 200f));
            _bubbleGroup = _bubble.gameObject.AddComponent<CanvasGroup>();
            _bubbleGroup.blocksRaycasts = false;

            // Tail: a navy square turned 45°, above the mascot. The bubble is see-through (BackgroundAlpha), so only the half below the
            // panel is drawn (clipped), otherwise the hidden half would show through as a darker patch.
            float tailX = MascotSpot.x - (BubbleRight - BubbleWidth * 0.5f);
            RectTransform tailClip = SystemWindowView.Rect("TailClip", _bubble, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(tailX, -12f), new Vector2(44f, 24f));
            tailClip.gameObject.AddComponent<RectMask2D>();
            RectTransform tail = SystemWindowView.Rect("Tail", tailClip, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero,
                new Vector2(30f, 30f));
            tail.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image tailImage = tail.gameObject.AddComponent<Image>();
            tailImage.color = new Color32(0x2E, 0x34, 0x6C, (byte)Mathf.RoundToInt(255f * BackgroundAlpha));
            tailImage.raycastTarget = false;

            // One background layer only (like the side cards): the kit panel at BackgroundAlpha, or a plain navy panel without a skin.
            RectTransform panel = SystemWindowView.Rect("Panel", _bubble, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image panelImage = panel.gameObject.AddComponent<Image>();
            panelImage.raycastTarget = false;
            if (skin?.Panel != null)
            {
                SystemWindowView.Stretch(panel, -PanelShadow);
                panelImage.sprite = skin.Panel;
                panelImage.type = Image.Type.Sliced;
                panelImage.color = new Color(1f, 1f, 1f, BackgroundAlpha);
            }
            else
            {
                SystemWindowView.Stretch(panel, 0f);
                panelImage.color = new Color(PanelNavy.r, PanelNavy.g, PanelNavy.b, PanelNavy.a * BackgroundAlpha);
            }

            _name = SystemWindowView.Label("Name", _bubble, font, 24f, Amber, TextAlignmentOptions.TopLeft);
            _name.text = MascotName;
            _name.fontStyle = FontStyles.Bold;
            _name.characterSpacing = 3f;
            TopStrip(_name.rectTransform);

            _body = SystemWindowView.Label("Body", _bubble, font, 28f, Cream, TextAlignmentOptions.TopLeft);
            _body.lineSpacing = 6f;
            TopStrip(_body.rectTransform);

            // "Click to go on", bottom right of the bubble, breathing while it waits.
            RectTransform hint = SystemWindowView.Rect("Hint", _bubble, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(Padding, Padding * 0.5f),
                new Vector2(-Padding, Padding * 0.5f + 34f));
            _hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            _hintGroup.blocksRaycasts = false;
            _hintGroup.alpha = 0f;
            TMP_Text hintText = SystemWindowView.Label("Text", hint, font, 20f, new Color(Cream.r, Cream.g, Cream.b, 0.8f), TextAlignmentOptions.Right);
            hintText.text = "Nhấn chuột để tiếp tục";
            hintText.textWrappingMode = TextWrappingModes.NoWrap;
            SystemWindowView.Stretch(hintText.rectTransform, 0f);
            if (skin?.Mouse != null)
            {
                float textWidth = hintText.GetPreferredValues(hintText.text).x;
                RectTransform mouse = SystemWindowView.Rect("Mouse", hint, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                    new Vector2(-(textWidth + 10f + 10f), 0f), new Vector2(20f, 27f));
                Image icon = mouse.gameObject.AddComponent<Image>();
                icon.sprite = skin.Mouse;
                icon.preserveAspect = true;
                icon.raycastTarget = false;
            }

            _bubble.gameObject.SetActive(false);
            _mascot = SystemMascotView.Create(transform, mascotArt);
        }

        private static void TopStrip(RectTransform rect)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
        }

        /// <summary>Forwards a left click on the full-screen layer.</summary>
        private sealed class ClickCatcher : MonoBehaviour, IPointerClickHandler
        {
            public Action Clicked;

            public void OnPointerClick(PointerEventData eventData)
            {
                if (eventData.button == PointerEventData.InputButton.Left)
                {
                    Clicked?.Invoke();
                }
            }
        }
    }
}
