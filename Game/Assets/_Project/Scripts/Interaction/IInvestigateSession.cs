using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// One investigate session at a time (P1-30). Owns spot states, hold timing (InvestigateConfig spot hold), the attempt counter
    /// (DL-478) and spot effects (SetFlag through <c>IStoryState</c> only). It has NO <c>IMeritLedger</c> dependency: Investigate never
    /// changes Merit (DL-115, DL-478); spot data with an AwardMerit effect is rejected when loaded. Start = <c>EnterMode(FocusView, this)</c>
    /// + <c>ICameraOverride.Push(view, this)</c> (§10); Exit disposes both, so the previous mode, camera view and the player's seat/pose are
    /// restored (P1-30 AC 4). Whether a spot is a clue is NOT exposed before it is completed (the view must not reveal the answer).
    /// <para>Attempt rule (DL-478): completing a non-clue spot uses one attempt (if the budget is limited); completing the clue spot uses
    /// none; an Investigated spot can never be held again; at <see cref="RemainingAttempts"/> == 0 only non-clue spots are blocked,
    /// nothing else is locked. Completion is internal: when the hold time reaches the configured duration the session completes the spot
    /// (Complete is not a public call, so the view cannot complete a spot itself).</para>
    /// <para>Shared contract v1.4, approved and frozen (DL-480; SHARED_INTERFACES §12). Changes need the user's approval.</para>
    /// </summary>
    public interface IInvestigateSession
    {
        bool IsActive { get; }

        /// <summary>Default when inactive (the view uses it to find the spot layout data).</summary>
        NpcId Npc { get; }

        /// <summary>Spots of the active set; empty when inactive.</summary>
        IReadOnlyList<string> SpotIds { get; }

        /// <summary>Unseen for unknown IDs.</summary>
        SpotState GetSpotState(string spotId);

        /// <summary>
        /// True when <see cref="BeginHold"/> would currently be accepted for this spot (Available, no hold running, and not blocked by
        /// the attempt rule). Lets Focus View grey out spots without knowing the rules. Changes are signalled by
        /// <see cref="SpotStateChanged"/>, <see cref="RemainingAttemptsChanged"/> and <see cref="HoldProgressChanged"/>.
        /// </summary>
        bool CanInvestigate(string spotId);

        /// <summary>Null when nothing is held.</summary>
        string HeldSpotId { get; }

        /// <summary>0..1 for <see cref="HeldSpotId"/>, else 0.</summary>
        float HoldProgress { get; }

        /// <summary>
        /// Incorrect attempts left for this NPC's set in this run; -1 = no limit. Báo baseline 2 (InvestigateConfig, BASELINE FOR
        /// TESTING, configurable for QA).
        /// </summary>
        int RemainingAttempts { get; }

        /// <summary>After the FocusView mode and the camera override are in place.</summary>
        event Action<NpcId> Started;

        event Action<string, SpotState> SpotStateChanged;

        /// <summary>0..1; 0 after a cancel or completion.</summary>
        event Action<string, float> HoldProgressChanged;

        /// <summary>Once per spot, after its flags and the attempt counter are updated.</summary>
        event Action<SpotResult> SpotCompleted;

        /// <summary>Only when the value changes.</summary>
        event Action<int> RemainingAttemptsChanged;

        /// <summary>After the FocusView mode and the camera override are released.</summary>
        event Action<NpcId> Exited;

        /// <returns>False: a session is already active, or the NPC has no investigate set.</returns>
        bool Start(NpcId npc);

        /// <returns>
        /// False when <see cref="CanInvestigate"/> is false (inactive, unknown, not Available, a hold is running, or the spot is not a
        /// clue and <see cref="RemainingAttempts"/> == 0). The clue spot is never blocked by attempts.
        /// </returns>
        bool BeginHold(string spotId);

        /// <summary>Early release or pointer left the spot: no effect, no attempt used (INT-09); no-op without a hold.</summary>
        void CancelHold();

        /// <summary>Cancels a running hold, then releases mode and camera; no-op when inactive.</summary>
        void Exit();
    }
}
