# Open Questions

> Unresolved questions that need the user's decision (the user is the decision-maker, see DL-004).
> When a question is answered, add a DECISION_LOG entry and mark the question **Resolved → DL-xxx**.
> Answered questions are kept (not deleted) so the history stays traceable. Partly answered questions stay open
> for their remaining part.
>
> Labels: **Recommendation** = Claude's suggestion, not a decision. **Blocks** = the listed tasks should not be
> finalized until this is answered. Created 2026-11-18; updated 2026-11-18 after the design clarification round
> (DL-201 – DL-218, DL-301 – DL-304); updated 2026-11-19 after the P1-01 audit / P1-05 plan review (DL-401 – DL-416) and the P1-05 final review (DL-417 – DL-423);
> updated 2026-11-19 after the P1-05 implementation (DL-424 – DL-431, new TA-13); updated 2026-11-20 after the P1-06/P1-07
> implementation (new TA-14) and after the v1 contract freeze (TA-14 partly resolved, DL-433 – DL-441); updated 2026-11-20 after the
> P1-26/P1-27 implementation (new TA-15) and after the TA-15 decisions (DL-442 – DL-446; ST-06 item 4 resolved); updated 2026-11-20 for P1-24 (TA-05 resolved → DL-447, DL-448; new TA-16) and after the TA-16 decisions (DL-450, DL-451); updated 2026-11-20 for the Dialogue & UI work package (new TA-17; proposals noted under GD-08 and TA-06) and after the TA-17 decisions (DL-453 – DL-459; GD-08 and the TA-06 font resolved); updated 2026-11-20 for the first playable train slice (PROPOSED implementations noted under GD-05, GD-09 – GD-11, GD-13 – GD-15, TA-07, TA-08, TA-14; new TA-18) and after its review decisions (GD-05, GD-10, GD-13 resolved → DL-462 – DL-464; GD-09 and TA-14 item 2 kept TBD → DL-465; TA-18 items 1 – 7 except 8 → DL-466, DL-467); updated 2026-11-21 for Phase 1 of the Báo First Event & Investigation package (DL-468 – DL-474 recorded; TA-18 item 8 closed; GD-11 proposals added; new GD-16, TA-19, conflict C-23); updated 2026-11-21 after the Phase 1 review (DL-475 – DL-479: GD-16 resolved, TA-19 partly resolved with superseded proposals marked, new TA-19 items 11 – 12); updated 2026-11-21 after the final Phase 1 approval (DL-480 – DL-484: v1.4 frozen, TA-19 and GD-11 resolved, TA-19 item 11 recommendation superseded by DL-483).

## Priority overview (open items only)

Ordered by how much downstream work each question blocks.

