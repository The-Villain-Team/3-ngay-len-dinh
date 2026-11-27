using System;

namespace CongQuaExpress.Systems
{
    /// <summary>Screen of the photo mini game (DL-507, DL-514). Presentation and input only; the flow decides what happens after.</summary>
    public interface IPhotoMinigameView
    {
        /// <summary>Shows the viewfinder and lets the player take <paramref name="session"/>'s three shots; calls
        /// <paramref name="finished"/> once with the number of sharp shots, after the screen has closed.</summary>
        void Play(PhotoShootSession session, Action<int> finished);

        /// <summary>Shows the photo of the player and the girl as posted on a photo-sharing app (all 3 shots sharp, DL-514); calls
        /// <paramref name="closed"/> once the player has closed it with a click.</summary>
        void ShowSelfie(Action closed);

        /// <summary>Closes the screen at once without calling any callback.</summary>
        void Stop();
    }
}
