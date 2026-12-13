using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The shared look of every minigame screen (mockup v2, approved by the user 2026-12-13; fe-experiment/work/minigame_ui): a blurred
    /// snapshot of the train under a navy dim, a title chip with an icon (top left), a token tray, a timer pill, a short control hint at
    /// the bottom, an instruction card before a stage (NPC face, one short line, one short hint, "Bắt đầu"), a feedback stamp ("NÉT!",
    /// "NGON!"…) and a result card. Text is kept to what is needed (user: "text hơi nhiều"); a control icon always has a word that says
    /// what it does ("Tiếp tục"). Presentation only; built in code under a full-screen RectTransform of a 1920×1080 canvas.
    /// Sizes of 9-slice sprites include their soft shadow margin (kit v1: pill 18 px, panel 28 px, stamp 24 px).
    /// </summary>
    internal sealed class MinigameFrame
    {
        public static readonly Color Cream = Hex(0xFFF1E6);
        public static readonly Color Navy = Hex(0x2D346C);
        public static readonly Color Amber = Hex(0xF4BE8A);
        public static readonly Color Coral = Hex(0xEA857D);
        private static readonly Color Dim = new Color(0.082f, 0.094f, 0.22f, 0.8f);

        private const float PillShadow = 18f;
        private const float PanelShadow = 28f;
        private const float StampShadow = 24f;
        private const float PopTime = 0.22f;

        private readonly MinigameFrameArt _art;
        private readonly TMP_FontAsset _font;
        private RawImage _snapshot;
        private RenderTexture _snapshotTexture;

        public MinigameFrame(RectTransform root, MinigameFrameArt art, TMP_FontAsset font)
        {
            Root = root;
            _art = art ?? new MinigameFrameArt();
            _font = font;
        }

        public RectTransform Root { get; }

        /// <summary>The frame's sprites, for games that build their own parts with the kit.</summary>
        public MinigameFrameArt Art => _art;

        // ---------- backdrop ----------

        /// <summary>The snapshot (filled by <see cref="CaptureBackdrop"/>) and the navy dim; the dim catches every click behind the screen.</summary>
        public void BuildBackdrop()
        {
            Image under = Img(Stretch(NewRect("Under", Root)), null, Hex(0x262A55));
            under.raycastTarget = true;
            _snapshot = Stretch(NewRect("Snapshot", Root)).gameObject.AddComponent<RawImage>();
            _snapshot.raycastTarget = false;
            _snapshot.enabled = false;
            Img(Stretch(NewRect("Dim", Root)), null, Dim).raycastTarget = false;
        }

        /// <summary>Takes a blurred picture of the game as it is now (like Focus View); run it before the screen shows.</summary>
        public IEnumerator CaptureBackdrop()
        {
            yield return new WaitForEndOfFrame();
            RenderTexture screen = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
            ReleaseBackdrop();
            _snapshotTexture = FocusView.Blur(screen);
            RenderTexture.ReleaseTemporary(screen);
            if (_snapshot != null)
            {
                _snapshot.texture = _snapshotTexture;
                _snapshot.uvRect = SystemInfo.graphicsUVStartsAtTop ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f);
                _snapshot.enabled = true;
            }
        }

        public void ReleaseBackdrop()
        {
            if (_snapshotTexture == null)
            {
                return;
            }

            if (_snapshot != null)
            {
                _snapshot.texture = null;
                _snapshot.enabled = false;
            }

            _snapshotTexture.Release();
            UnityEngine.Object.Destroy(_snapshotTexture);
            _snapshotTexture = null;
        }

        // ---------- top bar ----------

        /// <summary>The amber title chip at the top left; returns its right edge (x from the left of the screen).</summary>
        public float BuildTitle(string title, Sprite icon)
        {
            float width = 120f + title.Length * 23f;
            RectTransform chip = Place(NewRect("Title", Root), new Vector2(0f, 1f), new Vector2(40f - PillShadow, -34f + PillShadow),
                new Vector2(width + 2f * PillShadow, 68f + 2f * PillShadow), new Vector2(0f, 1f));
            Sliced(chip, _art.PillAmber, Amber);
            Img(Place(NewRect("Icon", chip), new Vector2(0f, 0.5f), new Vector2(PillShadow + 13f, 0f), new Vector2(50f, 50f), new Vector2(0f, 0.5f)),
                icon, Navy);
            TMP_Text text = Text(Place(NewRect("Text", chip), new Vector2(0f, 0.5f), new Vector2(PillShadow + 76f, 0f), new Vector2(width - 80f, 60f),
                new Vector2(0f, 0.5f)), title, 32f, Navy, true);
            text.alignment = TextAlignmentOptions.Left;
            text.characterSpacing = 4f;
            return 40f + width;
        }

        /// <summary>A navy tray of <paramref name="count"/> icons right of the title chip (shots, steps…).</summary>
        public List<Image> BuildTokens(float left, int count, Sprite sprite, Vector2 iconSize, float gap)
        {
            float width = count * iconSize.x + (count - 1) * gap + 56f;
            RectTransform tray = Place(NewRect("Tokens", Root), new Vector2(0f, 1f), new Vector2(left + 18f - PillShadow, -34f + PillShadow),
                new Vector2(width + 2f * PillShadow, 68f + 2f * PillShadow), new Vector2(0f, 1f));
            Sliced(tray, _art.Pill, Navy);
            var icons = new List<Image>();
            for (int i = 0; i < count; i++)
            {
                float x = PillShadow + 28f + i * (iconSize.x + gap) + iconSize.x / 2f;
                Image icon = Img(Place(NewRect("Token " + i, tray), new Vector2(0f, 0.5f), new Vector2(x, 0f), iconSize, new Vector2(0.5f, 0.5f)), sprite,
                    Color.white);
                icon.preserveAspect = true;
                icons.Add(icon);
            }

            return icons;
        }

        /// <summary>The timer pill (top, left of the station HUD); returns its text. Hide the pill through the text's parent.</summary>
        public TMP_Text BuildTimer() => BuildInfoPill("Timer", 1126f, 220f, _art.IconTimer, "0:00");

        /// <summary>A navy pill in the top bar (icon + short bold text) from <paramref name="left"/> (x from the left of the screen); returns
        /// its text. Hide the pill through the text's parent.</summary>
        /// <param name="goal">Amber pill with navy icon and text (a goal, e.g. the time to set) instead of the navy one.</param>
        public TMP_Text BuildInfoPill(string name, float left, float width, Sprite icon, string text, bool goal = false)
        {
            RectTransform pill = Place(NewRect(name, Root), new Vector2(0f, 1f), new Vector2(left - PillShadow, -34f + PillShadow),
                new Vector2(width + 2f * PillShadow, 68f + 2f * PillShadow), new Vector2(0f, 1f));
            Sliced(pill, goal ? _art.PillAmber : _art.Pill, goal ? Amber : Navy);
            Image image = Img(Place(NewRect("Icon", pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 18f, 0f), new Vector2(44f, 44f),
                new Vector2(0f, 0.5f)), icon, goal ? Navy : Amber);
            image.preserveAspect = true;
            image.color = icon != null ? (goal ? Color.white : Amber) : image.color;
            return Text(Place(NewRect("Text", pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 74f, 0f), new Vector2(width - 84f, 56f),
                new Vector2(0f, 0.5f)), text, 36f, goal ? Navy : Cream, true);
        }

        /// <summary>"Bỏ cuộc" with the close icon, bottom right (a control icon always says what it does).</summary>
        public Button BuildGiveUp(Action onClick)
        {
            RectTransform pill = Place(NewRect("GiveUp", Root), new Vector2(1f, 0f), new Vector2(-40f + PillShadow, 30f - PillShadow),
                new Vector2(190f + 2f * PillShadow, 60f + 2f * PillShadow), new Vector2(1f, 0f));
            Image back = Sliced(pill, _art.Pill, Navy);
            back.raycastTarget = true;
            back.raycastPadding = new Vector4(PillShadow, PillShadow, PillShadow, PillShadow);
            Image icon = Img(Place(NewRect("Icon", pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 24f, 0f), new Vector2(26f, 26f),
                new Vector2(0f, 0.5f)), _art.IconClose, Coral);
            icon.preserveAspect = true;
            TMP_Text text = Text(Place(NewRect("Text", pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 62f, 0f), new Vector2(120f, 44f),
                new Vector2(0f, 0.5f)), "Bỏ cuộc", 24f, Cream, false);
            text.alignment = TextAlignmentOptions.Left;
            Button button = pill.gameObject.AddComponent<Button>();
            button.targetGraphic = back;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            button.colors = colors;
            button.onClick.AddListener(() => onClick());
            return button;
        }

        /// <summary>A pill button (outline or amber) with a short word, for actions inside a game ("Gỡ hết").</summary>
        public Button BuildButton(string name, RectTransform parent, string word, Action onClick)
        {
            RectTransform pill = NewRect(name, parent);
            pill.anchorMin = pill.anchorMax = pill.pivot = new Vector2(0.5f, 0.5f);
            pill.sizeDelta = new Vector2(180f + 2f * PillShadow, 60f + 2f * PillShadow);
            Image back = Sliced(pill, _art.Pill, Navy);
            back.raycastTarget = true;
            back.raycastPadding = new Vector4(PillShadow, PillShadow, PillShadow, PillShadow);
            Image outline = Sliced(Stretch(NewRect("Outline", pill)), _art.PillOutline, new Color(1f, 1f, 1f, 0f));
            outline.color = _art.PillOutline != null ? new Color(1f, 1f, 1f, 0.7f) : outline.color;
            Text(Stretch(NewRect("Text", pill)), word, 26f, Cream, true);
            Button button = pill.gameObject.AddComponent<Button>();
            button.targetGraphic = back;
            button.onClick.AddListener(() => onClick());
            return button;
        }

        /// <summary>The short control hint at the bottom centre (mouse icon + 2–4 words).</summary>
        public HintPill BuildHint() => new HintPill(this);

        public IntroCard BuildIntroCard() => new IntroCard(this);

        public Stamp BuildStamp() => new Stamp(this);

        public ResultCard BuildResult() => new ResultCard(this);

        // ---------- parts ----------

        internal sealed class HintPill
        {
            private readonly RectTransform _pill;
            private readonly TMP_Text _text;

            public HintPill(MinigameFrame frame)
            {
                _pill = Place(NewRect("Hint", frame.Root), new Vector2(0.5f, 0f), new Vector2(0f, 30f - PillShadow), new Vector2(300f, 60f + 2f * PillShadow),
                    new Vector2(0.5f, 0f));
                frame.Sliced(_pill, frame._art.Pill, Navy);
                Image mouse = frame.Img(Place(NewRect("Mouse", _pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 26f, 0f), new Vector2(22f, 30f),
                    new Vector2(0f, 0.5f)), frame._art.IconMouse, Color.white);
                mouse.preserveAspect = true;
                _text = frame.Text(Place(NewRect("Text", _pill), new Vector2(0f, 0.5f), new Vector2(PillShadow + 60f, 0f), new Vector2(400f, 50f),
                    new Vector2(0f, 0.5f)), string.Empty, 24f, Cream, false);
                _text.alignment = TextAlignmentOptions.Left;
                _pill.gameObject.SetActive(false);
            }

            public void Show(string text)
            {
                _text.text = text;
                float width = _text.GetPreferredValues(text).x;
                // 26 px pad · icon 22 · 12 px gap · word · 28 px pad.
                _pill.sizeDelta = new Vector2(Mathf.Ceil(width) + 60f + 28f + 2f * PillShadow, _pill.sizeDelta.y);
                _pill.gameObject.SetActive(!string.IsNullOrEmpty(text));
            }

            public void Hide() => _pill.gameObject.SetActive(false);
        }

        /// <summary>The card before a stage: amber banner, round NPC face with a name chip, one line, one hint, "Bắt đầu ▶".</summary>
        internal sealed class IntroCard
        {
            private readonly RectTransform _card;
            private readonly TMP_Text _banner;
            private readonly Image _face;
            private readonly TMP_Text _name;
            private readonly TMP_Text _line;
            private readonly TMP_Text _hint;
            private Action _start;
            private float _age;

            // Layout (visible card 800 × 320, centre-anchored; user fix pass 2026-12-13, Fix1.png): the banner sits as a tab across the top
            // edge; left column = face disc (ring 172) with the name chip tucked under it; right column = line, hint and "Bắt đầu", all on
            // one left edge (x = TextLeft) and stacked on an even rhythm, the two columns centred on the same height. The card sits low in
            // the viewfinder so her face stays visible above it.
            private const float CardW = 800f;
            private const float CardH = 320f;
            private const float Disc = 150f;
            private const float TextLeft = -CardW / 2f + 272f;

            public IntroCard(MinigameFrame frame)
            {
                MinigameFrameArt art = frame._art;
                _card = Place(NewRect("IntroCard", frame.Root), new Vector2(0.5f, 0.5f), new Vector2(0f, -110f),
                    new Vector2(CardW + 2f * PanelShadow, CardH + 2f * PanelShadow), new Vector2(0.5f, 0.5f));
                frame.Sliced(_card, art.Panel, Navy);
                Vector2 mid = new Vector2(0.5f, 0.5f);

                RectTransform banner = Place(NewRect("Banner", _card), mid, new Vector2(0f, CardH / 2f),
                    new Vector2(280f + 2f * PillShadow, 60f + 2f * PillShadow), mid);
                frame.Sliced(banner, art.PillAmber, Amber);
                _banner = frame.Text(Stretch(NewRect("Text", banner)), string.Empty, 30f, Navy, true);
                _banner.characterSpacing = 4f;

                // Face column: centre x 48 px + half the ring from the left edge; ring + chip (overlap 14) centred on y = -5.
                float faceX = -CardW / 2f + 48f + 90f;
                float faceY = 11f;
                RectTransform faceRoot = Place(NewRect("Face", _card), mid, new Vector2(faceX, faceY), new Vector2(Disc, Disc), mid);
                Image mask = frame.Img(faceRoot, art.PortraitMask, Hex(0xC9D3F0));
                faceRoot.gameObject.AddComponent<Mask>().showMaskGraphic = true;
                _face = frame.Img(Stretch(NewRect("Picture", faceRoot)), null, Color.white);
                _face.preserveAspect = true;
                float ring = Disc * 212f / 184f;
                frame.Img(Place(NewRect("Ring", _card), mid, new Vector2(faceX, faceY), new Vector2(ring, ring), mid), art.PortraitRing, Amber);
                RectTransform nameChip = Place(NewRect("Name", _card), mid, new Vector2(faceX, faceY - ring / 2f + 14f - 23f),
                    new Vector2(160f + 2f * PillShadow, 46f + 2f * PillShadow), mid);
                frame.Sliced(nameChip, art.PillAmber, Amber);
                _name = frame.Text(Stretch(NewRect("Text", nameChip)), string.Empty, 22f, Navy, true);
                mask.raycastTarget = false;

                // Text column: line (44) · 12 · hint (36) · 30 · button (70) = 192 tall, centred on y = -5.
                Vector2 left = new Vector2(0f, 0.5f);
                _line = frame.Text(Place(NewRect("Line", _card), mid, new Vector2(TextLeft, 69f), new Vector2(CardW / 2f - 48f - TextLeft, 44f), left),
                    string.Empty, 34f, Cream, true);
                _line.alignment = TextAlignmentOptions.Left;
                _line.enableAutoSizing = true;
                _line.fontSizeMin = 26f;
                _line.fontSizeMax = 34f;
                Image mouse = frame.Img(Place(NewRect("Mouse", _card), mid, new Vector2(TextLeft + 2f, 17f), new Vector2(22f, 30f), left), art.IconMouse,
                    Color.white);
                mouse.preserveAspect = true;
                mouse.color = new Color(1f, 1f, 1f, 0.8f);
                _hint = frame.Text(Place(NewRect("Hint", _card), mid, new Vector2(TextLeft + 36f, 17f), new Vector2(400f, 36f), left), string.Empty, 26f,
                    new Color(Cream.r, Cream.g, Cream.b, 0.8f), false);
                _hint.alignment = TextAlignmentOptions.Left;

                RectTransform button = Place(NewRect("Start", _card), mid, new Vector2(TextLeft - PillShadow, -66f),
                    new Vector2(220f + 2f * PillShadow, 70f + 2f * PillShadow), left);
                Image buttonImage = frame.Sliced(button, art.PillAmber, Amber);
                buttonImage.raycastTarget = true;
                buttonImage.raycastPadding = new Vector4(PillShadow, PillShadow, PillShadow, PillShadow);
                Button click = button.gameObject.AddComponent<Button>();
                click.transition = Selectable.Transition.ColorTint;
                ColorBlock colors = click.colors;
                colors.highlightedColor = new Color(1.06f, 1.06f, 1.06f, 1f);
                colors.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
                click.colors = colors;
                click.onClick.AddListener(() => Start());
                // Just the word, centred (the kit arrow is amber, so it vanished on the amber button and pushed the word off-centre).
                frame.Text(Stretch(NewRect("Text", button)), "Bắt đầu", 32f, Navy, true);
                _card.gameObject.SetActive(false);
            }

            public bool IsOpen => _card.gameObject.activeSelf;

            /// <param name="faceCrop">Square of <paramref name="face"/> (pixels, from its top-left) shown in the disc; zero = the whole sprite.</param>
            public void Show(string banner, Sprite face, Rect faceCrop, string name, string line, string hint, Action start)
            {
                _banner.text = banner;
                ShowCropped(_face, face, faceCrop);
                _name.text = name;
                _line.text = line;
                _hint.text = hint;
                _start = start;
                _age = 0f;
                _card.localScale = Vector3.one * 0.85f;
                _card.SetAsLastSibling();
                _card.gameObject.SetActive(true);
            }

            /// <summary>Same as a click on "Bắt đầu"; for tools and tests.</summary>
            public void Start()
            {
                if (!IsOpen)
                {
                    return;
                }

                _card.gameObject.SetActive(false);
                Action start = _start;
                _start = null;
                start?.Invoke();
            }

            public void Hide()
            {
                _start = null;
                _card.gameObject.SetActive(false);
            }

            public void Tick(float dt)
            {
                if (!IsOpen)
                {
                    return;
                }

                _age += dt;
                _card.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, BackOut(Mathf.Clamp01(_age / PopTime)));
            }
        }

        /// <summary>The big feedback stamp: amber for good, coral for bad; slams down, then fades.</summary>
        internal sealed class Stamp
        {
            private readonly MinigameFrame _frame;
            private readonly RectTransform _stamp;
            private readonly Image _back;
            private readonly TMP_Text _text;
            private readonly CanvasGroup _group;
            private float _age = -1f;
            private float _hold;
            private float _angle;

            public Stamp(MinigameFrame frame)
            {
                _frame = frame;
                _stamp = Place(NewRect("Stamp", frame.Root), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(400f, 150f + 2f * StampShadow),
                    new Vector2(0.5f, 0.5f));
                _back = frame.Img(_stamp, frame._art.StampAmber, Amber);
                _back.type = frame._art.StampAmber != null ? Image.Type.Tiled : Image.Type.Simple;
                _text = frame.Text(Place(NewRect("Text", _stamp), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(900f, 130f), new Vector2(0.5f, 0.5f)),
                    string.Empty, 96f, Navy, true);
                _text.characterSpacing = 6f;
                _group = _stamp.gameObject.AddComponent<CanvasGroup>();
                _group.blocksRaycasts = false;
                _stamp.gameObject.SetActive(false);
            }

            public RectTransform Rect => _stamp;

            /// <summary>Shows <paramref name="text"/> for <paramref name="hold"/> seconds (≤ 0: until <see cref="Hide"/>).</summary>
            public void Show(string text, bool good, float hold, float angle)
            {
                bool tiled = (good ? _frame._art.StampAmber : _frame._art.StampCoral) != null;
                _back.sprite = good ? _frame._art.StampAmber : _frame._art.StampCoral;
                _back.type = tiled ? Image.Type.Tiled : Image.Type.Simple;
                _back.color = tiled ? Color.white : good ? Amber : Coral;
                _text.text = text;
                _text.color = good ? Navy : Cream;
                float width = _text.GetPreferredValues(text).x + 120f;
                _stamp.sizeDelta = new Vector2(Mathf.Ceil((width + 2f * StampShadow) / 12f) * 12f, _stamp.sizeDelta.y);
                _angle = angle;
                _hold = hold;
                _age = 0f;
                _stamp.SetAsLastSibling();
                _stamp.gameObject.SetActive(true);
                Tick(0f);
            }

            public void Hide()
            {
                _age = -1f;
                _stamp.gameObject.SetActive(false);
            }

            public void Tick(float dt)
            {
                if (_age < 0f)
                {
                    return;
                }

                _age += dt;
                float slam = Mathf.Clamp01(_age / 0.14f);
                _stamp.localScale = Vector3.one * Mathf.Lerp(1.45f, 1f, slam * slam);
                _stamp.localEulerAngles = new Vector3(0f, 0f, _angle);
                float fade = _hold > 0f ? Mathf.Clamp01((_age - _hold) / 0.2f) : 0f;
                _group.alpha = Mathf.Min(Mathf.Clamp01(_age / 0.06f), 1f - fade);
                if (_hold > 0f && fade >= 1f)
                {
                    Hide();
                }
            }
        }

        /// <summary>The card at the end: banner (amber / coral), big ✓ / ✕ badge, a row of tokens, "Tiếp tục" with the mouse icon.</summary>
        internal sealed class ResultCard
        {
            private readonly MinigameFrame _frame;
            private readonly RectTransform _card;
            private readonly Image _bannerBack;
            private readonly TMP_Text _banner;
            private readonly Image _badge;
            private readonly RectTransform _tokenRow;
            private readonly List<Image> _tokens = new List<Image>();
            private float _age;

            public ResultCard(MinigameFrame frame)
            {
                _frame = frame;
                MinigameFrameArt art = frame._art;
                // Layout (visible 480 × 340, centre-anchored; user fix pass 2026-12-13, Fix3.png): banner as a tab across the top edge, badge,
                // token row, then "Tiếp tục" centred at the bottom (mouse icon 10 px from its word) instead of alone in a corner.
                const float w = 480f;
                const float h = 340f;
                Vector2 mid = new Vector2(0.5f, 0.5f);
                Vector2 left = new Vector2(0f, 0.5f);
                _card = Place(NewRect("ResultCard", frame.Root), mid, new Vector2(0f, -90f), new Vector2(w + 2f * PanelShadow, h + 2f * PanelShadow), mid);
                frame.Sliced(_card, art.Panel, Navy);
                RectTransform banner = Place(NewRect("Banner", _card), mid, new Vector2(0f, h / 2f), new Vector2(280f + 2f * PillShadow, 60f + 2f * PillShadow),
                    mid);
                _bannerBack = frame.Sliced(banner, art.PillAmber, Amber);
                _banner = frame.Text(Stretch(NewRect("Text", banner)), string.Empty, 30f, Navy, true);
                _banner.characterSpacing = 4f;
                _badge = frame.Img(Place(NewRect("Badge", _card), mid, new Vector2(0f, 48f), new Vector2(120f, 120f), mid), art.ResultWin, Amber);
                _tokenRow = Place(NewRect("Tokens", _card), mid, new Vector2(0f, -62f), new Vector2(400f, 50f), mid);

                const string nextWord = "Tiếp tục";
                TMP_Text next = frame.Text(NewRect("Next", _card), nextWord, 22f, new Color(Cream.r, Cream.g, Cream.b, 0.65f), false);
                next.alignment = TextAlignmentOptions.Left;
                float wordWidth = Mathf.Ceil(next.GetPreferredValues(nextWord).x) + 4f;
                float rowLeft = -(18f + 10f + wordWidth) / 2f;
                float rowY = -h / 2f + 36f;
                Image mouse = frame.Img(Place(NewRect("Mouse", _card), mid, new Vector2(rowLeft, rowY), new Vector2(18f, 24f), left), art.IconMouse,
                    Color.white);
                mouse.preserveAspect = true;
                mouse.color = new Color(1f, 1f, 1f, 0.65f);
                Place((RectTransform)next.transform, mid, new Vector2(rowLeft + 28f, rowY), new Vector2(wordWidth, 32f), left);
                _card.gameObject.SetActive(false);
            }

            public bool IsOpen => _card.gameObject.activeSelf;

            /// <param name="tokens">One entry per token (true = lit), or null for none.</param>
            public void Show(string banner, bool good, IReadOnlyList<bool> tokens, Sprite on, Sprite off)
            {
                MinigameFrameArt art = _frame._art;
                _bannerBack.sprite = good ? art.PillAmber : art.PillCoral;
                _bannerBack.color = (good ? art.PillAmber : art.PillCoral) != null ? Color.white : good ? Amber : Coral;
                _banner.text = banner;
                _banner.color = good ? Navy : Cream;
                _badge.sprite = good ? art.ResultWin : art.ResultLose;
                _badge.color = _badge.sprite != null ? Color.white : good ? Amber : Coral;

                foreach (Image token in _tokens)
                {
                    UnityEngine.Object.Destroy(token.gameObject);
                }

                _tokens.Clear();
                int count = tokens?.Count ?? 0;
                // Without a token row the badge sits in the middle of the space above "Tiếp tục".
                ((RectTransform)_badge.transform).anchoredPosition = new Vector2(0f, count > 0 ? 48f : 0f);
                for (int i = 0; i < count; i++)
                {
                    Image token = _frame.Img(Place(NewRect("Token " + i, _tokenRow), new Vector2(0.5f, 0.5f), new Vector2((i - (count - 1) / 2f) * 84f, 0f),
                        new Vector2(64f, 50f), new Vector2(0.5f, 0.5f)), tokens[i] ? on : off, Color.white);
                    token.preserveAspect = true;
                    _tokens.Add(token);
                }

                _age = 0f;
                _card.localScale = Vector3.one * 0.85f;
                _card.SetAsLastSibling();
                _card.gameObject.SetActive(true);
            }

            public void Hide() => _card.gameObject.SetActive(false);

            public void Tick(float dt)
            {
                if (!IsOpen)
                {
                    return;
                }

                _age += dt;
                _card.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, BackOut(Mathf.Clamp01(_age / PopTime)));
            }
        }

        // ---------- helpers ----------

        /// <summary>A disc (mask + amber ring) of <paramref name="diameter"/> showing <paramref name="crop"/> of <paramref name="sprite"/>.</summary>
        public RectTransform Portrait(string name, RectTransform parent, float diameter, Sprite sprite, Rect crop)
        {
            RectTransform root = NewRect(name, parent);
            root.sizeDelta = new Vector2(diameter, diameter);
            RectTransform disc = Stretch(NewRect("Mask", root));
            Img(disc, _art.PortraitMask, Hex(0xC9D3F0));
            disc.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            ShowCropped(Img(Stretch(NewRect("Picture", disc)), null, Color.white), sprite, crop);
            RectTransform ring = NewRect("Ring", root);
            ring.anchorMin = Vector2.zero;
            ring.anchorMax = Vector2.one;
            float pad = diameter * (212f / 184f - 1f) / 2f;
            ring.offsetMin = new Vector2(-pad, -pad);
            ring.offsetMax = new Vector2(pad, pad);
            Img(ring, _art.PortraitRing, Amber);
            return root;
        }

        /// <summary>
        /// Shows the <paramref name="crop"/> square of <paramref name="sprite"/> (pixels from its top-left) filling the image's parent;
        /// a zero crop shows the whole sprite.
        /// </summary>
        public static void ShowCropped(Image image, Sprite sprite, Rect crop)
        {
            image.sprite = sprite;
            image.enabled = sprite != null;
            image.color = Color.white;
            var rect = (RectTransform)image.transform;
            if (sprite == null || crop.width <= 0f)
            {
                image.preserveAspect = true;
                Stretch(rect);
                return;
            }

            var holder = (RectTransform)rect.parent;
            float scale = holder.rect.width / crop.width;
            image.preserveAspect = false;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = sprite.rect.size * scale;
            rect.anchoredPosition = new Vector2(-crop.x * scale, crop.y * scale);
        }

        public Image Img(RectTransform rect, Sprite sprite, Color fallback)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = sprite != null ? Color.white : fallback;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>A 9-slice image; the rect already includes the sprite's shadow margin.</summary>
        public Image Sliced(RectTransform rect, Sprite sprite, Color fallback)
        {
            Image image = Img(rect, sprite, fallback);
            image.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            return image;
        }

        public TMP_Text Text(RectTransform rect, string text, float size, Color color, bool bold)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null)
            {
                label.font = _font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            return label;
        }

        public static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        public static RectTransform Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        /// <summary>Anchors the rect at one point of its parent (<paramref name="anchor"/>), with its own <paramref name="pivot"/>.</summary>
        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static float BackOut(float k)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = k - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        public static Color Hex(int rgb) => new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
    }
}
