using System.Collections.Generic;
using CongQuaExpress.Train;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Full-screen video presentation of the Investigate screen for NPCs that have an <see cref="InvestigateVisual"/> (user 2026-12-09,
    /// PROPOSED; work notes fe-experiment/work/investigate_video). Layers, back to front: the outside view (tiled, scrolled to the left at
    /// the train's speed) → the overview loop, whose flat-green window glass is keyed out by <c>SH_ChromaKeyUI</c> → (Focus View's spots
    /// and texts) → the detail loop of the investigated spot, faded in full screen while its thought is open.
    /// The videos are used exactly as generated (locked camera); the game only adds a gentle train sway and a small mouse parallax to the
    /// whole picture, and a short fade in/out.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InvestigateVideoView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RawImage _video;
        [SerializeField] private RectTransform _outside;
        [SerializeField] private VideoPlayer _overviewPlayer;
        [SerializeField] private CanvasGroup _detailGroup;
        [SerializeField] private RawImage _detail;
        [SerializeField] private VideoPlayer _detailPlayer;

        [Header("Motion (canvas units at 1920 x 1080)")]
        [Tooltip("Extra size of the picture so the sway never shows its edges (1.02 = 2%).")]
        [SerializeField] private float _overscan = 1.02f;
        [Tooltip("Horizontal train sway amplitude.")]
        [SerializeField] private float _swayX = 4f;
        [Tooltip("Vertical train sway amplitude.")]
        [SerializeField] private float _swayY = 1.5f;
        [Tooltip("Seconds per slow sway (about the rhythm of the character's own sway in the video).")]
        [SerializeField] private float _swayPeriod = 4f;
        [Tooltip("Fine rail vibration amplitude.")]
        [SerializeField] private float _rumble = 0.6f;
        [Tooltip("Mouse parallax: offset at the screen edge.")]
        [SerializeField] private float _parallax = 8f;
        [Tooltip("Mouse parallax of the outside view, relative to the picture (far away → moves less).")]
        [SerializeField] private float _outsideParallax = 0.4f;
        [SerializeField] private float _fadeSeconds = 0.3f;

        private readonly List<RectTransform> _tiles = new List<RectTransform>();
        private InvestigateVisual _visual;
        private RenderTexture _overviewTexture;
        private RenderTexture _detailTexture;
        private OutsideViewScroller _scroller;
        private Vector2 _pointer = new Vector2(0.5f, 0.5f);
        private Vector2 _parallaxNow;
        private Vector2 _canvasOffset;
        private bool _detailWanted;
        private float _scroll;
        private float _time;
        private float _targetAlpha;
        private float _detailTarget;
        private float _detailAspect = 1f;

        public bool IsShowing => _visual != null;

        public InvestigateVisual Visual => _visual;

        /// <summary>True from ShowDetail until HideDetail, including while the detail clip is still preparing.</summary>
        public bool IsDetailShowing => _detailWanted;

        /// <summary>Screen rectangle of the overview picture (moves with the sway), for spot placement.</summary>
        public Rect PictureScreenRect
        {
            get
            {
                if (_video == null)
                {
                    return new Rect(0f, 0f, Screen.width, Screen.height);
                }

                var corners = new Vector3[4];
                _video.rectTransform.GetWorldCorners(corners);
                Canvas canvas = _video.canvas;
                Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                Vector2 min = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
                Vector2 max = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
        }

        public void Show(InvestigateVisual visual)
        {
            Hide();
            if (visual == null)
            {
                return;
            }

            _visual = visual;
            gameObject.SetActive(true);
            _scroller = FindAnyObjectByType<OutsideViewScroller>();
            _time = 0f;
            _scroll = 0f;
            _parallaxNow = Vector2.zero;
            SetAlpha(_group, 0f);
            _targetAlpha = 0f;
            SetAlpha(_detailGroup, 0f);
            _detailTarget = 0f;
            _detailWanted = false;
            if (_detailGroup != null)
            {
                _detailGroup.gameObject.SetActive(false);
            }

            Layout();
            BuildOutside();
            _overviewTexture = Play(_overviewPlayer, visual.Overview, _video, () => _targetAlpha = 1f);
            if (_overviewTexture == null)
            {
                _targetAlpha = 1f; // no clip: show the (empty) layers anyway rather than stay invisible
            }
        }

        /// <summary>Fades in the spot's detail loop full screen; false when the spot has no detail video.</summary>
        public bool ShowDetail(string spotId)
        {
            VideoClip clip = _visual != null ? _visual.GetDetail(spotId) : null;
            if (clip == null || _detailPlayer == null || _detail == null)
            {
                return false;
            }

            StopDetail();
            _detailAspect = clip.height > 0 ? (float)clip.width / clip.height : 1f;
            _detailGroup.gameObject.SetActive(true);
            SetAlpha(_detailGroup, 0f);
            _detailWanted = true;
            _detailTexture = Play(_detailPlayer, clip, _detail, () => _detailTarget = _detailWanted ? 1f : 0f);
            Layout();
            return true;
        }

        public void HideDetail()
        {
            _detailWanted = false;
            _detailTarget = 0f;
        }

        /// <summary>Pointer position in screen pixels (from Focus View's Point action), for the parallax.</summary>
        public void SetPointer(Vector2 screenPosition)
        {
            if (Screen.width > 0 && Screen.height > 0)
            {
                _pointer = new Vector2(Mathf.Clamp01(screenPosition.x / Screen.width), Mathf.Clamp01(screenPosition.y / Screen.height));
            }
        }

        public void Hide()
        {
            _visual = null;
            if (_overviewPlayer != null)
            {
                _overviewPlayer.Stop();
                _overviewPlayer.targetTexture = null;
            }

            StopDetail();
            Release(ref _overviewTexture);
            if (_video != null)
            {
                _video.texture = null;
            }

            foreach (RectTransform tile in _tiles)
            {
                if (tile == null)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Destroy(tile.gameObject);
                }
                else
                {
                    DestroyImmediate(tile.gameObject); // EditMode tests
                }
            }

            _tiles.Clear();
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (_visual != null)
            {
                Hide();
            }
        }

        private void Update()
        {
            if (_visual == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            Fade(_group, _targetAlpha, dt);
            if (_detailGroup != null && _detailGroup.gameObject.activeSelf)
            {
                Fade(_detailGroup, _detailTarget, dt);
                if (!_detailWanted && _detailGroup.alpha <= 0f) // not while the clip is still preparing
                {
                    StopDetail();
                }
            }

            Layout();

            // Train sway: a slow, slightly irregular side-to-side drift plus a fine rail rumble (Perlin noise, so it never repeats exactly).
            float slow = _time / Mathf.Max(0.5f, _swayPeriod);
            var sway = new Vector2(
                (Mathf.PerlinNoise(slow, 0.31f) - 0.5f) * 2f * _swayX + (Mathf.PerlinNoise(_time * 7f, 3.7f) - 0.5f) * 2f * _rumble,
                (Mathf.PerlinNoise(0.73f, slow * 1.3f) - 0.5f) * 2f * _swayY + (Mathf.PerlinNoise(5.1f, _time * 9f) - 0.5f) * 2f * _rumble);
            Vector2 target = (_pointer - new Vector2(0.5f, 0.5f)) * 2f * -_parallax;
            _parallaxNow = Vector2.Lerp(_parallaxNow, target, 1f - Mathf.Exp(-dt * 4f));
            if (_content != null)
            {
                _content.anchoredPosition = _canvasOffset + sway + _parallaxNow;
            }

            if (_detail != null)
            {
                _detail.rectTransform.anchoredPosition = sway * 0.5f;
            }

            ScrollOutside(dt);
        }

        /// <summary>Sizes the overview picture to cover the screen (plus overscan) and the detail picture to fit its height.</summary>
        private void Layout()
        {
            var parent = transform as RectTransform;
            if (parent == null || _content == null || _visual == null)
            {
                return;
            }

            // Cover the whole canvas (the screen), even if this layer's parents are offset or inset.
            Vector2 size = parent.rect.size;
            _canvasOffset = Vector2.zero;
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.rootCanvas.transform is RectTransform screen)
            {
                Vector3 center = screen.TransformPoint(screen.rect.center);
                _canvasOffset = (Vector2)parent.InverseTransformPoint(center) - parent.rect.center;
                Vector3 a = parent.InverseTransformVector(screen.TransformVector(new Vector3(screen.rect.width, screen.rect.height, 0f)));
                size = new Vector2(Mathf.Abs(a.x), Mathf.Abs(a.y));
            }

            float aspect = _visual.Aspect;
            float width = Mathf.Max(size.x, size.y * aspect);
            _content.anchorMin = _content.anchorMax = new Vector2(0.5f, 0.5f);
            _content.pivot = new Vector2(0.5f, 0.5f);
            _content.sizeDelta = new Vector2(width, width / aspect) * _overscan;
            if (_detailGroup != null && _detailGroup.transform is RectTransform detailRoot)
            {
                detailRoot.anchorMin = detailRoot.anchorMax = detailRoot.pivot = new Vector2(0.5f, 0.5f);
                detailRoot.sizeDelta = size;
                detailRoot.anchoredPosition = _canvasOffset;
            }

            if (_detail != null)
            {
                float h = size.y * _overscan;
                float w = h * _detailAspect;
                if (w > size.x * _overscan)
                {
                    w = size.x * _overscan;
                    h = w / _detailAspect;
                }

                _detail.rectTransform.sizeDelta = new Vector2(w, h);
            }

            if (_outside != null)
            {
                Rect r = _visual.OutsideRect;
                _outside.anchorMin = r.min;
                _outside.anchorMax = r.max;
                _outside.offsetMin = _outside.offsetMax = Vector2.zero;
            }
        }

        private void BuildOutside()
        {
            if (_outside == null || _visual.Outside == null)
            {
                return;
            }

            // Enough tiles to cover the band twice over while it scrolls.
            Texture texture = _visual.Outside;
            float tileAspect = (float)texture.width / Mathf.Max(1, texture.height);
            float bandAspect = _visual.OutsideRect.height > 0f ? _visual.Aspect * _visual.OutsideRect.width / _visual.OutsideRect.height : 4f;
            int count = Mathf.CeilToInt(bandAspect / Mathf.Max(0.1f, tileAspect)) + 2;
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("OutsideTile " + i, typeof(RectTransform), typeof(RawImage));
                var tile = (RectTransform)go.transform;
                tile.SetParent(_outside, false);
                tile.anchorMin = new Vector2(0f, 0f);
                tile.anchorMax = new Vector2(0f, 1f);
                tile.pivot = new Vector2(0f, 0.5f);
                var image = go.GetComponent<RawImage>();
                image.texture = texture;
                image.raycastTarget = false;
                _tiles.Add(tile);
            }
        }

        private void ScrollOutside(float dt)
        {
            if (_tiles.Count == 0 || _outside == null)
            {
                return;
            }

            float height = _outside.rect.height;
            Texture texture = _visual.Outside;
            float tileWidth = height * texture.width / Mathf.Max(1, texture.height);
            if (tileWidth <= 1f)
            {
                return;
            }

            float speedFactor = _scroller != null ? _scroller.SpeedFactor : 1f;
            _scroll = Mathf.Repeat(_scroll + _visual.OutsideSpeed * height * speedFactor * dt, tileWidth);
            float shift = -_scroll + _parallaxNow.x * (_outsideParallax - 1f);
            for (int i = 0; i < _tiles.Count; i++)
            {
                _tiles[i].sizeDelta = new Vector2(tileWidth, 0f);
                _tiles[i].anchoredPosition = new Vector2(shift + (i - 1) * tileWidth, _parallaxNow.y * (_outsideParallax - 1f));
            }
        }

        private static RenderTexture Play(VideoPlayer player, VideoClip clip, RawImage target, System.Action onReady)
        {
            if (player == null || clip == null || target == null)
            {
                return null;
            }

            var texture = new RenderTexture((int)clip.width, (int)clip.height, 0) { name = "Investigate " + clip.name };
            player.playOnAwake = false;
            player.isLooping = true;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = texture;
            player.clip = clip;
            target.texture = texture;
            player.prepareCompleted -= OnPrepared;
            player.prepareCompleted += OnPrepared;
            player.Prepare();
            return texture;

            void OnPrepared(VideoPlayer source)
            {
                source.prepareCompleted -= OnPrepared;
                source.Play();
                onReady?.Invoke();
            }
        }

        private void StopDetail()
        {
            _detailWanted = false;
            _detailTarget = 0f;
            if (_detailPlayer != null)
            {
                _detailPlayer.Stop();
                _detailPlayer.targetTexture = null;
            }

            Release(ref _detailTexture);
            if (_detail != null)
            {
                _detail.texture = null;
            }

            if (_detailGroup != null)
            {
                SetAlpha(_detailGroup, 0f);
                _detailGroup.gameObject.SetActive(false);
            }
        }

        private void Fade(CanvasGroup group, float target, float dt)
        {
            if (group != null)
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, dt / Mathf.Max(0.01f, _fadeSeconds));
            }
        }

        private static void SetAlpha(CanvasGroup group, float alpha)
        {
            if (group != null)
            {
                group.alpha = alpha;
            }
        }

        private static void Release(ref RenderTexture texture)
        {
            if (texture == null)
            {
                return;
            }

            texture.Release();
            if (Application.isPlaying)
            {
                Destroy(texture);
            }
            else
            {
                DestroyImmediate(texture);
            }

            texture = null;
        }
    }
}
