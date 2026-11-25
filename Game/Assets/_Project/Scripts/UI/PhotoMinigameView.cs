using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox screen of the photo mini game (DL-507, layout and art PROPOSED placeholders). Builds its own UI in code under the
    /// RectTransform it sits on (a full-screen child of a Screen Space canvas), so the scene needs no extra set-up.
    /// <list type="bullet">
    /// <item>A camera viewfinder shows the girl posing in front of the train window. The blur of <see cref="PhotoFocusModel"/> is
    /// drawn as ghost copies of her picture that drift apart, plus a shake of the whole picture.</item>
    /// <item>The focus frame and the focus bar turn green while the picture is sharp. A left click anywhere takes a shot.</item>
    /// <item>After each shot: a white flash and "NÉT!" / "NHÒE..." for a moment. After the last shot: the score, then the screen
    /// closes and reports the number of sharp shots.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PhotoMinigameView : MonoBehaviour, IPhotoMinigameView
    {
        private const string Title = "Chụp ảnh giúp Linh";
        private const string Hint = "Tàu rung làm máy mất nét. Click chuột đúng lúc khung chuyển XANH để chụp!";

        [Header("Feel (PROPOSED)")]
        [SerializeField] private float _maxGhostOffset = 26f;
        [SerializeField] private float _maxShake = 18f;
        [SerializeField] private float _shotPause = 0.6f;
        [SerializeField] private float _resultPause = 1.8f;

        private static readonly Color Sharp = new Color(0.3f, 0.95f, 0.4f);
        private static readonly Color Blurry = new Color(1f, 0.35f, 0.3f);

        private static Sprite _girlSprite;
        private static Sprite _cornerSprite;

        private RectTransform _root;
        private RectTransform _subject;
        private Image _girl;
        private readonly List<Image> _ghosts = new List<Image>();
        private readonly List<RectTransform> _trees = new List<RectTransform>();
        private readonly List<Image> _corners = new List<Image>();
        private Image _focusFill;
        private Image _flash;
        private TMP_Text _status;
        private TMP_Text _counter;
        private TMP_Text _big;
        private readonly List<Image> _thumbs = new List<Image>();
        private readonly List<TMP_Text> _thumbLabels = new List<TMP_Text>();

        private PhotoFocusModel _model;
        private Action<int> _finished;
        private float _pause;
        private float _flashTime;
        private bool _closing;
        private float _treeScroll;

        public bool IsPlaying => _model != null;

        /// <summary>Creates the view as a full-screen child of <paramref name="parent"/> (the canvas of the dialogue box).</summary>
        public static PhotoMinigameView Create(Transform parent)
        {
            var go = new GameObject("PhotoMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<PhotoMinigameView>();
        }

        public void Play(PhotoFocusModel model, Action<int> finished)
        {
            Build();
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _finished = finished;
            _pause = 0f;
            _flashTime = 0f;
            _closing = false;
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            for (int i = 0; i < _thumbs.Count; i++)
            {
                _thumbs[i].gameObject.SetActive(i < model.ShotCount);
                _thumbs[i].color = new Color(1f, 1f, 1f, 0.15f);
                _thumbLabels[i].text = (i + 1).ToString();
            }

            _big.text = string.Empty;
            Refresh();
        }

        public void Stop()
        {
            _model = null;
            _finished = null;
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }

        /// <summary>Same as a click on the screen; for tools/tests.</summary>
        public void Shoot()
        {
            if (_model == null || _closing || _pause > 0f || _model.IsFinished)
            {
                return;
            }

            int index = _model.ShotsTaken;
            bool sharp = _model.TakeShot();
            _flashTime = 0.18f;
            _pause = _shotPause;
            if (index < _thumbs.Count)
            {
                _thumbs[index].color = sharp ? Sharp : Blurry;
                _thumbLabels[index].text = sharp ? "Nét" : "Nhòe";
            }

            _big.text = sharp ? "NÉT!" : "NHÒE...";
            _big.color = sharp ? Sharp : Blurry;
            if (_model.IsFinished)
            {
                _closing = true;
                _pause = _shotPause + _resultPause;
            }
        }

        private void Awake() => Build();

        private void Update()
        {
            if (_model == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            _flashTime = Mathf.Max(0f, _flashTime - dt);
            if (_pause > 0f)
            {
                _pause -= dt;
                if (_closing && _pause <= _resultPause && _model.IsFinished)
                {
                    _big.text = $"Ảnh đẹp: {_model.SharpShots}/{_model.ShotCount}";
                    _big.color = Color.white;
                }

                if (_pause <= 0f)
                {
                    _big.text = string.Empty;
                    if (_closing)
                    {
                        Finish();
                        return;
                    }
                }
            }
            else
            {
                _model.Advance(dt);
            }

            _treeScroll += dt * 520f;
            Refresh();
        }

        private void Finish()
        {
            int sharp = _model.SharpShots;
            Action<int> finished = _finished;
            Stop();
            finished?.Invoke(sharp);
        }

        private void Refresh()
        {
            if (_model == null)
            {
                return;
            }

            float blur = _model.Blur;
            float d = blur * _maxGhostOffset;
            Vector2[] directions = { new Vector2(1f, 0.3f), new Vector2(-1f, -0.3f), new Vector2(0.4f, 1f), new Vector2(-0.4f, -1f) };
            for (int i = 0; i < _ghosts.Count; i++)
            {
                ((RectTransform)_ghosts[i].transform).anchoredPosition = directions[i] * d;
                _ghosts[i].color = new Color(1f, 1f, 1f, 0.32f * Mathf.Clamp01(blur * 3f));
            }

            _girl.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.45f, blur));
            _subject.anchoredPosition = new Vector2(_model.ShakeX, _model.ShakeY) * _maxShake + new Vector2(0f, Mathf.Sin(_model.Time * 2f) * 4f);

            Color frame = _model.IsSharp ? Sharp : Blurry;
            foreach (Image corner in _corners)
            {
                corner.color = frame;
            }

            ((RectTransform)_focusFill.transform).anchorMax = new Vector2(1f - blur, 1f);
            _focusFill.color = frame;
            _status.text = _model.IsSharp ? "ĐÃ LẤY NÉT" : "Đang lấy nét...";
            _status.color = frame;
            _counter.text = $"Ảnh: {Mathf.Min(_model.ShotsTaken, _model.ShotCount)}/{_model.ShotCount}";
            _flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_flashTime / 0.18f) * 0.9f);

            for (int i = 0; i < _trees.Count; i++)
            {
                float x = Mathf.Repeat(-_treeScroll + i * 320f, 1280f) - 640f;
                _trees[i].anchoredPosition = new Vector2(x, _trees[i].anchoredPosition.y);
            }
        }

        // ---------- UI construction ----------

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            TMP_Text fontSource = GetComponentInParent<Canvas>() != null
                ? GetComponentInParent<Canvas>().rootCanvas.GetComponentInChildren<TMP_Text>(true)
                : null;

            _root = NewRect("Root", transform);
            Stretch(_root);
            Image dim = _root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.88f);
            Button click = _root.gameObject.AddComponent<Button>();
            click.transition = Selectable.Transition.None;
            click.onClick.AddListener(Shoot);

            // Viewfinder: the train window behind her.
            RectTransform finder = NewRect("Viewfinder", _root);
            Center(finder, new Vector2(0f, 30f), new Vector2(980f, 640f));
            RectMask2D mask = finder.gameObject.AddComponent<RectMask2D>();
            mask.enabled = true;
            AddImage(finder, new Color(0.18f, 0.2f, 0.24f));

            RectTransform window = NewRect("Window", finder);
            Center(window, new Vector2(0f, 90f), new Vector2(1280f, 300f));
            AddImage(window, new Color(0.62f, 0.82f, 0.96f));
            for (int i = 0; i < 4; i++)
            {
                RectTransform tree = NewRect("Tree " + i, window);
                Center(tree, new Vector2(0f, -70f + (i % 2) * 20f), new Vector2(90f + (i % 3) * 30f, 120f + (i % 2) * 40f));
                AddImage(tree, new Color(0.25f, 0.55f, 0.3f));
                _trees.Add(tree);
            }

            RectTransform frameBar = NewRect("WindowFrame", finder);
            Center(frameBar, new Vector2(0f, -70f), new Vector2(1280f, 26f));
            AddImage(frameBar, new Color(0.75f, 0.76f, 0.8f));

            _subject = NewRect("Subject", finder);
            Center(_subject, Vector2.zero, new Vector2(330f, 420f));
            for (int i = 0; i < 4; i++)
            {
                RectTransform ghost = NewRect("Ghost " + i, _subject);
                Stretch(ghost);
                Image image = AddImage(ghost, Color.white);
                image.sprite = GirlSprite();
                image.preserveAspect = true;
                _ghosts.Add(image);
            }

            RectTransform girl = NewRect("Girl", _subject);
            Stretch(girl);
            _girl = AddImage(girl, Color.white);
            _girl.sprite = GirlSprite();
            _girl.preserveAspect = true;

            // Focus frame: four corners around her face.
            Vector2[] cornerPositions = { new Vector2(-120f, 150f), new Vector2(120f, 150f), new Vector2(120f, -70f), new Vector2(-120f, -70f) };
            for (int i = 0; i < 4; i++)
            {
                RectTransform corner = NewRect("Corner " + i, finder);
                Center(corner, cornerPositions[i], new Vector2(56f, 56f));
                corner.localEulerAngles = new Vector3(0f, 0f, -90f * i);
                Image image = AddImage(corner, Blurry);
                image.sprite = CornerSprite();
                _corners.Add(image);
            }

            _flash = AddImage(Stretch(NewRect("Flash", finder)), Color.clear);

            // Texts, focus bar and the three shot slots.
            AddText(Center(NewRect("Title", _root), new Vector2(0f, 420f), new Vector2(1200f, 60f)), fontSource, Title, 44f, Color.white);
            AddText(Center(NewRect("Hint", _root), new Vector2(0f, 370f), new Vector2(1400f, 44f)), fontSource, Hint, 28f,
                new Color(0.85f, 0.85f, 0.85f));
            _status = AddText(Center(NewRect("Status", _root), new Vector2(0f, -330f), new Vector2(600f, 44f)), fontSource, string.Empty, 30f, Color.white);
            _counter = AddText(Center(NewRect("Counter", _root), new Vector2(620f, 330f), new Vector2(260f, 44f)), fontSource, string.Empty, 32f, Color.white);
            _big = AddText(Center(NewRect("Big", _root), new Vector2(0f, 30f), new Vector2(900f, 120f)), fontSource, string.Empty, 84f, Color.white);

            RectTransform bar = Center(NewRect("FocusBar", _root), new Vector2(0f, -375f), new Vector2(600f, 22f));
            AddImage(bar, new Color(1f, 1f, 1f, 0.15f));
            _focusFill = AddImage(Stretch(NewRect("Fill", bar)), Blurry);
            RectTransform mark = Center(NewRect("SharpMark", bar), new Vector2(300f * (1f - 2f * PhotoFocusModel.DefaultSharpThreshold), 0f),
                new Vector2(4f, 34f));
            AddImage(mark, Color.white);

            for (int i = 0; i < PhotoFocusModel.DefaultShotCount; i++)
            {
                RectTransform thumb = Center(NewRect("Shot " + i, _root), new Vector2(-150f + i * 150f, -440f), new Vector2(120f, 70f));
                _thumbs.Add(AddImage(thumb, new Color(1f, 1f, 1f, 0.15f)));
                _thumbLabels.Add(AddText(Stretch(NewRect("Label", thumb)), fontSource, (i + 1).ToString(), 28f, Color.black));
            }

            foreach (Graphic graphic in _root.GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = graphic.gameObject == _root.gameObject;
            }

            _root.gameObject.SetActive(false);
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static RectTransform Center(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static Image AddImage(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static TMP_Text AddText(RectTransform rect, TMP_Text fontSource, string text, float size, Color color)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (fontSource != null && fontSource.font != null)
            {
                label.font = fontSource.font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

        // ---------- Placeholder art, drawn once in code until real art exists ----------

        /// <summary>An "L" corner (top-left) of the focus frame.</summary>
        private static Sprite CornerSprite()
        {
            if (_cornerSprite != null)
            {
                return _cornerSprite;
            }

            const int size = 32;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool on = (x < 6 && y >= 0) || (y >= size - 6);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(on ? 255 : 0));
                }
            }

            _cornerSprite = MakeSprite("PhotoCorner", size, size, pixels);
            return _cornerSprite;
        }

        /// <summary>A simple girl with long dark hair and a pink dress, posing with a small tilt.</summary>
        private static Sprite GirlSprite()
        {
            if (_girlSprite != null)
            {
                return _girlSprite;
            }

            const int w = 220;
            const int h = 280;
            var pixels = new Color32[w * h];
            Color hair = new Color(0.17f, 0.11f, 0.09f);
            Color skin = new Color(1f, 0.86f, 0.74f);
            Color dress = new Color(0.95f, 0.55f, 0.7f);
            Color eye = new Color(0.12f, 0.08f, 0.08f);
            Color blush = new Color(1f, 0.6f, 0.65f);
            Color mouth = new Color(0.85f, 0.3f, 0.35f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    Color c = Color.clear;
                    // Long hair behind (down to the waist).
                    if (Circle(p, new Vector2(110f, 190f), 62f) < 0f || RoundBox(p, new Vector2(110f, 125f), new Vector2(64f, 66f), 30f) < 0f)
                    {
                        c = hair;
                    }

                    // Dress and arms.
                    if (RoundBox(p, new Vector2(110f, 40f), new Vector2(66f, 46f), 22f) < 0f)
                    {
                        c = dress;
                    }

                    // Raised hand making a "V" beside her face.
                    if (Segment(p, new Vector2(165f, 60f), new Vector2(178f, 150f)) < 9f)
                    {
                        c = skin;
                    }

                    if (Segment(p, new Vector2(178f, 150f), new Vector2(170f, 182f)) < 4f || Segment(p, new Vector2(178f, 150f), new Vector2(190f, 180f)) < 4f)
                    {
                        c = skin;
                    }

                    // Neck and face.
                    if (RoundBox(p, new Vector2(110f, 98f), new Vector2(13f, 16f), 4f) < 0f)
                    {
                        c = skin;
                    }

                    if (Ellipse(p, new Vector2(110f, 168f), new Vector2(44f, 52f)) < 0f)
                    {
                        c = skin;
                    }

                    // Bangs.
                    if (Circle(p, new Vector2(110f, 196f), 48f) < 0f && p.y > 196f + 10f * Mathf.Sin((p.x - 70f) * 0.09f))
                    {
                        c = hair;
                    }

                    // Side locks over the shoulders.
                    if (RoundBox(p, new Vector2(68f, 120f), new Vector2(10f, 50f), 8f) < 0f || RoundBox(p, new Vector2(152f, 120f), new Vector2(10f, 50f), 8f) < 0f)
                    {
                        c = hair;
                    }

                    // Eyes (one winking), blush and smile.
                    if (Circle(p, new Vector2(94f, 168f), 5.5f) < 0f || (Mathf.Abs(p.y - 168f) < 2f && Mathf.Abs(p.x - 126f) < 7f))
                    {
                        c = eye;
                    }

                    if (Circle(p, new Vector2(86f, 152f), 7f) < 0f || Circle(p, new Vector2(134f, 152f), 7f) < 0f)
                    {
                        c = Color.Lerp(skin, blush, 0.7f);
                    }

                    float smile = Mathf.Abs(Vector2.Distance(p, new Vector2(110f, 156f)) - 12f);
                    if (smile < 2f && p.y < 152f)
                    {
                        c = mouth;
                    }

                    pixels[y * w + x] = c;
                }
            }

            _girlSprite = MakeSprite("PhotoGirl", w, h, pixels);
            return _girlSprite;
        }

        private static Sprite MakeSprite(string name, int w, int h, Color32[] pixels)
        {
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f));
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        private static float Circle(Vector2 p, Vector2 c, float r) => Vector2.Distance(p, c) - r;

        private static float Ellipse(Vector2 p, Vector2 c, Vector2 r)
        {
            Vector2 q = new Vector2((p.x - c.x) / r.x, (p.y - c.y) / r.y);
            return q.magnitude - 1f;
        }

        private static float RoundBox(Vector2 p, Vector2 c, Vector2 half, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - c.x), Mathf.Abs(p.y - c.y)) - half + new Vector2(radius, radius);
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
