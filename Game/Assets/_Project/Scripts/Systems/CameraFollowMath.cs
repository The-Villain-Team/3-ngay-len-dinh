namespace CongQuaExpress.Systems
{
    /// <summary>Follow-camera bounds (P1-16), plain math so it is EditMode-testable.</summary>
    public static class CameraFollowMath
    {
        /// <summary>
        /// Camera centre x that follows <paramref name="targetX"/> but never shows anything outside
        /// [<paramref name="minX"/>, <paramref name="maxX"/>]. If the view is wider than the area, the area is centred.
        /// </summary>
        public static float ClampCenterX(float targetX, float halfWidth, float minX, float maxX)
        {
            float low = minX + halfWidth;
            float high = maxX - halfWidth;
            if (low > high)
            {
                return (minX + maxX) * 0.5f;
            }

            return targetX < low ? low : targetX > high ? high : targetX;
        }
    }
}
