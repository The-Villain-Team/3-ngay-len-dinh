using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The talk expression sprites (user 2026-12-13, DL-598): one list, looked up by sprite name. An expression sprite is named
    /// <c>&lt;base sprite&gt;_&lt;Expression&gt;</c> (<c>PLAYER_Stand_Smug</c>, <c>NPC_KHANH_Sit_Crushed</c>), so the pose the character is in
    /// picks the variant. Read by <see cref="DialogueActing"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "TalkExpressions", menuName = "Cong Qua Express/Art/Talk Expressions")]
    public sealed class TalkExpressionSet : ScriptableObject
    {
        [Tooltip("Every talk expression sprite. Name = <base sprite>_<Expression>, e.g. PLAYER_Stand_Smug.")]
        [SerializeField] private Sprite[] _sprites = new Sprite[0];

        private Dictionary<string, Sprite> _byName;

        public IReadOnlyList<Sprite> Sprites => _sprites;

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

            return _byName.TryGetValue(SpriteName(baseSprite.name, expression), out Sprite found) ? found : null;
        }

        /// <summary>Name of the expression sprite: <c>PLAYER_Stand</c> + <c>Smug</c> → <c>PLAYER_Stand_Smug</c>.</summary>
        public static string SpriteName(string baseSpriteName, string expression) => baseSpriteName + "_" + expression;

        private void OnValidate() => _byName = null;
    }
}
