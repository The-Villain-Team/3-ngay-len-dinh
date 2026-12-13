using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Presentation only: a scene character that is not an <see cref="NpcActor"/> (a <c>DialogueProp</c> passenger such as the car-1
    /// sleeping couple) and belongs only to some days (user 2026-12-11: the new car-1 passengers are day 1 only). On a listed day it is
    /// shown and the background-passenger silhouettes of the seats it sits on stay hidden; on any other day it is hidden and those
    /// silhouettes are shown again, so the seats do not look empty. Applied by the story host with <see cref="DayRoster"/> at the start of
    /// every day. Changes no seat or story state.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DayProp : MonoBehaviour
    {
        [Tooltip("Days on which this character is on the train.")]
        [SerializeField] private int[] _days = { 1 };

        [Tooltip("Background-passenger renderers (Carriage Seat_XX/Passenger) of the seats this character sits on: hidden while it is shown.")]
        [SerializeField] private Renderer[] _seatPassengers = new Renderer[0];

        /// <summary>Pure rule (tests): whether a character listed for <paramref name="days"/> is on the train on <paramref name="day"/>.</summary>
        public static bool ShownOn(int day, int[] days)
        {
            if (days == null)
            {
                return false;
            }

            foreach (int d in days)
            {
                if (d == day)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether this character is on the train on <paramref name="day"/>.</summary>
        public bool IsShownOn(int day) => ShownOn(day, _days);

        /// <summary>Shows or hides this character and the seat silhouettes it covers for <paramref name="day"/>.</summary>
        public void Apply(int day)
        {
            bool shown = ShownOn(day, _days);
            gameObject.SetActive(shown);
            foreach (Renderer passenger in _seatPassengers)
            {
                if (passenger != null)
                {
                    passenger.enabled = !shown;
                }
            }
        }
    }
}
