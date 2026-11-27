using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>How one shot of the photo mini game is played (DL-514).</summary>
    public enum PhotoShotKind
    {
        /// <summary>Shot 1: click while the shaking camera is in focus (<see cref="PhotoFocusModel"/>, DL-507).</summary>
        Focus,

        /// <summary>Shot 2: keep her icon inside the frame (hold one button to rise, release to fall) until the bar is full
        /// (<see cref="PhotoTrackModel"/>).</summary>
        Track,

        /// <summary>Shot 3: steer the reticle onto the swaying focus point and click (<see cref="PhotoAlignModel"/>).</summary>
        Align,
    }

    /// <summary>
    /// The three shots of the photo mini game in order (DL-514, user request 2026-11-26): shot 1 <see cref="PhotoShotKind.Focus"/>,
    /// shot 2 <see cref="PhotoShotKind.Track"/>, shot 3 <see cref="PhotoShotKind.Align"/>. Counts the sharp shots. Plain C#.
    /// </summary>
    public sealed class PhotoShootSession
    {
        public const int ShotCount = 3;

        public PhotoShootSession(int seed)
        {
            Focus = new PhotoFocusModel(seed, 1);
            Track = new PhotoTrackModel(seed + 1);
            Align = new PhotoAlignModel(seed + 2);
        }

        public PhotoFocusModel Focus { get; }

        public PhotoTrackModel Track { get; }

        public PhotoAlignModel Align { get; }

        public int ShotsTaken { get; private set; }

        public int SharpShots { get; private set; }

        public bool IsFinished => ShotsTaken >= ShotCount;

        /// <summary>The kind of the shot being played now (the last one once finished).</summary>
        public PhotoShotKind CurrentKind => (PhotoShotKind)Mathf.Min(ShotsTaken, ShotCount - 1);

        /// <summary>A click / Space takes the shot (shots 1 and 3); shot 2 ends by itself.</summary>
        public bool CanShoot => !IsFinished && CurrentKind != PhotoShotKind.Track;

        /// <summary>
        /// Moves the current shot by one step. <paramref name="move"/> is the W/A/S/D input (each axis −1 … 1; shot 2 reads only
        /// "y &gt; 0" as its one button held). Returns true when the
        /// step ended the shot by itself (shot 2), with the result in <paramref name="sharp"/>.
        /// </summary>
        public bool Advance(float deltaTime, Vector2 move, out bool sharp)
        {
            sharp = false;
            if (IsFinished)
            {
                return false;
            }

            switch (CurrentKind)
            {
                case PhotoShotKind.Focus:
                    Focus.Advance(deltaTime);
                    return false;
                case PhotoShotKind.Track:
                    Track.Advance(deltaTime, move.y > 0f);
                    if (!Track.IsDone)
                    {
                        return false;
                    }

                    sharp = Track.IsSharp;
                    Record(sharp);
                    return true;
                default:
                    Align.Advance(deltaTime, move);
                    return false;
            }
        }

        /// <summary>Takes shot 1 or 3 now. Returns true when it is sharp; ignored (false) on shot 2 or once finished.</summary>
        public bool TakeShot()
        {
            if (!CanShoot)
            {
                return false;
            }

            bool sharp = CurrentKind == PhotoShotKind.Focus ? Focus.TakeShot() : Align.IsAligned;
            Record(sharp);
            return sharp;
        }

        private void Record(bool sharp)
        {
            ShotsTaken++;
            if (sharp)
            {
                SharpShots++;
            }
        }
    }
}
