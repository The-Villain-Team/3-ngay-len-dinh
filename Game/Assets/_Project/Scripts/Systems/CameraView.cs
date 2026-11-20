using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// A camera viewpoint requested through <see cref="ICameraOverride"/>. What Focus View frames is TBD (P1-30/P1-31);
    /// the Ending 2 window viewpoint is a fixed configured point (DL-216, location GD-12).
    /// </summary>
    public readonly struct CameraView
    {
        public CameraView(Vector2 center, float orthographicSize = 0f)
        {
            Center = center;
            OrthographicSize = orthographicSize;
        }

        public Vector2 Center { get; }

        /// <summary>Zero or less keeps the current size.</summary>
        public float OrthographicSize { get; }

        public override string ToString() => $"center={Center} size={OrthographicSize}";
    }
}
