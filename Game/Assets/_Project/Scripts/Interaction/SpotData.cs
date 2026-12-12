using System;
using CongQuaExpress.Dialogue;

namespace CongQuaExpress.Interaction
{
    /// <summary>One spot in an investigate set file (format: <see cref="SpotSetFileData"/>).</summary>
    [Serializable]
    public sealed class SpotData
    {
        public string id;
        public SpotRegionData region;
        public string clue;
        public string info;
        public string thought;

        /// <summary>Optional picture key shown with the thought (DL-526, e.g. <c>HANH_BAG</c>); see <c>UI/DialogueImageView</c>.</summary>
        public string image;
        public DialogueEffectData[] effects;

        /// <summary>Optional alternative texts chosen by a Story Flag condition at completion (see <see cref="SpotVariantData"/>).</summary>
        public SpotVariantData[] variants;
    }
}
