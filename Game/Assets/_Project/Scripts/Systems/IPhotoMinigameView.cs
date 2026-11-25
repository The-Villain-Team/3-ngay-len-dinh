using System;

namespace CongQuaExpress.Systems
{
    /// <summary>Screen of the photo mini game (DL-507). Presentation and click input only; the flow decides what happens after.</summary>
    public interface IPhotoMinigameView
    {
        /// <summary>Shows the viewfinder and lets the player take <paramref name="model"/>'s shots; calls <paramref name="finished"/>
        /// once with the number of sharp shots, after the screen has closed.</summary>
        void Play(PhotoFocusModel model, Action<int> finished);

        /// <summary>Closes the screen at once without calling the finished callback.</summary>
        void Stop();
    }
}
