using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of the kid's phone game (Day 3, DL-521; greybox look PROPOSED). Built in code on the UI canvas like
    /// <see cref="ClockMinigameView"/>: a phone held sideways, with <see cref="PhoneSwordGame"/> drawn in its screen. Input (New Input
    /// System): A / D or the arrow keys move the hero; the mouse points the sword hand. A short "Sẵn sàng" countdown first; at the end
    /// a win / lose banner, then the screen closes. "Bỏ cuộc" ends it as a loss.
    /// </summary>
    public sealed class PhoneGameView : MonoBehaviour, IPhoneGameView
    {
        private const float Scale = 70f; // canvas units per field unit (16 x 9 field = 1120 x 630)
        private const float CountdownSeconds = 2.5f;
        private const float EndBannerSeconds = 1.6f;

        private static readonly Color SkillColor = new Color(1f, 0.55f, 0.15f);
        private static readonly Color RockColor = new Color(0.55f, 0.5f, 0.47f);

        private RectTransform _root;
        private RectTransform _field;
        private RectTransform _objectLayer;
        private RectTransform _hero;
        private Image _heroBody;
        private RectTransform _sword;
        private RectTransform _monster;
        private Image[] _hearts;
        private TMP_Text _time;
        private TMP_Text _phase;
        private TMP_Text _banner;
        private TMP_Text _hint;
        private readonly Dictionary<PhoneGameObject, RectTransform> _drawn = new Dictionary<PhoneGameObject, RectTransform>();
        private readonly Stack<RectTransform> _pool = new Stack<RectTransform>();
        private readonly List<(RectTransform rect, Image image, float life)> _slashes = new List<(RectTransform, Image, float)>();
        private PhoneSwordGame _game;
        private Action<bool> _finished;
        private float _countdown;
        private float _endDelay;
        private static Sprite _circle;

        public static PhoneGameView Create(Transform parent)
        {
            var go = new GameObject("PhoneGameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<PhoneGameView>();
        }

        public void Play(PhoneSwordGame game, Action<bool> finished)
        {
            Build();
            Unhook();
            ClearObjects();
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _finished = finished;
            _game.ObjectCut += OnCut;
            _countdown = CountdownSeconds;
            _endDelay = 0f;
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            _banner.gameObject.SetActive(true);
            _hint.text = "A / D: chạy trái phải để né đá  •  Rê chuột vung kiếm để chém cầu lửa  •  Trụ 20 giây!";
            Refresh();
        }

        public void Stop()
        {
            Unhook();
            _game = null;
            _finished = null;
            ClearObjects();
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }

        private void OnDestroy() => Unhook();

        private void Unhook()
        {
            if (_game != null)
            {
                _game.ObjectCut -= OnCut;
            }
        }

        private void Update()
        {
            if (_game == null)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            UpdateSlashes(dt);

            if (_countdown > 0f)
            {
                _countdown -= dt;
                _banner.text = _countdown > 0.6f ? $"Sẵn sàng... {Mathf.CeilToInt(_countdown - 0.5f)}" : "Chiến!";
                _banner.color = Color.white;
                if (_countdown <= 0f)
                {
                    _banner.gameObject.SetActive(false);
                }

                Refresh();
                return;
            }

            if (_endDelay > 0f)
            {
                _endDelay -= dt;
                if (_endDelay <= 0f)
                {
                    Close(_game.Won);
                }

                return;
            }

            _game.Tick(dt, ReadMove(), ReadAim(_game.Aim));
            Refresh();
            if (_game.IsOver)
            {
                _banner.gameObject.SetActive(true);
                _banner.text = _game.Won ? "QUA MÀN!" : "THUA RỒI...";
                _banner.color = _game.Won ? new Color(0.5f, 1f, 0.55f) : new Color(1f, 0.45f, 0.4f);
                _endDelay = EndBannerSeconds;
            }
        }

        private static float ReadMove()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return 0f;
            }

            float move = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                move -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                move += 1f;
            }

            return move;
        }

        /// <summary>The mouse in field units; the last aim when there is no mouse.</summary>
        private Vector2 ReadAim(Vector2 fallback)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return fallback;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_field, mouse.position.ReadValue(), eventCamera, out Vector2 local))
            {
                return fallback;
            }

            // _field's pivot is its bottom-left corner, so local = field units * Scale.
            return local / Scale;
        }

        private void OnCut(PhoneGameObject cut)
        {
            RectTransform slash = NewRect("Slash", _objectLayer);
            slash.anchorMin = slash.anchorMax = Vector2.zero;
            slash.pivot = new Vector2(0.5f, 0.5f);
            slash.anchoredPosition = cut.Position * Scale;
            slash.sizeDelta = new Vector2(cut.Radius * Scale * 3.2f, 10f);
            slash.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(-60f, 60f));
            Image image = AddImage(slash, new Color(1f, 1f, 0.75f));
            image.raycastTarget = false;
            _slashes.Add((slash, image, 0.25f));
        }

        private void UpdateSlashes(float dt)
        {
            for (int i = _slashes.Count - 1; i >= 0; i--)
            {
                (RectTransform rect, Image image, float life) = _slashes[i];
                life -= dt;
                if (life <= 0f)
                {
                    Destroy(rect.gameObject);
                    _slashes.RemoveAt(i);
                    continue;
                }

                image.color = new Color(1f, 1f, 0.75f, life / 0.25f);
                _slashes[i] = (rect, image, life);
            }
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            _hero.anchoredPosition = new Vector2(_game.HeroX * Scale, 0f);
            bool blink = _game.InvulnerableLeft > 0f && Mathf.Repeat(_game.InvulnerableLeft, 0.2f) < 0.1f;
            _heroBody.color = blink ? new Color(1f, 0.35f, 0.35f) : new Color(0.3f, 0.6f, 1f);

            Vector2 pivot = _game.SwordPivot;
            Vector2 direction = _game.SwordTip - pivot;
            _sword.anchoredPosition = pivot * Scale;
            _sword.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            _monster.anchoredPosition = new Vector2(_game.MonsterX * Scale, PhoneSwordGame.MonsterY * Scale);

            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].color = i < _game.Lives ? new Color(1f, 0.25f, 0.3f) : new Color(1f, 1f, 1f, 0.15f);
            }

            _time.text = $"{Mathf.CeilToInt(_game.TimeLeft)}s";
            PhoneGamePhase phase = _game.Phase;
            _phase.text = phase == PhoneGamePhase.Easy ? "Dễ" : phase == PhoneGamePhase.Hard ? "Khó" : "QUỶ DỮ";
            _phase.color = phase == PhoneGamePhase.Easy ? new Color(0.6f, 1f, 0.6f) : phase == PhoneGamePhase.Hard ? new Color(1f, 0.85f, 0.4f)
                : new Color(1f, 0.3f, 0.3f);

            DrawObjects();
        }

        private void DrawObjects()
        {
            var alive = new HashSet<PhoneGameObject>(_game.Objects);
            var gone = new List<PhoneGameObject>();
            foreach (KeyValuePair<PhoneGameObject, RectTransform> pair in _drawn)
            {
                if (!alive.Contains(pair.Key))
                {
                    gone.Add(pair.Key);
                }
            }

            foreach (PhoneGameObject old in gone)
            {
                Release(_drawn[old]);
                _drawn.Remove(old);
            }

            foreach (PhoneGameObject current in _game.Objects)
            {
                if (!_drawn.TryGetValue(current, out RectTransform rect))
                {
                    rect = Take();
                    Image image = rect.GetComponent<Image>();
                    bool skill = current.Kind == PhoneGameObjectKind.Skill;
                    image.sprite = skill ? Circle() : null;
                    image.color = skill ? SkillColor : RockColor;
                    rect.sizeDelta = Vector2.one * current.Radius * 2f * Scale;
                    rect.localEulerAngles = skill ? Vector3.zero : new Vector3(0f, 0f, 45f);
                    _drawn[current] = rect;
                }

                rect.anchoredPosition = current.Position * Scale;
            }
        }

        private RectTransform Take()
        {
            if (_pool.Count > 0)
            {
                RectTransform pooled = _pool.Pop();
                pooled.gameObject.SetActive(true);
                return pooled;
            }

            RectTransform rect = NewRect("Object", _objectLayer);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            AddImage(rect, Color.white).raycastTarget = false;
            return rect;
        }

        private void Release(RectTransform rect)
        {
            rect.gameObject.SetActive(false);
            _pool.Push(rect);
        }

        private void ClearObjects()
        {
            foreach (RectTransform rect in _drawn.Values)
            {
                Release(rect);
            }

            _drawn.Clear();
            foreach ((RectTransform rect, Image image, float life) slash in _slashes)
            {
                Destroy(slash.rect.gameObject);
            }

            _slashes.Clear();
        }

        private void Close(bool won)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(won);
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
            Vector2 screenSize = new Vector2(PhoneSwordGame.FieldWidth, PhoneSwordGame.FieldHeight) * Scale;

            _root = NewRect("Root", transform);
            Stretch(_root);
            AddImage(_root, new Color(0f, 0f, 0f, 0.85f));

            // The phone: a dark body with a bezel around the game screen.
            RectTransform phone = Place(NewRect("Phone", _root), new Vector2(0f, 20f), screenSize + new Vector2(150f, 60f));
            AddImage(phone, new Color(0.08f, 0.08f, 0.1f));
            AddImage(Place(NewRect("Camera", phone), new Vector2(-(screenSize.x / 2f + 45f), 0f), new Vector2(16f, 16f)), new Color(0.2f, 0.2f, 0.25f))
                .sprite = Circle();

            _field = NewRect("Screen", phone);
            _field.anchorMin = _field.anchorMax = new Vector2(0.5f, 0.5f);
            _field.pivot = Vector2.zero;
            _field.sizeDelta = screenSize;
            _field.anchoredPosition = -screenSize / 2f;
            AddImage(_field, new Color(0.13f, 0.1f, 0.22f));
            _field.gameObject.AddComponent<RectMask2D>();

            RectTransform ground = NewRect("Ground", _field);
            ground.anchorMin = Vector2.zero;
            ground.anchorMax = new Vector2(1f, 0f);
            ground.pivot = new Vector2(0.5f, 0f);
            ground.sizeDelta = new Vector2(0f, 0.65f * Scale);
            ground.anchoredPosition = Vector2.zero;
            AddImage(ground, new Color(0.22f, 0.32f, 0.2f));

            _monster = NewRect("Monster", _field);
            _monster.anchorMin = _monster.anchorMax = Vector2.zero;
            _monster.pivot = new Vector2(0.5f, 0.5f);
            _monster.sizeDelta = new Vector2(150f, 120f);
            AddImage(_monster, new Color(0.55f, 0.2f, 0.65f)).sprite = Circle();
            AddImage(Place(NewRect("EyeL", _monster), new Vector2(-30f, 12f), new Vector2(30f, 30f)), new Color(1f, 0.9f, 0.2f)).sprite = Circle();
            AddImage(Place(NewRect("EyeR", _monster), new Vector2(30f, 12f), new Vector2(30f, 30f)), new Color(1f, 0.9f, 0.2f)).sprite = Circle();
            AddImage(Place(NewRect("Mouth", _monster), new Vector2(0f, -28f), new Vector2(70f, 12f)), new Color(0.15f, 0.02f, 0.1f));

            _objectLayer = NewRect("Objects", _field);
            Stretch(_objectLayer);
            _objectLayer.pivot = Vector2.zero;

            // The hero stands on the ground; body centre at HeroBodyY.
            _hero = NewRect("Hero", _field);
            _hero.anchorMin = _hero.anchorMax = Vector2.zero;
            _hero.pivot = new Vector2(0.5f, 0f);
            _hero.sizeDelta = new Vector2(1f, 1f);
            float bodyY = PhoneSwordGame.HeroBodyY * Scale;
            RectTransform body = Place(NewRect("Body", _hero), Vector2.zero, new Vector2(0.8f * Scale, 1.1f * Scale));
            body.anchorMin = body.anchorMax = new Vector2(0.5f, 0f);
            body.anchoredPosition = new Vector2(0f, bodyY);
            _heroBody = AddImage(body, Color.white);
            RectTransform head = Place(NewRect("Head", _hero), Vector2.zero, new Vector2(0.65f * Scale, 0.65f * Scale));
            head.anchorMin = head.anchorMax = new Vector2(0.5f, 0f);
            head.anchoredPosition = new Vector2(0f, bodyY + 0.85f * Scale);
            AddImage(head, new Color(1f, 0.85f, 0.7f)).sprite = Circle();

            // The sword: pivot at the hand, pointing along +x before rotation.
            _sword = NewRect("Sword", _field);
            _sword.anchorMin = _sword.anchorMax = Vector2.zero;
            _sword.pivot = new Vector2(0f, 0.5f);
            _sword.sizeDelta = new Vector2(PhoneSwordGame.SwordLength * Scale, 12f);
            AddImage(_sword, new Color(0.85f, 0.9f, 0.95f)).raycastTarget = false;
            RectTransform guard = NewRect("Guard", _sword);
            guard.anchorMin = guard.anchorMax = new Vector2(0f, 0.5f);
            guard.pivot = new Vector2(0.5f, 0.5f);
            guard.anchoredPosition = new Vector2(14f, 0f);
            guard.sizeDelta = new Vector2(8f, 34f);
            AddImage(guard, new Color(0.75f, 0.6f, 0.2f)).raycastTarget = false;

            // HUD inside the screen.
            _hearts = new Image[PhoneSwordGame.StartLives];
            for (int i = 0; i < _hearts.Length; i++)
            {
                RectTransform heart = NewRect("Heart" + i, _field);
                heart.anchorMin = heart.anchorMax = new Vector2(0f, 1f);
                heart.pivot = new Vector2(0f, 1f);
                heart.anchoredPosition = new Vector2(20f + i * 46f, -18f);
                heart.sizeDelta = new Vector2(36f, 36f);
                _hearts[i] = AddImage(heart, Color.white);
                _hearts[i].sprite = Circle();
            }

            _time = AddText(Corner(NewRect("Time", _field), new Vector2(1f, 1f), new Vector2(-20f, -14f), new Vector2(160f, 50f)), fontSource,
                string.Empty, 40f, Color.white);
            _time.alignment = TextAlignmentOptions.Right;
            _phase = AddText(Corner(NewRect("Phase", _field), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(300f, 50f)), fontSource,
                string.Empty, 34f, Color.white);

            _banner = AddText(Place(NewRect("Banner", _root), new Vector2(0f, 60f), new Vector2(1000f, 120f)), fontSource, string.Empty, 72f, Color.white);
            _banner.fontStyle = FontStyles.Bold;

            AddText(Place(NewRect("Title", _root), new Vector2(0f, 420f), new Vector2(1500f, 60f)), fontSource,
                "Cậu nhóc: \"Màn này khó lắm đó, anh trụ đủ 20 giây giùm em nha!\"", 34f, new Color(1f, 0.9f, 0.55f));
            _hint = AddText(Place(NewRect("Hint", _root), new Vector2(0f, -405f), new Vector2(1500f, 60f)), fontSource, string.Empty, 26f, Color.white);

            RectTransform giveUp = Place(NewRect("GiveUp", _root), new Vector2(760f, -405f), new Vector2(200f, 60f));
            Image background = AddImage(giveUp, new Color(0.35f, 0.2f, 0.2f));
            Button button = giveUp.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() =>
            {
                if (_game != null && !_game.IsOver)
                {
                    Close(false);
                }
            });
            AddText(Place(NewRect("Text", giveUp), Vector2.zero, new Vector2(200f, 60f)), fontSource, "Bỏ cuộc", 28f, Color.white);

            _root.gameObject.SetActive(false);
        }

        private static RectTransform Corner(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static Sprite Circle()
        {
            if (_circle != null)
            {
                return _circle;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d) * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            _circle = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
            return _circle;
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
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
            label.raycastTarget = false;
            return label;
        }
    }
}
