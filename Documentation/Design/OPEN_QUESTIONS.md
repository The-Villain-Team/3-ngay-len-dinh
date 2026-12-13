# Open Questions

> **Only unresolved questions** (open or partly resolved) that need the user's decision (the user is the decision-maker, see DL-004).
> When a question is answered: add the DECISION_LOG entry, then move the whole entry (with its `<a id>` anchor) to
> [Archive/OPEN_QUESTIONS_RESOLVED.md](../Archive/OPEN_QUESTIONS_RESOLVED.md) and update links to it. A partly answered question stays
> here for its remaining part. Answered questions and resolved source conflicts are archived there, not deleted.
>
> Labels: **Recommendation** = Claude's suggestion, not a decision. **Blocks** = the listed tasks should not be
> finalized until this is answered.

## Priority overview (open items only)

Ordered by how much downstream work each question blocks.

| Priority | ID | Question (short) | Blocks |
|---|---|---|---|
| 1 | [GD-09](#gd-09) | When does the Timer start, and what is `PlayerFirstSit`, now that the player starts seated? Kept TBD until P1-39 (DL-465); implemented as a config switch | P1-15, P1-18, P1-39, P1-50 |
| 2 | [GD-06](#gd-06) | How do the parallel Timer and journey fit the GDD Day End sequence? Station timing? | P1-36, P1-39 – P1-41, P1-46, P1-50 |
| 5 | [ST-01](#st-01) | What sets `D1_KHANH_CONNECTED`? | P1-34 – P1-36, P1-49 |
| 6 | [GD-17](#gd-17), [ST-10](#st-10) | Station time vs the real-time Timer / Day End; review the integrated-slice proposals (Quân, the girl, station costs) | P1-36, P1-39 – P1-41; story data |
| 6 | [ST-11](#st-11) | Frozen §12 text after the daily Investigate budget; can the budget lock the story? | P1-30 – P1-32; story data |
| 7 | [GD-12](#gd-12) | Exact fixed window-view location for Ending 2 | P1-17, P1-38, P1-46 |
| 8 | [ST-06](#st-06) | Edge cases of awarding Ending 2's +1 at "Thôi, đừng buồn" | P1-27, P1-36, P1-41, P1-49 |
| 10 | [TA-07](#ta-07), [TA-08](#ta-08) | Physics body type, camera implementation (dialogue format TA-05 resolved, DL-447) | P1-12, P1-16 and later |
| 11 | [TA-14](#ta-14) | Remaining item: does Stamina pause during Cutscene? (other items resolved/deferred, DL-433 – DL-440). Implemented as a TBD config switch (2026-11-20); kept TBD (DL-465) | P1-15 |
| 9 | [ST-16](#st-16) | Day 2 follow-up (seat layout, Day 1 NPCs on Day 2, Investigate, requests, mini-game) | Day 2 content |
| 9 | [ST-17](#st-17) | Day 3 follow-up (final text, Tân, Thiên Ân threshold, Merit values, seat layout, Gia Huy arrival) | Day 3 content |
| 9 | [ST-19](#st-19) | Day 2 follow-up (DL-517): wording, Merit values, positions, Investigate spots, Day 3 notebook event, +30 s, Achievements | Day 2 content |
| 9 | [ST-20](#st-20) | Day 3 gamer kid / phone sword game (DL-527): wording, numbers, position, sister follow-up | Day 3 content |
| 9 | [ST-23](#st-23) | 9-station day and Day End (DL-534): delay, end screen wording | Day flow |
| 9 | [ST-21](#st-21) | Day 3 draw.io implementation (DL-528): unclear arrows, missing lines, pictures, Merit values | Day 3 content |
| 9 | [ST-22](#st-22) | Opening system scene (DL-530): look, sounds, timings, wording | Day 1 content |
| 9 | [ST-29](#st-29) | Investigate video screen values (DL-579 / DL-583): detail card, clue lines, opacity | Investigate screen of every NPC |
| 9 | [ST-32](#st-32) | Day 3 flow (DL-623): opening lines, An's range, sketchbook wording / look / timing, day 4 hint, day-end rewards (teammate) | Day 3 content |
| 9 | [ST-31](#st-31) | Day 2 plan (DL-601): Claude's lines for Khang / Nguyên, Merit tier edges, station hold, Nguyên spots, Cô Hạnh mini game | Day 2 content |
| 9 | [ST-30](#st-30) | Khánh's proposal scene and photo Merit (DL-592): +1 value, positions, greybox kneel, wording | Day 1 content |
| 9 | [ST-18](#st-18) | Photo mini game feel (shot 2 / 3 values, DL-516 mouse controls), selfie caption and layout, girlfriend follow-up flags (DL-514) | Day 1 content |
| – | [TA-12](#ta-12), [TA-13](#ta-13), [GD-15](#gd-15), [ST-07](#st-07), [ST-08](#st-08), [GD-07](#gd-07), [GD-14](#gd-14), [ST-03](#st-03), [ST-04](#st-04), [ST-05](#st-05), [CFG-01](#cfg-01), [CFG-06](#cfg-06), [TA-09](#ta-09), [SRC-03](#src-03) – [SRC-05](#src-05) | narrower impact | see sections |

## Status summary

| Status | IDs |
|---|---|
| **Resolved** | SRC-01, SRC-02 (DL-013), GD-02 (DL-206/207, remainder in GD-09/GD-13), GD-03 (DL-209, remainder in GD-11), GD-04 (DL-203, remainder in GD-10), ST-02 (DL-123), TA-03 (DL-302, PROVISIONAL), TA-04 (DL-303, PROVISIONAL), TA-06 (stack DL-304, PROVISIONAL; font DL-454), TA-10 (DL-301, PROVISIONAL), **CFG-02 (DL-401)**, **TA-01 (DL-403)**, **TA-02 (DL-404/405/413; details in TA-11)**, **CFG-03 (DL-406 – DL-409; details in TA-11)**, **CFG-04 (DL-410/411, DL-418, DL-422)**, **CFG-05 (DL-415)**, **TA-11 (DL-417 – DL-421; remainder DL-431)**, **TA-15 (DL-442 – DL-445)**, **TA-05 (DL-447, DL-448)**, **TA-16 (DL-450; items 2 – 5 deferred, DL-451)**, **TA-17 (DL-453 – DL-459)**, **GD-08 (DL-455)**, **GD-05 (DL-462, BASELINE)**, **GD-10 (DL-406, DL-419, DL-463)**, **GD-13 (DL-464, BASELINE)**, **TA-18 (DL-466, DL-467; item 8 closed 2026-11-21)**, **GD-16 (DL-471, DL-478)**, **GD-11 (DL-482)**, **TA-19 (DL-475 – DL-484)** |
| **Partly resolved** | GD-01 (DL-201/202/204/205; remainder GD-14), GD-06 (DL-210/212), GD-07 (DL-204/210/212/213, camera frame DL-412), GD-14 (draw order DL-411/DL-422, layer DL-418), ST-01 (DL-215), ST-04, CFG-01 (DL-012 → title; Player Settings deferred to P1-52, DL-414), CFG-06 (branch DL-402, superseded by DL-424; sources committed in `b0fea4f`), TA-07 (DL-202, DL-416), **TA-14 (DL-433 – DL-440; Stamina in Cutscene kept TBD, DL-465)** |
| **Open** | everything else listed in the priority overview |

---

<a id="source-conflicts"></a>
## Source conflicts

Open conflicts between the handoff, the GDD (Draft v0.95), the Rev B layouts, the repository and user decisions. Resolved conflicts (C-01, C-02, C-03, C-04, C-05, C-06, C-07, C-08, C-11, C-12, C-14, C-15, C-16, C-17, C-18, C-20, C-21, C-22, C-23) are in the [archive](../Archive/OPEN_QUESTIONS_RESOLVED.md#source-conflicts-resolved).
Source files are never edited. For Prototype 1, explicit user decisions take precedence (DECISION_LOG header).

| ID | Conflict | Sources | Handling | Status |
|---|---|---|---|---|
| C-09 | Connection condition: "biết bạn gái ở toa khác" (no flag) vs "Tìm thấy bạn gái" vs flag `D1_KHANH_CONNECTED` | Handoff P1-35; GDD §8.8, §9.1, §10.4 | Flag chosen (DL-215) | Trigger open → ST-01 |
| C-10 | Ending 2 window view: unspecified ("góc nhìn từ trong toa") vs a WE point at door 2 of every car, Toa 4 primary (PROPOSED) | GDD §9.2, §12.3; handoff P1-38; Rev B Sheets 2–4 | Fixed scripted location; exact place TBD (DL-216) | Open → GD-12 |
| C-13 | Proposal plan revealed in Khánh's Option B line, but `D1_KHANH_PROPOSAL_INFO` only set after "Thời gian..." | GDD §8.8, §10.4 | – | Open → ST-07 |
| C-19 | Timer and journey run in parallel vs "Timer reaches 0 → … → train reaches Bến xe Suối Tiên" | DL-210 vs GDD §12.2 / DL-212 | Both kept as decided | Open → GD-06 |

---

## 1. Missing source documents and references

<a id="src-03"></a>
### SRC-03: Items referenced but not available — **Open**
- **Known:** P1-01 references "quyết định Q1 của GD/PM". The Q1 list is not in any source. The Master Task Board and task comments live in Notion.
- **Unknown:** Q1's contents; whether Notion has task changes made after the handoff export.
- **Blocks:** no (P1-01's engine question is covered by [CFG-02](../Archive/OPEN_QUESTIONS_RESOLVED.md#cfg-02)). Q1 is not reconstructed or inferred.

<a id="src-04"></a>
### SRC-04: "GDD cũ" (older GDD) referenced for the reward — **Open, non-blocking**
- **Known:** GDD TBD-09: "Phần thưởng cụ thể khi đạt 7 Công đức — Thêm theo như GDD cũ." The older GDD is not in the repo.
- **Blocks:** no. P1 shows eligibility only (DL-116). Recorded so nobody invents a reward ([ST-05](#st-05)).

<a id="src-05"></a>
### SRC-05: Is the repository copy of the layout concept the latest? — **Open, non-blocking**
- **Known:** GDD §3.6 links to an online claude.ai artifact as the environment concept. The repo copy (`CarriageLayouts/index.html`, titled "Công Quả Express Carriage Layouts") is Rev B dated 14/11/2026. The online version was not opened.
- **Recommendation:** confirm the repo copy is the version to follow; treat it as the reference otherwise.

---

## 2. Game design decisions

<a id="gd-01"></a>
### GD-01: Train-car layout, depth lanes, movement directions, seat numbering — **Partly resolved**
- **Decided:** one gameplay seat row with a decorative opposite row (DL-201); no depth movement, A/D horizontal (DL-202);
  Rev B dimensions as BASELINE FOR TESTING (DL-204); Rev B seat positions and left-to-right numbering as BASELINE (DL-205).
- **Remaining:** decorative row presentation ([GD-14](#gd-14)). Whether Rev B's closed outer ends (T1 left, T4 right) and
  left-to-right player progression are acceptable. They are adopted as part of the Rev B baseline *(INFERRED)*; confirm if they matter.
- **Blocks:** no longer blocks P1-08 for the first greybox.

<a id="gd-06"></a>
### GD-06: Timer, journey and Day End — **Partly resolved**
- **Decided:** Timer and journey run in parallel (DL-210). The GDD Day End sequence is kept: Timer 0 → transitions finish →
  train reaches Bến xe Suối Tiên → Day End (DL-212). The journey continues after Endings (DL-211). Timer duration configurable (DL-210).
- **Unknown (C-19):**
  1. When the Timer reaches 0, is the train always already at (or arriving at) Bến xe Suối Tiên? If not, what happens to the remaining stations (including An Phú if not yet reached)?
  2. If the train reaches Bến xe Suối Tiên before the Timer reaches 0, what happens?
  3. Station timing and the An Phú arrival time (GDD TBD-02, TBD-03: "chờ playtest").
  4. Does the journey start at Bến Thành when the scene starts (independent of the Timer)? *(INFERRED from DL-206 + DL-209, not stated.)*
- **Why it matters:** these define the events between P1-39, P1-40, P1-36 and P1-41, and whether Ending 2 can be skipped (ST-06).
- **Affects:** P1-36, P1-39 – P1-43, P1-46, P1-50. **Blocks:** yes for P1-40/P1-41 semantics. No timing behaviour will be invented.
- **Note:** GDD §13.4 also lists "Lưu kết quả ngày". No P1 task covers saving *(INFERRED out of P1 scope; confirm if wanted)*.

<a id="gd-07"></a>
### GD-07: Tuning values — **Partly resolved**
- **Decided:** carriage dimensions BASELINE (DL-204); Merit values BASELINE (DL-213); Timer duration configurable, not finalized (DL-210);
  hold-to-stand duration configurable (DL-203, BASELINE 0.45 s).
- **Still PROPOSED (GDD/handoff):** stand-up 0.5 s; spot hold 0.4 s; stamina max/start 100, −0.8/s moving, −0.2/s standing still,
  +1/s seated, speed 100%/80%/60% at 31–100/11–30/0–10; Too Far toast 1.2 s; interaction range (GD-05); camera frame 10.4 × 5.85u (Rev B).
- **Decided 2026-11-19:** camera frame 10.4 × 5.85u → orthographic size 2.925 with 1 Rev B unit = 1 Unity unit (DL-412, BASELINE).
  It covers the seated interaction view (Rev B F1) at 16:9 only; it is not a follow-camera spec (DL-423, [GD-15](#gd-15)).
- **Unknown:** **base movement speed has no source value** (GDD TBD-12: "Mức stamina và tốc độ di chuyển cuối cùng — chờ playtest").
- **Blocks:** no. **Recommendation:** treat all of these as BASELINE FOR TESTING once you approve, and pick a placeholder speed at the M1 playtest.

<a id="gd-09"></a>
### GD-09: Timer start and `PlayerFirstSit` with a seated start — **Open; kept TBD until P1-39 (DL-465, 2026-11-20)**
- **Known:** the protagonist starts seated at T1-04 (DL-206). The GDD (§12.2) and handoff (P1-39) say the Timer starts "ngay khi nhân vật chính ngồi
  xuống ghế lần đầu tiên" and "không đợi đến sau sự kiện xin ghế của Báo". Handoff P1-18 requires `PlayerFirstSit` to fire once.
  Báo no longer depends on it (DL-209).
- **Unknown:** does the Timer start at scene start (the initial seat counts as the first sit), at a later point (e.g. departure from
  Bến Thành), or at the player's first *manual* sit after standing? Does `PlayerFirstSit` still fire for the initial seat?
- **Why it matters:** it decides the Timer start, and possibly stamina regen at start.
- **Affects:** P1-15, P1-18, P1-39, P1-47, P1-50. **Blocks:** yes for P1-39.
- **Implemented as a switch (2026-11-20, P1-18; value TBD):** `SeatSetup_Day1.asset` → "initial seat counts as PlayerFirstSit" = **false**
  (status TBD). With false, `PlayerFirstSit` fires at the first manual sit; with true, at scene start. Either way it fires once per run.
  The Timer itself is not built (P1-39).

<a id="gd-12"></a>
### GD-12: Fixed Ending 2 window-view location — **Open (new)**
- **Known:** fixed scripted location; not auto-moving the player (DL-216). GDD: "Camera chuyển sang góc nhìn từ trong toa. Người chơi nhìn qua cửa sổ."
  Rev B proposes a WE point at door 2 of every car, with Toa 4 marked "chính (ĐỀ XUẤT)". It also asks GD "Cảnh nhìn cửa sổ kết thúc diễn ra ở toa nào?"
- **Unknown:** which car and point. Does the scene show the protagonist at all (Rev B draws P with their back to the camera at WE)?
  How does control return afterwards (the player stays where they were)?
- **Affects:** P1-10, P1-17, P1-38, P1-46. **Blocks:** final staging of P1-38 (a placeholder can use a configurable point).
- **Placeholder (2026-11-20, P1-10 / P1-17):** marker `MK_ENDING2_VIEW` at T4 door 2 (status TBD), used by the test scene's camera
  override check. Not a decision.

<a id="gd-14"></a>
### GD-14: Decorative opposite seat row — **Partly resolved**
- **Known:** the row is decorative, with no occupancy or interaction (DL-201). Rev B cuts away the near wall so the far wall is the "stage".
  A `Decorative` physics layer (DL-410) and a `DecorativeSeats` sorting layer drawn behind `Characters` (DL-411) now exist in the approved baseline.
- **Unknown:** the row's on-screen position and look, given that it sorts behind characters but must not hide the gameplay row.
  Non-interactivity is settled: the row is on `Decorative` and interaction raycasts include only `NPC` and `Interactable` (DL-418).
- **Greybox presentation (2026-11-20, P1-08; PROPOSED):** 12 low dark shapes below the floor line at the gameplay seats' x positions,
  sorting layer `DecorativeSeats`, no collider. Partly visible at the bottom of the frame; never covers the gameplay row.

<a id="gd-15"></a>
### GD-15: Follow-camera framing and non-16:9 aspect ratios — **Open (new, 2026-11-19), non-blocking for P1-05**
- **Known:** orthographic size 2.925 is the seated-interaction view (Rev B F1) at 16:9 (DL-423). Rev B also names F2 (camera follows P
  horizontally through the cars) and F3 (window-view ending), with no separate size given.
- **Unknown:** the follow-camera (F2) size or framing; behaviour at other aspect ratios (e.g. 16:10, ultrawide) under the
  fullscreen-window setting. Should width or height be kept?
- **Affects:** P1-16, P1-17, P1-38, P1-44. **Blocks:** not P1-05 (Main.unity can start with 2.925). To decide during the P1-16 / M1 testing.
- **Implemented (2026-11-20, P1-16; PROPOSED):** the follow camera uses the same 2.925 size (`CameraConfig`), centre y 2.2 u, and computes
  its bounds from the real aspect ratio (keeps height). Testing at other aspect ratios is still open.
- **Affects:** P1-08, P1-19 (must not be pickable). **Blocks:** no (art/staging).

<a id="gd-17"></a>
### GD-17: Station time (DL-488) vs the GDD's real-time Timer and Day End — **Partly answered (DL-519, 2026-11-29): items 1 – 2**
- **Answered (DL-519):** station time only, no real-time Timer; Day End when the train reaches Bến xe Suối Tiên. Items 3 – 4 stay open, plus: how the train always reaches the final station, the day result display, what follows the last day.
- **Situation:** the integrated slice charges **station time** for completed actions (1 station = 1 time unit, DL-488). The GDD (§2.3, §12.2)
  describes a **real-time Timer** (3 – 5 min) that runs in parallel with the journey (DL-210) and ends Day 1 at Bến xe Suối Tiên (DL-212).
- **Questions:**
  1. Does station time **replace** the real-time Timer, or do both exist (e.g. the Timer for pressure, stations for choices)?
  2. With station time only, Day 1 ends when the train reaches station 14 (Bến xe Suối Tiên). Is that the Day End trigger? (Day End, P1-41,
     is not built; the journey stops at the final station.)
  3. Should the opening departure (Bến Thành → Nhà hát Thành phố, which triggers Báo) be automatic at the start (now: the DL-474 stub after
     8 s or F5), or tied to the player's first sit (GD-09)?
  4. Should An Phú (station 7) be reachable within a normal playthrough? Today only charged actions move the train (Báo refusal, Quân refusal,
     the girl's seat change, a confirmed seat change, Khánh's "Có dịp gì quan trọng sao?"), so the endings at An Phú (P1-36 – P1-38) may
     never come.
- **Affects:** P1-36, P1-39 – P1-41, P1-46, P1-50; GD-06, GD-09. **Blocks:** Day End and the An Phú endings; not the slice itself.

---

## 3. Story and content decisions

<a id="st-01"></a>
### ST-01: What sets `D1_KHANH_CONNECTED` — **Partly resolved → DL-215**
- **Decided:** `D1_KHANH_CONNECTED` is the intended flag for the Ending 1 connection condition.
- **Known context (not a decision):** GDD §8.8 lists four conditions before "Tôi nghĩ anh nên biết một chuyện..." (proposal plan;
  "biết bạn gái đang ở toa khác"; study abroad; breakup intent). GDD §9.1 uses "Tìm thấy bạn gái" and "Thông báo cho Khánh".
  GDD §8.9 has a confirmation dialogue ("…bạn trai của cậu có phải tên là Khánh không?") that only appears if the player already knows Khánh's An Phú 3 p.m. appointment.
- **Unknown:**
  1. Which event or choice sets `D1_KHANH_CONNECTED`?
  2. Does it replace only the "knows the girlfriend is in another car" condition, or represent the whole connection step?
- **Affects:** P1-26, P1-34, P1-35, P1-36, P1-49. **Blocks:** yes for P1-35. No trigger will be invented.
- **Implemented as a proposal (2026-11-21, P1-34 / P1-35 data; PROPOSED, not decided):** `D1_KHANH_CONNECTED` is set when the player asks
  the girlfriend "Bạn đang đợi ai à?" while already knowing Khánh's An Phú 3 p.m. appointment (`D1_KHANH_MEETING_INFO`), i.e. the GDD §8.9
  confirmation exchange ("…bạn trai của cậu có phải tên là Khánh không?"). It stands for "biết bạn gái đang ở toa khác" (item 2: only that
  condition). Khánh's "Tôi nghĩ anh nên biết một chuyện..." appears when `D1_KHANH_PROPOSAL_INFO && D1_KHANH_CONNECTED && D1_GF_STUDY_ABROAD
  && D1_GF_BREAKUP_INTENT` and no ending choice was made yet. Data only (`Data/Dialogue/D1_KHANH*.json`); change it there if you decide
  otherwise. **Your call.**

<a id="st-09"></a>
### ST-09: Story-content gaps found while implementing P1-33 – P1-35 — **Open (new, 2026-11-21)**
1. **Opening lines.** The GDD gives Khánh's and the girlfriend's first choices with no line before them; the dialogue format needs one, so
   both files open with a neutral "…" line (PROPOSED placeholder). Replace with approved text if wanted.
2. **Thought order in the girlfriend's confirmation.** GDD §8.9 shows the thought "Khoan đã, lại là ga An Phú lúc 3 giờ ư?" before the
   confirmation lines; the runner only shows thoughts after a dialogue ends (DL-473), so it appears after the exchange. Mid-dialogue thoughts
   would need a runner change (DL-451 item 3).
3. **Ending 1 Merit timing.** +3 (`D1_MERIT_KHANH_ENDING_1`) is awarded as a choice effect of "Hãy cầu hôn cô ấy đi" (GDD §8.8 "Kết quả:
   Kích hoạt Ending 1. Cộng 3 Công đức"), like Ending 2 (DL-214). Confirm.
4. **Ending scenes not built:** Ending 1 staging (P1-37: Khánh runs to the girlfriend's car, the §9.1 proposal dialogue) and Ending 2 at An
   Phú (P1-38) need the ending trigger logic (P1-36, ST-06), the An Phú arrival (P1-40, [GD-06](#gd-06)) and the window view
   ([GD-12](#gd-12)). Choosing an ending currently sets its flag and Merit only.
5. **Investigate for Khánh** ("Bó hoa", no clue, GDD §8.8 / §10.2) has no entry point: his dialogue has no Investigate option and the
   "Interaction Menu" of GDD §10.1 does not exist. Not built.
6. **Days 2 and 3** do not exist in any source (the GDD covers Day 1; Prototype 1 is Day 1 only). Nothing was invented.
- **Affects:** P1-34 – P1-38, P1-48, P1-49. **Blocks:** no (items 4 – 6 are outside what can be built without decisions).

<a id="st-10"></a>
### ST-10: Integrated slice proposals awaiting approval (Quân, the girl, station costs) — **Open (new, 2026-11-21)**
Built and testable in `BaoEvent_Test` (DL-488 – DL-493). Each item is a PROPOSED choice made where the sources are silent:
1. **Quân's trigger:** arrival at station 2 (Ba Son), the station after Báo's, once Báo's event is Done (GDD only says "xuất hiện tiếp
   theo"). If the player reaches station 2 before Báo's event finished, Quân waits for it.
2. **After refusing Quân:** he steps aside to a standing point beside seat T1-09 in car 1 and stays (GDD §8.2 says only "Quân không nhận
   ghế"). The confrontation needs him somewhere; as a cameo he stands at the same point.
3. **Station costs not stated by you:** Expose = 1, Quân's refusal = 1, the girl's seat change plus confrontation = 1 (all configurable in
   `EventConfig`; 0 disables a charge). Alternatives: Expose free; Quân's refusal free; the girl's event free.
4. **The girl's seat change:** she moves to the free seat beside Quân (T1-09; else the nearest free seat; else she stands beside him), her
   old seat becomes Free. Her Investigate option appears only after Quân's photos were found. The kiss animation is not built.
   *→ Superseded by DL-494 (user): T1-09 only, no fallback; a taken T1-09 makes the event fail cleanly (ST-11 item 6).*
5. **"Có chuyện gì vậy?"** is not in the GDD or the data; the cost was put on Khánh's **"Có dịp gì quan trọng sao?"** (A2). Note that choice
   B "Sao anh lại đem hoa lên tàu vậy" reaches the same information for free. Should B cost a station too, or did you mean another line?
6. **Seat-change confirmation scope:** asked after giving the seat to Báo **or Quân**, and for every later sit, not only the first.
7. **Frozen documentation:** SHARED_INTERFACES §7 ("only approved flag IDs: DL-114 plus `D1_KHANH_CONNECTED`") and §8 (three award IDs) still
   describe the old sets. The code follows DL-489. Updating that frozen text needs your approval (documentation only; no interface member
   changes). Also confirm the new ID strings `NPC_QUAN`, `D1_MERIT_QUAN_SEAT_GIVEN`, `D1_MERIT_GIRL_WARNED`, `SPEND_STATIONS`,
   `QUAN_GIVE_SEAT`, `QUAN_STEP_ASIDE`, `GIRL_CONFRONT_QUAN`.
8. **Effects of an aborted choice:** as for Báo, a choice's SetFlag / Merit effects apply at once, while its commands are discarded on abort
   (DL-473 / DL-476). Aborting right after the warning choice leaves `D1_GIRL_WARNED` and +3 set without the seat change. Only an abort
   (not normal play) can cause this.
- **Affects:** story data, P1-33 – P1-35, P1-48. **Blocks:** no (all values and texts are data or config).

<a id="st-11"></a>
### ST-11: After the Play Mode feedback (daily Investigate budget, the girl's seat, new spots) — **Open (new, 2026-11-21)**
Built and tested (DL-494 – DL-497). Questions for you:
1. **Frozen text (needs approval, documentation only):** SHARED_INTERFACES v1.4 §12 and the comments in `IInvestigateSession.cs` /
   `SpotResult.cs` still describe the old rule. They say attempts are counted per NPC, a clue never uses an attempt and is never blocked,
   `ConsumedAttempt` is false for clues, and `RemainingAttempts` is -1 while inactive. The code now follows DL-495 with **no member change**;
   only those comments and the §12 text need updating. May I update them?
2. **The story can be locked by spending the budget.** At 0 the clue is blocked too, so a player who uses the 3 investigations on neutral
   spots (or on Báo's watch) cannot find Quân's photos or confirm the girl's identity that day. The minimal path for the Quân / girl story
   is exactly 3 (Quân's pocket + the girl's clip; Báo's watch is optional). Intended? Alternatives: let the clue spots stay investigable at 0,
   or raise the budget.
3. **Day transition:** only `StorySystemsHost.BeginNewDay()` (F9 in the test scene) resets the budget; no Day End / Day 2 exists. Spot
   states (already Investigated) are **not** reset by a new day. Correct?
4. **Text proposals:** the student ID card's info and thought (DL-496), the counter labels "Lượt điều tra còn lại hôm nay: {0}" / "Đã hết
   lượt điều tra hôm nay", and the pause beat carried by Quân ("...") in the confrontation (DL-497).
5. ~~**The girl's Investigate option** only after Quân's photos.~~ **Resolved (user, 2026-11-21) → DL-498:** available from the start.
   *Follow-up (minor, user said the order will be made seamless later):* the clip's thought ("…giống hệt chi tiết trong mấy tấm ảnh mình
   vừa xem") assumes the photos were seen. Examined first, it still sets `D1_QUAN_IDENTITY_CONFIRMED` with that text. Options later: a
   different thought before the photos, or let the clip only count after the photos.
6. **If T1-09 is taken** (for example the player sat there after refusing Quân), the warning has been given (+3, `D1_GIRL_WARNED`) but the
   seat change fails and there is no confrontation and no retry. Alternatives: keep T1-09 reserved for her once Quân stands there, or
   retry when it becomes free.
- **Affects:** P1-30 – P1-32, story data, P1-48. **Blocks:** no.

<a id="st-03"></a>
### ST-03: Khánh and girlfriend after An Phú — **Open**
- **Known:** TBD in handoff (P1-36, P1-38) and not covered in the GDD.
- **Affects:** P1-37, P1-38, P1-46. **Blocks:** no (leave staging neutral).

<a id="st-04"></a>
### ST-04: Ánh Dương position (optional task) — **Partly resolved by source proposal**
- **Known:** Rev B proposes T2-12 (alternatives T3-11, T4-03); GDD TBD-06 "Tech lead đề xuất". Not approved.
- **Affects:** P1-11 only (optional).

<a id="st-05"></a>
### ST-05: Specific reward for reaching 7 Merit — **Open, non-blocking**
TBD in all sources (GDD TBD-09 refers to an older GDD, [SRC-04](#src-04)). P1 shows eligibility only.

<a id="st-06"></a>
### ST-06: Edge cases of the Ending 2 Merit timing — **Open (new)**
- **Decided:** +1 is awarded when "Thôi, đừng buồn" is chosen, even if the Ending 2 scene never plays (DL-214).
- **Unknown / implications to confirm:**
  1. Ending 2 can also play **without** that choice (one side discovered, no connection made; DL-123, GDD END-03/04). Does that path award +1 when the scene plays, or 0? (GDD §11.2 lists "Khánh – Ending 2 – +1" without a timing; MER-08 "Ending 2 → +1".)
  2. If the choice is made but An Phú is never reached before Day End (depends on GD-06), the player keeps +1 per DL-214. Confirm this is intended.
  3. After choosing "Thôi, đừng buồn", can Ending 1 still be triggered later (e.g. by talking to Khánh again)? If so, the "never both" rule (DL-118) interacts with an already-awarded +1.
  4. Award ID strings are not defined by any source ([SHARED_INTERFACES §8](../Technical/SHARED_INTERFACES.md#8-merit-award-ids)).
     → *Resolved, DL-444 (user decision, 2026-11-20). Items 1 – 3 stay open.*
- **Affects:** P1-27, P1-35, P1-36, P1-41, P1-49. **Blocks:** P1-36 acceptance tests for these cases.

<a id="st-07"></a>
### ST-07: Proposal-plan knowledge vs `D1_KHANH_PROPOSAL_INFO` — **Open (new)**
- **Known:** Khánh says "Tôi đang chuẩn bị cầu hôn bạn gái…" in Option B (and via A2). But `D1_KHANH_PROPOSAL_INFO` is set only after the "Thời gian..." option (GDD §8.8, handoff P1-34).
  "Biết kế hoạch cầu hôn" is a condition for Khánh's side being discovered and for the connection.
- **Unknown:** should hearing the Option B line already count as knowing the plan (which would mean another flag set point), or does only "Thời gian..." count?
- **Affects:** P1-34, P1-35, P1-36. **Blocks:** no. The current rule follows the source literally.

<a id="st-08"></a>
### ST-08: Khánh's dismissive branch — **Open (new, low priority)**
- **Known:** GDD §8.8 A1 "Tôi không quan tâm" → "Kết thúc, không thu thập thêm thông tin."
- **Unknown:** does this end the conversation only, or close Khánh's story for the rest of Day 1?
- **Affects:** P1-34, P1-49.

### ST-12: Remaining Day 1 NPCs: details chosen by Claude (DL-501) — **Open (PROPOSED, 2026-11-22)**

All reversible; each is data or a constant.
1. Worker trigger: station index 4 (Tân Cảng), after Báo and Quân are Done (GDD: "thời điểm chính xác TBD").
2. Player standing at the trigger: the worker appears as a cameo beside seat T2-03 (car 2) and the event ends (GDD §6.2 does not name his car).
3. The worker stops beside the player like Báo (same offset); his refusal costs the same station time as Báo's; giving the seat costs none.
4. "Không": he walks to the car connector and leaves (the GDD only says he does not take the seat).
5. New IDs: `NPC_WORKER`, `NPC_ANH_DUONG`, `D1_CHUONG_BADGE_FOUND` (unlocks "Mã LC-07…"), `WORKER_GIVE_SEAT`, `WORKER_LEAVE`, `D1_MERIT_WORKER_SEAT_GIVEN`, `D1_MERIT_WORKER_REFUSED`; files `D1_CHUONG`, `D1_WORKER_INTRO`, `D1_WORKER_REQUEST`, spots `CHUONG`, `WORKER`, `KHANH`, `KHANH_GIRLFRIEND`.
6. Written by Claude (no GDD text): Chương's "Công việc?" answer; non-clue spots for Khánh and the girlfriend; the girlfriend's "Khoan đã…" is now a line inside the exchange (was a thought after it); her answer to "Bạn đã nói chuyện này…" is new (the GDD repeated her previous line).
7. Ánh Dương stands in car 3, 4 units left of Khánh (GDD: position awaits layout). Tân's lines show in turn while the player is within 6 units.
- **Affects:** `Data/Dialogue`, `Data/Investigate`, `WorkerEventFlow`, `BaoEvent_Test`.

<a id="st-13"></a>
### ST-13: Overheard confrontation and full carriage: details chosen by Claude (DL-502) — **Open (PROPOSED, 2026-11-22)**

1. Thought after she sits: "Mình cũng tò mò không biết cô ấy sẽ xử lý tên kia thế nào. Lại gần nghe thử xem." (`GirlSeatChangeFlow.ListenThought`).
2. Passengers: greyed copies of the girl's sprite, not clickable, IDs `NPC_CROWD_<seat>`; all free seats of the girl's carriage (T1), including the player's old seat.
3. ~~Worker meets a standing player at station 4~~ **Answered by DL-503 (user, 2026-11-22):** the worker has no fixed station and comes only while the player is seated (no cameo).
4. The station cost of the girl's event is still charged once, after the overheard talk.
- **Affects:** `GirlSeatChangeFlow`, `StorySystemsHost`, `WorkerEventFlow` timing.

---

### ST-14: Repeat flirt, temporary HUD, stamina numbers: details chosen by Claude (DL-504) — **Open (PROPOSED, 2026-11-22)**

1. Repeat-flirt thought wording (node `flirt_again_think`) and the flag ID `D1_GF_FLIRT_REJECTED`.
2. HUD: top-right corner (top-left is used by the test scenes' debug text), bar 190 × 12, text 22 px, popup 1.6 s; hidden in Focus View and Ending, shown in Dialogue and Cutscene.
3. ~~Stamina numbers~~ **Obsolete: stamina removed (DL-505).** The HUD now shows only Merit.
- **Affects:** dialogue data, `HudView`.

---

### ST-15: Feedback round details chosen by Claude (DL-505) — **Open (PROPOSED, 2026-11-23)**

1. **Talk time:** a "topic" = a choice that leads back to a choice list; farewells and Investigate don't count; counted per conversation
   (restarts after Investigate); event dialogues, the three seat-request dialogues and a conversation that already paid
   (`SPEND_STATIONS`, Khánh's "Có dịp gì quan trọng sao?") are not charged. Threshold 2 / cost 1 are constants in `TalkTimeRule`.
2. **Full cars:** background passengers added on T1-02, T1-09, T2-06, T3-06, T4-11 (one free seat left in cars 2–4: T2-04, T3-04, T4-03).
   Quân becomes a cameo (rather than waiting) if car 1 has a free seat at his check.
3. **Nhi** stands 0.8 left of Quân (`EventConfig._girlStandOffsetX`). Her name is shown from the first line (before she introduces herself).
4. **Pronouns:** Báo's own lines now use anh/em ("Anh hỏi thử thôi", "anh cũng hồi phục… Cảm ơn em"); the player's choice
   "Không, tôi cũng mệt mà." is unchanged. Chương: greeting / menu / first leave line changed from anh/em to chú/con.
   The first thought keeps your wording "Có vẻ anh ấy là nhân viên…" — should it be "chú ấy"?
5. **Investigate icon:** placeholder magnifier drawn in code, 88 px, above the box's right edge (`DialogueBoxView` fields).
6. **Voice acting** (Chương with a Western-region accent, Nhi): needs recorded audio; no audio playback for dialogue exists yet.
- **Affects:** `TalkTimeRule`, `SeatSetup_Day1.asset`, `EventConfig`, dialogue data, `DialogueBoxView`.

---

### ST-16: Day 2 follow-up tasks (DL-510) — **Open (new, 2026-11-25)**

The Day 2 NPCs exist only as placeholders. Still to do or decide (user will write the flows and dialogue):
1. Do the Day 1 NPCs appear on Day 2? (Their visibility is unchanged for now; the Day 1 *events* do not start on Day 2.)
2. Day 2 seat layout / carriage (`SeatSetup_Day2`) and where the Day 2 NPCs stand (placeholder x 30 – 45).
3. Investigate spots: Nguyên (box label, watch → exposure choice), Chú Trần (notebook), Khang's badge.
4. Seat requests: Nguyên, Khang, Chú Bảy (refuses, gets off soon), Cô Lan; Khang's exposure choice via `D1_CHUONG_LC_KNOWLEDGE`
   (refusing from suspicion costs no Merit); Chú Bảy's water-jug help (extra Công quả).
5. Anh Hưng's hand mini-game (+30 s play time today and the next day, a watch, an Achievement): needs the Timer (P1-39 – P1-41)
   and an Achievement system (none exists).
6. Voice/final text, Cô Hạnh and Chú Trần story beats, Day 2 Merit values.
- **Affects:** Day 2 content, P1-39 – P1-41.


---

### ST-17: Day 3 follow-up tasks (DL-511) — **Open (new, 2026-11-25)**

Day 3 NPCs exist as placeholders; stories "Xuân – Bi – Dũng" (Phase C) and "Móc túi" (Phase D) follow. PROPOSED values, all configurable:
1. Final dialogue text (user rewrites the `[PLACEHOLDER]` lines).
2. Tân's testimony line (not shown on day 3); Thiên Ân referral threshold 3 (BASELINE FOR TESTING); Merit: accusation +2 (wrong/early 0), helping Ân +1, convincing Dũng +2.
3. Day 3 seat layout (`SeatSetup_Day3`) and NPC positions (placeholder x 30 – 45); how Gia Huy "comes from another car".
4. Gia Huy's seat request = trap (giving the seat lets him near a new target); exact consequences TBD with the user.
5. Day Merit is computed in the host (snapshot at day start), not in `IMeritLedger`.
- **Affects:** Day 3 content.

<a id="st-19"></a>
### ST-19: Day 2 story follow-up (DL-517) — **Open (new, 2026-11-28)**

PROPOSED (Claude), please confirm or change:
1. All Day 2 dialogue text (Cô Hạnh, Nguyên, Chú Bảy, Cô Lan, Khang, the milk tea girl, Chú Trần, Anh Hưng) and the "Ngày N" screen text.
2. Merit: Hạnh +2 / −1, Nguyên +1 / 0 (he is a fake charity collector), Chú Bảy help +2 (costs 1 station), Lan +2 / −1, Khang exposed +2. Refusing costs 1 station (as Báo).
3. Positions: Khang + the girl in car 2 (x 45 / 46.4), Anh Hưng car 3 (x 90), Chú Trần car 4 (x 115); Day 2 seating = Day 1 with the day 1 story NPCs replaced by background passengers.
4. Not built yet: Investigate spots (Nguyên's box / watch, Chú Trần's notebook; Khang's badge and Cô Hạnh's bag done in DL-526) and the "Investigate" menu entry for Day 2; Nguyên's exposure; the Day 3 event that sets `D3_ANH_DUONG_NOTEBOOK_PICKED` (and the guard hand-over); day 4 content.
5. Anh Hưng: +30 s today and next day needs the Timer (P1-39 – P1-41); the Achievement is only a thought line (no Achievement system). Clock: tolerance ±2 min, six possible times.
6. Does the Day 1 photo girl / Chương etc. ever return on later days with another look/role (user: "có thể có người cũ")?
7. DL-518: Khang scene range 2.5 units; Hoa Mai's crying thought "Cô ấy cứ khóc mãi, chẳng nói được gì."; adjusted exposing lines ("Nhân viên metro ở đây ai cũng có mã LC hết. Anh cho em xem thẻ nhân viên được không?", "mã của tôi là BL... bộ phận... lưu động!") and Hoa Mai's thanks ("Suýt nữa em bị phạt oan rồi."); after the milk tea talk without the LC knowledge only "Thôi, em không xen vào." is offered; rules sign: greybox yellow "NỘI QUY" board, 0.55 × 0.8, left of the first door in every car; Cô Hạnh's second thought was shortened too ("Hóa ra là hộp cơm... Mình đoán sai rồi."), confirm.
8. DL-520 – DL-522 clock repair (all code constants): gear levels (`GearPuzzle.CreateLevel`, solver-made, one working set each: level 1 = one output, 5 empty shafts, 5 gears; levels 2 / 3 = minute + hour wheel needing opposite directions, 6 / 8 empty shafts, 6 / 7 gears); sizes 45 / 60 / 75 / 90; mesh tolerance 0.5; solved after 1.5 s engaged; "Gỡ hết" button. Gears (DL-524): only levels 1 – 2 are played. Oiling (`OilPuzzle.CreateDefault`, DL-523 / DL-524): 5 holes, 2 fixed (bands 3–4, 5–6) and 3 on a meshed wheel train (bands 2–3, 4–5, 3–4; big wheel 36°/s), tube gauges, spout target ring, train jolt every 3.5 – 6.5 s (0.7 s, ±45), sneeze spray / cuckoo jokes, first drop after 0.35 s then faster (0.38 s → 0.14 s), catch radius 32, done after 0.6 s without a drop, spill = wiped empty for 1.4 s; squeak every 1.7 s. Stage 3 kept (user: a bit easy; harder options: 45 s, exact minute, or a second time to set). A lost or abandoned run resumes at the stage / gear level reached (until the scene reloads); a win restarts from gear level 1. The dialogue still says "Anh sửa xong cái đồng hồ rồi" / "Hai cây kim nó dính nhau" (kept; reword?). DL-524: stage 3 exact minute, no dial numbers (with 60 s, maybe too hard? test). DL-525: skewed hands (1/3, −2×), hour hand ±6°, intro text "Hai kim bị lệch, kéo kim này kim kia cũng chạy theo. Chỉnh cả hai về đúng chỗ."; plain alternating needs ≈ 12 (max 15) drags, so 60 s may be tight (raise `HandsTimeLimitSeconds` or the tolerance if playtests fail). DL-523: 4 screws (1.2 s each) to open the back cover (only from gear level 1), the flip before stage 3, stamp words, 88 % dark layer. Texts, synthesised sounds, greybox look.
9. DL-526: worker seated delay 15 s; Chú Trần's "Hỏi chuyện" lines (Claude's text: the IT quarrel, two days without daring to visit, the protagonist encourages him); Khang badge thought "Thẻ nhân viên ghi mã BL-10."; Cô Hạnh spot thoughts ("Khẩu trang kín mít.", "Áo chống nắng trùm kín người.", "Túi bọc kỹ, còn hơi ấm."), intro thought "Cô này che kín mít, ôm khư khư túi đồ.", second thought "Hóa ra là cơm nhà."; Anh Hưng's first menu box "(Anh ấy đang chăm chú vặn một chiếc đồng hồ cũ.)" with "Em bận rồi anh ơi." kept as the leave choice; Chú Trần's first box "Hửm? Con gọi chú hả?"; spot regions; the code-drawn notebook (replace with real art later). Day 2 seat requests (Nguyên, Chú Bảy, Cô Lan) still wait for a later station, like the old worker rule: apply the same delay there?
10. User 2026-12-11: Anh Hưng and Chú Trần sit on day 2. Seats PROPOSED: Anh Hưng T3-09 (x 104.85), Chú Trần T4-05 (x 133.55), each replacing a background passenger in `SeatSetup_Day2` (free seats unchanged). No sit art yet: they stand at the seat until `NPC_ANH_HUNG_Sit` / `NPC_CHU_TRAN_Sit` exist (then add `NpcSeatPose`).
11. DL-574: clock hands only, ratios 0.45 and 1.6×, both hands the same way tolerance ±1 minute / hour hand ±8° (naive alternating ≈ 17 drags in 40 s; may be too hard, tune `ClockRepairSettings` after playing).
- **Affects:** Day 2 / 3 / 4 content, P1-39 – P1-41.

### ST-22: Opening "Hệ thống Tích Đức" scene (DL-530) — **Open (new, 2026-12-05)**

PROPOSED (Claude), please confirm or change after playing it:
1. Text in `OpeningSystemFlow.DefaultScript()` (approved draft) plus the UI words "[ HỆ THỐNG TÍCH ĐỨC ]", "Nhấn chuột để tiếp tục", "Bỏ qua  >>", the floating "Ting!" words.
2. Look (code-drawn greybox): dark-navy window with a cyan border and glow, "!" badge, opens with a flicker / jitter and the screen dimmed 45 %; protagonist thoughts in a dark bar at the bottom.
3. Sounds synthesised in `UI/SystemSounds` (ting, error-like chord, glitch, typing ticks, activation chirp, close); replace with real audio later.
4. Timings (`SystemWindowView` constants): 1 s quiet before the first ting, two tings 0.45 s apart, typing 38 characters/s, activation bar 1.5 s with a short stall.
5. Later: what the reward and the punishment are and the end-of-day system result window (ST-05, GD-17).
- **Affects:** the start of Day 1. **Blocks:** nothing.

### ST-25: Train sound and sway (DL-560), system mascot (DL-561) — **Open (new, 2026-12-10)**
PROPOSED values, in code constants: fade 2.5 s (`StorySystemsHost.IntroFadeSeconds`); music volume 0.6 at start (no fade-in) → 0.15, rumble 0.3 running / 0.08 stopped
(`TrainAmbience`); sway 0.006 u vibration, 0.05 u jolt every 6 – 12 s (`TrainCameraShake`; full table: [TRAIN_SHAKE_VALUES.md](TRAIN_SHAKE_VALUES.md)). Open: which music file (user downloads one to
`_Project/Audio/Resources/TrainMusic.mp3`); a volume setting / mute; whether minigame screens should hush the music. Mascot (DL-561): real art, name, does it speak / react, size 190 px at the window's right.

<a id="st-29"></a>
### ST-29: Investigate video screen values (DL-579, DL-583) — **Open (new, 2026-12-11)**
PROPOSED, please confirm or change after a Play Mode look:
- **Detail card:** 396 ref px; top margin 132 (under the clue lines), 24 from the other edges; cone line 13 px; dot 10 + 3 px ring; cone fill cream at 13 %.
- **Clue lines:** gap 22 (user asked for more than 8); background 50 %.
- **Opacity:** side cards and mascot bubble 70 % (`FocusView._sideBackgroundAlpha` and `MascotGuideView.BackgroundAlpha`, keep them equal).
- **DL-579 wording and layout:** still PROPOSED.
- **Also check:**
  - The clue lines stack from the top while the card's top margin is fixed. With many lines, the card (hidden lines) and the list could collide on screen height.
  - A long list may reach the bottom of the screen.
- **Affects:** every NPC's Investigate screen (the Báo reference, DL-577). **Blocks:** nothing.

### ST-27: Late boarding and "Bỏ qua ngày" (DL-569) — **Open (new, 2026-12-11)**
PROPOSED, please confirm or change: prompt "Bỏ qua ngày này?" / "Ngày sẽ kết thúc ngay và chuyển sang bảng tổng kết." / "Bỏ qua" · "Không"; button = outlined pill 240 × 58 ref px at the old "Bỏ qua" spot; day 1 boarding only after the worker (none if he never comes); new passengers use the 3 crowd sprites until their own art exists.
- **Affects:** every day after the seat requests; all days (skip). **Blocks:** nothing.

<a id="st-30"></a>
### ST-32: Day 3 flow (DL-623) — **Open (new, 2026-12-13)**
PROPOSED, please confirm or change after playing: the day 3 opening lines (Claude's, "dùng tạm"); Thiên Ân's walking range x 96–114 in car 3; Ánh Dương gets off at the second-to-last station and her sketchbook (brown greybox, 0.55 × 0.18 u) is gone at the next station; the notebook lines and "Nhặt giữ lại" / "Để đó..."; the end-screen hint for day 4. Still open from `DAY3_FLOW_REVIEW.md`: the wallet lock after "Chúc may mắn", Tân's sudden "ĐÚNG RỒI!!", Thiên Bảo's tattoo, Anh Dũng's position, Investigate budget. Day-end rewards are built by a teammate.
- **Affects:** Day 3 content. **Blocks:** nothing.

### ST-31: Day 2 plan (DL-601) — **Open (new, 2026-12-13)**
PROPOSED, please confirm or change after playing: Claude's lines (Khang's rounds, Hoa Mai's reactions, Nguyên's poverty line, excuses and exposure, his seated pitch, the "+1 ga" window); greeting tiers ≥ 7 / 1 – 6 / ≤ 0 (user wrote "> 7" and "< 0"); the hold also stops the seated clock once (not the dev panel); Nguyên's Investigate regions (watch, box) measured from his sprite, not checked on screen; day 3 has no greeting yet. Still to design with the user: a thought at Ánh Dương after Chú Trần. **DL-610 (Cô Hạnh catch game, built):** stand-spot rule (door area out of view + 1.5 u, clear 1.2 u); spill 3 s after she stops; hearing range 24 u (in view = seen, beyond = nothing) and the "seen" thought; game 20 s, 14 of her things, win ≥ 11, 10 litter from 5 s, 3 mice (dash every 0.5 – 1.3 s), 3 hearts, unannounced jolts every 1.4 – 2.6 s, fall speed 4.2 → 7.6 u/s, bag half width 0.95 (`HanhCatchGame` constants); the slipper instead of a cockroach; "Thôi, cô tự dọn nhé" costs nothing extra; Claude's other lines in `D2_HANH_SPILL.json`; synthesised clatter; greybox mess and game screen. DL-602: Hoa Mai's seat search range 18 u (she takes T2-04, the only free seat in car 2), the retry line "Sao rồi em, muốn thử lại cái đồng hồ không?"; the user edits Nguyên's lines (`DAY2_NGUYEN_DIALOGUE.md`); Chú Bảy removed without replacement (DL-603).
- **Affects:** Day 2 content, day 3 station count. **Blocks:** nothing.

### ST-30: Khánh's proposal scene and photo Merit (DL-592) — **Open (new, 2026-12-12)**
PROPOSED, please confirm or change after playing: photo Merit **+1** (`MeritConfig.asset`); positions from the girlfriend: Khánh stops 0.9 u in front of her, the player 6.2 u away (edge of the view), both appear 9 u away, camera 2.3 u toward them (`KhanhProposalFlow` constants); kneel = Khánh's body squashed to 70 % height until kneel art exists (no separate "takes out the flowers" pose: his sprite already holds them); the closing thought and the after-scene click thought (Claude's text, approved in the table); Khánh's seat stays free afterwards and the player loses their seat (they were moved). Not decided: after the train passes Đại học Quốc gia without an ending, does "Tôi nghĩ anh nên biết..." still appear? Ending 2's window view is still not built.
- **Affects:** Day 1 Khánh story, photo game. **Blocks:** nothing.

### ST-28: Free time between seat requests, instant station charges (DL-580) — **Open (new, 2026-12-12)**
PROPOSED, please confirm or change after playing: pause 20 s (user: 15–20 s; `EventConfig.SeatRequestGapSeconds`); it counts while standing too, so a player who stands through it gets the next request as soon as they sit again; Chị Xuân's 10 s seated fallback runs during the pause. A talk can now cost twice: the 2nd topic charges at once, and a `SPEND_STATIONS` choice picked after it charges again (before, such a choice anywhere in the talk replaced the topic charge; now only when picked before the 2nd topic).
- **Affects:** day 1–3 seat requests, talk costs. **Blocks:** nothing.

### ST-26: WASD and the controls line (DL-566), seat click (DL-565) — **Open (new, 2026-12-10)**
PROPOSED, please confirm or change: W = one press stands up (no hold); S sits on the nearest free seat in reach without the plain prompt
(only the station-cost prompt); the controls line at the bottom-left (48, 112 ref px), white at 32 %, text 42 / keys 56 ref px, shown on every day whenever input is free;
code-drawn keycap and mouse icons until real art; Quicksand Bold only on this line (other UI keeps Nunito); plain seat-click prompt with an empty body line and the button "Ngồi xuống"; arrive tolerance 0.04 u.
- **Affects:** Day 1 start, all seat changes. **Blocks:** nothing.

### ST-24: Investigate unlock window (DL-557) — **Open (new, 2026-12-10)**

PROPOSED (Claude), please confirm or change:
1. The window opens with the same error sound and glitch as the opening scene (DL-530); the "Bỏ qua" button also unlocks the skill.
2. The unlock is not stored as a story flag: day 2+ is always unlocked, and on day 1 it is unlocked once Báo's event is over even if the window never played (e.g. his event failed).
3. DL-558 hint: yellow pulsing ring + "Bấm vào đây / để Investigate" on a dark plate above the icon; it stays on every Investigate icon
   until the first Investigate (also on other NPCs if the player skips it at Báo); placeholder look until real art.
4. DL-559 guide window: shown only on day 1 (not again after a day change); its 2 pages of wording.
- **Affects:** Day 1 start, Báo's scene. **Blocks:** nothing.

### ST-23: 9-station day and Day End (DL-534) — **Open (new, 2026-12-09)**

PROPOSED (Claude), please confirm or change:
1. 1.5 s of free play at the final station before the summary (`DayEndFlow.DelaySeconds`).
2. End screen after the last day: "Kết thúc hành trình", no subtitle, stays black (the real ending is not built).
3. Day screen subtitle "Tuyến Metro số 1 · Thảo Điền → Suối Tiên".
4. Time still passes only on player actions (DL-488), so a player who does nothing never reaches the final station (DL-519, open).
- **Affects:** day flow.

### ST-21: Day 3 dialogues from the draw.io design (DL-528) — **Open (new, 2026-12-05)**

Choices Claude made where the diagram was unclear (PROPOSED), please confirm or change:
1. **Missing arrows** (boxes side by side, no arrow) read left to right: Huy "Hỏi thăm" → "Bạn bị sao vậy" → …; Ân "Khi nào" → …; Xuân "Không để tâm" → "..."; Bi "Nay ba có đi không?" → ….
2. **Gia Huy:** before "Hỏi thăm" only "Hỏi thăm" (+ Investigate) is offered; after the bandage question only "Nhường ghế" / "Từ chối" (arrows), so the tattoo question is gone. "Hình xăm..." ends as a refusal (he leaves, −1). After "Từ chối" the glare is a placeholder picture on a "..." line (`GIA_HUY_GLARE`). Once seated, clicking him shows "...". Giving him the seat gives no Merit.
3. **Thiên Bảo** always opens with the thought "Người gì mà ăn mặc kín mít thế" (the diagram shows it only before Thiên Ân). "Cái ví đó !?" needs Thiên Ân's talk AND the wallet investigated. The running away (draw.io note) is not animated; Tân and Chú Chương are speakers only. Tân's lines corrected by the user (2026-12-05): "Tôi, tôi có thấy anh ta…", "Ai đó đã…".
4. **Chú Chương:** "Chú LC-07!!" when `D1_CHUONG_LC_KNOWLEDGE` OR `D1_CHUONG_BADGE_FOUND`; Bảo (and an exposed Huy) disappear right after.
5. **Thiên Ân:** "Trả ví" is offered when he is clicked again (the wallet can only be found after his talk). Later clicks: the sad thought; after the wallet "Mình cảm ơn.". His walking between cars (draw.io note) is not built.
6. **Chị Xuân / Bé Bi:** one shared talk, both clickable after the seat; Investigate (ring, Bi's drawing, bag) on Chị Xuân; "Không để tâm" makes both leave like a Day 2 refusal. If "Nay ba có đi không?" is picked before "Mặt trời?", the badge meaning is lost for the day, so Anh Dũng's magic stays locked (red note "Cho thêm option hỏi riêng về cái mặt trời đi rồi hãy hỏi" read as already done by "Mặt trời?").
7. **Talk time:** `D3_GIA_HUY` / `D3_CHI_XUAN` are excluded like the Day 2 request dialogues. Seat requests still need the player seated in a full car (after giving Huy the seat, Xuân comes only if the player sits in a full car again).
8. **Pictures** are code-drawn greybox cards: `GIA_HUY_TATTOO`, `BAO_WALLET`, `BI_DRAWING`, `GIA_HUY_GLARE`; art missing (`DUNG_SUN_BADGE` removed from `ANH_DUNG.json` by the user 2026-12-14: the badge close-up video replaces it) (also the "half-hidden" tattoo looks of the draw.io notes).
9. **Merit values** (applied, user): Huy exposed +1, tattoo −1, Xuân seat +2, ignored −1, Bảo confronted +2, wallet returned +2, Dũng +2. ST-17 items on the Thiên Ân threshold, Tân and Gia Huy's arrival are superseded by DL-528.
10. **[Update 2026-12-05, user]** Tân now sits beside Thiên Bảo as a day 3 greybox (`NPC_D3_TAN`, x 38.4, not clickable) after Bảo's "..." Bảo runs toward the nearest car connector and Chú Chương's greybox (`NPC_D3_CHUONG`) comes from the next car and blocks him, says his two lines, then leads Bảo out; Tân stays (user; supersedes "speakers only" in 3 and "disappear right after" in 4). Bảo "runs" at walking speed (one NPC speed). Thiên Ân walks back and forth (user): range x 24 – 50 (right part of car 1 to the middle of car 2), 2 s pause at each end, stands still outside Gameplay. PROPOSED: escape direction, meeting point, the range and pause, Tân's place and colour. "Chúc may mắn" at Thiên Ân hides both of Bảo's wallet options, "Hỏi về cái ví..." and "Cái ví đó !?" even with the wallet investigated (`D3_AN_LUCK_WISHED`, user). Huy's Investigate spots: bandage now on the right of the picture (his left arm, user), the tattoo moved to the left (PROPOSED).
11. **[Update 2026-12-09, DL-533]** Anh Dũng from the new draw.io: mood lines when he stands with his family are drafts by Claude (hòa giải: "Cả nhà trông vui vẻ hẳn lên" on him, "Cả nhà trông thật hạnh phúc" on Chị Xuân; BAD END: "Không khí giữa ba người có vẻ hơi gượng gạo..."); stage notes ("Nói xong anh Dũng khó chịu quay đi") are not shown; spelling fixed ("vể" → "về", "đii" → "đi"); the 6 endings set no separate flags besides `D3_DUNG_TALK_ENDED` / `D3_DUNG_CONVINCED` / `D3_DUNG_GOES_UNADVISED`.
- **Affects:** Day 3 content.

### ST-20: Day 3 gamer kid and phone sword game (DL-527) — **Open (new, 2026-11-30)**

PROPOSED (Claude), please confirm or change:
1. Wording: the kid's lines (bump, "sorry" reply, menu, retry "Cho anh phục thù!", win thanks, "gà" line, later greetings) and the two protagonist thoughts after win / lose; speaker name "Cậu nhóc" (does he have a name?).
2. Game rules in `PhoneSwordGame` constants: fireballs can be cut, rocks cannot (dodge only); the sword cuts only while it moves (tip ≥ 4 units/s); 1 s invulnerability after a hit; fireball interval 1.3 / 0.75 / 0.45 s and speed 5 / 7 / 9.5; rock interval 2 / 1.15 / 0.65 s and speed 6 / 8 / 10.5 (easy / hard / quỷ dữ); in quỷ dữ 35 % of fireballs come as a spread of three; 2.5 s "Sẵn sàng" countdown; "Bỏ cuộc" counts as a loss.
3. Bump range 1.2 units (`EventConfig`); kid's position (car 3, x 65) and greybox look; phone screen look (code-drawn greybox).
4. The sister: who she is, at which station, and what meeting her gives (needs Day End, DL-519).
- **Affects:** Day 3 content.

### ST-18: Photo mini game and girlfriend menu follow-up (DL-514) — **Open (new, 2026-11-26)**

PROPOSED, all in code constants (`PhotoTrackModel`, `PhotoAlignModel`, `PhotoMinigameView`) or data:
1. Shot 2: time limit 7 s, bar fills in 2.5 s inside the frame, no drain outside, frame height 0.4 of the lane; one button (left mouse button, DL-515, DL-516): lift 4.5, gravity 3.5, max speed 1.6.
2. Shot 3 (DL-516): align radius 0.09; the circle follows the mouse at rate 14/s; the target heads for random points every 0.35 – 1.1 s at 0.45 – 1.3 × 0.9 units/s inside ±0.7 × ±0.5; left click shoots; no time limit.
3. "Chuẩn bị..." pause of 1.2 s before shots 2 and 3.
4. Selfie: caption "thợ chụp đại tài", time "vừa xong", the player's look (short dark hair, blue shirt), no app logo; closed by a click.
5. Girlfriend: picked follow-ups stay hidden for the rest of the run (flags), "Vậy thôi.." ends without a line.
6. Quỳnh Anh's glasses are not on the in-scene greybox (only in the mini game art) until real art exists.
- **Affects:** Day 1 content.

---

## 4. Technical architecture decisions

<a id="ta-07"></a>
### TA-07: Movement physics — **Partly resolved**
- **Decided:** horizontal-only movement (DL-202), so no depth representation is needed for the player. Global Physics 2D gravity
  is not changed during P1-05 (DL-416).
- **Open:** Rigidbody2D (gravityScale 0 / kinematic) vs transform-based movement with colliders. Decided at P1-12, not P1-05.
- **Recommendation:** kinematic Rigidbody2D with a horizontal clamp; don't change global gravity. **Affects:** P1-12, P1-29, P1-44.
- **Implemented as recommended (2026-11-20, P1-12; awaiting confirmation):** kinematic `Rigidbody2D`, the player's box collider is cast
  horizontally against layer `World` (train end walls); the floor height is fixed. Global gravity and the layer collision matrix unchanged.

<a id="ta-08"></a>
### TA-08: Camera implementation — **Open**
- **Known:** Cinemachine is not installed. With DL-202 the camera only follows horizontally (Rev B F2). The Dialogue camera view is deferred (DL-217).
- **Recommendation:** small custom follow/clamp/override script, no package change. **Affects:** P1-16, P1-17, P1-31, P1-37, P1-38.
- **Implemented as recommended (2026-11-20, P1-16 / P1-17; awaiting confirmation):** `CameraRig` + `CameraOverrideStack`, no package added.

<a id="ta-09"></a>
### TA-09: Test execution — **Open**
- **Options:** (a) the user runs tests in Test Runner; (b) approve Claude running `Unity.exe -batchmode -runTests` while the Editor is closed.
- **Recommendation:** start with (a).

<a id="ta-12"></a>
### TA-12: Folder for systems not named in the DL-420 mapping — **Open (new, 2026-11-19), non-blocking for P1-05**
- **Known:** DL-420 maps GameState/bootstrap/modes, player, carriage/seats/stations, NPCs, raycasting/targets/interactables, dialogue,
  timer/merit/day progression and UI.
- **Not named:** camera follow/override (P1-16/17), StoryState and conditions (P1-26), EventDirector (P1-28), Investigate logic (P1-30),
  Ending logic (P1-35/36), tuning config types (P1-04).
- **Recommendation:** decide each one at its own `/start-task`. Placeholder suggestion in [ARCHITECTURE §2.2](../Technical/ARCHITECTURE.md#22-scripts-and-folders) (PROPOSED).
- **Blocks:** no (none of these systems is created in P1-05).

<a id="ta-13"></a>
### TA-13: URP post-processing shader warnings in the Windows player — **Open (new, 2026-11-19), deferred (DL-430)**
- **Observed (CONFIRMED, P1-05 build, `Player.log`):** `Shader '… /Bloom' is not supported or has been stripped from the build (in
  'BloomPostProcessPass'). PostProcessing render passes will not execute.` 17 times, plus the same message once or twice for
  GaussianDepthOfField, BokehDepthOfField, CameraMotionBlur and PaniniProjection. They appear right after the scene loads. No stack traces,
  no errors, and the player runs normally.
- **Evidence (CONFIRMED, read in the Editor):** Main Camera `renderPostProcessing = false`; no Volume in `Main.unity`; the URP asset has
  one renderer (`Renderer2D.asset`, index 0) with no renderer features but with `postProcessData` = URP's default `PostProcessData`;
  the URP default Volume Profile (`Assets/Settings/DefaultVolumeProfile.asset`) contains Bloom with intensity 0; URP shader stripping
  `stripUnusedPostProcessingVariants = true`; URP 17.6.0.
- **Diagnosis (INFERRED):** the shaders are correctly stripped because nothing in the build uses post-processing. Because `Renderer2D`
  still references `PostProcessData`, URP creates the post-processing passes, each pass checks its shader and logs the warning, and the
  pass then does nothing. Bloom is not enabled by mistake, and this does not look like a package bug.
- **Options (PROPOSED):** (a) if Prototype 1 uses no post-processing, clear `postProcessData` on `Renderer2D`; (b) if post-processing is
  planned, add a Volume and enable post-processing on the camera, or turn off "Strip Unused Post Processing Variants". Re-check the
  player log after the next build either way.
- **Blocks:** no. Revisit when camera/visual work starts (P1-16) or before the final build (P1-52).

<a id="ta-14"></a>
### TA-14: P1-06 / P1-07 contract review items — **Partly resolved → DL-433 – DL-440 (2026-11-20); item 2 kept TBD (DL-465)**
- **Known:** the contracts exist as compiling C# ([SHARED_INTERFACES](../Technical/SHARED_INTERFACES.md), v0.2 at the time of the
  question, frozen as v1 by DL-433); GameState/InputLock are implemented with EditMode tests.
- **Decisions (user, 2026-11-20):** item 1 → **DL-433** (v1 frozen; baseline DL-434 – DL-436); item 2 → **still open**; item 3 →
  **DL-437** (accepted); item 4 → **DL-439** (deferred to the first integration task that needs it); item 5 → **DL-440** (accepted as
  PROVISIONAL); item 6 → **DL-438** (accepted). The original questions are kept below.
- **Still open:** item 2 (Stamina in Cutscene). Unchanged labels: Cutscene = mandatory transition stays INFERRED; the Cutscene →
  `InputLockReason.Transition` mapping stays PROPOSED (DL-435).
- **Questions as asked:**
  1. **Freeze:** approve SHARED_INTERFACES v0.2 as "v1 frozen" (with or without changes)? Until then later tasks build against a draft.
     → *Resolved, DL-433.*
  2. **Stamina in Cutscene:** the source lists no drain/regen in Dialogue, FocusView and Ending only. Does a Cutscene (mandatory transition)
     also pause Stamina? *(Gameplay rule; Claude does not decide it.)* → ***Open (TBD).*** Needed by P1-15 at the latest.
  3. **StandingUp and clicks:** `IInputLock.IsLocked` blocks all gameplay input, so an NPC click during the stand-up animation is rejected
     (`RejectedInputLocked`). GDD §4.5 lists Standing Up under movement locks only. **Recommendation:** keep one meaning (block everything);
     the stand-up is short (BASELINE 0.45 s). → *Resolved, DL-437 (accepted).*
  4. **Scene composition:** where `GameStateHost` lives (e.g. one `GameSystems` object in `Main.unity`, ARCHITECTURE §2.3, PROPOSED).
     **Recommendation:** decide in the first task that needs it in a scene (P1-12/P1-44), not now. → *Deferred, DL-439. That task also
     adds the rule "exactly one GameStateHost per scene" and a check for it.*
  5. **Code placement (TA-12 follow-up):** per-folder namespaces (`CongQuaExpress.Core`, `.Train`, `.Player`, `.Interaction`, `.Dialogue`,
     `.Systems`); shared IDs in `Core/Ids/`; StoryState, Merit, command registry, Timer and camera contracts in `Systems/`.
     **Recommendation:** accept as PROVISIONAL. → *Resolved, DL-440 (PROVISIONAL). TA-12 stays open for later implementations.*
  6. **Leak safety net:** `GameStateHost` releases requests of destroyed owners every frame, with a warning, in all builds.
     **Recommendation:** keep it in all builds (a stuck lock is worse than a warning). → *Resolved, DL-438 (accepted).*
- **Related TBD kept for a later task (not a TA-14 item):** what EventDirector does when `IDialogueRunner.StartDialogue` returns
  `RejectedAlreadyRunning` (wait for `DialogueEnded`, retry or skip). Decided in P1-28 / P1-33 with [GD-11](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11); see SHARED_INTERFACES §5.
- **Affects:** P1-06, P1-07 and every consumer (P1-12 – P1-15, P1-17 – P1-20, P1-22, P1-25 – P1-30, P1-39). **Blocks:** nothing now;
  item 2 must be answered before P1-15 (Stamina) is finalized.
- **Item 2 as a switch (2026-11-20, P1-15):** `StaminaConfig` → "pause during Cutscene" = **false, status TBD** (the source list has only
  Dialogue, Focus View and Ending). Changing the answer is a config edit; no code change.

## 5. Unity Editor and project configuration decisions

<a id="cfg-01"></a>
### CFG-01: Official game title — **Resolved → DL-012**; Player Settings follow-up **deferred to P1-52 (DL-414)**
- **Remaining:** Player Settings `productName` is "3 Ngay Len Dinh" (ASCII) and `companyName` is "DefaultCompany". Should the build use
  "3 Ngày lên đỉnh" with diacritics? This is a ProjectSettings change that needs approval. Left unchanged until P1-52 (DL-414).
  Note: the code namespace is `CongQuaExpress` (DL-404), which is independent of the product name.

<a id="cfg-06"></a>
### CFG-06: Git workflow and committing source files — **Partly resolved**
- **Resolved:** the source files were committed with the docs in `b0fea4f` and pushed on `docs/project-foundation`. P1-05 works on
  the local branch `feature/prototype1-foundation` (DL-402).
- **Open:** a general branch-per-task convention, and when/how `feature/prototype1-foundation` is published. Pushing it needs the user's approval.
- **[Update 2026-11-19]** P1-05 was actually implemented on `feature/p1-05-project-setup` (DL-424), which follows a per-task naming
  pattern *(INFERRED)*. Still open: whether that becomes the convention, a commit-message convention, and when this branch is
  committed, pushed and merged (each needs the user's approval).
