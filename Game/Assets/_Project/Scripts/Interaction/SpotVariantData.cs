using System;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Optional alternative text of a spot in an investigate set file (<see cref="SpotData.variants"/>, user 2026-12-12, PROPOSED): when
    /// <see cref="condition"/> is true at completion (before the spot's own effects), its <see cref="info"/> and <see cref="thought"/>
    /// replace the spot's. The first matching variant wins.
    /// </summary>
    [Serializable]
    public sealed class SpotVariantData
    {
        public string condition;
        public string info;
        public string thought;
    }
}
