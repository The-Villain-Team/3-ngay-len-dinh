# Project Status

> Concise snapshot (target ≤ 4 KB) for a fresh Claude Code session. Replace outdated content; no history (that lives in Git,
> DECISION_LOG and `Documentation/Archive/`). Details: ARCHITECTURE §1, TASK_INDEX, DECISION_LOG, OPEN_QUESTIONS.
> **Last updated:** 2026-11-25

## Repository state

- **Branch:** `feature/hud-merit-stamina` (local, from `main` `fa38690`). No PR yet. **Uncommitted:** DL-504, DL-505 (below) + art plan.
- **Branch `feature/day3`, uncommitted:** Phase A of `Planning/Prototype1/PLAN_DAY3.md` (DL-511): six placeholder Day 3 NPCs under `Day3NPCs`, decisions D1–D8 answered; Phase C (Xuân – Bi – Dũng, DL-512) implemented, EditMode 475/475, not played in Play Mode; Phase D (Móc túi, DL-513) implemented, EditMode 484/484, not played in Play Mode; follow-ups in ST-17.
- **Branch `feature/devpanel-day2`, uncommitted:** Dev Panel (Phase A of `Planning/Prototype1/PLAN_DEVPANEL_DAY2.md`, F1; F5/F9 removed). Phase B done (DL-510): day counter 1–3, 7 placeholder Day 2 NPCs under `Day2NPCs` (shown only on day 2), Day 1 events start only on day 1; follow-ups in ST-16.
- Unity `6000.6.9f1`, controlled through Unity MCP. Test scene: `Game/Assets/_Project/Scenes/Test/BaoEvent_Test.unity` (whole Day 1 slice).

## Current work: Day 1 playable story slice

| Part | Status |
|---|---|
| Báo, Quân, the girl (seat change, overheard confrontation), Khánh / girlfriend, station time, Investigate (P1-30 – P1-35, DL-488 – DL-502) | Implemented and tested (EditMode + PlayMode suite); awaiting the user's playthrough; several details PROPOSED (ST-10 – ST-13) |
| Remaining Day 1 NPCs: worker, Chương, Tân, Ánh Dương (DL-501) | Implemented and tested in EditMode; new NPCs not in a PlayMode test |
| **DL-503 (new):** worker only while the player is seated, at a later station than Quân's end, never at the final station (no cameo); first-click thought for the girl / Khánh / girlfriend / Chương and a "known" thought later; Investigate 5/day | Implemented and tested (EditMode, PlayMode budget test); not yet seen in a playthrough; wording PROPOSED |
| **DL-504:** repeat flirt → thought only; temporary corner HUD (Merit with +/- popup, `UiRoot.prefab`) | Implemented; EditMode tested; wording PROPOSED (ST-14) |
| **DL-505 (new, playtest feedback):** stamina removed; Báo / Chương lines; girl named Nhi; seat requests only in a full car; Nhi stands beside Quân; ≥ 2 topics in a talk = +1 station; Investigate as an icon | Implemented; EditMode + PlayMode pass; icon look not checked in Play Mode; details PROPOSED (ST-15) |
| **DL-507 (new):** girlfriend wording, click dialogues always open with a thought, photo mini game NPC (Linh) | Done: Linh placed in `BaoEvent_Test` and wired; EditMode 476/476 pass; Play Mode (scripted) checked. DL-508: the "Cầu vồng" menu cannot be left by a click outside; Linh moved to car 2, x 55.35 (user) |
| **DL-514 (new, 2026-11-26):** girlfriend follow-up menu loops with "Vậy thôi.."; photo girl = Quỳnh Anh (new lines, blonde greybox); shots 2 (track, hold to rise) and 3 (align); Locket-style selfie after 3 sharp shots; dev panel "Reset chụp ảnh". **DL-516 (2026-11-27):** photo game mouse only (shot 3 circle follows the mouse, target wanders unpredictably); Quỳnh Anh / girlfriend line edits | DL-514/515: EditMode 510/510. DL-516: code done, **tests not yet run**, not played in Play Mode; values PROPOSED (ST-18) |
| **DL-509 (new):** in-game dev panel (`BaoEvent_Test`, F1) | Done; Play Mode checked (all buttons); day buttons are placeholders |
| Timer, Day End, An Phú events, endings (P1-36 – P1-41), Main-scene integration (P1-45) | Not implemented |

**Art plan (PROPOSED):** `Documentation/Design/ART_PLAN_FLAT_VECTOR.md` (Flat Vector 2D; decisions listed in its §6).

## Latest test results (2026-11-22)

- **EditMode (2026-11-25):** 467 / 467 (incl. `Day2SkeletonTests`, Báo `StartAllowed`).
- **PlayMode (2026-11-25):** 8 passed (incl. Day 2 NPC visibility), 2 skipped (Input System package tests), 0 failed.
- **Not tested:** the user's playthrough; how the Investigate icon looks; talk time in the scene.

## Needs the user's decision (see OPEN_QUESTIONS)

- **ST-15 / DL-505:** talk-time topic rule, which seats are filled, Nhi's position, pronouns, icon. **ST-14:** flirt wording, HUD layout. **Art plan §6:** outline, PNG vs SVG, animation, sorting layers.
- **DL-503:** approve the thought wording; may SHARED_INTERFACES §5 list the new optional dialogue fields `firstNode` / `openings`?
- **ST-13:** thought wording, passenger look (item 3 answered by DL-503).
- **ST-12:** worker / Chương / Tân / Ánh Dương details and polished dialogue text.
- **ST-11:** update frozen §12 text for the daily budget; may the budget block story clues; reserve T1-09 for the girl?
- **ST-10:** proposed station costs; "Có dịp gì quan trọng sao?" mapping; new ID strings.
- **GD-17:** station time vs the real-time Timer and Day End. Older: ST-01, ST-09, GD-06, GD-09, GD-12.
- **Known limitations:** NPCs have no seated pose; Unity's trailing spaces in `.unity` / `.prefab` files.

## Next recommended task

1. **User:** play `BaoEvent_Test` (Báo's "Khoảng cách chạy", Chương, the Investigate icon, talk time); answer ST-15 / ST-14 and the
   art plan §6; commit on `feature/hud-merit-stamina`. Write the filler NPCs (art plan §7).
2. **Then (Claude, new session):** apply the feedback. Next milestone depends on GD-17: Timer / Day End (P1-39 – P1-41) or
   Main-scene integration (P1-45).
