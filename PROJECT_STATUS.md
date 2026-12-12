# Project Status

> Concise snapshot (target ≤ 4 KB) for a fresh Claude Code session. Replace outdated content; no history (that lives in Git,
> DECISION_LOG and `Documentation/Archive/`). Details: ARCHITECTURE §1, TASK_INDEX, DECISION_LOG, OPEN_QUESTIONS.
> **Last updated:** 2026-12-13

## Repository state

- **Branch:** `design/day2-flow-review` (PR #53; `main` merged in 2026-12-13); DL-601 – DL-603 Day 2 work.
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
| **DL-509:** in-game dev panel (`BaoEvent_Test`, F1) | Done; day buttons now do real day changes (DL-517) |
| **DL-517 (new, 2026-11-28):** "Ngày N" day-change screen + scene reload (flags / Merit carried); 4 days, secret day 4 (Chú Trần + notebook); Day 2: seat requests Cô Hạnh → Nguyên → Chú Bảy → Cô Lan, Khang's fake fine (exposed with Chương's LC clue), Chú Trần, Anh Hưng's clock mini game | Done; EditMode 524/524; PlayMode suite pass; scripted Play Mode check (day 1 → 2 → 3 screen, Day 2 roster and seats, Cô Hạnh arrives, clock screen). **Not yet played by the user**; text/values PROPOSED (ST-19) |
| **DL-518 (new, 2026-11-29):** Khang / Hoa Mai scene (walk-in argument, new menu, LC choice after the milk tea talk), clickable metro rules sign in every car, shorter thoughts | Done; EditMode 529/529; PlayMode suite pass; scripted Play Mode check (scene triggers in range only, both NPCs clickable after it, Khang menu, Hoa Mai thought, sign opens the rules). **Not yet played by the user**; wording/range/sign look PROPOSED (ST-19 item 7) |
| **DL-520 – DL-525 (2026-11-29 – 30):** Anh Hưng's clock repair: a real round clock (4 screws open the back, flips to the face for stage 3), little text + big stamps, train visible behind (88 % dark); gears (2 solver-made levels), oiling (5 holes, 3 on a meshed wheel train, tube gauges, train jolts, sneeze / cuckoo jokes), hands (exact minute, no numbers, 60 s; DL-525 skewed linkage 1/3 · −2×, hour hand ±6°); synthesised sounds | Done; EditMode 555/555. DL-523 / DL-524 look **not checked in Play Mode** (only compiled + tests); user to play. Values/texts PROPOSED (ST-19 item 8) |
| **DL-526 (new, 2026-11-30):** Day 1 worker bug (he also comes after 15 s seated, no station needed); Khang Investigate (belly, badge → LC choice needs badge + Chương); Anh Hưng and Chú Trần talks rewritten (notebook picture, `image` field in dialogue nodes); Cô Hạnh shorter thoughts + Investigate (bag → "Túi đồ?") | Done; EditMode 533/533; PlayMode 8 pass / 2 skipped; Play Mode checked by script (worker comes at the same station; notebook shown and hidden). **Not yet played by the user**; wording/values PROPOSED (ST-19 item 8) |
| **DL-527 (new, 2026-11-30):** Day 3 gamer kid: walking past bumps him; "Xin lỗi" or "Để anh chơi cho" → 20 s phone sword game (A/D dodge rocks, mouse sword cuts fireballs, 3 lives, 5/10/5 s phases); win → thanks + sister flag, lose → "gà", retry by click, no Merit | Done: kid placed in `BaoEvent_Test` (Day3NPCs, x 65, also in the NPC host list); F1 dev panel got a scrollbar; `TEST_NPC_T1` marker made non-clickable (no "no dialogue" warning); `Day3GamerKidTests` 11/11 pass; Play Mode checked by script (day 3: kid visible, walking up starts the bump; game screen runs; loss → "gà"). **Not yet played by the user**; values PROPOSED (ST-20) |
| **DL-529 (new, 2026-12-05):** mouse-only control: hold the left button beside the protagonist to walk that way, hold on the seated protagonist to stand, hold on a seat to sit; NPC / prop clicks unchanged; keyboard movement removed | Done; `PointerGestureTests` 8/8; PlayMode seat test now stands / walks / sits with the mouse. **Not yet played by the user** |
| **DL-530 (new, 2026-12-05):** opening "Hệ thống Tích Đức" scene at the start of day 1 (ting sounds, manhwa system window, Merit mission, reward / punishment announced; skippable; dev panel "Mở đầu Hệ thống") | Done; EditMode 597/598 (the 1 failure is the older `ClockRepairTests.Flow_DialogueStartsTheRepairAtStageOne_AndAWinSetsTheFlag`: "Để em thử" is no longer in `D2_ANH_HUNG`); PlayMode 8 pass / 2 skipped; Play Mode checked by script (thought, window, bar, last page, then Báo starts). **Not yet played by the user**; look / sounds / timings PROPOSED (ST-22) |
| **DL-528 (new, 2026-12-05):** Day 3 from `3_ngay_len_dinyh.drawio`: Gia Huy and Chị Xuân + Bé Bi seat requests (like Day 2), Thiên Bảo / Tân / Chú Chương arrest, wallet back to Thiên Ân, Bi's drawing and sun badge, Anh Dũng's magic (needs badge meaning AND his badge), greybox pictures; old placeholders and the Thiên Ân referral removed | Done; EditMode 574/575 (the 1 failure is the pre-existing clock test, see below); PlayMode 8 pass / 2 skipped; Play Mode checked by script (day 3: Huy arrives at station 1 with his request). **Not yet played by the user**; choices listed in ST-21 PROPOSED |
| **DL-534 (new, 2026-12-09):** day = 9 stations (Thảo Điền → Bến xe Suối Tiên); Day End built: final station → Merit summary → next day; after the last day the end screen "Kết thúc hành trình" | Done; `DayEndFlowTests` 5/5; EditMode 622/623 (old ClockRepairTests failure); PlayMode 8/8 (+2 Unity-ignored) |
| **DL-533 (new, 2026-12-09):** Anh Dũng rewritten from the new draw.io: "Chào hỏi..." → "Chị Xuân bé Bi..." → 6 endings; only hòa giải gives Merit; hòa giải / BAD END send him to Chị Xuân with a mood line; other endings: "..." | Done; Day 3 tests pass; EditMode 617/618 (1 old ClockRepairTests failure) |
| **DL-531 (new, 2026-12-06):** end-of-day Merit summary window (system style, PHẦN THƯỞNG / HÌNH PHẠT, threshold 7); opened only from the F1 dev panel | Done; `DaySummaryTests` 8/8; EditMode 605/606 (pre-existing clock test); Play Mode checked by script (both results, "Tiếp tục" closes and returns to Gameplay). **Not yet played by the user**; labels/wording PROPOSED |
| **DL-557 (new, 2026-12-10):** Investigate locked on day 1 until Báo's first line; then a "Hệ thống" window unlocks it (5 uses/day) and Báo's choices follow. **DL-558:** window right after the line (quick chime) + pulsing "Bấm vào đây để Investigate" hint on the magnifier until first use. **DL-559:** first Investigate (day 1) = system guide window; the Focus View banner over the character is gone | Done, rebased on main `cb340e2`; EditMode 653/654 (old ClockRepairTests failure); PlayMode 9/9 (+2 Unity-ignored); Play Mode checked by script with screenshots (unlock window, hint, guide over Báo's graphic B video, screen free afterwards). **Not yet played by the user**; wording/look PROPOSED (ST-24) |
| **DL-560 (new, 2026-12-10):** game start fades from black to the seated scene, then the opening system; train music (synth stand-in until `Audio/Resources/TrainMusic.mp3` exists) + synthesised rumble for the whole game; camera sway (small vibration + jolt every 6 – 12 s while running) | Code done (intro now plain black; the user saw the fade work). **DL-561:** winged-tyre mascot (greybox) flies in beside every system window; music starts louder and settles when the system appears. **Not compiled / tested by Claude** (Unity MCP bridge off); new `TrainAmbienceTests`, `SystemMascotTests`; values PROPOSED (ST-25) |
| **DL-562 (new, 2026-12-10, branch `ui/implement_v2`):** intro gameplay video shot: protagonist acts during the opening system (startled → looks around → looks at the system → calm); Nhi scrolls her phone whenever seated; new background passengers Chị Thư (laptop, T1-05) and Ông Tư (newspaper, T1-06) with idle loops; phone / laptop screen glow; `TEST_NPC_T1` removed from `BaoEvent_Test` | Done; `OpeningActingTests` 4/4; Play Mode checked by script + screenshots (look-around, window, end, four seated). Startle at the chime not caught on screenshot (1.5 s), covered by the test. **Full EditMode suite not run** (user stopped it). Not committed; timings / glow PROPOSED |
| **DL-566 (new, 2026-12-10, replaces the DL-565 click-to-move / tutorial):** A/D walk, W stand up, S sit (nearest free seat); mouse = interaction (a seat click asks "Bạn có muốn ngồi ghế này không?" then walks there and sits, DL-565); faint white controls line on the floor under the seats (keycap icons, Quicksand Bold, new `FNT_QuicksandBold_SDF`) | Done; `BaoEvent_Test` Player wired to the Input Actions; EditMode 663/665 (2 failures not from this work: old `ClockRepairTests`, and DL-560 `TrainAmbienceTests.Shake_…` 0.00617 > 0.00601); PlayMode 9/9 (+2 Unity-ignored); line position checked in Play Mode by screenshot. **Not yet played by the user**; values PROPOSED (ST-26) |
| **DL-569 (new, 2026-12-11):** after the day's last seat request (worker / Cô Lan / Chị Xuân) new passengers fill every free seat at the next station; system window "Bỏ qua" removed, "Bỏ qua ngày" button in its place (asks, then Merit summary → next day) | Done; `LateBoardingTests` 7/7; **DL-570:** the worker no longer cuts in while Quân is exposed (new regression test). EditMode 682/684 then (2 old failures: `ClockRepairTests`, DL-560 `TrainAmbienceTests.Shake_…`); Play Mode checked by script with screenshots (button, prompt, summary; passengers placed on T2-04 / T3-04 / T4-03). **Not yet played by the user**; texts PROPOSED (ST-27) |
| **DL-571 (new, 2026-12-11):** about 10 s seated in free play = next station (repeats; standing pauses the count; any new station restarts it); sitting again keeps DL-492 | Done; `SeatedStationClockTests` 6/6; EditMode 688/690 (2 old failures); PlayMode 9/9 (clock off in the fixture; the seat-change test failed once in a full run, passed alone and in the next full run); Play Mode checked by script (station every 10 s seated, count paused while standing). **Not yet played by the user** |
| **DL-572 / DL-573 (new, 2026-12-11):** every stand → sit asks "-1 ga" and moves the train on at once; the worker waits 20 s of seated free play after Quân's event (any outcome) | Done; EditMode 688/690 (2 old failures); PlayMode 9/9; Play Mode checked by script (prompt "-1 ga" without a seat given, station +1 after the sit). **Not yet played by the user** |
| **DL-580 (new, 2026-12-12, branch `feature/seat-request-pause`):** 20 s of free time (seated or standing) after every seat request before the next requester; costly talk choices and the stand → sit prompt move the train at once | Done; EditMode 694/695 (`TrainAmbienceTests` shake, unrelated); PlayMode 9/9. **Not yet played by the user** |
| **DL-574 (new, 2026-12-11):** Anh Hưng / Chú Trần sit on day 2 (stand at their seat, no sit art); clock game = hands only, linkage 0.45 · 1.6× (same direction), 40 s, tolerance ±1 min / ±8° | Done; `ClockRepairTests` 26/26 (old "Để em thử" failure fixed); EditMode 689/690 (old `TrainAmbienceTests.Shake_…`); Play Mode checked by script (hands screen, 40 s, no pips). **Not yet played by the user**; ratios / seats PROPOSED (ST-19 items 10 – 11) |
| **DL-519:** Day End = final station, station time only (no Timer) | Built by DL-534 |
| **DL-592 (new, 2026-12-12, branch `feature/photo-merit-khanh-proposal`):** Khánh's proposal scene (black screen → girlfriend's place, player stops at the edge, Khánh proposes, greybox kneel); meeting station → Đại học Quốc gia; photo game: 1 sharp shot = +1 Merit once | Done; EditMode 707/708 (1 old `TrainAmbienceTests` failure); Play Mode checked by script + screenshots. **Not yet played by the user**; values PROPOSED (ST-30) |
| **DL-596 (new, 2026-12-13, branch `fix/day1-npc-feedback`):** Nhi / Quân walk to a free door area to talk and face each other; Chương = "chú"; "-1 ga" mark for the 2nd-topic charge; fast "no more seat requests" system window. **DL-597:** late warning after giving Quân the seat (+3), requesters wait for open doors, talk spot to the right beside the old woman (last round not tested, user request) | Done; EditMode 724/726 (old `TrainAmbienceTests` shake + `KhanhStoryTests` rainbow speaker "Minh Anh", not from this work); PlayMode all pass. **Not yet played by the user**; values PROPOSED |
| **DL-601 (new, 2026-12-13, branch `design/day2-flow-review`):** Day 2 plan (`Documentation/Design/DAY2_PLAN.md`): Khang 3-round argument (+1 / +2), Nguyên poverty lie + 2 Investigate clues (+2, seat −1), Anh Hưng +1 ga (day 2 station hold, day 3 from Tân Cảng), day 2 opening window by day 1 Merit; Cô Hạnh mini game postponed | Done; EditMode 749/751 (2 old failures: `TrainAmbienceTests` shake, `KhanhStoryTests` rainbow); PlayMode 9/9 (`GiveBaoTheSeat…` failed 4× then passed 3× with the same code: flaky); Play Mode checked by script (day 2 window). **Not yet played by the user**; wording PROPOSED (ST-31) |
| **DL-602 (new, 2026-12-13):** Hưng's clock game costs 1 station per try (+ retry offer); Khang leaves after any argument end, Hoa Mai sits on T2-04; every dialogue re-opened after Investigate continues at the choices where it was picked; Nguyên's lines exported for the user. **DL-603:** Chú Bảy removed (requests Hạnh → Nguyên → Lan) | Done; EditMode 753/755 (same 2 old failures); PlayMode 9/9. **Not yet played by the user** |
| Timer (dropped by DL-519), Day End, An Phú events, endings (P1-36 – P1-41), Main-scene integration (P1-45) | Not implemented |

