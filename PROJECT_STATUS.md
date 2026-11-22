# Project Status

> Concise snapshot (target ≤ 4 KB) for a fresh Claude Code session. Replace outdated content; no history (that lives in Git,
> DECISION_LOG and `Documentation/Archive/`). Details: ARCHITECTURE §1, TASK_INDEX, DECISION_LOG, OPEN_QUESTIONS.
> **Last updated:** 2026-11-22

## Repository state

- **Branch:** `feature/day1-npc-thoughts-worker` (local, from `main` `d934dcd`). No PR yet. **Uncommitted:** DL-503 + doc slimming (below).
- Unity `6000.6.9f1`, controlled through Unity MCP. Test scene: `Game/Assets/_Project/Scenes/Test/BaoEvent_Test.unity` (whole Day 1 slice).

## Current work: Day 1 playable story slice

| Part | Status |
|---|---|
| Báo, Quân, the girl (seat change, overheard confrontation), Khánh / girlfriend, station time, Investigate (P1-30 – P1-35, DL-488 – DL-502) | Implemented and tested (EditMode + PlayMode suite); awaiting the user's playthrough; several details PROPOSED (ST-10 – ST-13) |
| Remaining Day 1 NPCs: worker, Chương, Tân, Ánh Dương (DL-501) | Implemented and tested in EditMode; new NPCs not in a PlayMode test |
| **DL-503 (new):** worker only while the player is seated, at a later station than Quân's end, never at the final station (no cameo); first-click thought for the girl / Khánh / girlfriend / Chương and a "known" thought later; Investigate 5/day | Implemented and tested (EditMode, PlayMode budget test); not yet seen in a playthrough; wording PROPOSED |
| Timer, Day End, An Phú events, endings (P1-36 – P1-41), Main-scene integration (P1-45) | Not implemented |

**Doc slimming (2026-11-22, uncommitted):** `CLAUDE.md` cut from 17 to ~7 KB; full procedures moved to
`Documentation/Technical/CLAUDE_WORKFLOW.md` (skills and links updated). `AmbientChatter` obsolete-API warning fixed.

## Latest test results (2026-11-22)

- **EditMode:** 461 / 461 (full suite 460 + new openings test in `JourneySliceTests` 34 / 34).
- **PlayMode:** project tests passed after updating the budget test to 5 (2 Input System package tests skipped as unstable).
- After the `AmbientChatter` one-line fix: recompiled with 0 errors and 0 warnings; tests not rerun (no behaviour change).
- **Not tested:** the user's manual playthrough; Khánh and the new NPCs in Play Mode.

## Needs the user's decision (see OPEN_QUESTIONS)

- **DL-503:** approve the thought wording; may SHARED_INTERFACES §5 list the new optional dialogue fields `firstNode` / `openings`?
- **ST-13:** thought wording, passenger look (item 3 answered by DL-503).
- **ST-12:** worker / Chương / Tân / Ánh Dương details and polished dialogue text.
- **ST-11:** update frozen §12 text for the daily budget; may the budget block story clues; reserve T1-09 for the girl?
- **ST-10:** proposed station costs; "Có dịp gì quan trọng sao?" mapping; new ID strings.
- **GD-17:** station time vs the real-time Timer and Day End. Older: ST-01, ST-09, GD-06, GD-09, GD-12.
- **Known limitations:** NPCs have no seated pose; Unity's trailing spaces in `.unity` / `.prefab` files.

## Next recommended task

1. **User:** play `BaoEvent_Test` (first clicks show thoughts; sit after Quân's event and advance a station → the worker comes);
   answer DL-503 / ST-12 / GD-17; commit on `feature/day1-npc-thoughts-worker`.
2. **Then (Claude, new session):** apply the feedback. Next milestone depends on GD-17: Timer / Day End (P1-39 – P1-41) or
   Main-scene integration (P1-45).
