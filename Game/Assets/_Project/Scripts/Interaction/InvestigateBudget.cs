using System;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// The day's Investigate budget (DL-495): <b>completed</b> spot investigations allowed per in-game day, shared by every NPC and every
    /// Focus View session. One instance per run, owned by the story systems host and passed to the <see cref="InvestigateSession"/>.
    /// <list type="bullet">
    /// <item>Every completed investigation (clue or not) uses 1 through <see cref="TryConsume"/>; a cancelled or incomplete hold uses
    /// nothing because only completion calls it.</item>
    /// <item>Leaving Focus View, starting another NPC's session and advancing stations do not change it.</item>
    /// <item>Only <see cref="StartNewDay"/> restores it (the day transition calls it; Day End / Day 2 do not exist yet).</item>
    /// <item><see cref="Limit"/> &lt; 0 = no limit (<see cref="Remaining"/> stays -1).</item>
    /// </list>
    /// </summary>
    public sealed class InvestigateBudget
    {
        public InvestigateBudget(int limit)
        {
            Limit = limit < 0 ? -1 : limit;
            Remaining = Limit;
            Day = 1;
        }

        /// <summary>Raised with the new value whenever <see cref="Remaining"/> changes.</summary>
        public event Action<int> Changed;

        /// <summary>Completed investigations allowed per day; -1 = no limit.</summary>
        public int Limit { get; }

        /// <summary>Investigations left today; -1 = no limit.</summary>
        public int Remaining { get; private set; }

        /// <summary>The in-game day the budget belongs to (1 = Day 1).</summary>
        public int Day { get; private set; }

        public bool IsUnlimited => Limit < 0;

        public bool IsExhausted => !IsUnlimited && Remaining <= 0;

        /// <summary>Uses one investigation. False (nothing changes) when the day's budget is used up.</summary>
        public bool TryConsume()
        {
            if (IsUnlimited)
            {
                return true;
            }

            if (Remaining <= 0)
            {
                return false;
            }

            Remaining--;
            Raise();
            return true;
        }

        /// <summary>The day transition: a new in-game day restores the full budget.</summary>
        public void StartNewDay()
        {
            Day++;
            Debug.Log($"[InvestigateBudget] Day {Day}: {(IsUnlimited ? "no limit" : Limit + " investigation(s)")}.");
            if (Remaining != Limit)
            {
                Remaining = Limit;
                Raise();
            }
        }

        private void Raise()
        {
            try
            {
                Changed?.Invoke(Remaining);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