**Frontend:** ChatGPT draws, Claude prompts / evaluates / implements (DL-539 – DL-544; investigate graphic B: character DL-543, background DL-544); see `Documentation/Design/FRONTEND_GUIDE.md`.
Style target: `ArtSource/_Reference/REF.png`. Train art, characters (DL-545 – DL-548) and **lighting pass 1 (DL-549, user: "fine for now",
2026-12-08)** and the **Player walk (DL-550: 12 ChatGPT frames, 12 fps)** are in the test scenes, not yet committed.
**Player walk approved by the user (round 13, 2026-12-08)**; lessons + fast pose-to-pose process for other characters in skill `fe-animation/WALK_CYCLE.md`.
**Seated poses (DL-551, DL-552, 2026-12-09):** 25 sit sprites (Player, 12 story NPCs, 12 passengers) in `BaoEvent_Test` via `NpcSeatPose`;
`SeatSetup_Day3` (Chị Xuân + Bé Bi seated) unused since the PR #26 merge: day 3 seating follows `main` (DL-532). Checked by script in Play Mode; **not yet played by the user**, not committed.
**Carriage v2 (DL-553, 2026-12-09):** door-side wall panels 1.5 u (carriage 37.4 u, train 0 – 157.4) in all 3 test scenes; new panel + wall-kit
art waiting for ChatGPT (`fe-experiment/work/train_v2/PROMPT_01–02.md`). **DL-554:** `CharacterDepthLane` (draw order by state + front lane when walking past).
New Quỳnh Anh / strap poses: template proposal waiting for the user (`train_v2/POSE_INPUT.md`). Not yet played by the user, not committed.
**UI skin v1 (DL-555, 2026-12-09, branch `ui/implement`):** dialogue / choices / thought / confirm / toast / HUD (station + Merit chips) / new
"Nói chuyện" hover hint restyled like REF, Nunito font; mockup approved by the user. **Round 2 (DL-556):** Focus View (clue chip no longer under the
thought), shape-following hover outline, "Ngày N" screen, UI fades. Play Mode checked by script; **not yet played by the user**, not committed.
EditMode 595 pass, 1 fail not from this work (`ClockRepairTests.Flow_…` expects the old Anh Hưng choice "Để em thử"); PlayMode 7 pass / 1 flaky in the full run (passes alone) / 2 skipped.
**Next FE step:** technical tests for the walk (EditMode + PlayMode, also whether 2D shadows follow animated frames), then the user commits.
**Investigate graphic B (DL-575 – DL-579, DL-583, branch `investigate/char`):**
- Báo's portrait panel and spot glow are approved as the reference for every NPC (DL-577).
- Side UI and the mascot guide (DL-579), the detail card with its cone, the clue list and the see-through UI (DL-583) are
  implemented but **not compiled or tested** (the user skipped the tests).