| Priority | ID | Question (short) | Blocks |
|---|---|---|---|
| 1 | [GD-09](#gd-09) | When does the Timer start, and what is `PlayerFirstSit`, now that the player starts seated? Kept TBD until P1-39 (DL-465); implemented as a config switch | P1-15, P1-18, P1-39, P1-50 |
| 2 | [GD-06](#gd-06) | How do the parallel Timer and journey fit the GDD Day End sequence? Station timing? | P1-36, P1-39 – P1-41, P1-46, P1-50 |
| 5 | [ST-01](#st-01) | What sets `D1_KHANH_CONNECTED`? | P1-34 – P1-36, P1-49 |
| 7 | [GD-12](#gd-12) | Exact fixed window-view location for Ending 2 | P1-17, P1-38, P1-46 |
| 8 | [ST-06](#st-06) | Edge cases of awarding Ending 2's +1 at "Thôi, đừng buồn" | P1-27, P1-36, P1-41, P1-49 |
| 10 | [TA-07](#ta-07), [TA-08](#ta-08) | Physics body type, camera implementation (dialogue format TA-05 resolved, DL-447) | P1-12, P1-16 and later |
| 11 | [TA-14](#ta-14) | Remaining item: does Stamina pause during Cutscene? (other items resolved/deferred, DL-433 – DL-440). Implemented as a TBD config switch (2026-11-20); kept TBD (DL-465) | P1-15 |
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

Conflicts between the handoff, the GDD (Draft v0.95), the Rev B layouts, the repository and user decisions.
Source files are never edited. For Prototype 1, explicit user decisions take precedence (DECISION_LOG header).

| ID | Conflict | Sources | Handling | Status |
|---|---|---|---|---|
| C-01 | Seat arrangement: two 4-seat benches "mỗi dãy … về một phía của lối đi" vs all 12 seats in one row along the far wall | GDD §3.3 vs Rev B Sheet 1 | One gameplay row; opposite row decorative only (DL-201). Presentation of the decorative row: GD-14 | Resolved for P1 |
| C-02 | Rev B three depth lanes (seat lane / aisle / front lane) and GDD W/S "di chuyển lên/xuống" vs no depth movement | Rev B Sheets 1, 4; GDD §4.1 | No depth movement (DL-202). Rev B lanes remain a visual/staging reference only | Resolved for P1 |
| C-03 | Handoff P1-12 "WASD và phím mũi tên … bốn hướng" vs A/D-only horizontal movement | Handoff P1-12 | DL-202. TASK_REFERENCE carries an added note | Resolved for P1; arrows → GD-10 |
| C-04 | GDD "Giữ phím mũi tên / w khi ngồi → đứng dậy và tiếp tục di chuyển theo hướng đó" vs W = hold-to-stand, S = sit, stand before moving | GDD §4.1, §4.4; handoff P1-13 | DL-203 | Resolved for P1; details → GD-10 |
| C-05 | Báo triggered by `PlayerFirstSit` / "sau khi nhân vật chính ngồi", and the GDD loop where the protagonist "tìm được một ghế ngồi", vs a seated start and a station-based Báo trigger | Handoff P1-28, P1-33; GDD §2.1, §6.1 | DL-206, DL-209 | Resolved for Báo; Timer start → GD-09 |
| C-06 | Seat transfer order: NPC sits, then protagonist stands, vs protagonist stands first | GDD §5.7 vs handoff P1-18, Rev B Sheet 3.1 | Protagonist stands first (DL-208) | Resolved |
| C-07 | Merit values "theo quyết định GD/PM" vs "mức đề xuất ban đầu để kiểm thử" | Handoff P1-27 vs GDD §11.2 | BASELINE FOR TESTING (DL-213) | Resolved |
| C-08 | Ending 2 +1 Merit when the scene actually triggers vs when "Thôi, đừng buồn" is chosen | Handoff P1-27 AC, P1-36 vs GDD §8.8 | Awarded at the choice (DL-214) | Resolved; edge cases → ST-06 |
| C-09 | Connection condition: "biết bạn gái ở toa khác" (no flag) vs "Tìm thấy bạn gái" vs flag `D1_KHANH_CONNECTED` | Handoff P1-35; GDD §8.8, §9.1, §10.4 | Flag chosen (DL-215) | Trigger open → ST-01 |
| C-10 | Ending 2 window view: unspecified ("góc nhìn từ trong toa") vs a WE point at door 2 of every car, Toa 4 primary (PROPOSED) | GDD §9.2, §12.3; handoff P1-38; Rev B Sheets 2–4 | Fixed scripted location; exact place TBD (DL-216) | Open → GD-12 |
| C-11 | Rev B marks T1-04 both "ĐÃ XÁC NHẬN" (Sheet 3.1) and "SỐ GHẾ ĐỀ XUẤT" (notes table) | Rev B | User confirmed T1-04 (DL-206) | Resolved |
| C-12 | Interaction range 1.5× character width vs seated range r ≈ 3.4u | GDD §5.3, handoff P1-20 vs Rev B Sheets 3.1, 4 | BASELINE FOR TESTING: standing 1.5 × width, seated 3.4 u (DL-462) | Resolved for testing (DL-462) |
| C-13 | Proposal plan revealed in Khánh's Option B line, but `D1_KHANH_PROPOSAL_INFO` only set after "Thời gian..." | GDD §8.8, §10.4 | – | Open → ST-07 |
| C-14 | Tân has ambient phone dialogue and animation vs static marker without dialogue/ambient animation | GDD §6.5, §8.6 vs handoff P1-11 | Handoff scope applies to P1 (DL-102) | Resolved for P1 |
| C-15 | GDD MVP 1.0 features absent from the P1 task list: Dialogue camera view (§12.3), audio (§13.2), saving day results (§13.4), Quân/girl/worker/Chương/cameo content | GDD vs handoff | Dialogue camera and audio deferred (DL-217); characters out of P1 (DL-102); saving day results not in any P1 task *(INFERRED out of scope)* | Resolved for P1 except saving → see GD-06 note |
| C-16 | Game name "CÔNG QUẢ EXPRESS" vs "3 ngày lên đỉnh" | Handoff, GDD, Rev B vs repo | Official title "3 Ngày lên đỉnh" (DL-012); sources unchanged | Resolved |
| C-17 | "Engine và project hiện tại chưa được xác minh" vs Unity 6000.6.9f1 already in the repo | Handoff §1 vs repo | User formally confirmed Unity 6000.6.9f1, Windows PC (DL-401) | Resolved |
| C-18 | General dynamic seat request: "Nếu người chơi đang ngồi: NPC được điều hướng đến toa hiện tại" vs Báo at T1-04 as intended location | GDD §6.2 vs DL-209 | Báo goes to the seat the player currently occupies (GDD §6.2 applied to Báo); if the player stands, the event waits until they sit (DL-482) | Resolved for P1 (DL-482) |
| C-19 | Timer and journey run in parallel vs "Timer reaches 0 → … → train reaches Bến xe Suối Tiên" | DL-210 vs GDD §12.2 / DL-212 | Both kept as decided | Open → GD-06 |
| C-20 | After giving up the seat, "P bước ra làn trước, cạnh cửa 1 (x ≈ 8,6)" uses a depth lane that no longer exists for movement | Rev B Sheets 3.1, 4 vs DL-202 | The player stays where the stand-up ended; no front lane, no automatic walk (DL-482) | Resolved for P1 (DL-482) |
| C-21 | Spot hold 0.4 s: stated plainly in GDD §10.1 and INT-08, but "phải để cấu hình" in the handoff | GDD vs handoff P1-30 | Treated as BASELINE value in config *(INFERRED, compatible)* | No action needed |
| C-22 | Enter advances dialogue ("Space / Enter → chuyển sang hộp thoại tiếp theo"; "chuyển hộp thoại bằng click, Space hoặc Enter"; P1-05 "Space/Enter") vs Enter = UI Submit only, Space = Advance only | GDD §4.1; handoff P1-05, P1-22; DL-112 vs DL-406 | DL-406's Enter-as-Submit rule was withdrawn by DL-417: Space and Enter both advance, as the sources state, and UI Submit has no Enter binding. **No conflict remains.** Row kept for traceability | Resolved (withdrawn) |
| C-23 | Investigation attempts: no source has attempts, turns or "incorrect" investigations (GDD §5.4, §8.1, §10.1 – §10.3, INT-07 – INT-09; handoff P1-30 – P1-32); the user added the rule that an incorrect investigation consumes one attempt | User decision (2026-11-21) vs sources (silent) | Addition beyond the sources, not a contradiction: the GDD spot results and thoughts are unchanged, Investigate still never awards Merit (GDD §11), early release still cancels (INT-09). Rule DL-471; mechanism [GD-16](#gd-16) | Resolved for P1 (rule DL-471, mechanism DL-478) |

---

## 1. Missing source documents and references

<a id="src-01"></a>
### SRC-01: GDD Day 1, Draft v0.95 — **Resolved → DL-013**
Now at `Documentation/Source/GDD - Ngày 1.docx`. Note: its own status is "Pending Final GD/PM Review", and
statements it labels CONFIRMED are treated as source requirements, subject to user decisions (DECISION_LOG precedence).

<a id="src-02"></a>
### SRC-02: Train Map Layout Rev B — **Resolved → DL-013**
Now at `Documentation/Source/CarriageLayouts/index.html` (+ `sheets/`). Its status is "CHỜ GAME DESIGNER DUYỆT · CHƯA CHỐT".
For P1 it is used per DL-201, DL-202, DL-204, DL-205.

<a id="src-03"></a>
### SRC-03: Items referenced but not available — **Open**
- **Known:** P1-01 references "quyết định Q1 của GD/PM". The Q1 list is not in any source. The Master Task Board and task comments live in Notion.
- **Unknown:** Q1's contents; whether Notion has task changes made after the handoff export.
- **Blocks:** no (P1-01's engine question is covered by [CFG-02](#cfg-02)). Q1 is not reconstructed or inferred.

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

<a id="gd-02"></a>
### GD-02: Initial player state and seat states — **Resolved → DL-206, DL-207**
Start at Bến Thành, seated at T1-04. Most seats NPC-occupied with a few free per car. Remaining parts moved to
[GD-09](#gd-09) (Timer start) and [GD-13](#gd-13) (counts).

<a id="gd-03"></a>
### GD-03: Báo trigger condition — **Resolved → DL-209**
Báo boards at the station after Bến Thành and starts the event automatically. Edge cases moved to [GD-11](#gd-11).

<a id="gd-04"></a>
### GD-04: Hold-to-stand input — **Resolved → DL-203**
W, hold for a configurable duration (BASELINE 0.45 s). Details moved to [GD-10](#gd-10).

<a id="gd-05"></a>
### GD-05: Interaction range and edge cases — **Resolved → DL-462 (BASELINE FOR TESTING, 2026-11-20)**
- **Known:** range is measured from the protagonist, or from the Seat Anchor when seated (GDD §5.3, CONFIRMED in handoff P1-20).
  No interaction through large obstacles (GDD §5.3). Seated actions: talk, choose, Investigate, receive seat request (GDD §5.4).
  No new NPC click while an interaction is running (GDD §4.5). Clicking a non-interactable NPC opens nothing. Interaction areas must not overlap (GDD §3.5).
- **Unknown:**
  1. **Range value conflict** (C-12): 1.5× character width (GDD/handoff, PROPOSED) vs r ≈ 3.4u around T1-04 (Rev B, PROPOSED).
  2. Clicking an out-of-range **seat**: show the Too Far message or ignore it?
  3. Clicking an occupied/reserved seat: any feedback?
  4. Priority rule when an NPC and a seat overlap (only the example "seated girl ≠ seat click" exists).
- **Affects:** P1-18, P1-19, P1-20, P1-45, P1-47. **Blocks:** partially.
- **Recommendation:** keep both range values in config, start with the Rev B value for seated interaction, and decide after the M2 playtest.
- **Implemented as a proposal (2026-11-20, train slice, [ARCHITECTURE §1.9](../Technical/ARCHITECTURE.md#19-first-playable-train-slice-record-p1-02--p1-04-p1-08--p1-10-p1-12--p1-20); PROPOSED, not decided):** *→ Approved by the user as BASELINE FOR TESTING (DL-462, 2026-11-20).*
  1. Both values in `InteractionConfig`: standing 1.5 × 1.0 u width = 1.5 u; seated 3.4 u from the Seat Anchor; measured horizontally.
  2. Out-of-range seat click → the same Too Far toast as NPCs.
  3. Occupied/reserved seats are not interactable: no hover, a click does nothing, no feedback.
  4. Pick priority NPC > Seat > Prop; same kind → closest to the pointer (only targets under the pointer).
  5. No line-of-sight check (no large obstacle in the greybox).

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

<a id="gd-08"></a>
### GD-08: Thought UI behaviour — **Resolved → DL-455 (2026-11-20)**
- **Unknown:** how a thought closes (click / key / timeout) and its duration. The GDD gives none.
- **Affects:** P1-23, P1-30, P1-32. **Blocks:** minor. Make it configurable.
- **Proposal (2026-11-20, P1-23; PROPOSED, not decided):** the player closes a thought with a click anywhere, Space or Enter (the same
  inputs as dialogue advance); no timed close and no duration value. Implemented that way in `ThoughtView`; review item
  [TA-17](#ta-17) item 3. → *Resolved: the user approved this behaviour (DL-455): click anywhere, Space or Enter; no automatic timer.*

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

<a id="gd-10"></a>
### GD-10: Control details after DL-202/DL-203 — **Resolved → DL-406, DL-419, DL-463 (items 2 – 4 BASELINE FOR TESTING, 2026-11-20)**
- **Known:** A left, D right, W hold-to-stand, S sit, stand before moving, no E (DL-202, DL-203, DL-105). GDD §4.1 also allows
  "Chuột trái vào ghế trống → ngồi" (click a free seat to sit).
- **Resolved → DL-406:** arrow keys. Left/Right = alternative horizontal movement, Up = alternative Stand, Down = alternative Sit.
  **Resolved → DL-419:** the Up arrow uses exactly the same hold-duration behaviour as W (measured in code, no Hold interaction).
- **Unknown:**
  1. *(resolved, see above)*
  2. When **S** is pressed, which seat is taken: the free seat the player stands in front of, the nearest free seat in range, or something else?
     (The no-auto-select rule DL-106 concerns NPCs; a seat rule is needed.) What happens if no free seat is in range?
  3. Does **clicking a free seat** still sit the player (GDD §4.1), in addition to S? If so, does the player walk there or must already be in range?
  4. While seated, are A/D ignored *(INFERRED from "must stand before moving")*? After standing with W, does the player stay standing until A/D is pressed?
- **Affects:** P1-12, P1-13, P1-14, P1-18, P1-19, P1-20. **Blocks:** yes for P1-14 (no longer blocks the P1-05 input asset).
- **Implemented as a proposal (2026-11-20, train slice; PROPOSED, not decided):** *→ Approved by the user as BASELINE FOR TESTING (DL-463, 2026-11-20).*
  - Item 2: S sits on the nearest Free seat whose anchor is within 0.6 u horizontally (config `PlayerConfig` sit reach); nothing happens
    otherwise.
  - Item 3: yes, a left click on a Free seat in range sits a standing player. The player snaps to the Seat Anchor and does not walk there.
    Out of range → Too Far.
  - Item 4: A/D are ignored while seated and during the stand-up. After the stand-up the player stays standing; A/D held at that moment
    starts movement at once. A seated player must stand before taking another seat.

<a id="gd-11"></a>
### GD-11: Báo event edge cases and staging — **Resolved → DL-482 (2026-11-21)**
- **Resolved (user, 2026-11-21) → DL-482:** proposals 1 – 5 below are approved as written (PROVISIONAL; entry point and stop offset
  BASELINE FOR TESTING). Unknown items 1 – 3 are answered by proposals 1, 2 and 3; the Cutscene staging and the `RejectedAlreadyRunning`
  reaction by proposal 4. The marker statuses in the scene (`MK_BAO_SPAWN`, `MK_BAO_STOP`, `MK_PLAYER_AFTER_GIVE_SEAT`) are updated in the
  Editor when the Báo scene is built (Phase 7); `MK_PLAYER_AFTER_GIVE_SEAT` is no longer used by the flow (proposal 3).
- **Known:** Báo boards at the station after Bến Thành, approaches T1-04, auto-starts the event (DL-209). Rev B: Báo stops at point R
  beside the bench; his starting point is TBD (Rev B: "xuất phát TBD"; door 1, door 2 or a connector).
- **Unknown:**
  1. What happens if the player has stood up or left T1-04 / Toa 1 before Báo arrives? (GDD §6.2's general rule sends a seat-request NPC to the player's current car if seated, otherwise the NPC appears as a cameo. Does it apply to Báo? C-18)
  2. Which door or connector does Báo enter from?
  3. Where does the protagonist stand after giving up the seat, now that there is no front lane (C-20)? For example a fixed aisle position beside door 1.
- **Affects:** P1-10, P1-28, P1-29, P1-33, P1-48. **Blocks:** yes for P1-33 robustness.
- **Placeholders (2026-11-20, P1-10):** `MK_BAO_SPAWN` at door 1 (TBD), `MK_BAO_STOP` (point R beside the bench, PROPOSED from Rev B),
  `MK_PLAYER_AFTER_GIVE_SEAT` in the aisle at x ≈ 8.6 (TBD). Movable markers only; nothing decided.
- **Decided around this question (2026-11-21):** the trigger source until P1-40 exists is a temporary station-arrival stub (DL-474), and
  transitions chosen in Báo's dialogue run after `DialogueEnded` (DL-473), so a stand-up never starts while the dialogue box is open.
- **Proposals (audit 2026-11-21; PROPOSED at the time; approved by DL-482):**
  1. Báo goes to the **seat the player currently occupies** (any car), following GDD §6.2. If the player is standing when the station
     trigger fires, the event waits (still `NotRun`) until the player is seated and the mode is Gameplay, then runs. This keeps
     "Báo is always the first seat request" (DL-117) without inventing a cameo branch for Báo.
  2. Entry: the **nearest door anchor of the player's car** (for T1-04 that is door 1, matching `MK_BAO_SPAWN`). Stop point: the seat anchor
     plus a configurable horizontal offset (initial value taken from `MK_BAO_STOP` relative to T1-04; BASELINE FOR TESTING once approved).
  3. After giving the seat the player **stays where the stand-up ended** (the seat's x position). No automatic walk and no new player API.
     Báo and the player overlap visually; acceptable for the greybox.
  4. **Staging lock:** Báo's approach and the Branch A transfer run in `GameMode.Cutscene` (input locked through the `Transition` lock,
     whose mapping is still PROPOSED, DL-435). The dialogue starts only when no other mode or lock is active; if another dialogue is running
     (`RejectedAlreadyRunning`), the event waits for `DialogueEnded` and retries (answers the SHARED_INTERFACES §5 TBD).
  5. Leaving (Branch B / Expose): Báo walks to the nearest connector and is hidden. Báo is never clickable (`IsInteractable = false`).
  Review: [TA-19](#ta-19).

<a id="gd-12"></a>
### GD-12: Fixed Ending 2 window-view location — **Open (new)**
- **Known:** fixed scripted location; not auto-moving the player (DL-216). GDD: "Camera chuyển sang góc nhìn từ trong toa. Người chơi nhìn qua cửa sổ."
  Rev B proposes a WE point at door 2 of every car, with Toa 4 marked "chính (ĐỀ XUẤT)". It also asks GD "Cảnh nhìn cửa sổ kết thúc diễn ra ở toa nào?"
- **Unknown:** which car and point. Does the scene show the protagonist at all (Rev B draws P with their back to the camera at WE)?
  How does control return afterwards (the player stays where they were)?
- **Affects:** P1-10, P1-17, P1-38, P1-46. **Blocks:** final staging of P1-38 (a placeholder can use a configurable point).
- **Placeholder (2026-11-20, P1-10 / P1-17):** marker `MK_ENDING2_VIEW` at T4 door 2 (status TBD), used by the test scene's camera
  override check. Not a decision.

<a id="gd-13"></a>
### GD-13: Initial seat occupancy — **Resolved → DL-464 (BASELINE FOR TESTING, 2026-11-20)**
- **Known:** most seats NPC-occupied, a few free in each car, the count follows the GDD initially (DL-207). **The GDD gives no count.**
  Rev B: non-story seats are "trống cho hành khách nền (thiết kế quyết định)". Rev B keeps T2-04/T2-06 free around Tân, T3-04/T3-06 around Khánh, T4-11 next to the girlfriend.
- **Unknown:** the number of free seats per car and which seats. Are background passengers seated-only (no hover, non-interactive, GDD §5.2)? Do they ever leave their seats?
- **Affects:** P1-10, P1-18, P1-44. **Blocks:** seat data for P1-18 (a configurable placeholder layout is possible).
- **Recommendation:** start with 2 free seats per car in the seat data as a BASELINE FOR TESTING, chosen away from story seats. **Your call.**
- **Implemented as a proposal (2026-11-20, `SeatSetup_Day1.asset`; PROPOSED, not decided):** *→ Approved by the user as BASELINE FOR TESTING (DL-464, 2026-11-20).* free seats T1-02, T1-09, T2-04, T2-06,
  T3-04, T3-06, T4-03, T4-11 (Rev B's kept-free seats where it names them); every other seat holds a background passenger (seated only,
  no hover, no interaction, never leaves). Story seats: girl T1-05, Tân T2-05, Khánh T3-05, girlfriend T4-12 (Rev B).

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

<a id="gd-16"></a>
### GD-16: Investigation attempts after DL-471 — **Resolved → DL-471, DL-478 (2026-11-21)**
- **Resolved (user, 2026-11-21) → DL-478:** incorrect = 1 attempt, correct = 0; an investigated spot cannot be investigated again; incorrect
  results are neutral, no clue, no Merit; at zero only investigations that would consume an attempt are prevented (the clue stays
  investigable; nothing else is locked); Báo's classification verified against GDD §8.1 (Trang phục and Băng keo trên mặt: not clues;
  Đồng hồ: the clue); budget **2**, BASELINE FOR TESTING, configurable for QA. Proposal items 1 – 3 and 5 below are accepted as written;
  **item 4 is superseded** by DL-478 rule 4. *Observation (INFERRED):* with Báo's two non-repeatable non-clue spots, a budget of 2 never
  blocks an investigation; the limit only matters if QA lowers it. The text below is the original proposal, kept for history.
- **Decided (DL-471):** an incorrect investigation consumes one attempt, gives no clue, does not change Merit, and its result is neutral and
  factual (it must not falsely suggest the NPC is suspicious). A correct investigation reveals its intended clue. No large turn system.
- **Source check (2026-11-21):** no source defines attempts, turns or "incorrect" investigations (GDD §5.4, §8.1, §10.1 – §10.3, INT-07 – INT-09;
  handoff P1-30 – P1-32; Rev B). Conflict table C-23. Related source rules kept: early release cancels without effect (INT-09, handoff
  P1-30); a completed spot completes once (P1-30); Investigate never awards Merit (GDD §11, DL-115).
- **Proposed smallest mechanism (PROPOSED, not decided):**
  1. **Which result is incorrect (Báo):** a completed hold on a spot whose data marks it as **not a clue**. For Báo: Spot 1 (Trang phục) and
     Spot 2 (Băng keo trên mặt) are not clues (GDD: "Không mở lựa chọn mới"); Spot 3 (Đồng hồ) is the clue (opens Expose through
     `D1_BAO_WATCH_FOUND`). Their approved GDD thoughts are already neutral and factual, so **no new text is needed** *(INFERRED reading of
     DL-471)*. The alternative, a hold on Báo outside any spot, would need a new result text that no source approves; not proposed.
  2. **Counter:** one integer of remaining attempts per investigate set (Báo), kept for the whole run, so leaving and reopening Focus View does
     not refund attempts. Exposed as `IInvestigateSession.RemainingAttempts` (draft v1.4); `-1` means no limit.
  3. **Cost:** an incorrect completion costs 1. An early release costs nothing (it is a cancel, INT-09). Holding an already investigated
     spot is not possible, so it costs nothing.
  4. ~~**At zero:** spots that are still `Available` can no longer be held (`BeginHold` returns false); their state does not change (the
     handoff's four states stay as they are).~~ ***Superseded by DL-478 rule 4:*** *at zero only non-clue spots are blocked; the clue spot
     stays investigable.* Focus View can still be left with ESC. Báo's Investigate choice stays visible (dialogue
     conditions read flags only; no new flag is proposed).
  5. **Display:** a plain number of remaining attempts in Focus View, without a text label until one is approved.
- **Needs the user's decision:**
  1. Confirm item 1 (Spot 1 and Spot 2 count as incorrect for Báo).
  2. **Attempt budget** for Báo (no source value). Config field in `InvestigateConfig`, status TBD. Example consequences: with 3 or more, the
     player can investigate all three spots; with 1 or 2 and a correct investigation free, the order of exploration matters.
  3. **Does a correct investigation also cost an attempt?** DL-471 states the cost for incorrect investigations only; the proposal reads it
     literally (correct = no cost) *(INFERRED)*.
  4. Confirm items 2, 4 and 5 (counter per run, behaviour at zero, numeric display).
  → *All answered by DL-478 (2026-11-21): 1 yes; 2 = 2 (BASELINE FOR TESTING); 3 no; 4 per-run counter and numeric display accepted,
  behaviour at zero changed (see item 4).*
- **Affects:** P1-30, P1-31, P1-32, P1-33, P1-48. **Blocks:** nothing now. *(Originally: the attempt rules in P1-30 tests and the Báo spot
  data.)*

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

<a id="st-02"></a>
### ST-02: Composite flag conditions — **Resolved → DL-123** (GDD §9.2/§10.4). See [ST-07](#st-07) for a caveat.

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

---

## 4. Technical architecture decisions

<a id="ta-01"></a>
### TA-01: Scene organization — **Resolved → DL-403 (PROVISIONAL)**
One main scene `Assets/_Project/Scenes/Main/Main.unity` plus test scene `Assets/_Project/Scenes/Test/Prototype1_Test.unity`.
`SampleScene.unity` kept as a file, removed from the build list (DL-415).

<a id="ta-02"></a>
### TA-02: Code organization, namespace and assembly definitions — **Resolved → DL-404, DL-405, DL-413 (PROVISIONAL)**
Root namespace `CongQuaExpress`; assemblies `CongQuaExpress.Game` and `CongQuaExpress.Tests.EditMode`; script folders
`Core`, `Player`, `Train`, `NPC`, `Interaction`, `Dialogue`, `Systems`, `UI`. Remaining details (test folder location,
task → folder mapping): [TA-11](#ta-11).

<a id="ta-03"></a>
### TA-03: How systems communicate — **Resolved → DL-302 (PROVISIONAL)**
C# events, references wired in the Inspector. A small registry only where Inspector wiring becomes awkward would need a further decision.

<a id="ta-04"></a>
### TA-04: Tuning config format — **Resolved → DL-303 (PROVISIONAL)**
ScriptableObjects. Whether there is one asset or several grouped assets is an implementation detail for P1-04, to be proposed at `/start-task P1-04`.

<a id="ta-05"></a>
### TA-05: Dialogue data format — **Resolved → DL-447 (JSON TextAssets), DL-448 (2026-11-20)**
- **Known:** DL-303 says ScriptableObjects for configurable gameplay data. Dialogue is content data with long verbatim Vietnamese text.
- **Unknown:** does DL-303 cover dialogue too (ScriptableObject dialogue assets), or should dialogue use JSON TextAssets (easier diffs, easier verbatim authoring from the GDD)?
- **Recommendation:** JSON TextAssets for dialogue, ScriptableObjects for tuning/merit/stations/seat setup. **Your call.**
- **Affects:** P1-24, P1-25, P1-32, P1-34. **Blocks:** P1-24. → *Resolved: the user chose JSON TextAssets (DL-447) and required
  explicit SetFlag values and single-string command args (DL-448). Follow-up review items: [TA-16](#ta-16).*

<a id="ta-06"></a>
### TA-06: UI stack and Vietnamese font — **Resolved (stack) → DL-304 (PROVISIONAL); font → DL-454 (2026-11-20)**
A TextMeshPro font asset covering Vietnamese diacritics and "…" still has to be chosen and tested (P1-21).
- **Proposal (2026-11-20, P1-21; PROPOSED, not decided):** **Liberation Sans** (SIL OFL), the font that ships with TextMesh Pro's essential
  resources (no new package). Verified: the TTF maps all 154 checked characters (every Vietnamese letter in both cases plus `…`, dashes,
  curly quotes); the project font asset `Assets/_Project/UI/Fonts/LiberationSans-Vietnamese SDF.asset` is a static atlas with 240
  characters (ASCII, Vietnamese, GDD punctuation) and an EditMode test checks every Vietnamese letter. Rendering checked in Play Mode.
  Review item [TA-17](#ta-17) item 2. → *Resolved: the user approved Liberation Sans (DL-454).*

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

<a id="ta-10"></a>
### TA-10: GameState modes vs Player states — **Resolved → DL-301 (PROVISIONAL)**
GameState owns the global modes. The Player state machine reacts to `ModeChanged` and does not set global modes itself
*(the Player-side detail is INFERRED from DL-301; to be fixed in P1-06)*.

<a id="ta-11"></a>
### TA-11: P1-05 setup details not covered by the approved baseline — **Resolved → DL-417 – DL-421 (PROVISIONAL); remainder resolved → DL-431**
Raised 2026-11-19, resolved the same day by the final review:
1. **Layer assignment** → DL-418. Clickable NPCs stay on `NPC`; seats and clickable props on `Interactable`; raycasts include `NPC` + `Interactable`.
2. **EditMode test folder** → DL-421: `Assets/_Project/Tests/EditMode/`.
3. **Task → folder mapping** → DL-420 for the listed responsibilities. Systems not named there: [TA-12](#ta-12).
4. **Submit / Cancel bindings** → DL-417. UI Submit has no Enter binding (it may stay without a keyboard binding); UI Cancel is bound
   explicitly to `<Keyboard>/escape`. Enter and Space are bound to the Player `Advance` action.
5. **Pen and Joystick bindings** → DL-419: removed.
6. **Unused UI actions** → DL-419: RightClick, MiddleClick, ScrollWheel and TrackedDevice* removed.
7. **Control schemes** → DL-419: only Keyboard&Mouse kept.
- **Minor remainder (non-blocking, decide during P1-05):** the UI `Navigate` action is left with no bindings (DL-408). Keep it empty for
  the UI input module, or delete it? *Recommendation:* keep it empty, like Submit, so the module configuration stays standard.
- **[Update 2026-11-19, P1-05 implementation]** The implemented input asset **keeps `Navigate` with no bindings** (verified in
  `InputSystem_Actions.inputactions`). This matches the recommendation, but no explicit user decision is recorded yet. Confirm or
  change it at P1-21 at the latest.
- **[Resolved 2026-11-19 → DL-431]** The user confirmed the recommendation: keep `Navigate` without keyboard bindings, keep `Submit`
  without a keyboard binding, keep `Cancel` on Escape; UI choices stay mouse-driven. Nothing remains open in TA-11.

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
  `RejectedAlreadyRunning` (wait for `DialogueEnded`, retry or skip). Decided in P1-28 / P1-33 with [GD-11](#gd-11); see SHARED_INTERFACES §5.
- **Affects:** P1-06, P1-07 and every consumer (P1-12 – P1-15, P1-17 – P1-20, P1-22, P1-25 – P1-30, P1-39). **Blocks:** nothing now;
  item 2 must be answered before P1-15 (Stamina) is finalized.
- **Item 2 as a switch (2026-11-20, P1-15):** `StaminaConfig` → "pause during Cutscene" = **false, status TBD** (the source list has only
  Dialogue, Focus View and Ending). Changing the answer is a config edit; no code change.

<a id="ta-15"></a>
### TA-15: P1-26 / P1-27 review items and the P1-04 configuration dependency — **Resolved → DL-442 – DL-445 (2026-11-20)**
- **Decisions (user, 2026-11-20):** item 1 → **DL-442** (contract v1.1 approved and frozen); item 2 → **DL-443** (option (b); minimal root
  `TuningConfig` + `MeritConfig` created; P1-04 stays Partial); item 3 → **DL-444** (award IDs approved; values BASELINE FOR TESTING);
  item 4 → **DL-445** (PROVISIONAL). The questions as asked are kept below.
- **Known:** StoryState, the condition evaluator and the Merit ledger are implemented as plain C# with EditMode tests on branch
  `feature/p1-26-27-story-state-merit` ([ARCHITECTURE §1.6](../Technical/ARCHITECTURE.md#16-p1-26--p1-27-implementation-record)).
- **Needs the user's decision:**
  1. **Contract v1.1:** approve the additive changes to SHARED_INTERFACES v1: the condition syntax (`!`, `&&`, `||`, parentheses;
     NOT > AND > OR; §6) and `IMeritLedger.TotalEarned` / `TotalLost` / `Breakdown` / `HasAwarded` + `MeritEntry` (§8)?
     **Recommendation:** approve. Both were left open by v1 for P1-26/P1-27; no v1 member changes.
  2. **P1-04 blocks the Merit award table (genuine blocker for one P1-27 deliverable).** P1-27 needs "Bảng award ID/value" from the
     approved shared configuration (P1-27, P1-04 acceptance "Các module liên quan đọc chung một nguồn cấu hình", DL-122). P1-04 is
     **Partial**: no `TuningConfig` type or asset exists, and its structure (one asset vs a root with per-system sections) is not decided.
     The ledger is finished and takes the table as input; the 3 BASELINE values (DL-213) are deliberately **not** written in code.
     **Options:** (a) one `TuningConfig` ScriptableObject with all sections; (b) a root `TuningConfig` referencing per-system section
     assets, e.g. `MeritConfig` with a `List<MeritAwardDefinition>` (P1-04 allows sub-files if no two sources conflict); (c) a standalone
     `MeritConfig` now, folded into P1-04 later (risks two config patterns). **Recommendation:** (b), done as the next small P1-04 step:
     add the config types, create the assets through the Unity Editor (MCP) with each value's status label, and wire `MeritLedger` to
     `MeritConfig`. That completes P1-27 without duplicating values.
  3. **Award ID strings:** `D1_MERIT_BAO_SEAT_GIVEN`, `D1_MERIT_KHANH_ENDING_1`, `D1_MERIT_KHANH_ENDING_2` are PROPOSED (no source
     defines them; [ST-06](#st-06) item 4). They are now constants in `MeritAwards.cs`. Approve or rename?
  4. **Implementation placement (TA-12 follow-up):** StoryState, ConditionEvaluator and MeritLedger are in `Scripts/Systems/` with
     namespace `CongQuaExpress.Systems` (consistent with DL-420 "merit" and DL-440 contract placement). **Recommendation:** accept as PROVISIONAL.
- **Unchanged and still open:** what sets `D1_KHANH_CONNECTED` ([ST-01](#st-01)); [ST-06](#st-06) items 1 – 3; [ST-07](#st-07). The
  girlfriend flags `D1_GF_MEETING_INFO`, `D1_GF_STUDY_ABROAD`, `D1_GF_BREAKUP_INTENT` and `D1_GF_STORY_DISCOVERED` are approved IDs
  (DL-114, DL-123); where they are set is P1-34's work. No flag exists for "biết bạn gái đang ở toa khác" (TBD, ST-01).
- **Affects:** P1-04, P1-24 – P1-27, P1-33 – P1-36, P1-41. **Blocks:** item 2 blocks P1-27's award table and therefore P1-27 completion;
  items 1, 3 and 4 block nothing technically but are needed before the work package is accepted.

<a id="ta-16"></a>
### TA-16: P1-24 review items — **Resolved → DL-450 (v1.2 frozen), DL-451 (deferrals) (2026-11-20)**
- **Known:** P1-24 is implemented with the JSON format (DL-447) and the explicit SetFlag value / single-string args rules (DL-448)
  ([ARCHITECTURE §1.7](../Technical/ARCHITECTURE.md#17-p1-24-implementation-record)).
- **Decisions (user, 2026-11-20):** item 1 → **DL-450**: v1.2 approved and frozen, with the shared contract limited to the schema,
  its validation rules and `DialogueDefinition` / `DialogueNode` / `DialogueChoice` (reusing `DialogueEffect`); the loader, its result
  and issue types, `DialogueLibrary` and the JSON mirror types stay P1-24 implementation details. Items 2 – 5 → **DL-451**: kept
  deferred, still undecided (the deferral is the decision; the questions themselves remain open for their tasks). The questions as
  asked are kept below.
- **Questions as asked:**
  1. **Contract v1.2:** approve the additive §5 additions in SHARED_INTERFACES (schema rules; `DialogueDefinition`, `DialogueNode`,
     `DialogueChoice`, `DialogueLoader`, `DialogueLoadResult`, `DialogueIssue`, `DialogueLibrary`)? P1-25 will build on them.
     **Recommendation:** approve. → *Resolved, DL-450 (narrowed scope, see above).*
- **Deferred to later tasks (DL-451; not decided, recorded so nothing is invented):**
  2. **Where the game's dialogue files live and how the runner finds them** (e.g. `Assets/_Project/Data/Dialogue/*.json` plus a catalog
     asset listing the TextAssets). Decide with the first real data (P1-32) or the runner (P1-25). Until then the only JSON file is
     test data under `Tests/EditMode/TestData/`.
  3. **Protagonist thoughts after a choice** (GDD "Hiển thị suy nghĩ", e.g. §8.1 Option A): not dialogue lines. The schema can express
     them as a `Command` effect with the thought text as `args`, without a schema change; whether that is the mechanism, and how the
     thought view closes ([GD-08](#gd-08)), is decided in P1-25 / P1-32. *(Close rule since resolved: DL-455. The trigger mechanism
     is still deferred.)*
  4. **First-use tutorial text** before Investigate (GDD §8.1 Option C): UI / Investigate (P1-30/P1-31), not dialogue data.
  5. **Actual Báo and Khánh dialogue data:** owned by P1-32 and P1-34.
- **Update 2026-11-21 (still not decided):** the Báo package proposes answers for items 2 – 4 (item 2: `Assets/_Project/Data/Dialogue/`;
  item 3: a `SHOW_THOUGHT` command whose argument is the verbatim thought text, run after `DialogueEnded` per DL-473; item 4: a banner in
  Focus View on the first Investigate session of a run). Review in [TA-19](#ta-19). Item 5 for Báo is P1-32 in that package.
  *Decided for Báo 2026-11-21:* item 2 → `Data/Dialogue/` (DL-475, DL-477); item 4 → Focus View banner (DL-477); item 3 → the
  `SHOW_THOUGHT` command (DL-481). For Khánh (P1-34) items 2 – 3 stay deferred (not decided).
- **Affects:** P1-24, P1-25, P1-30 – P1-32, P1-34. **Blocks:** nothing now. Item 2 must be decided before the runner (P1-25) loads
  real data; item 3 together with GD-08.

<a id="ta-17"></a>
### TA-17: Dialogue & UI work package review items (P1-21, P1-22, P1-23, P1-25) — **Resolved → DL-453 – DL-459 (2026-11-20)**
- **Decisions (user, 2026-11-20, after a manual test of `DialogueUI_Test`):** item 1 → **DL-453** (v1.3 frozen; scope reviewed: `INotificationView`
  and `IThoughtView` shared, `UiPointerGuard` kept as an implementation detail, the "ignore world clicks over UI" rule shared); item 2 →
  **DL-454**; item 3 → **DL-455** (GD-08 resolved); item 4 → **DL-456**; item 5 → **DL-457**; item 6 → **DL-458** (toast duration value
  stays PROPOSED); item 7 → **DL-459** (PROVISIONAL). The original questions are kept below.
- **Known:** implemented on `feature/p1-21-22-23-25-dialogue-system` (DL-452); record in
  [ARCHITECTURE §1.8](../Technical/ARCHITECTURE.md#18-dialogue--ui-work-package-record-p1-21-p1-22-p1-23-p1-25). Every item below is
  implemented as described and stays **PROPOSED** until the user decides.
- **Needs the user's decision:**
  1. **Contract v1.3:** approve `INotificationView`, `IThoughtView` and `UiPointerGuard` with the P1-19 rule (SHARED_INTERFACES §11)?
     **Recommendation:** approve; they are additive and have named consumers.
  2. **Vietnamese font ([TA-06](#ta-06)):** Liberation Sans from TMP's essential resources, static atlas. **Recommendation:** approve for
     Prototype 1 (no new package, OFL licence, coverage verified). Importing TMP's essential resources added `Assets/TextMesh Pro/`
     (Unity's own content, including `TMP Settings.asset`); the TMP default font settings were not changed.
  3. **Thought close ([GD-08](#gd-08)):** click anywhere, Space or Enter; no timed close. **Recommendation:** approve as the Prototype 1
     behaviour.
  4. **Dialogue advance by click:** a click **anywhere** on the dialogue overlay advances (the source says "click"; the area is not
     specified). Choices: left click only; Space/Enter never pick a choice. **Recommendation:** approve.
  5. **Runner edge case:** a node whose choices are all hidden by conditions behaves as a last node (Advance ends the dialogue; a
     warning is logged). **Recommendation:** approve; it prevents a stuck dialogue without inventing a story rule.
  6. **Toast policy:** one toast slot; a new message replaces the current one and restarts the duration (1.2 s, PROPOSED in P1-21, in
     `UiConfig.asset`, unscaled time). **Recommendation:** approve.
  7. **Test tooling placement:** test-scene scripts in `Scripts/DevTools/` (`DialogueUiTestHarness`, `WorldClickProbe`,
     `LoggingCommandRegistry` test double) and the scene `Scenes/Test/DialogueUI_Test.unity` (not in the build list). UI scripts in
     `Scripts/UI/`, namespace `CongQuaExpress.UI` / `CongQuaExpress.DevTools`. **Recommendation:** accept as PROVISIONAL (TA-12 follow-up).
- **Deferred, not decided here:** how a thought is triggered from dialogue data (DL-451 item 3), the dialogue catalog / loading strategy
  for the game (DL-451 item 2), wiring the Too Far toast to the router (P1-20), Main-scene integration (P1-44 / P1-45).
- **Affects:** P1-19 – P1-23, P1-25, P1-30, P1-32, P1-44, P1-45. **Blocks:** nothing now (resolved). *Originally:* item 3 blocked P1-23 completion; item 1 blocked the v1.3 freeze;
  items 2, 4 – 7 block final acceptance of P1-21 / P1-22 / P1-25 but no implementation.

<a id="ta-18"></a>
### TA-18: First playable train slice review items — **Resolved → DL-466 (items 1 – 5, 7), DL-467 (item 6) (2026-11-20); item 8 closed (2026-11-21)**
- **Known:** the train-slice work package ([ARCHITECTURE §1.9](../Technical/ARCHITECTURE.md#19-first-playable-train-slice-record-p1-02--p1-04-p1-08--p1-10-p1-12--p1-20))
  implements existing contracts only; SHARED_INTERFACES v1.3 is unchanged. The gameplay proposals are listed under GD-05, GD-09, GD-10,
  GD-11, GD-13, GD-14, GD-15 and TA-14 item 2. The items below are technical choices Claude made for the implementation (all PROPOSED).
- **Review items:**
  1. **Code placement** (TA-12 follow-up): stamina in `Player/`; camera follow/override and `CameraConfig`, `TimerConfig` in `Systems/`;
     `InteractionConfig`, `InvestigateConfig`, picking/router in `Interaction/`; `NpcDialogueHandler` in `Dialogue/`; train, seats, seat setup
     and markers in `Train/`; NPC placeholders in `NPC/`; values as `TunedFloat` / `TunedBool` (value + status + source) in `Core/`.
  2. **ID formats:** door/window/connector anchors `T1-D2`, `T1-W3`, `T1-C1`; markers `MK_…`; NPC IDs `NPC_PINK_HAIR_GIRL`, `NPC_CHUONG`,
     `NPC_BAO`, `NPC_TAN`, `NPC_KHANH`, `NPC_KHANH_GIRLFRIEND`; background passengers `BG_T<car>_<seat>`.
  3. **Seat setup as data:** `Data/SeatSetup_Day1.asset` (ScriptableObject, DL-303); `SeatRegistry.Reserve` and `PlaceInitial` stay
     implementation members, not contract members.
  4. **Carriage geometry lives in the prefab** (anchors editable in the Editor), not in a ScriptableObject; connector stub 1.3 u taken from the
     Rev B drawing (*INFERRED*).
  5. **Test tooling:** `TrainSlice_Test.unity` (not in the build list), `TrainSliceTestHarness` (DevTools), the test NPC `TEST_NPC_T1` on
     T1-06 mapped to the sample dialogue, F1 – F4 debug keys, placeholder sprite `Art/Placeholder/WhiteSquare.png`.
  6. **Unity's re-serialization of `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset`** (third-party TMP asset, format
     upgrade written while TMP world text was created). **Recommendation:** discard it (with Unity closed, per CLAUDE.md) and do not commit it.
     *Audit 2026-11-20 (CONFIRMED by inspection):* TMP's own essential-resources font, not project-created; only `TMP Settings.asset`
     references it; serialization-only change (250 characters/glyphs, atlas texture, objects and GUIDs identical before and after). Unity may
     write the same upgrade again whenever TMP world text is created; if it keeps coming back, the alternative is to commit it once as a
     separate "TMP asset format upgrade" change.
  7. The "exactly one GameStateHost per scene" check (DL-439) logs an error in `Awake`; it does not destroy the extra host.
  8. **Package changes outside the work package (found 2026-11-20):** `Packages/manifest.json` / `packages-lock.json` now add
     `com.unity.ai.assistant` 2.22.0-pre.1 (a pre-release) and `com.unity.ai.inference` 2.6.1 with dependencies, and move the
     `com.unity.pipeline` entry. Made after the work package's last change, not by it; no approval is recorded (CLAUDE.md requires one).
     **Recommendation:** keep them out of the train-slice commit. If you want the AI Assistant, approve and commit it separately (and note it
     in DECISION_LOG like DL-425); otherwise remove it through the Package Manager, not by editing the files.
     *Update 2026-11-20 (inspection, Unity closed):* the packages also wrote, at the Editor quit, `ProjectSettings/EditorBuildSettings.asset`
     (new `com.unity.dt.app-ui` config object, asset inside the package cache), `ProjectSettings/ProjectSettings.asset` (Standalone scripting
     defines `SENTIS_ANALYTICS_ENABLED;APP_UI_EDITOR_ONLY`; HEAD has none) and the untracked
     `ProjectSettings/Packages/com.unity.ai.assistant/Settings.json` (default values only); plus git-ignored `UserSettings/AI.*` files. Nothing
     in `Assets/` or project code references these packages. All of these stay out of the train-slice commit; the removal plan (restore the four
     tracked files to HEAD with Unity closed, delete the untracked settings folder, reopen Unity and verify) awaits the user's approval.
     *Item 6 done:* the TMP font asset was re-verified (format-only) with Unity closed and restored to HEAD (`git restore` of that one file).
- **Recommendation:** accept items 1 – 5 and 7 as PROVISIONAL; discard item 6; decide item 8 separately. → *Decided 2026-11-20: items 1 – 5 and 7 accepted as PROVISIONAL (DL-466); item 6 discarded (DL-467); item 8 kept out of the train-slice commit, removal plan pending (DL-467).* **Blocks:** nothing; affects the
  commit of this work package.
- **Item 8 closed (2026-11-21):** the removal was carried out as planned (record: [ARCHITECTURE §1.9](../Technical/ARCHITECTURE.md#19-first-playable-train-slice-record-p1-02--p1-04-p1-08--p1-10-p1-12--p1-20):
  the four tracked files restored to HEAD, `ProjectSettings/Packages/com.unity.ai.assistant/` removed, EditMode 247 / 247). Verified at `d8413ee`
  (after PR #10): `Packages/manifest.json` and `packages-lock.json` contain no `com.unity.ai` entry. The train slice was merged into `main` via
  PR #10 (`4e32de2`, merge `d8413ee`).

<a id="ta-19"></a>
### TA-19: Báo First Event & Investigation package: proposals awaiting review — **Resolved → DL-475 – DL-484 (2026-11-21)**
- **Final decisions (user, 2026-11-21):** item 1 → **DL-480** (v1.4 frozen); item 4 → **DL-481** (the four command IDs and arguments);
  item 10 → **DL-482** ([GD-11](#gd-11) resolved); item 11 → **DL-483**: the recommendation below (keep values applied at choice time) is
  **superseded**: option A writes nothing at choice time; `D1_BAO_SEAT_GIVEN` and +1 Merit are written only after `CompleteTransfer`
  returns `Accepted`; no rollback system; item 12 → **DL-484** (steps approved, timeouts configurable). Nothing in TA-19 is open. What stays
  deferred is listed in [ARCHITECTURE §1.10](../Technical/ARCHITECTURE.md#110-báo-first-event--investigation-package-plan-p1-23-p1-28--p1-33)
  ("Deferred").
- **Review decisions (user, 2026-11-21):** items 2 – 3 → **DL-475**; item 4 → the `Aborted` proposal is **superseded by DL-476** (pending
  transitions are discarded, the event recovers safely), the command ID strings stay open; items 5 – 9 → **DL-477** (PROVISIONAL);
  safety requirements → **DL-479**; attempts → **DL-478** ([GD-16](#gd-16)). Items 1 and 10 stay open; items 11 – 12 are new. The
  original questions are kept below.
- **Known:** decided for this package: DL-468 (scope, order), DL-469 (`BaoEvent_Test.unity`, no Main scene), DL-470 (v1 – v1.3 unchanged,
  v1.4 additive and limited), DL-471 (incorrect investigation), DL-472 (`CancelTransfer` implementation-only), DL-473 (transitions after
  `DialogueEnded`), DL-474 (station-arrival stub). Plan: [ARCHITECTURE §1.10](../Technical/ARCHITECTURE.md#110-báo-first-event--investigation-package-plan-p1-23-p1-28--p1-33).
  Contract: [SHARED_INTERFACES §12](../Technical/SHARED_INTERFACES.md#12-báo-package-contracts-v14) (v1.4, frozen by DL-480).
- **Needs the user's decision (each PROPOSED; recommendation given):**
  1. **Contract v1.4 freeze** (`INpcMover`, `IInvestigateSession`, `SpotState`, `SpotResult`, `EventRunState`; SHARED_INTERFACES §12).
     **Recommendation:** approve before Phase 2; the C# contract files are written only after that.
  2. **Báo dialogue layout:** two JSON files, `D1_BAO_INTRO` (GDD §8.1 lines 1 – 2) and `D1_BAO_REQUEST` (line 3 as the choice node, the
     choices and their outcome lines). After Investigate, `D1_BAO_REQUEST` starts again, so only line 3 is repeated. This avoids a
     "start at node" API. **Recommendation:** approve.
  3. **Speaker label for the protagonist's lines:** the dialogue schema requires a speaker on every node. The GDD labels these lines **"NVC"**
     and gives the protagonist no name. **Recommendation:** "NVC" (the GDD's own label, nothing invented). Alternatives need new text.
  4. **Command IDs and arguments** (the list belongs to P1-28; SHARED_INTERFACES §6 left it TBD): `BAO_GIVE_SEAT`, `BAO_LEAVE`,
     `OPEN_INVESTIGATE` (argument: NPC ID, e.g. `NPC_BAO`), `SHOW_THOUGHT` (argument: the verbatim thought text from the data, e.g. Branch A
     "Chắc mình nên đi coi mấy toa khác còn ghế không."). All four are queued and run after `DialogueEnded` (DL-473). ~~**On
     `DialogueEndReason.Aborted`:** run the queued requests anyway, because the choice's flags and Merit were already applied and the world
     must match them.~~ ***Superseded by DL-476:*** *on `Aborted` the queued requests are discarded and the event recovers to a safe state.*
     **Recommendation (still open for the ID strings and arguments):** approve. This also answers [TA-16](#ta-16) item 3 (thought after a choice).
  5. **Focus View rules (P1-30 / P1-31):** camera override pushed onto the NPC (size in `InvestigateConfig`) plus a screen-space overlay;
     spot regions in NPC-local coordinates from the spot data; hold with the left mouse button through the UI; release or leaving the spot
     cancels; an investigated spot cannot be held again; while a thought is open, holds are ignored and ESC closes the thought first;
     leaving Focus View returns to Báo's choices (`D1_BAO_REQUEST`). **Recommendation:** approve.
  6. **Tutorial and info display:** the first-use tutorial "Bạn có thể chọn Investigate để quan sát kĩ hơn về nhân vật này." as a banner in
     Focus View on the first Investigate session of a run; the watch info "300m trong ngày hôm nay." as an info line shown before the watch
     thought. Both verbatim from GDD §8.1. **Recommendation:** approve ([TA-16](#ta-16) item 4).
  7. **Spot data format:** one JSON TextAsset per investigate set (`Data/Investigate/BAO.json`): spot ID, region, clue or not, info text,
     thought text, SetFlag effects only (AwardMerit rejected at load: Investigate never awards Merit). Same reasons as DL-447.
     **Recommendation:** approve.
  8. **Story systems host:** a production `StorySystemsHost` (`Scripts/Systems/`) builds StoryState, MeritLedger, DialogueLibrary,
     DialogueRunner, CommandRegistry and EventDirector for a scene. Today only DevTools harnesses build them; P1-45 needs a production host.
     **Recommendation:** approve.
  9. **Code and data placement:** `Systems/` EventDirector, CommandRegistry, Báo flow, story host; `NPC/` mover; `Interaction/` Investigate
     logic and spot loader; `UI/` Focus View; `DevTools/` station stub; data in `Data/Dialogue/` and `Data/Investigate/` ([TA-16](#ta-16)
     item 2). **Recommendation:** accept as PROVISIONAL (TA-12 follow-up).
  10. **Báo staging and edge cases:** [GD-11](#gd-11) proposals 1 – 5. **Recommendation:** approve as PROVISIONAL / BASELINE FOR TESTING.
  - *Status 2026-11-21: items 2 – 3 decided (DL-475); item 4 partly (DL-476; IDs open); items 5 – 9 decided (DL-477). Items 1 and 10 open.*
  11. **(new, 2026-11-21) Choice effects after an abort or a failed transition.** `SetFlag` / `AwardMerit` run at choice time (P1-25,
      unchanged), before the transition. If the dialogue is aborted or `BAO_GIVE_SEAT` fails, the world is made safe (DL-476, DL-479) but
      the flags and Merit already applied stay (for example `D1_BAO_SEAT_GIVEN` and +1 while the player keeps the seat). `IMeritLedger` has no
      remove operation; flags could be reset with `IStoryState.Set(flag, false)`. Aborts happen only through `IDialogueRunner.Abort`, the
      runner's `OnDisable` (scene teardown) or a bug, never in normal play. ~~**Recommendation:** keep the applied values, log an error naming
      them, and mark the event `Done` (no retry); do not add rollback code or move effects out of the dialogue data.~~
      ***Superseded by DL-483 (user's required correction):*** *option A carries no SetFlag / AwardMerit effect; the Báo flow writes
      `D1_BAO_SEAT_GIVEN` and awards `D1_MERIT_BAO_SEAT_GIVEN` only after `CompleteTransfer` returns `Accepted`; a failure or an abort before
      that writes neither; no rollback system (premature writes are prevented). "No retry" and "event `Done`" stay (DL-484).*
  12. **(new, 2026-11-21) Approve the proposed safety steps** of SHARED_INTERFACES §12 ("Command and event safety"): the `BAO_GIVE_SEAT`
      step table, `BAO_LEAVE` fallback (`Remove` at once), the recovery list, the "no retry after abort" rule, and two safety timeouts
      (stand-up confirmation, Báo arrival; values PROPOSED in config). **Recommendation:** approve.
- **Configuration only (PROPOSED values, no decision needed now):** Báo walk speed, stub delay, Báo stop offset, Focus View camera size,
  the two safety timeouts. The spot hold (0.4 s) already exists in `InvestigateConfig`; the attempt budget (2) is BASELINE (DL-478).
- **Affects:** P1-23, P1-28 – P1-33. **Blocks:** nothing now. *(Originally: item 1 Phase 2 code; items 2 – 4 P1-32 data and P1-28
  commands; items 5 – 7 P1-30 / P1-31; item 8 P1-33 wiring; items 10 – 12 P1-33.)* The configuration values above get their PROPOSED
  starting values in the phase that creates them (DL-484).

---

## 5. Unity Editor and project configuration decisions

<a id="cfg-01"></a>
### CFG-01: Official game title — **Resolved → DL-012**; Player Settings follow-up **deferred to P1-52 (DL-414)**
- **Remaining:** Player Settings `productName` is "3 Ngay Len Dinh" (ASCII) and `companyName` is "DefaultCompany". Should the build use
  "3 Ngày lên đỉnh" with diacritics? This is a ProjectSettings change that needs approval. Left unchanged until P1-52 (DL-414).
  Note: the code namespace is `CongQuaExpress` (DL-404), which is independent of the product name.

<a id="cfg-02"></a>
### CFG-02: Formal engine/version confirmation (P1-01) — **Resolved → DL-401**
The user formally confirmed Unity 6000.6.9f1 and Windows PC on 2026-11-19, supported by the P1-01 audit
([ARCHITECTURE §1.3](../Technical/ARCHITECTURE.md#13-p1-01-audit-record)). Conflict C-17 resolved.

<a id="cfg-03"></a>
### CFG-03: Replace the template input actions (P1-05) — **Resolved → DL-406 – DL-409, DL-417, DL-419 (PROVISIONAL)**
- **Player input:**
  - A/D (+ Left/Right arrows): horizontal movement.
  - Hold W (+ Up arrow, same hold behaviour): stand, timed in code.
  - S (+ Down arrow): sit.
  - **Space and Enter: Advance.**
  - Mouse position + left click. No E.
- **UI map:**
  - Point, Click.
  - Cancel = Escape.
  - Submit without an Enter binding.
  - Navigate without WASD/arrows.
  - RightClick, MiddleClick, ScrollWheel and TrackedDevice* removed.
- **Asset:** only the Keyboard&Mouse scheme; Gamepad, Touch, XR, Joystick and Pen removed.
- **Wiring:** `InputActionReference`; no generated class.

<a id="cfg-04"></a>
### CFG-04: Layers, sorting layers, tags — **Resolved → DL-410, DL-411, DL-418, DL-422 (PROVISIONAL)**
Layers `Player`, `NPC`, `World`, `Interactable`, `Decorative`, with the assignment rules in DL-418. Sorting order back to front: `Default`, `Background`,
`Environment`, `DecorativeSeats`, `Characters`, `Foreground`. No tags were requested.

<a id="cfg-05"></a>
### CFG-05: Build Settings scene list — **Resolved → DL-415 (PROVISIONAL)**
`Main.unity` first; SampleScene removed from the list once Main exists; SampleScene asset kept.

<a id="cfg-06"></a>
### CFG-06: Git workflow and committing source files — **Partly resolved**
- **Resolved:** the source files were committed with the docs in `b0fea4f` and pushed on `docs/project-foundation`. P1-05 works on
  the local branch `feature/prototype1-foundation` (DL-402).
- **Open:** a general branch-per-task convention, and when/how `feature/prototype1-foundation` is published. Pushing it needs the user's approval.
- **[Update 2026-11-19]** P1-05 was actually implemented on `feature/p1-05-project-setup` (DL-424), which follows a per-task naming
  pattern *(INFERRED)*. Still open: whether that becomes the convention, a commit-message convention, and when this branch is
  committed, pushed and merged (each needs the user's approval).
