using System;
using CongQuaExpress.Core;
using CongQuaExpress.Player;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Click dispatch (P1-20), implementing <see cref="IInteractionRouter"/>. Plain C#. Checks, in the order of
    /// <see cref="InteractionResult"/>: input lock (incl. StandingUp, DL-437) → target interactable → range from
    /// <see cref="IPlayer.InteractionOrigin"/> (Seat Anchor while seated). Then raises exactly one event.
    /// <list type="bullet">
    /// <item>Range: horizontal distance (no depth, DL-202), value from <see cref="InteractionConfig"/> (BASELINE FOR TESTING, DL-462).</item>
    /// <item>Never picks another target and never moves the player (DL-106).</item>
    /// <item>No line-of-sight check: the greybox has no large obstacle between aisle and seats, so
    /// <see cref="InteractionResult.RejectedBlocked"/> is never returned (no line-of-sight check in the greybox, DL-462).</item>
    /// </list>
    /// </summary>
    public sealed class InteractionRouter : IInteractionRouter
    {
        private readonly IInputLock _inputLock;
        private readonly IPlayer _player;
        private readonly Func<bool, float> _rangeForSeated;

        /// <param name="rangeForSeated">Range in units; the argument is true while the player is seated.</param>
        public InteractionRouter(IInputLock inputLock, IPlayer player, Func<bool, float> rangeForSeated)
        {
            _inputLock = inputLock ?? throw new ArgumentNullException(nameof(inputLock));
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _rangeForSeated = rangeForSeated ?? throw new ArgumentNullException(nameof(rangeForSeated));
        }

        public event Action<InteractionRequest> InteractionRequested;

        public event Action<InteractionRequest> InteractionRejected;

        /// <summary>The result of the last call, or null before the first click (debug view).</summary>
        public InteractionResult? LastResult { get; private set; }

        public InteractionResult TryInteract(IInteractable target)
        {
            Vector2 origin = _player.InteractionOrigin;
            SeatId? seat = _player.CurrentSeat;
            InteractionResult result = Evaluate(target, origin, seat.HasValue);
            LastResult = result;

            var request = new InteractionRequest(target, origin, seat, result);
            Raise(result == InteractionResult.Accepted ? InteractionRequested : InteractionRejected, request);
            return result;
        }

        private InteractionResult Evaluate(IInteractable target, Vector2 origin, bool seated)
        {
            if (_inputLock.IsLocked)
            {
                return InteractionResult.RejectedInputLocked;
            }

            if (target == null || !target.IsInteractable)
            {
                return InteractionResult.RejectedNotInteractable;
            }

            float distance = Mathf.Abs(target.Position.x - origin.x);
            return distance > _rangeForSeated(seated) ? InteractionResult.RejectedTooFar : InteractionResult.Accepted;
        }

        private static void Raise(Action<InteractionRequest> handlers, InteractionRequest request)
        {
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<InteractionRequest>)subscriber).Invoke(request);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
