using CongQuaExpress.Core;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// A named point in the train scene (P1-10): player start, story NPC position, Báo spawn/stop, standing point after giving
    /// the seat, window/ending viewpoints. Each marker has a unique ID and its design status; the status colours the greybox
    /// sprite and label so CONFIRMED and PROPOSED/TBD markers can be told apart (P1-10 acceptance). Markers are movable
    /// placeholders: a position is not final unless its status says so.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameplayMarker : MonoBehaviour
    {
        [SerializeField] private string _markerId;
        [SerializeField] private GameplayMarkerKind _kind;
        [SerializeField] private ConfigValueStatus _status;
        [SerializeField] [Range(1, 4)] private int _carIndex = 1;
        [SerializeField] [TextArea] private string _note;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private TMP_Text _label;

        [Tooltip("Show the greybox diamond and label while the game runs (debug only). Off: they appear only in Edit Mode.")]
        [SerializeField] private bool _showInPlayMode;

        public string MarkerId => _markerId ?? string.Empty;

        public GameplayMarkerKind Kind => _kind;

        public ConfigValueStatus Status => _status;

        public int CarIndex => _carIndex;

        public string Note => _note ?? string.Empty;

        public Vector2 Position => transform.position;

        public static Color ColorFor(ConfigValueStatus status) => status switch
        {
            ConfigValueStatus.Confirmed => new Color(0.20f, 0.70f, 0.30f),
            ConfigValueStatus.Provisional => new Color(0.20f, 0.55f, 0.75f),
            ConfigValueStatus.BaselineForTesting => new Color(0.25f, 0.45f, 0.90f),
            ConfigValueStatus.Proposed => new Color(0.60f, 0.30f, 0.85f),
            _ => new Color(0.90f, 0.25f, 0.25f),
        };

        private void Awake()
        {
            Apply();

            // While the game runs (Play Mode and builds) the greybox diamond and "MK_..." label are hidden; they are for the
            // team in the Scene view only. The position stays usable. Tick _showInPlayMode to see them again.
            if (!_showInPlayMode)
            {
                if (_sprite != null)
                {
                    _sprite.enabled = false;
                }

                if (_label != null)
                {
                    _label.enabled = false;
                }
            }
        }

        private void OnValidate()
        {
            Apply();
        }

        private void Apply()
        {
            Color color = ColorFor(_status);
            if (_sprite != null)
            {
                _sprite.color = color;
            }

            if (_label != null)
            {
                _label.text = $"{MarkerId}\n{_status}";
                _label.color = color;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = ColorFor(_status);
            Gizmos.DrawWireCube(transform.position, new Vector3(0.4f, 0.4f, 0f));
        }
    }
}
