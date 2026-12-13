using CongQuaExpress.Systems;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// HUD of Mướp's red light / green light chase (user 2026-12-14, fe-experiment/work/minigame_ui/INPUT_05_cat.md). The game is played
    /// in the world, so this is only a light layer made of the shared minigame frame's parts (<see cref="MinigameFrame"/>) with NO backdrop,
    /// card or "Bỏ cuộc": the title chip "BẮT MÈO" with three hearts (top left), a status pill at the top centre (eye icon + one or two
    /// words, coloured cream / amber / coral, never traffic-light green / red), a coral stamp "THẤY RỒI!" when the cat sees a move, and an
    /// end stamp. The rules are said in D3_CAT_RULES before the game and the result dialogue follows it; the move keys are already in the
    /// game's own control hint. Nothing here takes raycasts: the player keeps walking and clicking the world.
    /// </summary>
    public sealed class CatChaseHudView : MonoBehaviour, ICatChaseView
    {
        private const float PillShadow = 18f;
        private const float PopTime = 0.22f;
        private const float SpottedHold = 0.8f;
        private const float ShakeTime = 0.35f;
        private const float ShakeSize = 10f;
        private const float StampY = 250f;

        private MinigameFrameArt _frameArt;
        private CatChaseMinigameArt _art;
        private MinigameFrame _frame;
        private RectTransform _root;
        private CanvasGroup _group;
        private List<Image> _hearts;
        private RectTransform _status;
        private Image _statusBack;
        private Image _statusIcon;
        private TMP_Text _statusText;
        private MinigameFrame.Stamp _stamp;
        private CatRedLightGame _game;
        private CatLight _shownPhase;
        private int _shownHearts;
        private int _poppedHeart = -1;
        private float _statusAge;
        private float _heartAge;
        private float _shake;
        private bool _ended;

        public static CatChaseHudView Create(Transform parent, MinigameFrameArt frameArt = null, CatChaseMinigameArt art = null)
        {
            var go = new GameObject("CatChaseHud", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            MinigameFrame.Stretch(rect);
            CatChaseHudView view = go.AddComponent<CatChaseHudView>();
            view._frameArt = frameArt ?? new MinigameFrameArt();
            view._art = art ?? new CatChaseMinigameArt();
            return view;
        }

        public void Show(CatRedLightGame game)
        {
            Build();
            Unhook();
            _game = game;
            if (_game != null)
            {
                _game.Spotted += OnSpotted;
            }

            _ended = false;
            _shake = 0f;
            _poppedHeart = -1;
            _shownHearts = _game != null ? _game.Hearts : CatRedLightGame.StartHearts;
            _stamp.Hide();
            for (int i = 0; i < _hearts.Count; i++)
            {
                SetHeart(i, i < _shownHearts);
                _hearts[i].rectTransform.localScale = Vector3.one;
            }

            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            ShowPhase(_game != null ? _game.Phase : CatLight.Green);
        }

        public void ShowResult(bool won)
        {
            if (_root == null)
            {
                return;
            }

            _ended = true;
            Refresh(); // the last heart may have just been lost
            _stamp.Show(won ? "BẮT ĐƯỢC!" : "CHẠY MẤT…", won, 0f, won ? -5f : 5f);
            _stamp.Rect.anchoredPosition = new Vector2(0f, StampY);
        }

        public void Hide()
        {
            Unhook();
            _game = null;
            if (_root != null)
            {
                _stamp.Hide();
                _root.gameObject.SetActive(false);
            }
        }

        private void OnDestroy() => Unhook();

        private void Unhook()
        {
            if (_game != null)
            {
                _game.Spotted -= OnSpotted;
            }
        }

        private void OnSpotted()
        {
            _stamp.Show("THẤY RỒI!", false, SpottedHold, -6f);
            _stamp.Rect.anchoredPosition = new Vector2(0f, StampY);
            _shake = ShakeTime;
        }

        private void Update()
        {
            if (_root == null || !_root.gameObject.activeSelf)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            Refresh();
            _stamp.Tick(dt);

            _statusAge += dt;
            float pop = Mathf.LerpUnclamped(0.85f, 1f, MinigameFrame.BackOut(Mathf.Clamp01(_statusAge / PopTime)));
            _status.localScale = Vector3.one * pop;
            if (_shownPhase == CatLight.Turning && !_ended)
            {
                // quick amber blink: "stop now!"
                float blink = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 22f);
                _statusBack.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0.55f), blink);
            }
            else
            {
                _statusBack.color = _statusBack.sprite != null ? Color.white : _statusBack.color;
            }

            if (_poppedHeart >= 0)
            {
                _heartAge += dt;
                float k = Mathf.Clamp01(_heartAge / 0.3f);
                _hearts[_poppedHeart].rectTransform.localScale = Vector3.one * Mathf.Lerp(1.45f, 1f, k);
                if (k >= 1f)
                {
                    _poppedHeart = -1;
                }
            }

            if (_shake > 0f)
            {
                _shake -= dt;
                float s = Mathf.Max(0f, _shake / ShakeTime) * ShakeSize;
                _root.anchoredPosition = new Vector2(Mathf.Sin(Time.unscaledTime * 70f) * s, Mathf.Cos(Time.unscaledTime * 55f) * s * 0.5f);
            }
            else
            {
                _root.anchoredPosition = Vector2.zero;
            }
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            if (_game.Phase != _shownPhase)
            {
                ShowPhase(_game.Phase);
            }

            if (_game.Hearts != _shownHearts)
            {
                for (int i = 0; i < _hearts.Count; i++)
                {
                    SetHeart(i, i < _game.Hearts);
                }

                if (_game.Hearts < _shownHearts && _game.Hearts < _hearts.Count)
                {
                    _poppedHeart = _game.Hearts; // the heart just lost pops, then stays empty
                    _heartAge = 0f;
                }

                _shownHearts = _game.Hearts;
            }
        }

        private void SetHeart(int index, bool on)
        {
            Image heart = _hearts[index];
            Sprite sprite = on ? _frameArt.Heart : _frameArt.HeartEmpty;
            heart.sprite = sprite;
            heart.color = sprite != null ? Color.white : on ? MinigameFrame.Coral : new Color(1f, 1f, 1f, 0.2f);
        }

        /// <summary>Status pill: eye closed + "ĐI!" (cream on navy) · eye half + "DỪNG!" (navy on amber, blinks) · eye open + "ĐỨNG IM"
        /// (cream on coral) · eye open + "CHẠY RỒI!" (coral).</summary>
        private void ShowPhase(CatLight phase)
        {
            _shownPhase = phase;
            _statusAge = 0f;
            Sprite back;
            Color fallback;
            Color ink;
            Sprite eye;
            string word;
            switch (phase)
            {
                case CatLight.Turning:
                    back = _frameArt.PillAmber;
                    fallback = MinigameFrame.Amber;
                    ink = MinigameFrame.Navy;
                    eye = _art.EyeHalf;
                    word = "DỪNG!";
                    break;
                case CatLight.Red:
                    back = _frameArt.PillCoral;
                    fallback = MinigameFrame.Coral;
                    ink = MinigameFrame.Cream;
                    eye = _art.EyeOpen;
                    word = "ĐỨNG IM";
                    break;
                case CatLight.Fleeing:
                    back = _frameArt.PillCoral;
                    fallback = MinigameFrame.Coral;
                    ink = MinigameFrame.Cream;
                    eye = _art.EyeOpen;
                    word = "CHẠY RỒI!";
                    break;
                default:
                    back = _frameArt.Pill;
                    fallback = MinigameFrame.Navy;
                    ink = MinigameFrame.Cream;
                    eye = _art.EyeClosed;
                    word = "ĐI!";
                    break;
            }

            _statusBack.sprite = back;
            _statusBack.type = back != null ? Image.Type.Sliced : Image.Type.Simple;
            _statusBack.color = back != null ? Color.white : fallback;
            _statusIcon.sprite = eye;
            _statusIcon.enabled = eye != null;
            _statusIcon.color = ink;
            _statusText.text = word;
            _statusText.color = ink;
            // 24 pad · icon 48 · 14 gap · word · 30 pad
            float width = Mathf.Ceil(_statusText.GetPreferredValues(word).x) + 24f + (eye != null ? 62f : 0f) + 30f;
            _status.sizeDelta = new Vector2(width + 2f * PillShadow, _status.sizeDelta.y);
            ((RectTransform)_statusText.transform).anchoredPosition = new Vector2(PillShadow + 24f + (eye != null ? 62f : 0f), 0f);
        }

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;
            _root = MinigameFrame.Stretch(MinigameFrame.NewRect("Root", transform));
            _group = _root.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;
            _frame = new MinigameFrame(_root, _frameArt, fontSource != null ? fontSource.font : null);

            float right = _frame.BuildTitle("BẮT MÈO", _art.IconCat);
            _hearts = _frame.BuildTokens(right, CatRedLightGame.StartHearts, _frameArt.Heart, new Vector2(44f, 40f), 10f);

            _status = MinigameFrame.Place(MinigameFrame.NewRect("Status", _root), new Vector2(0.5f, 1f), new Vector2(0f, -34f + PillShadow),
                new Vector2(260f + 2f * PillShadow, 68f + 2f * PillShadow), new Vector2(0.5f, 1f));
            _statusBack = _frame.Sliced(_status, _frameArt.Pill, MinigameFrame.Navy);
            _statusIcon = _frame.Img(MinigameFrame.Place(MinigameFrame.NewRect("Eye", _status), new Vector2(0f, 0.5f), new Vector2(PillShadow + 24f, 0f),
                new Vector2(48f, 48f), new Vector2(0f, 0.5f)), _art.EyeClosed, MinigameFrame.Cream);
            _statusIcon.preserveAspect = true;
            _statusText = _frame.Text(MinigameFrame.Place(MinigameFrame.NewRect("Text", _status), new Vector2(0f, 0.5f), new Vector2(PillShadow + 86f, 0f),
                new Vector2(320f, 56f), new Vector2(0f, 0.5f)), string.Empty, 36f, MinigameFrame.Cream, true);
            _statusText.alignment = TextAlignmentOptions.Left;
            _statusText.characterSpacing = 4f;

            _stamp = _frame.BuildStamp();
            _root.gameObject.SetActive(false);
        }
    }
}
