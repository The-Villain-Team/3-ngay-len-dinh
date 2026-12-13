using System;
using CongQuaExpress.Player;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Ambient lines above a non-interactive cameo (Tân's phone call, GDD §6.5 / §8.6; DL-501). While the player is within
    /// <see cref="_hearRange"/> on x, the lines are shown one after another in a small world-space text above the NPC; out of range
    /// the text is hidden. No dialogue, no input lock, no Merit. The text object is created at run time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AmbientChatter : MonoBehaviour
    {
        [SerializeField] private string[] _lines = new string[0];
        [SerializeField] private TMP_FontAsset _font;
        [Tooltip("Seconds each line stays on screen.")]
        [SerializeField] private float _lineSeconds = 3.5f;
        [Tooltip("Seconds of silence between two lines.")]
        [SerializeField] private float _gapSeconds = 1.5f;
        [Tooltip("The lines can be heard while the player is this close on x (world units).")]
        [SerializeField] private float _hearRange = 6f;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 3.4f, 0f);
        [SerializeField] private float _fontSize = 2.2f;

        private TextMeshPro _text;
        private Transform _player;
        private int _index;
        private float _timer;
        private bool _showing;
        private Func<bool> _canHear;

        public static void Create(Transform speaker, TMP_FontAsset font, string[] lines, Func<bool> canHear)
        {
            AmbientChatter chatter = speaker.gameObject.AddComponent<AmbientChatter>();
            chatter._font = font;
            chatter._lines = lines;
            chatter._canHear = canHear;
            chatter._offset = new Vector3(0.65f, 3.15f, 0f);
        }

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            _player = player != null ? player.transform : null;

            var child = new GameObject("AmbientLine");
            child.transform.SetParent(transform, false);
            child.transform.localPosition = _offset;
            _text = child.AddComponent<TextMeshPro>();
            if (_font != null)
            {
                _text.font = _font;
            }

            _text.fontSize = _fontSize;
            _text.alignment = TextAlignmentOptions.Center;
            _text.textWrappingMode = TextWrappingModes.Normal;
            _text.rectTransform.sizeDelta = new Vector2(7f, 2f);
            _text.color = new Color(1f, 1f, 1f, 0.95f);
            _text.fontStyle = FontStyles.Italic;
            _text.sortingOrder = 50;
            _text.text = string.Empty;
        }

        private void Update()
        {
            if (_text == null || _lines.Length == 0)
            {
                return;
            }

            bool inRange = _player != null && Mathf.Abs(_player.position.x - transform.position.x) <= _hearRange
                && (_canHear == null || _canHear());
            if (!inRange)
            {
                _text.text = string.Empty;
                _showing = false;
                _timer = 0f;
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _showing = !_showing;
            if (_showing)
            {
                _text.text = _lines[_index];
                _index = (_index + 1) % _lines.Length;
                _timer = _lineSeconds;
            }
            else
            {
                _text.text = string.Empty;
                _timer = _gapSeconds;
            }
        }
    }
}
