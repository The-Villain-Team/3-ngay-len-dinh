# Project Status

> Concise snapshot for a fresh Claude Code session. Replace outdated content; do not append history.
> Details live in `Documentation/` (system map: ARCHITECTURE §1; TASK_INDEX, DECISION_LOG, OPEN_QUESTIONS). Past task records:
> `Documentation/Archive/` (read only when history is needed).
> **Last updated:** 2026-11-21

## Repository state

- **Branch:** `feature/p1-30-investigate-workflow` (pushed to `origin`; based on `main` `4d4e338`, PR #11). No PR yet.
- The story slice and the documentation restructure are committed. **Uncommitted:** PlayMode test infrastructure (DL-500, see below).
- Unity `6000.6.9f1`, controlled through Unity MCP. Test scene: `Game/Assets/_Project/Scenes/Test/BaoEvent_Test.unity`.

## Current work: Day 1 playable story slice (Báo → Quân → the girl, Khánh, station time)

| Part | Status |
|---|---|
| P1-30 Investigate logic; P1-31 Focus View (centred window, no side column); P1-32 Báo data | Implemented and tested (EditMode + Play Mode); awaiting the user's playthrough |
| P1-33 Báo event flow (`BaoEventFlow`, `StorySystemsHost`) | Implemented and tested; awaiting the user's playthrough |
| P1-34 Khánh / girlfriend dialogue data | Implemented and tested in EditMode; Khánh's click at range not tested in Play Mode |
| P1-35 connection and ending choices | Implemented on a PROPOSED trigger (ST-01); ending scenes not implemented (P1-36 – P1-38 blocked) |
| Station time (`TrainJourney`, DL-488) | Implemented and tested; relation to the GDD real-time Timer is open (GD-17) |
| Quân event, girl's seat change to T1-09, seat-change confirmation (DL-489 – DL-494) | Implemented and tested; several parts PROPOSED (ST-10, ST-11) |
| Daily Investigate budget: 3 per day, shared (DL-495) | Implemented and tested; frozen §12 text not yet updated (needs approval, ST-11 item 1) |
| Quân / girl three spots each; confrontation pacing (DL-496, DL-497) | Implemented and tested |
| The girl on T1-03 (player's left, only the player beside her), Quân stops on the right, her Investigate always offered (DL-498) | Implemented and tested (EditMode + scripted Play Mode); awaiting the user's playthrough |
| Investigate after Quân's "Tại sao?"; "Mà thôi." for the girl, Khánh, his girlfriend (DL-499) | Implemented and tested in EditMode (data only); not run in Play Mode; awaiting the user's playthrough |
| Timer, Day End, Train Journey events at An Phú, endings, Main-scene integration | Not implemented |

**Modified systems:**
- **Story:** `Systems/` (StorySystemsHost, BaoEventFlow, QuanEventFlow, GirlSeatChangeFlow, NpcSeatTransfer, SeatChangeConfirmation, TrainJourney).
- **Investigate:** `Interaction/` (InvestigateSession, InvestigateBudget, spot loader); `UI/` (FocusView, InvestigateStage, ConfirmPromptView).
- **Seats and player:** `Train/SeatRegistry.CancelTransfer`, `Player/PlayerController.RequestSit`.
- **Data:** `Data/Dialogue/*.json`, `Data/Investigate/*.json`; EventConfig, MeritConfig and InvestigateConfig assets.

## Latest test results (2026-11-21)

- **EditMode:** 457 / 457 passed (full suite, after DL-500).
- **PlayMode tests (new, DL-500):** 5 / 5 passed in `BaoEvent_Test` with real keyboard/mouse events, about 45 s: smoke + F5;
  refuse Báo → Quân stops right (x 12.6) → the girl offers Investigate → "Mà thôi."; give Báo the seat → thought → seat prompt
  cancel/confirm (+1 station, Quân cameo); Quân "Tại sao?" keeps Investigate → Esc back to his request; three spots use the daily budget → F9.
  DL-499 now runs in Play Mode too.
- **Play Mode (DL-498):** `BaoEvent_Test` scripted run through the real dialogue UI buttons: the girl on T1-03 at x 9.75, T1-02 free;
  refuse Báo, then Quân stops at x 12.6 (right of the player); refuse Quân, then the girl offers "Chào bạn..." / "Investigate" without
  the photos. Screenshots checked; no warnings or errors.
- **Play Mode (earlier):** scripted runs in `BaoEvent_Test` using real Input System events; screenshots checked; no warnings or errors from the runs.
  - Báo: refuse and give-seat.
  - Seat confirmation: cancel and confirm.
  - Quân: three spots and refuse.
  - The girl: spots, warning, move to T1-09 on camera, confrontation beats.
  - Budget: exhausted UI, F9 new day.
  - Khánh: station cost.
- **Not tested:** the user's own manual playthrough; Khánh in Play Mode (not in the first PlayMode batch).

## Needs the user's decision (see OPEN_QUESTIONS)

- **ST-11:**
  - May the frozen SHARED_INTERFACES §12 text be updated for the daily budget?
  - May the budget block story clues (it can lock the Quân/girl story)?
  - Should T1-09 be reserved for the girl?
  - Minor: the clip's thought mentions the photos, but the clip can now be examined first (item 5 follow-up).
- **ST-10:**
  - Proposed station costs (Expose, Quân's refusal, the girl's event).
  - "Có chuyện gì vậy?" was mapped to "Có dịp gì quan trọng sao?".
  - New ID strings.
- **GD-17:** station time vs the real-time Timer and Day End.
- **Older open items:** ST-01 (`D1_KHANH_CONNECTED` trigger), ST-09; GD-06, GD-09, GD-12 (Timer, journey, endings).
- **Known limitations:**
  - NPCs have no seated pose.
  - Unity's trailing spaces in `.unity` / `.prefab` files.

## PlayMode test infrastructure (DL-500, uncommitted)

- New: `Game/Assets/_Project/Tests/PlayMode/` (`CongQuaExpress.Tests.PlayMode.asmdef`, `StorySceneFixture.cs`, `BaoEventScenePlayTests.cs`);
  `Game/Packages/manifest.json` gets `"testables": ["com.unity.inputsystem"]` (user-approved). Docs: DECISION_LOG DL-500, ARCHITECTURE §1 Tests / §2.8,
  CLAUDE.md testing and MCP-economy rules. Replaces hand-scripted MCP Play Mode runs; how to run: ARCHITECTURE §1 "Tests".

## Workflow and documentation (2026-11-21)

- Docs restructured to cut context cost: ARCHITECTURE is now a current system map; task records moved to
  `Documentation/Archive/ARCHITECTURE_HISTORY.md`, resolved questions to `Documentation/Archive/OPEN_QUESTIONS_RESOLVED.md`;
  contents tables added to DECISION_LOG and SHARED_INTERFACES (contract text unchanged).
- New rules in CLAUDE.md § "Task workflow and context budget" and the start-task / finish-task skills: one task per session,
  `/clear` between tasks, targeted reading, one decision round, conditional doc updates, short handoff.

## Next recommended task

1. **User:** play `BaoEvent_Test` (status line at the top, F5 = departure, F9 = new day) and answer ST-11 items 1 – 2 and GD-17.
2. **User:** open a PR for `feature/p1-30-investigate-workflow` once satisfied.
3. **Then (Claude):** apply the approved answers, starting with the frozen-text update for DL-495 if approved. The next implementation
   milestone depends on GD-17: the Timer / Day End path (P1-39 – P1-41), or Main-scene integration of the slice (P1-45).
