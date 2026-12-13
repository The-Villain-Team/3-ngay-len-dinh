using System;
using System.Collections;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of Cô Hạnh's catch game (DL-610), on the shared minigame frame (<see cref="MinigameFrame"/>; user 2026-12-13,
    /// fe-experiment/work/minigame_ui/INPUT_03_hanh.md approved as proposed). Her things and the litter fall straight over the blurred
    /// train (no box), her open cream cloth bag follows the mouse x (New Input System) along a faint floor strip. Good and bad items are
    /// told apart by picture and a soft halo behind them (cream = hers, coral = avoid), not by words. Top bar: title chip, 3 hearts,
    /// "0/11" pill, timer. An instruction card first (her face, one line, one hint, "Bắt đầu"); a jolt shakes the field and stamps "RẦM!";
    /// a wrong catch bounces out of the bag with a short speech bubble (a mouse: a big "ÁAA! CHUỘT!" stamp); a result card at the end.
    /// Presentation only: <see cref="HanhCatchGame"/> holds the rules.
    /// </summary>
    public sealed class HanhCatchView : MonoBehaviour, IHanhCatchView
    {
        private const float Scale = 94f; // canvas units per field unit (16 × 9 field = 1504 × 846)
        private const float FieldY = -8f; // field centre below the screen centre (between the top bar and the hint)
        private const float WarningSeconds = 5f;
        private const float EndPause = 1.1f;
        private const float BubbleSeconds = 0.9f;
        private const float ShakeSeconds = 0.3f;
        private const float ShakePixels = 14f;
        private const float BagMouthFromTop = 0.2f; // the bag sprite's mouth line, as a share of its height from the top
        private const string HanhName = "Cô Hạnh";

        /// <summary>Her face in NPC_CO_HANH_Stand (px from the top-left).</summary>
        private static readonly Rect HanhFace = new Rect(110f, 0f, 290f, 290f);

        private MinigameFrameArt _frameArt;
        private HanhCatchMinigameArt _art;
        private MinigameFrame _frame;
        private RectTransform _root;
        private RectTransform _field;
        private RectTransform _itemLayer;
        private RectTransform _bag;
        private RectTransform _bubble;
        private TMP_Text _bubbleText;
        private List<Image> _hearts;
        private TMP_Text _time;
        private TMP_Text _count;
        private Image _countBack;
        private Image _countIcon;
        private MinigameFrame.HintPill _hint;
        private GameObject _giveUp;
        private MinigameFrame.Stamp _stamp;
        private MinigameFrame.Stamp _joltStamp;
        private MinigameFrame.IntroCard _introCard;
        private MinigameFrame.ResultCard _result;

        private readonly Dictionary<HanhCatchItem, Drawn> _drawn = new Dictionary<HanhCatchItem, Drawn>();
        private readonly List<Flyer> _flyers = new List<Flyer>();
        private HanhCatchGame _game;
        private Action<bool> _finished;
        private Phase _phase;
        private float _phaseTimer;
        private bool _closeNextFrame;
        private float _shake;
        private float _bubbleLeft;
        private float _bagTilt;
        private float _bagPuff;
        private float _lastBagX;
        private float _countPop;
        private float _heartPop;
        private bool _enoughStamped;
        private static Sprite _halo;

        private enum Phase
        {
            Intro,
            Playing,
            Ending,
            Result,
        }

        private sealed class Drawn
        {
            public RectTransform Rect;
            public Image Picture;
            public Image Halo;
            public float Age;
            public float LastX;
            public float Spin;
        }

        private sealed class Flyer
        {
            public RectTransform Rect;
            public Image Picture;
            public Vector2 Velocity;
            public float Spin;
            public float Age;
        }

        public static HanhCatchView Create(Transform parent, MinigameFrameArt frameArt = null, HanhCatchMinigameArt art = null)
        {
            var go = new GameObject("HanhCatchView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            MinigameFrame.Stretch(rect);
            rect.SetAsLastSibling();
            HanhCatchView view = go.AddComponent<HanhCatchView>();
            view._frameArt = frameArt ?? new MinigameFrameArt();
            view._art = art ?? new HanhCatchMinigameArt();
            return view;
        }

        public void Play(HanhCatchGame game, Action<bool> finished)
        {
            Build();
            Unhook();
            ClearItems();
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _finished = finished;
            _game.ItemCaught += OnCaught;
            _game.Jolted += OnJolted;
            _closeNextFrame = false;
            _shake = 0f;
            _bubbleLeft = 0f;
            _bagTilt = 0f;
            _bagPuff = 0f;
            _countPop = 0f;
            _heartPop = 0f;
            _enoughStamped = false;
            _lastBagX = _game.BagX;
            _bubble.gameObject.SetActive(false);
            _stamp.Hide();
            _joltStamp.Hide();
            _result.Hide();
            _hint.Hide();
            _giveUp.SetActive(true);
            transform.SetAsLastSibling();
            Refresh();
            StopAllCoroutines();
            StartCoroutine(OpenAfterSnapshot());
        }

        public void Stop()
        {
            StopAllCoroutines();
            Unhook();
            _game = null;
            _finished = null;
            ClearItems();
            if (_root != null)
            {
                _introCard.Hide();
                _root.gameObject.SetActive(false);
                _frame.ReleaseBackdrop();
            }
        }

        /// <summary>Same as a click on "Bắt đầu" of the instruction card; for tools and tests.</summary>
        public void StartPlay() => _introCard?.Start();

        private void OnDestroy()
        {
            Unhook();
            _frame?.ReleaseBackdrop();
        }

        private void Unhook()
        {
            if (_game != null)
            {
                _game.ItemCaught -= OnCaught;
                _game.Jolted -= OnJolted;
            }
        }

        private IEnumerator OpenAfterSnapshot()
        {
            _root.gameObject.SetActive(false);
            yield return _frame.CaptureBackdrop();
            if (_game == null)
            {
                yield break;
            }

            _root.gameObject.SetActive(true);
            _phase = Phase.Intro;
            _introCard.Show("HỨNG ĐỒ", _art.Hanh, _art.Hanh != null ? HanhFace : Rect.zero, HanhName, "Ối, đồ của cô rơi hết rồi!",
                "Di chuột để hứng · Né rác", () =>
                {
                    _phase = Phase.Playing;
                    _hint.Show("Hứng đồ của cô · Né rác, dép, chuột"); // user 2026-12-13: keep it short
                });
        }

        // ---------- game events ----------

        private void OnCaught(HanhCatchItem item)
        {
            if (item.IsHers)
            {
                _bagPuff = 1f;
                _countPop = 1f;
                if (!_enoughStamped && _game.Caught >= HanhCatchGame.CatchToWin)
                {
                    _enoughStamped = true;
                    _stamp.Show("ĐỦ RỒI!", true, 0.7f, -6f);
                }

                return;
            }

            Eject(item);
            _heartPop = 1f;
            if (item.Kind == HanhCatchKind.Rat)
            {
                _stamp.Show("ÁAA! CHUỘT!", false, 0.8f, 5f);
                return;
            }

            ShowBubble(item.Kind == HanhCatchKind.Slipper ? "Dép của ai đây..." : "Ơ, rác mà!");
        }

        private void OnJolted()
        {
            _shake = ShakeSeconds;
            _joltStamp.Show("RẦM!", false, 0.35f, UnityEngine.Random.value < 0.5f ? -5f : 5f);
        }

        private void ShowBubble(string text)
        {
            _bubbleText.text = text;
            float width = Mathf.Ceil(_bubbleText.GetPreferredValues(text).x) + 48f;
            _bubble.sizeDelta = new Vector2(width + 36f, _bubble.sizeDelta.y);
            _bubble.gameObject.SetActive(true);
            _bubbleLeft = BubbleSeconds;
        }

        /// <summary>A wrongly caught item jumps back out of the bag and falls away, spinning and fading.</summary>
        private void Eject(HanhCatchItem item)
        {
            RectTransform rect = NewItemRect(item.Kind, out Image picture, out Image halo);
            UnityEngine.Object.Destroy(halo.gameObject);
            rect.anchoredPosition = new Vector2(_game.BagX * Scale, HanhCatchGame.BagY * Scale + 20f);
            float side = item.Position.x >= _game.BagX ? 1f : -1f;
            _flyers.Add(new Flyer
            {
                Rect = rect,
                Picture = picture,
                Velocity = new Vector2(side * UnityEngine.Random.Range(180f, 300f), UnityEngine.Random.Range(620f, 760f)),
                Spin = side * -360f,
            });
        }

        // ---------- per frame ----------

        private void Update()
        {
            if (_game == null || _root == null || !_root.gameObject.activeSelf)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _introCard.Tick(dt);
            _stamp.Tick(dt);
            _joltStamp.Tick(dt);
            _result.Tick(dt);
            switch (_phase)
            {
                case Phase.Intro:
                    break;
                case Phase.Playing:
                    _game.Tick(dt, ReadPointerX(_game.BagX));
                    if (_game.IsOver)
                    {
                        _phase = Phase.Ending;
                        _phaseTimer = EndPause;
                        _hint.Hide();
                        _giveUp.SetActive(false);
                    }

                    break;
                case Phase.Ending:
                    _phaseTimer -= dt;
                    if (_phaseTimer <= 0f)
                    {
                        ShowResult();
                    }

                    break;
                case Phase.Result:
                    // Closed one frame after the click, so the same click does not also reach the train.
                    if (_closeNextFrame)
                    {
                        Close(_game.Won);
                        return;
                    }

                    Mouse mouse = Mouse.current;
                    if (_phaseTimer > 0f)
                    {
                        _phaseTimer -= dt;
                    }
                    else if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                    {
                        _closeNextFrame = true;
                    }

                    break;
            }

            Animate(dt);
            Refresh();
        }

        private void ShowResult()
        {
            _phase = Phase.Result;
            _phaseTimer = 0.4f;
            _stamp.Hide();
            _joltStamp.Hide();
            _bubble.gameObject.SetActive(false);
            string banner = _game.Won ? "HỨNG GỌN!" : _game.Hearts <= 0 ? "TOÀN RÁC…" : "RƠI MẤT RỒI…";
            var hearts = new List<bool>();
            for (int i = 0; i < HanhCatchGame.StartHearts; i++)
            {
                hearts.Add(i < _game.Hearts);
            }

            _result.Show(banner, _game.Won, hearts, _frameArt.Heart, _frameArt.HeartEmpty);
        }

        private void OnGiveUpPressed()
        {
            if (_game == null || _game.IsOver || _phase == Phase.Result)
            {
                return;
            }

            _game.GiveUp();
            Close(false);
        }

        private void Close(bool won)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(won);
        }

        private float ReadPointerX(float fallback)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return fallback;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(_field, mouse.position.ReadValue(), eventCamera, out Vector2 local)
                ? local.x / Scale // _field's pivot is its bottom-left corner
                : fallback;
        }

        /// <summary>Shake, bag tilt / puff, pops, bubble and the items jumping out of the bag.</summary>
        private void Animate(float dt)
        {
            _shake = Mathf.Max(0f, _shake - dt);
            float shakeX = _shake > 0f ? Mathf.Sin(_shake * 70f) * ShakePixels * (_shake / ShakeSeconds) : 0f;
            _field.anchoredPosition = new Vector2(-HanhCatchGame.FieldWidth * Scale / 2f + shakeX, FieldY - HanhCatchGame.FieldHeight * Scale / 2f);

            // The bag leans into its run a little.
            float speed = dt > 0f ? (_game.BagX - _lastBagX) / dt : 0f;
            _lastBagX = _game.BagX;
            _bagTilt = Mathf.Lerp(_bagTilt, Mathf.Clamp(-speed * 0.9f, -10f, 10f), 1f - Mathf.Exp(-12f * dt));
            _bagPuff = Mathf.Max(0f, _bagPuff - dt / 0.22f);
            _bag.localEulerAngles = new Vector3(0f, 0f, _bagTilt);
            float puff = Mathf.Sin(_bagPuff * Mathf.PI);
            _bag.localScale = new Vector3(1f + 0.08f * puff, 1f + 0.12f * puff, 1f);

            _countPop = Mathf.Max(0f, _countPop - dt / 0.25f);
            _count.transform.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(_countPop * Mathf.PI));

            _heartPop = Mathf.Max(0f, _heartPop - dt / 0.4f);
            for (int i = 0; i < _hearts.Count; i++)
            {
                bool lost = i == _game.Hearts && _heartPop > 0f; // the heart just lost flashes before it empties
                _hearts[i].transform.localScale = Vector3.one * (lost ? 1f + 0.4f * Mathf.Sin(_heartPop * Mathf.PI) : 1f);
            }

            if (_bubbleLeft > 0f)
            {
                _bubbleLeft -= dt;
                _bubble.anchoredPosition = new Vector2(Mathf.Clamp(_game.BagX * Scale, 160f, HanhCatchGame.FieldWidth * Scale - 160f),
                    HanhCatchGame.BagY * Scale + 92f);
                if (_bubbleLeft <= 0f)
                {
                    _bubble.gameObject.SetActive(false);
                }
            }

            for (int i = _flyers.Count - 1; i >= 0; i--)
            {
                Flyer flyer = _flyers[i];
                flyer.Age += dt;
                flyer.Velocity += new Vector2(0f, -2200f) * dt;
                flyer.Rect.anchoredPosition += flyer.Velocity * dt;
                flyer.Rect.localEulerAngles += new Vector3(0f, 0f, flyer.Spin * dt);
                flyer.Picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - (flyer.Age - 0.35f) / 0.3f));
                if (flyer.Age > 0.65f)
                {
                    UnityEngine.Object.Destroy(flyer.Rect.gameObject);
                    _flyers.RemoveAt(i);
                }
            }
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            _bag.anchoredPosition = new Vector2(_game.BagX * Scale, HanhCatchGame.BagY * Scale);
            for (int i = 0; i < _hearts.Count; i++)
            {
                bool full = i < _game.Hearts || (i == _game.Hearts && _heartPop > 0.5f);
                _hearts[i].sprite = full ? _frameArt.Heart : _frameArt.HeartEmpty;
                _hearts[i].color = _frameArt.Heart != null ? Color.white : full ? MinigameFrame.Coral : new Color(1f, 1f, 1f, 0.2f);
            }

            int seconds = Mathf.CeilToInt(_game.TimeLeft);
            _time.text = $"0:{seconds:00}";
            _time.color = seconds <= WarningSeconds ? MinigameFrame.Coral : MinigameFrame.Cream;

            bool enough = _game.Caught >= HanhCatchGame.CatchToWin;
            _count.text = $"{_game.Caught}/{HanhCatchGame.CatchToWin}";
            _count.color = enough ? MinigameFrame.Navy : MinigameFrame.Cream;
            _countBack.sprite = enough ? _frameArt.PillAmber : _frameArt.Pill;
            _countBack.color = _countBack.sprite != null ? Color.white : enough ? MinigameFrame.Amber : MinigameFrame.Navy;
            _countIcon.color = _frameArt.IconBag != null ? (enough ? Color.white : MinigameFrame.Amber) : _countIcon.color;
            DrawItems();
        }

        private void DrawItems()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            var alive = new HashSet<HanhCatchItem>(_game.Falling);
            var gone = new List<HanhCatchItem>();
            foreach (KeyValuePair<HanhCatchItem, Drawn> pair in _drawn)
            {
                if (!alive.Contains(pair.Key))
                {
                    gone.Add(pair.Key);
                }
            }

            foreach (HanhCatchItem item in gone)
            {
                Destroy(_drawn[item].Rect.gameObject);
                _drawn.Remove(item);
            }

            foreach (HanhCatchItem item in _game.Falling)
            {
                if (!_drawn.TryGetValue(item, out Drawn drawn))
                {
                    RectTransform rect = NewItemRect(item.Kind, out Image picture, out Image halo);
                    drawn = new Drawn
                    {
                        Rect = rect, Picture = picture, Halo = halo, LastX = item.Position.x,
                        Spin = (item.Id % 2 == 0 ? 1f : -1f) * (25f + item.Id * 17 % 35),
                    };
                    _drawn[item] = drawn;
                }

                drawn.Age += _phase == Phase.Playing ? dt : 0f;
                drawn.Rect.anchoredPosition = item.Position * Scale;
                // Fades in as it comes out from under the top bar.
                float alpha = Mathf.Clamp01((HanhCatchGame.SpawnY - item.Position.y) / 0.6f);
                Color tint = drawn.Picture.sprite != null ? Color.white : FallbackColor(item.Kind);
                drawn.Picture.color = new Color(tint.r, tint.g, tint.b, alpha);
                drawn.Halo.color = new Color(drawn.Halo.color.r, drawn.Halo.color.g, drawn.Halo.color.b, (item.IsHers ? 0.45f : 0.6f) * alpha);

                if (item.Kind == HanhCatchKind.Rat)
                {
                    float vx = dt > 0f ? (item.Position.x - drawn.LastX) / dt : 0f;
                    bool dashing = item.Dashing;
                    Sprite sprite = dashing && _art.RatDash != null ? _art.RatDash : _art.Rat;
                    if (sprite != null && drawn.Picture.sprite != sprite)
                    {
                        drawn.Picture.sprite = sprite;
                        drawn.Picture.rectTransform.sizeDelta = FitSize(sprite, dashing ? 140f : 120f);
                    }

                    float facing = dashing && vx < 0f ? -1f : 1f; // the dash picture faces right
                    drawn.Picture.rectTransform.localScale = new Vector3(facing, 1f, 1f);
                    drawn.Rect.localEulerAngles = new Vector3(0f, 0f, dashing ? 0f : Mathf.Sin(drawn.Age * 14f + item.Id) * 9f);
                }
                else
                {
                    drawn.Rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(drawn.Age * 1.6f + item.Id) * 14f + drawn.Age * drawn.Spin * 0.4f);
                }

                drawn.LastX = item.Position.x;
            }
        }

        private void ClearItems()
        {
            foreach (Drawn drawn in _drawn.Values)
            {
                if (drawn.Rect != null)
                {
                    Destroy(drawn.Rect.gameObject);
                }
            }

            _drawn.Clear();
            foreach (Flyer flyer in _flyers)
            {
                if (flyer.Rect != null)
                {
                    Destroy(flyer.Rect.gameObject);
                }
            }

            _flyers.Clear();
        }

        // ---------- items ----------

        private Sprite SpriteOf(HanhCatchKind kind)
        {
            switch (kind)
            {
                case HanhCatchKind.RiceBox: return _art.RiceBox;
                case HanhCatchKind.Fruit: return _art.Fruit;
                case HanhCatchKind.WaterBottle: return _art.WaterBottle;
                case HanhCatchKind.BananaPeel: return _art.BananaPeel;
                case HanhCatchKind.EmptyCan: return _art.EmptyCan;
                case HanhCatchKind.Rat: return _art.Rat;
                default: return _art.Slipper;
            }
        }

        /// <summary>Longest side of each item on screen (px).</summary>
        private static float SizeOf(HanhCatchKind kind)
        {
            switch (kind)
            {
                case HanhCatchKind.Fruit: return 98f;
                case HanhCatchKind.EmptyCan: return 106f;
                case HanhCatchKind.Rat: return 120f;
                case HanhCatchKind.Slipper: return 122f;
                default: return 115f;
            }
        }

        private static Color FallbackColor(HanhCatchKind kind)
        {
            switch (kind)
            {
                case HanhCatchKind.RiceBox: return new Color(0.97f, 0.95f, 0.86f);
                case HanhCatchKind.Fruit: return new Color(1f, 0.6f, 0.2f);
                case HanhCatchKind.WaterBottle: return new Color(0.55f, 0.8f, 1f);
                case HanhCatchKind.BananaPeel: return new Color(0.75f, 0.65f, 0.3f);
                case HanhCatchKind.EmptyCan: return new Color(0.6f, 0.62f, 0.65f);
                case HanhCatchKind.Rat: return new Color(0.55f, 0.53f, 0.52f);
                default: return new Color(0.55f, 0.6f, 0.66f);
            }
        }

        private static Vector2 FitSize(Sprite sprite, float longest)
        {
            if (sprite == null)
            {
                return new Vector2(longest * 0.7f, longest * 0.7f);
            }

            Vector2 size = sprite.rect.size;
            return size.x >= size.y ? new Vector2(longest, longest * size.y / size.x) : new Vector2(longest * size.x / size.y, longest);
        }

        /// <summary>An item: a soft halo (cream = hers, coral = avoid) behind its picture; pivot at its centre, in field pixels.</summary>
        private RectTransform NewItemRect(HanhCatchKind kind, out Image picture, out Image halo)
        {
            RectTransform rect = MinigameFrame.NewRect(kind.ToString(), _itemLayer);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = Vector2.zero;

            float longest = SizeOf(kind);
            Color haloColor = HanhCatchGame.IsHers(kind) ? MinigameFrame.Cream : MinigameFrame.Coral;
            halo = _frame.Img(MinigameFrame.Place(MinigameFrame.NewRect("Halo", rect), new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.one * longest * 1.35f, new Vector2(0.5f, 0.5f)), Halo(), haloColor);
            halo.color = haloColor;

            Sprite sprite = SpriteOf(kind);
            picture = _frame.Img(MinigameFrame.Place(MinigameFrame.NewRect("Picture", rect), new Vector2(0.5f, 0.5f), Vector2.zero,
                FitSize(sprite, longest), new Vector2(0.5f, 0.5f)), sprite, FallbackColor(kind));
            return rect;
        }

        /// <summary>A soft round glow (white, alpha falling off to the edge), tinted per item.</summary>
        private static Sprite Halo()
        {
            if (_halo != null)
            {
                return _halo;
            }

            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                    float a = Mathf.Clamp01(1f - d);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.SmoothStep(0f, 1f, a) * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            _halo = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
            return _halo;
        }

        // ---------- UI construction ----------

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;
            Vector2 size = new Vector2(HanhCatchGame.FieldWidth, HanhCatchGame.FieldHeight) * Scale;

            _root = MinigameFrame.Stretch(MinigameFrame.NewRect("Root", transform));
            _frame = new MinigameFrame(_root, _frameArt, fontSource != null ? fontSource.font : null);
            _frame.BuildBackdrop();

            // The field: no box, just a faint floor strip under the bag and two soft marks where the bag stops.
            _field = MinigameFrame.NewRect("Field", _root);
            _field.anchorMin = _field.anchorMax = new Vector2(0.5f, 0.5f);
            _field.pivot = Vector2.zero;
            _field.sizeDelta = size;
            _field.anchoredPosition = new Vector2(-size.x / 2f, FieldY - size.y / 2f);

            RectTransform floor = MinigameFrame.Place(MinigameFrame.NewRect("Floor", _field), Vector2.zero, new Vector2(-24f, -10f),
                new Vector2(size.x + 48f, 0.62f * Scale), Vector2.zero);
            Image floorImage = _frame.Sliced(floor, _frameArt.Round, MinigameFrame.Navy);
            floorImage.color = new Color(MinigameFrame.Navy.r, MinigameFrame.Navy.g, MinigameFrame.Navy.b, 0.55f);
            foreach (float x in new[] { 0f, size.x })
            {
                RectTransform mark = MinigameFrame.Place(MinigameFrame.NewRect("Edge", _field), Vector2.zero, new Vector2(x, 6f), new Vector2(6f, 70f),
                    new Vector2(0.5f, 0f));
                _frame.Sliced(mark, _frameArt.Round, MinigameFrame.Cream).color = new Color(MinigameFrame.Cream.r, MinigameFrame.Cream.g,
                    MinigameFrame.Cream.b, 0.35f);
            }

            _itemLayer = MinigameFrame.Stretch(MinigameFrame.NewRect("Items", _field));
            _itemLayer.pivot = Vector2.zero;

            // The bag: pivot on its mouth line (logic BagY), the body below it.
            float bagWidth = HanhCatchGame.BagHalfWidth * 2f * Scale + 34f;
            Vector2 bagSize = FitSize(_art.Bag, bagWidth);
            if (_art.Bag == null)
            {
                bagSize = new Vector2(bagWidth, 0.8f * Scale);
            }

            _bag = MinigameFrame.Place(MinigameFrame.NewRect("Bag", _field), Vector2.zero, Vector2.zero, bagSize, new Vector2(0.5f, 1f - BagMouthFromTop));
            _frame.Img(_bag, _art.Bag, MinigameFrame.Hex(0xE6DCD2));

            // Speech bubble over the bag after a wrong catch.
            _bubble = MinigameFrame.Place(MinigameFrame.NewRect("Bubble", _field), Vector2.zero, Vector2.zero, new Vector2(260f, 56f + 36f),
                new Vector2(0.5f, 0f));
            _frame.Sliced(_bubble, _frameArt.Pill, MinigameFrame.Navy);
            _bubbleText = _frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", _bubble)), string.Empty, 26f, MinigameFrame.Coral, true);
            _bubble.gameObject.SetActive(false);

            float right = _frame.BuildTitle("HỨNG ĐỒ", _frameArt.IconBag);
            _hearts = _frame.BuildTokens(right, HanhCatchGame.StartHearts, _frameArt.Heart, new Vector2(42f, 38f), 14f);
            _time = _frame.BuildTimer();
            _count = _frame.BuildInfoPill("Count", 1126f - 18f - 200f, 200f, _frameArt.IconBag, "0/11");
            _countBack = _count.transform.parent.GetComponent<Image>();
            _countIcon = _count.transform.parent.Find("Icon").GetComponent<Image>();
            _hint = _frame.BuildHint();
            _giveUp = _frame.BuildGiveUp(OnGiveUpPressed).gameObject;

            // Jolt stamp: small, high, so it does not hide the falling things.
            RectTransform joltHolder = MinigameFrame.Place(MinigameFrame.NewRect("JoltStamp", _root), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f),
                Vector2.zero, new Vector2(0.5f, 0.5f));
            joltHolder.localScale = Vector3.one * 0.6f;
            _joltStamp = _frame.BuildStamp();
            _joltStamp.Rect.SetParent(joltHolder, false);
            _joltStamp.Rect.anchoredPosition = Vector2.zero;

            _stamp = _frame.BuildStamp();
            _introCard = _frame.BuildIntroCard();
            _result = _frame.BuildResult();

            _root.gameObject.SetActive(false);
        }
    }
}
