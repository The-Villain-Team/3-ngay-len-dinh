using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The talk expression sprites (user 2026-12-13, DL-598): one list, looked up by sprite name. An expression sprite is named
    /// <c>&lt;base sprite&gt;_&lt;Expression&gt;</c> (<c>PLAYER_Stand_Smug</c>, <c>NPC_KHANH_Sit_Crushed</c>), so the pose the character is in
    /// picks the variant. Read by <see cref="DialogueActing"/>.
    /// <para>Also holds the idle gestures (team feedback 2026-12-13, PROPOSED): short frame sequences a standing or seated NPC plays now
    /// and then while its body shows the gesture's base sprite (Chương wipes his forehead, Minh Anh sighs, Khánh fidgets). Read by
    /// <see cref="IdleGestures"/>.</para>
    /// </summary>
    [CreateAssetMenu(fileName = "TalkExpressions", menuName = "Cong Qua Express/Art/Talk Expressions")]
    public sealed class TalkExpressionSet : ScriptableObject
    {
        [Tooltip("Every talk expression sprite. Name = <base sprite>_<Expression>, e.g. PLAYER_Stand_Smug.")]
        [SerializeField] private Sprite[] _sprites = new Sprite[0];

        [Tooltip("Idle gestures: played now and then while a character's body shows the gesture's base sprite (not during dialogue).")]
        [SerializeField] private IdleGesture[] _idleGestures = new IdleGesture[0];

        [Tooltip("Shortest pause (s) between two idle gestures of one character (PROPOSED 4).")]
        [SerializeField] private float _idleMinPause = 4f;

        [Tooltip("Longest pause (s) between two idle gestures of one character (PROPOSED 7).")]
        [SerializeField] private float _idleMaxPause = 7f;

        private Dictionary<string, Sprite> _byName;

        public IReadOnlyList<Sprite> Sprites => _sprites;

        public IReadOnlyList<IdleGesture> IdleGestures => _idleGestures;

        public float IdleMinPause => _idleMinPause;

        public float IdleMaxPause => _idleMaxPause;

        /// <summary>The expression sprite of <paramref name="baseSprite"/> for <paramref name="expression"/>, or null.</summary>
        public Sprite Find(Sprite baseSprite, string expression)
        {
            if (baseSprite == null || string.IsNullOrEmpty(expression))
            {
                return null;
            }

            if (_byName == null)
            {
                _byName = new Dictionary<string, Sprite>(StringComparer.Ordinal);
                foreach (Sprite sprite in _sprites)
                {
                    if (sprite != null)
                    {
                        _byName[sprite.name] = sprite;
                    }
                }
            }

            // SpriteFrameLoop writes the current seated idle frame even during a conversation.
            // Share each character's seated expressions across those frames, leaving walking poses alone.
            string pose = baseSprite.name switch
            {
                "NPC_PINK_HAIR_GIRL_Sit_Phone1" or "NPC_PINK_HAIR_GIRL_Sit_Phone2" => "NPC_PINK_HAIR_GIRL_Sit",
                "NPC_CHU_TRAN_Sit_01" or "NPC_CHU_TRAN_Sit_02" or "NPC_CHU_TRAN_Sit_03" => "NPC_CHU_TRAN_Sit",
                "NPC_ANH_HUNG_Sit_01" or "NPC_ANH_HUNG_Sit_02" or "NPC_ANH_HUNG_Sit_03" => "NPC_ANH_HUNG_Sit",
                _ => baseSprite.name,
            };

            return _byName.TryGetValue(SpriteName(pose, expression), out Sprite found) ? found : null;
        }

        /// <summary>Name of the expression sprite: <c>PLAYER_Stand</c> + <c>Smug</c> → <c>PLAYER_Stand_Smug</c>.</summary>
        public static string SpriteName(string baseSpriteName, string expression) => baseSpriteName + "_" + expression;

        private void OnValidate() => _byName = null;
    }

    /// <summary>One idle gesture: the sprite it starts from and its frames, each shown for its own time; then the base sprite returns.</summary>
    [Serializable]
    public sealed class IdleGesture
    {
        [Tooltip("The gesture plays only while the body shows this sprite (e.g. NPC_CHUONG_Stand).")]
        [SerializeField] private Sprite _base;

        [SerializeField] private IdleGestureStep[] _steps = new IdleGestureStep[0];

        public IdleGesture()
        {
        }

        public IdleGesture(Sprite baseSprite, params IdleGestureStep[] steps)
        {
            _base = baseSprite;
            _steps = steps ?? new IdleGestureStep[0];
        }

        public Sprite Base => _base;

        public IReadOnlyList<IdleGestureStep> Steps => _steps;
    }

    /// <summary>One frame of an <see cref="IdleGesture"/>.</summary>
    [Serializable]
    public sealed class IdleGestureStep
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private float _seconds = 0.25f;

        public IdleGestureStep()
        {
        }

        public IdleGestureStep(Sprite sprite, float seconds)
        {
            _sprite = sprite;
            _seconds = seconds;
        }

        public Sprite Sprite => _sprite;

        public float Seconds => _seconds;
    }
}
