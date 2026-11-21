using System;

namespace CongQuaExpress.Interaction
{
    /// <summary>Spot area in an investigate set file, in NPC-local units: lower-left corner and size (width and height &gt; 0).</summary>
    [Serializable]
    public sealed class SpotRegionData
    {
        public float x;
        public float y;
        public float width;
        public float height;
    }
}