- Next: compile, run `FocusViewTests` + `BaoEventFlowTests`, then a Play Mode look (ST-29).
- Rules for other NPCs: `.claude/skills/fe-world-art/INVESTIGATE_PANEL_PIPELINE.md` §0.
**Talk expressions Day 1 (DL-598, 2026-12-13, branch `chars/expression`):** 31 sprites in game, 64 Day-1 lines tagged with `"expression"`,
talkers face each other. EditMode `DialogueActingTests` 6/6; full EditMode 715 / 716 (fail = `TrainAmbienceTests.Shake_…`, not this work).
Play Mode checked by script (Quân intro: Sage / Smug / Panic swap and restore); **not yet played by the user**, not committed.

## Latest test results (2026-12-05, DL-529)

- **EditMode:** 582 / 583. Failing: `ClockRepairTests.Flow_DialogueStartsTheRepairAtStageOne_AndAWinSetsTheFlag` (pre-existing since the PR #23 / #24 merge: it picks "Để em thử", no longer in the rewritten `D2_ANH_HUNG.json`).
- **PlayMode:** 8 passed, 2 skipped, 0 failed.

## Needs the user's decision (see OPEN_QUESTIONS)

- **ST-31 / DL-601 (new):** Day 2 lines (Khang, Nguyên), Merit tier edges, station hold, Cô Hạnh mini game design.

- **ST-29 / DL-579, DL-583 (new):** Investigate detail card size and margins, cone line, clue gap, opacity 70 / 50 %.
- **ST-27 / DL-569 (new):** skip-day prompt texts, button look, day 1 boarding only after the worker.
- **ST-26 / DL-566:** W press vs hold, S without prompt, controls line position / opacity / every day, plain sit prompt.
- **ST-25 / DL-560 (new):** music file to download, volumes, sway strength.

- **ST-24 / DL-557 – DL-559 (new):** unlock window look (glitch sound), unlock rule without a story flag, magnifier hint look, guide window day 1 only + wording.

- **ST-21 / DL-528 (new):** Day 3 draw.io gaps (missing arrows, Huy menus, Bảo's opener, Xuân / Bi details, pictures, Merit values).
- **ST-20 / DL-527:** gamer kid wording, game numbers, position, the sister.
- **ST-19 / DL-517, DL-518:** Day 2 wording, Merit values, NPC positions; Investigate spots, Day 3 notebook event, +30 s Timer, Achievements.
- **ST-15 / DL-505:** talk-time topic rule, which seats are filled, Nhi's position, pronouns, icon. **ST-14:** flirt wording, HUD layout. **Art plan §6:** outline, PNG vs SVG, animation, sorting layers.
- **DL-503:** approve the thought wording; may SHARED_INTERFACES §5 list the new optional dialogue fields `firstNode` / `openings`?
- **ST-13:** thought wording, passenger look (item 3 answered by DL-503).
- **ST-12:** worker / Chương / Tân / Ánh Dương details and polished dialogue text.
- **ST-11:** update frozen §12 text for the daily budget; may the budget block story clues; reserve T1-09 for the girl?
- **ST-10:** proposed station costs; "Có dịp gì quan trọng sao?" mapping; new ID strings.
- **GD-17:** station time vs the real-time Timer and Day End. Older: ST-01, ST-09, GD-06, GD-09, GD-12.
- **Known limitations:** seated pose (DL-552) only in `BaoEvent_Test`; Unity's trailing spaces in `.unity` / `.prefab` files.

## Next recommended task

1. **User:** play `BaoEvent_Test` (Báo's "Khoảng cách chạy", Chương, the Investigate icon, talk time); answer ST-15 / ST-14 and the
   art plan §6; commit on `feature/hud-merit-stamina`. Write the filler NPCs (art plan §7).
2. **Then (Claude, new session):** apply the feedback. Next milestone depends on GD-17: Timer / Day End (P1-39 – P1-41) or
   Main-scene integration (P1-45).
