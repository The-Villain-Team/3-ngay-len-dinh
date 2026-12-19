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
    /// Screen of the kid's phone game (Day 3, DL-527), on the shared minigame frame (<see cref="MinigameFrame"/>; user 2026-12-14,
    /// fe-experiment/work/minigame_ui/INPUT_04_phone.md approved as proposed). The phone is the kid's black phone held sideways; its
    /// screen is the game world of <see cref="PhoneSwordGame"/> (chibi knight with an orange scarf and mint headphones, the purple boss,
    /// fireballs, rocks). The game's own HUD (3 hearts, a 20 s progress bar with the three bands, the band badge) lives inside the screen;
    /// the frame's top bar only has the title chip and the timer. Input (New Input System): A / D or the arrows move the hero, the mouse
    /// points the sword hand. Flow: instruction card ("Bắt đầu") → "SẴN SÀNG…" / "CHIẾN!" → play (band stamps, "x3" combos) → result card.
    /// "Bỏ cuộc" ends it as a loss at once. Presentation only: <see cref="PhoneSwordGame"/> holds the rules.
    /// </summary>
    public sealed class PhoneGameView : MonoBehaviour, IPhoneGameView
    {
        private const float Scale = 76f; // canvas units per field unit (the 16 x 9 play field = 1216 x 684)
        private const float PhoneY = -8f; // phone centre below the screen centre (between the top bar and the hint)
        private const float WarningSeconds = 5f;
        private const float ReadySeconds = 1f;
        private const float EndPause = 1.1f;
        private const float ShakeSeconds = 0.3f;
        private const float ShakePixels = 10f;
        private const float FeetY = 0.66f; // the hero's feet and the ground line, field units
        private const float HeroHeight = 2f;
        private const float BossWidth = 2f;
        private const float BossDrop = 0.7f; // drawn lower than its logic height (fireballs come out of its belly), clear of the HUD
        private const float ComboWindow = 1.5f;
        private const string KidName = "Cậu nhóc";

        /// <summary>Keep the portrait centred on the face if Unity scales the 840 x 1871 source texture.</summary>
        private static Rect KidFace(Sprite kid)
        {
            if (kid == null) return Rect.zero;

            float scale = kid.rect.width / 840f;
            return new Rect(80f * scale, 200f * scale, 650f * scale, 650f * scale);
        }

        private MinigameFrameArt _frameArt;
        private PhoneGameMinigameArt _art;
        private MinigameFrame _frame;
        private RectTransform _root;
        private RectTransform _phone;
        private RectTransform _hole;
        private RectTransform _field;
        private RectTransform _objectLayer;
        private RectTransform _hero;
        private Image _heroImage;
        private RectTransform _sword;
        private RectTransform _boss;
        private Image _bossImage;
        private Image _hellTint;
        private RectTransform _barFill;
        private float _barWidth;
        private Image _badgeBack;
        private TMP_Text _badgeText;
        private RectTransform _combo;
        private TMP_Text _comboText;
        private List<Image> _hearts;
        private TMP_Text _time;
        private MinigameFrame.HintPill _hint;
        private GameObject _giveUp;
        private MinigameFrame.Stamp _stamp;
        private MinigameFrame.Stamp _phaseStamp;
        private MinigameFrame.IntroCard _introCard;
        private MinigameFrame.ResultCard _result;

        private readonly Dictionary<PhoneGameObject, RectTransform> _drawn = new Dictionary<PhoneGameObject, RectTransform>();
        private readonly List<Slash> _slashes = new List<Slash>();
        private PhoneSwordGame _game;
        private Action<bool> _finished;
        private Phase _phase;
        private float _phaseTimer;
        private bool _closeNextFrame;
        private float _shake;
        private float _heartPop;
        private float _age;
        private float _lastHeroX;
        private float _heroTilt;
        private int _combo3;
        private float _lastCutAt = -99f;
        private float _comboLeft;
        private PhoneGamePhase _shownBand;

        private enum Phase
        {
            Intro,
            Ready,
            Playing,
            Ending,
            Result,
        }

        private sealed class Slash
        {
            public RectTransform Rect;
            public Image Picture;
            public float Life;
        }

        public static PhoneGameView Create(Transform parent, MinigameFrameArt frameArt = null, PhoneGameMinigameArt art = null)
        {
            var go = new GameObject("PhoneGameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            MinigameFrame.Stretch(rect);
            rect.SetAsLastSibling();
            PhoneGameView view = go.AddComponent<PhoneGameView>();
            view._frameArt = frameArt ?? new MinigameFrameArt();
            view._art = art ?? new PhoneGameMinigameArt();
            return view;
        }

        public void Play(PhoneSwordGame game, Action<bool> finished)
        {
            Build();
            Unhook();
            ClearObjects();
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _finished = finished;
            _game.ObjectCut += OnCut;
            _game.HeroHit += OnHit;
            _closeNextFrame = false;
            _shake = 0f;
            _heartPop = 0f;
            _age = 0f;
            _heroTilt = 0f;
            _lastHeroX = _game.HeroX;
            _combo3 = 0;
            _lastCutAt = -99f;
            _comboLeft = 0f;
            _shownBand = PhoneGamePhase.Easy;
            _combo.gameObject.SetActive(false);
            _stamp.Hide();
            _phaseStamp.Hide();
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
            ClearObjects();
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
                _game.ObjectCut -= OnCut;
                _game.HeroHit -= OnHit;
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
            _introCard.Show("TRỤ 20 GIÂY", _art.Kid, KidFace(_art.Kid), KidName, "Trụ 20 giây giùm em nha!",
                "A D: né đá · Chuột: chém lửa", () =>
                {
                    _phase = Phase.Ready;
                    _phaseTimer = ReadySeconds;
                    _stamp.Show("SẴN SÀNG…", true, ReadySeconds, -4f);
                    _hint.Show("A D: chạy · Chuột: vung kiếm");
                });
        }

        // ---------- game events ----------

        private void OnCut(PhoneGameObject cut)
        {
            RectTransform rect = MinigameFrame.Place(MinigameFrame.NewRect("Slash", _objectLayer), Vector2.zero, cut.Position * Scale,
                new Vector2(2.3f * Scale, 2.3f * Scale * 154f / 334f), new Vector2(0.5f, 0.5f));
            rect.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(-35f, 35f));
            Image picture = _frame.Img(rect, _art.Slash, new Color(1f, 1f, 0.75f));
            _slashes.Add(new Slash { Rect = rect, Picture = picture, Life = 0.25f });

            _combo3 = _game.Elapsed - _lastCutAt <= ComboWindow ? _combo3 + 1 : 1;
            _lastCutAt = _game.Elapsed;
            if (_combo3 >= 3)
            {
                _comboText.text = "x" + _combo3;
                _comboLeft = 0.8f;
                _combo.gameObject.SetActive(true);
            }
        }

        private void OnHit()
        {
            _shake = ShakeSeconds;
            _heartPop = 1f;
            _combo3 = 0;
            _comboLeft = 0f;
            _combo.gameObject.SetActive(false);
        }

        // ---------- per frame ----------

        private void Update()
        {
            if (_game == null || _root == null || !_root.gameObject.activeSelf)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _age += dt;
            _introCard.Tick(dt);
            _stamp.Tick(dt);
            _phaseStamp.Tick(dt);
            _result.Tick(dt);
            UpdateSlashes(dt);
            switch (_phase)
            {
                case Phase.Intro:
                    break;
                case Phase.Ready:
                    _phaseTimer -= dt;
                    if (_phaseTimer <= 0f)
                    {
                        _phase = Phase.Playing;
                        _stamp.Show("CHIẾN!", true, 0.5f, 4f);
                    }

                    break;
                case Phase.Playing:
                    _game.Tick(dt, ReadMove(), ReadAim(_game.Aim));
                    if (_game.Phase != _shownBand)
                    {
                        _shownBand = _game.Phase;
                        _phaseStamp.Show(_shownBand == PhoneGamePhase.Hell ? "QUỶ DỮ!" : "KHÓ HƠN!", _shownBand != PhoneGamePhase.Hell, 0.8f,
                            _shownBand == PhoneGamePhase.Hell ? 5f : -5f);
                    }

                    if (_game.IsOver)
                    {
                        _phase = Phase.Ending;
                        _phaseTimer = EndPause;
                        _hint.Hide();
                        _giveUp.SetActive(false);
                        _combo.gameObject.SetActive(false);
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
            _phaseStamp.Hide();
            var hearts = new List<bool>();
            for (int i = 0; i < PhoneSwordGame.StartLives; i++)
            {
                hearts.Add(i < _game.Lives);
            }

            _result.Show(_game.Won ? "QUA MÀN!" : "THUA RỒI…", _game.Won, hearts, _frameArt.Heart, _frameArt.HeartEmpty);
        }

        private void OnGiveUpPressed()
        {
            if (_game == null || _game.IsOver || _phase == Phase.Result)
            {
                return;
            }

            Close(false);
        }

        private void Close(bool won)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(won);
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

        private void UpdateSlashes(float dt)
        {
            for (int i = _slashes.Count - 1; i >= 0; i--)
            {
                Slash slash = _slashes[i];
                slash.Life -= dt;
                if (slash.Life <= 0f)
                {
                    Destroy(slash.Rect.gameObject);
                    _slashes.RemoveAt(i);
                    continue;
                }

                float k = slash.Life / 0.25f;
                slash.Picture.color = new Color(1f, 1f, 1f, k);
                slash.Rect.localScale = Vector3.one * (1.25f - 0.25f * k);
            }
        }

        /// <summary>Phone shake, hero lean, combo pop, heart flash, red tint of the last band.</summary>
        private void Animate(float dt)
        {
            _shake = Mathf.Max(0f, _shake - dt);
            float shakeX = _shake > 0f ? Mathf.Sin(_shake * 70f) * ShakePixels * (_shake / ShakeSeconds) : 0f;
            _phone.anchoredPosition = new Vector2(shakeX, PhoneY);

            float speed = dt > 0f ? (_game.HeroX - _lastHeroX) / dt : 0f;
            _lastHeroX = _game.HeroX;
            _heroTilt = Mathf.Lerp(_heroTilt, Mathf.Clamp(-speed * 0.7f, -8f, 8f), 1f - Mathf.Exp(-12f * dt));
            bool running = Mathf.Abs(speed) > 0.5f;
            _hero.localEulerAngles = new Vector3(0f, 0f, _heroTilt);
            _hero.localScale = new Vector3(1f, 1f + (running ? 0.035f * Mathf.Sin(_age * 22f) : 0f), 1f);

            _heartPop = Mathf.Max(0f, _heartPop - dt / 0.4f);
            for (int i = 0; i < _hearts.Count; i++)
            {
                bool lost = i == _game.Lives && _heartPop > 0f;
                _hearts[i].transform.localScale = Vector3.one * (lost ? 1f + 0.4f * Mathf.Sin(_heartPop * Mathf.PI) : 1f);
            }

            if (_comboLeft > 0f)
            {
                _comboLeft -= dt;
                float pop = 1f + 0.25f * Mathf.Sin(Mathf.Clamp01(_comboLeft / 0.8f * 6f) * Mathf.PI * 0.5f);
                _combo.localScale = Vector3.one * pop;
                _combo.anchoredPosition = new Vector2(_game.HeroX * Scale, (FeetY + HeroHeight + 0.55f) * Scale);
                if (_comboLeft <= 0f)
                {
                    _combo.gameObject.SetActive(false);
                }
            }

            float tint = _game.Phase == PhoneGamePhase.Hell ? 0.2f : 0f;
            Color current = _hellTint.color;
            _hellTint.color = new Color(current.r, current.g, current.b, Mathf.MoveTowards(current.a, tint, dt * 0.5f));
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            _hero.anchoredPosition = new Vector2(_game.HeroX * Scale, FeetY * Scale);
            bool hurt = _game.InvulnerableLeft > 0f;
            if (_art.HeroHurt != null && _art.HeroNormal != null)
            {
                _heroImage.sprite = hurt ? _art.HeroHurt : _art.HeroNormal;
            }

            bool blink = hurt && Mathf.Repeat(_game.InvulnerableLeft, 0.2f) < 0.1f;
            _heroImage.color = _heroImage.sprite != null ? new Color(1f, 1f, 1f, blink ? 0.55f : 1f)
                : blink ? new Color(1f, 0.35f, 0.35f) : new Color(0.3f, 0.6f, 1f);

            Vector2 pivot = _game.SwordPivot;
            Vector2 direction = _game.SwordTip - pivot;
            _sword.anchoredPosition = pivot * Scale;
            _sword.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            _sword.localScale = new Vector3(1f, direction.x < 0f ? -1f : 1f, 1f); // keep the hilt art upright when aiming left

            bool hell = _game.Phase == PhoneGamePhase.Hell;
            if (_art.BossEnraged != null && _art.BossNormal != null)
            {
                _bossImage.sprite = hell ? _art.BossEnraged : _art.BossNormal;
                _bossImage.rectTransform.sizeDelta = BossSize(_bossImage.sprite);
            }

            _boss.anchoredPosition = new Vector2(_game.MonsterX * Scale, (PhoneSwordGame.MonsterY - BossDrop) * Scale + Mathf.Sin(_age * 3.2f) * 7f);

            for (int i = 0; i < _hearts.Count; i++)
            {
                bool full = i < _game.Lives || (i == _game.Lives && _heartPop > 0.5f);
                _hearts[i].sprite = full ? _frameArt.Heart : _frameArt.HeartEmpty;
                _hearts[i].color = _frameArt.Heart != null ? Color.white : full ? MinigameFrame.Coral : new Color(1f, 1f, 1f, 0.2f);
            }

            int seconds = Mathf.CeilToInt(_game.TimeLeft);
            _time.text = $"0:{seconds:00}";
            _time.color = seconds <= WarningSeconds ? MinigameFrame.Coral : MinigameFrame.Cream;

            float progress = Mathf.Clamp01(_game.Elapsed / PhoneSwordGame.Duration);
            _barFill.sizeDelta = new Vector2(Mathf.Max(18f, (_barWidth - 8f) * progress), _barFill.sizeDelta.y);
            PhoneGamePhase band = _game.Phase;
            _badgeText.text = band == PhoneGamePhase.Easy ? "DỄ" : band == PhoneGamePhase.Hard ? "KHÓ" : "QUỶ DỮ";
            Sprite badge = band == PhoneGamePhase.Easy ? _frameArt.Pill : band == PhoneGamePhase.Hard ? _frameArt.PillAmber : _frameArt.PillCoral;
            _badgeBack.sprite = badge;
            _badgeBack.color = badge != null ? Color.white : band == PhoneGamePhase.Easy ? MinigameFrame.Navy : band == PhoneGamePhase.Hard
                ? MinigameFrame.Amber : MinigameFrame.Coral;
            _badgeText.color = band == PhoneGamePhase.Hard ? MinigameFrame.Navy : MinigameFrame.Cream;

            DrawObjects();
        }

        private Vector2 BossSize(Sprite sprite)
        {
            if (sprite == null)
            {
                return new Vector2(BossWidth, BossWidth * 0.8f) * Scale;
            }

            // One scale for both boss pictures (the angry one is taller: smoke).
            float perPixel = BossWidth * Scale / (_art.BossNormal != null ? _art.BossNormal.rect.width : sprite.rect.width);
            return sprite.rect.size * perPixel;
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
                Destroy(_drawn[old].gameObject);
                _drawn.Remove(old);
            }

            foreach (PhoneGameObject current in _game.Objects)
            {
                if (!_drawn.TryGetValue(current, out RectTransform rect))
                {
                    rect = NewObject(current);
                    _drawn[current] = rect;
                }

                rect.anchoredPosition = current.Position * Scale;
                if (current.Kind == PhoneGameObjectKind.Rock)
                {
                    rect.localEulerAngles = new Vector3(0f, 0f, (_age * 70f + current.Id * 37f) % 360f * (current.Id % 2 == 0 ? 1f : -1f));
                }
            }
        }

        private RectTransform NewObject(PhoneGameObject current)
        {
            bool skill = current.Kind == PhoneGameObjectKind.Skill;
            Sprite sprite = skill ? _art.Fireball : _art.Rock;
            RectTransform rect = MinigameFrame.NewRect(skill ? "Fireball" : "Rock", _objectLayer);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = skill ? new Vector2(0.78f, 0.5f) : new Vector2(0.5f, 0.5f); // the fireball's head is the hit point
            if (skill)
            {
                // Head diameter = 2 x radius; the head is about 120 px of the 266 px picture.
                float perPixel = current.Radius * 2f * Scale / 120f;
                rect.sizeDelta = sprite != null ? sprite.rect.size * perPixel : Vector2.one * current.Radius * 2f * Scale;
                rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(current.Velocity.y, current.Velocity.x) * Mathf.Rad2Deg);
            }
            else
            {
                rect.sizeDelta = Vector2.one * current.Radius * 2f * 1.1f * Scale;
            }

            _frame.Img(rect, sprite, skill ? new Color(1f, 0.55f, 0.15f) : new Color(0.55f, 0.5f, 0.47f)).preserveAspect = true;
            return rect;
        }

        private void ClearObjects()
        {
            foreach (RectTransform rect in _drawn.Values)
            {
                if (rect != null)
                {
                    Destroy(rect.gameObject);
                }
            }

            _drawn.Clear();
            foreach (Slash slash in _slashes)
            {
                if (slash.Rect != null)
                {
                    Destroy(slash.Rect.gameObject);
                }
            }

            _slashes.Clear();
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

            _root = MinigameFrame.Stretch(MinigameFrame.NewRect("Root", transform));
            _frame = new MinigameFrame(_root, _frameArt, fontSource != null ? fontSource.font : null);
            _frame.BuildBackdrop();

            // The phone: the screen hole (cut from the black screen of the picture) is the play area; the body is drawn over it.
            Vector2 bodySize = _art.Body != null ? _art.Body.rect.size : PhoneArtGeometry.BodySize;
            float k = PhoneSwordGame.FieldHeight * Scale / PhoneArtGeometry.Hole.height; // canvas px per picture px
            _phone = MinigameFrame.Place(MinigameFrame.NewRect("Phone", _root), new Vector2(0.5f, 0.5f), new Vector2(0f, PhoneY), bodySize * k,
                new Vector2(0.5f, 0.5f));

            _hole = MinigameFrame.Place(MinigameFrame.NewRect("Screen", _phone), new Vector2(0f, 1f),
                new Vector2(PhoneArtGeometry.Hole.x * k, -PhoneArtGeometry.Hole.y * k), PhoneArtGeometry.Hole.size * k, new Vector2(0f, 1f));
            _hole.gameObject.AddComponent<RectMask2D>();
            Image background = _frame.Img(MinigameFrame.Stretch(MinigameFrame.NewRect("Background", _hole)), _art.Background, MinigameFrame.Hex(0x4A2D6E));
            background.type = Image.Type.Simple;
            _hellTint = _frame.Img(MinigameFrame.Stretch(MinigameFrame.NewRect("HellTint", _hole)), null, MinigameFrame.Coral);
            _hellTint.color = new Color(MinigameFrame.Coral.r, MinigameFrame.Coral.g, MinigameFrame.Coral.b, 0f);

            // The play field (16 x 9 units), centred in the screen (the picture's screen is a little wider than 16:9).
            _field = MinigameFrame.NewRect("Field", _hole);
            _field.anchorMin = _field.anchorMax = new Vector2(0.5f, 0.5f);
            _field.pivot = Vector2.zero;
            _field.sizeDelta = new Vector2(PhoneSwordGame.FieldWidth, PhoneSwordGame.FieldHeight) * Scale;
            _field.anchoredPosition = -_field.sizeDelta / 2f;

            _boss = MinigameFrame.Place(MinigameFrame.NewRect("Boss", _field), Vector2.zero, Vector2.zero, BossSize(_art.BossNormal), new Vector2(0.5f, 0.5f));
            _bossImage = _frame.Img(_boss, _art.BossNormal, MinigameFrame.Hex(0x8A4FB8));

            _objectLayer = MinigameFrame.Stretch(MinigameFrame.NewRect("Objects", _field));
            _objectLayer.pivot = Vector2.zero;

            // The hero stands on the ground line, pivot at his feet.
            Vector2 heroPicture = _art.HeroNormal != null ? _art.HeroNormal.rect.size : new Vector2(0.6f, 1f);
            _hero = MinigameFrame.Place(MinigameFrame.NewRect("Hero", _field), Vector2.zero, Vector2.zero,
                new Vector2(HeroHeight * Scale * heroPicture.x / heroPicture.y, HeroHeight * Scale), new Vector2(0.5f, 0f));
            _heroImage = _frame.Img(_hero, _art.HeroNormal, new Color(0.3f, 0.6f, 1f));

            // The sword: pivot on the grip (15 % from the hilt end), so the tip sits SwordLength from the hand.
            float swordWidth = PhoneSwordGame.SwordLength * Scale / 0.85f;
            Vector2 swordPicture = _art.Sword != null ? _art.Sword.rect.size : new Vector2(350f, 113f);
            _sword = MinigameFrame.Place(MinigameFrame.NewRect("Sword", _field), Vector2.zero, Vector2.zero,
                new Vector2(swordWidth, swordWidth * swordPicture.y / swordPicture.x), new Vector2(0.15f, 0.5f));
            _frame.Img(_sword, _art.Sword, new Color(0.85f, 0.9f, 0.95f));

            BuildScreenHud();

            // "x3" combo pop above the hero.
            _combo = MinigameFrame.Place(MinigameFrame.NewRect("Combo", _field), Vector2.zero, Vector2.zero, new Vector2(120f + 36f, 56f + 36f),
                new Vector2(0.5f, 0.5f));
            _frame.Sliced(_combo, _frameArt.PillAmber, MinigameFrame.Amber);
            _comboText = _frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", _combo)), "x3", 34f, MinigameFrame.Navy, true);
            _combo.gameObject.SetActive(false);

            // The body over the hole.
            if (_art.Body != null)
            {
                _frame.Img(MinigameFrame.Stretch(MinigameFrame.NewRect("Body", _phone)), _art.Body, Color.white);
            }

            _frame.BuildTitle("GAME", _frameArt.IconPhone);
            _time = _frame.BuildTimer();
            _hint = _frame.BuildHint();
            _giveUp = _frame.BuildGiveUp(OnGiveUpPressed).gameObject;

            // Band stamp: smaller and higher, so it does not hide the fight.
            RectTransform holder = MinigameFrame.Place(MinigameFrame.NewRect("BandStamp", _root), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f),
                Vector2.zero, new Vector2(0.5f, 0.5f));
            holder.localScale = Vector3.one * 0.7f;
            _phaseStamp = _frame.BuildStamp();
            _phaseStamp.Rect.SetParent(holder, false);
            _phaseStamp.Rect.anchoredPosition = Vector2.zero;

            _stamp = _frame.BuildStamp();
            _introCard = _frame.BuildIntroCard();
            _result = _frame.BuildResult();

            _root.gameObject.SetActive(false);
        }

        /// <summary>The game's own HUD inside the phone screen: hearts (top left), 20 s bar with the band marks and the band badge (top centre).</summary>
        private void BuildScreenHud()
        {
            const float pad = 18f;
            const float shadow = 18f;
            Vector2 topLeft = new Vector2(0f, 1f);

            int count = PhoneSwordGame.StartLives;
            Vector2 iconSize = new Vector2(42f, 38f);
            float trayWidth = count * iconSize.x + (count - 1) * 8f + 36f;
            RectTransform tray = MinigameFrame.Place(MinigameFrame.NewRect("Hearts", _hole), topLeft, new Vector2(pad - shadow, -pad + shadow),
                new Vector2(trayWidth + 2f * shadow, 56f + 2f * shadow), topLeft);
            _frame.Sliced(tray, _frameArt.Pill, MinigameFrame.Navy).color = _frameArt.Pill != null ? new Color(1f, 1f, 1f, 0.85f) : MinigameFrame.Navy;
            _hearts = new List<Image>();
            for (int i = 0; i < count; i++)
            {
                float x = shadow + 18f + i * (iconSize.x + 8f) + iconSize.x / 2f;
                Image heart = _frame.Img(MinigameFrame.Place(MinigameFrame.NewRect("Heart " + i, tray), new Vector2(0f, 0.5f), new Vector2(x, 0f),
                    iconSize, new Vector2(0.5f, 0.5f)), _frameArt.Heart, MinigameFrame.Coral);
                heart.preserveAspect = true;
                _hearts.Add(heart);
            }

            _barWidth = 380f;
            RectTransform bar = MinigameFrame.Place(MinigameFrame.NewRect("Progress", _hole), new Vector2(0.5f, 1f), new Vector2(78f, -pad - 2f),
                new Vector2(_barWidth, 26f), new Vector2(0.5f, 1f));
            _frame.Sliced(bar, _frameArt.Round, MinigameFrame.Navy).color = new Color(MinigameFrame.Navy.r, MinigameFrame.Navy.g, MinigameFrame.Navy.b, 0.75f);
            _barFill = MinigameFrame.Place(MinigameFrame.NewRect("Fill", bar), new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(18f, 18f),
                new Vector2(0f, 0.5f));
            _frame.Sliced(_barFill, _frameArt.Round, MinigameFrame.Amber).color = MinigameFrame.Amber;
            foreach (float share in new[] { PhoneSwordGame.EasyEnd / PhoneSwordGame.Duration, PhoneSwordGame.HardEnd / PhoneSwordGame.Duration })
            {
                RectTransform mark = MinigameFrame.Place(MinigameFrame.NewRect("Mark", bar), new Vector2(0f, 0.5f), new Vector2(4f + (_barWidth - 8f) * share, 0f),
                    new Vector2(4f, 26f), new Vector2(0.5f, 0.5f));
                _frame.Sliced(mark, _frameArt.Round, MinigameFrame.Cream).color = new Color(MinigameFrame.Cream.r, MinigameFrame.Cream.g, MinigameFrame.Cream.b, 0.7f);
            }

            RectTransform badge = MinigameFrame.Place(MinigameFrame.NewRect("Band", _hole), new Vector2(0.5f, 1f), new Vector2(-(_barWidth / 2f + 12f + 55f) + 78f, 7f),
                new Vector2(110f + 2f * shadow, 44f + 2f * shadow), new Vector2(0.5f, 1f));
            _badgeBack = _frame.Sliced(badge, _frameArt.Pill, MinigameFrame.Navy);
            _badgeText = _frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", badge)), "DỄ", 24f, MinigameFrame.Cream, true);
            _badgeText.characterSpacing = 3f;
        }
    }
}
