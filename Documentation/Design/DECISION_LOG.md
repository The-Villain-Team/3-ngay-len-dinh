# Decision Log

> **What belongs here:** decisions that have actually been made, either approved by the user (the
> decision-maker, DL-004), established in [CLAUDE.md](../../CLAUDE.md), or stated as requirements in a source
> document in [`Documentation/Source/`](../Source/). Recommendations and unresolved items stay in
> [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md).
>
> **Status labels used in this file:**
>
> | Label | Meaning |
> |---|---|
> | **CONFIRMED** | Stated as a requirement in a source, or explicitly decided by the user |
> | **PROVISIONAL** | Approved direction, open to review later; not a frozen contract |
> | **BASELINE FOR TESTING** | Approved starting value for the first implementation/playtest; expected to change; must stay configurable |
>
> PROPOSED / TBD / INFERRED items never appear here as decisions. Where a decision depends on an inferred
> detail, the detail is marked *(INFERRED)* inline.
>
> **Rules:** never delete an entry. If a decision changes, add a new entry and mark the old one
> "Superseded (in part) by DL-xxx". Source documents are never edited; where a user decision overrides a source
> statement for Prototype 1, the conflict is listed in
> [OPEN_QUESTIONS.md § Source conflicts](OPEN_QUESTIONS.md#source-conflicts).
>
> **Precedence for Prototype 1:** explicit user decision > handoff task text > GDD > Rev B layout. Source
> text stays intact and traceable.

## 1. Project & process decisions

| ID | Topic | Decision | Reason (if known) | Affects | Status / source |
|---|---|---|---|---|---|
| DL-001 | Execution arrangement | For the current stage the user is the sole executor of all 52 Prototype 1 tasks. Original Member A/B ownership is preserved as source information only. The roadmap is optimized for one developer working sequentially. | Other members are unavailable. A future team structure is not assumed. | EXECUTION_ROADMAP, TASK_INDEX, CLAUDE.md | CONFIRMED: user, 2026-11-18 |
| DL-002 | Source of task definitions | The handoff is stored as `Documentation/Source/Prototype1_Notion_Handoff.docx` (renamed from `Cong_Qua_Express_Prototype1_Notion_Handoff_VI_Detailed (1).docx`, byte-identical, SHA-256 `e48a2c4c…0f51a08c6f`). It is the primary source for task definitions. | Single source in the repo | TASK_REFERENCE, all docs | CONFIRMED: user, 2026-11-18 |
| DL-003 | Live task status | Notion remains the authoritative source for live task status. Repository docs do not track completion. | Task tracking is maintained outside the repo | TASK_INDEX | CONFIRMED: CLAUDE.md; user, 2026-11-18 |
| DL-004 | Decision authority | The user is the decision-maker. Claude proposes and records, but does not decide design or architecture. | – | All | CONFIRMED: user, 2026-11-18 |
| DL-005 | Unity version | Everyone uses Unity **6000.6.9f1** exactly. | Avoid project upgrades and serialization drift | All | CONFIRMED: CLAUDE.md. *Formal P1-01 confirmation is tracked separately in [CFG-02](OPEN_QUESTIONS.md#cfg-02).* |
| DL-006 | Render pipeline | Universal 2D / URP with the 2D Renderer. Pipeline assets stay in `Game/Assets/Settings/`. | – | All rendering | CONFIRMED: CLAUDE.md |
| DL-007 | Input API | New Input System only. The legacy `UnityEngine.Input` API must not be used. | – | P1-05, P1-12, P1-13, P1-19, P1-22, P1-30 | CONFIRMED: CLAUDE.md |
| DL-008 | Serialization & play mode | Visible meta files; Force Text; Domain Reload and Scene Reload **enabled**. Do not change without agreement. | Mergeable YAML; predictable static state | All scripts with static state | CONFIRMED: CLAUDE.md |
| DL-009 | Git hygiene | LF normalization via `.gitattributes`; no Git LFS; no Unity Smart Merge. Commit `.meta` with assets. Move/rename/delete assets only inside Unity. | – | All | CONFIRMED: CLAUDE.md |
| DL-010 | Content location | Team content goes in `Game/Assets/_Project/`. `Settings/` stays in place. Third-party content in its own root folder. | – | P1-05 | CONFIRMED: CLAUDE.md |
| DL-011 | Git safety | Never commit, push, merge, rebase, publish a branch or create a PR without explicit approval. No destructive Git commands. | User controls the repo via GitHub Desktop | All | CONFIRMED: CLAUDE.md |
| DL-012 | Official title | The official game title is **"3 Ngày lên đỉnh"**. The source documents (handoff, GDD, Rev B layouts) use **"CÔNG QUẢ EXPRESS"**. Their content and filenames are preserved unchanged, and the source name is treated as the name used in those documents. | Resolves [CFG-01](OPEN_QUESTIONS.md#cfg-01) | PROJECT_BRIEF, CLAUDE.md, P1-52 | CONFIRMED: user, 2026-11-18. *Player Settings `productName` is still "3 Ngay Len Dinh" (no diacritics); any change is a P1-52/CFG-01 follow-up.* |
| DL-013 | Additional sources | `Documentation/Source/GDD - Ngày 1.docx` (GDD Day 1, Draft v0.95, "Pending Final GD/PM Review") and `Documentation/Source/CarriageLayouts/` (Rev B, 14/11/2026, "CHỜ GAME DESIGNER DUYỆT · CHƯA CHỐT": `index.html` + 8 SVG sheets) are stored unchanged (hash-verified). The Q1 decision list is still unavailable and is not reconstructed. | Sources added by the user | All design docs | CONFIRMED: user, 2026-11-18 |
| DL-014 | Status labels | Documentation uses CONFIRMED, PROVISIONAL, BASELINE FOR TESTING, PROPOSED, TBD, INFERRED (definitions in CLAUDE.md and the header above). | Distinguish approved-but-revisable items | All docs | CONFIRMED: user, 2026-11-18 |

## 2. Prototype 1 requirements stated in the handoff (and GDD)

| ID | Topic | Decision (as stated) | Affects | Source / status |
|---|---|---|---|---|
| DL-101 | Scope | Greybox Playable Slice on PC: four connected cars, Player/Camera/Seat/Interaction, Dialogue/StoryState/Merit, Báo event, Khánh & girlfriend story with two Endings, Timer/Train Journey/Stamina/HUD/Day Result, Integration and QA. | All | Handoff §1 |
| DL-102 | Exclusions | Out of scope: Quân and the followed girl, Chương, the worker, extra interactive cameos, the full NPC Event Schedule. Tân and Ánh Dương at most as static markers. P1-11 is optional. *The GDD describes these for MVP 1.0; the handoff scope applies to Prototype 1.* | P1-10, P1-11, P1-28 | Handoff §1, P1-11, P1-28 |
| DL-103 | No schedule data | No timeline, hours, per-day workload, or deadlines. Deadline "Not set". | Planning docs | Handoff §1 |
| DL-104 | Greybox quality bar | Neutral materials and simple shapes. No final art or polish. The build is not delayed for art. | P1-08, P1-52 | P1-08, P1-52; GDD §1.2, §13.1 |
| DL-105 | Input set | Basic input actions: WASD/arrows, left mouse, Space/Enter, ESC. **No E binding** for interaction. *Superseded in part by DL-202/DL-203: the meaning of W/A/S/D is now defined there. The E ban is unchanged. Arrow keys: [GD-10](OPEN_QUESTIONS.md#gd-10).* | P1-05, P1-12, P1-19, P1-22 | P1-05, P1-03, P1-19; GDD §4.1 |
| DL-106 | No auto-targeting | Never auto-select the nearest NPC or another target. Clicks act only on the clicked target. Too far → message, no auto-walk. | P1-19, P1-20 | P1-03, P1-19, P1-20; GDD §5.1 (CONFIRMED there) |
| DL-107 | Too Far text | Exact text: "Nhân vật đang ở quá xa." | P1-20, P1-21 | P1-20, P1-21; GDD §5.1 |
| DL-108 | Car composition | Four connected cars, each with 12 seats (2 + 4 + 4 + 2) and 3 door positions, a corridor, windows, Seat Anchors and Door Anchors. *DL-201 places all 12 gameplay seats in one row.* | P1-08 – P1-10, P1-18 | P1-02, P1-08; GDD §3.3, §14.7 (3 doors "tạm thời") |
| DL-109 | Seat IDs | Stable IDs in the form `T<car>-<seat>` (example `T1-04`), unique across cars. *Numbering order: DL-205.* | P1-09, P1-18 | P1-09; Rev B Sheet 1 |
| DL-110 | Seat ownership | SeatSystem is the single source of truth for occupants. Player holds a `CurrentSeat` reference only. Seat states: Free, Occupied by Player, Occupied by NPC, Reserved. Operations TryOccupy / Release / Transfer. Transfer completes only after Player reports stand-up completion. `PlayerFirstSit` fires once per run. *Because the player now starts seated (DL-206), the meaning of "first sit" is open: [GD-09](OPEN_QUESTIONS.md#gd-09).* | P1-06, P1-14, P1-18, P1-33 | P1-06, P1-14, P1-18; GDD §5.5 |
| DL-111 | Single InputLock | One GameState/InputLock module (modes: Gameplay, Dialogue, FocusView, Cutscene/Ending + transitions). Locks are acquired by reason and don't override each other. Other systems must not implement a second InputLock. | P1-07 and consumers | P1-07; GDD §4.5 |
| DL-112 | Dialogue controls | Several dialogue boxes in sequence. No auto-advance. Advance with click, Space or Enter. Choices with left click. UI never evaluates conditions or flags. | P1-22, P1-25 | P1-22; GDD §4.1, §13.1 |
| DL-113 | Dialogue data | Content is separate from code. Node schema: ID, speaker, text, next node, choices (each with condition and effects/commands). Approved Vietnamese text, punctuation and ellipses preserved exactly. The approved Prototype 1 dialogue text is in GDD §8.1, §8.8, §8.9, §9.1. | P1-24, P1-32, P1-34 | P1-24; GDD Part 8 principle |
| DL-114 | Story flag IDs | `D1_BAO_SEAT_GIVEN`, `D1_BAO_SEAT_REFUSED`, `D1_BAO_WATCH_FOUND`, `D1_BAO_EXPOSED`, `D1_KHANH_PROPOSAL_INFO` (after "Thời gian..."), `D1_KHANH_MEETING_INFO` (after "Địa điểm..."), `D1_GF_MEETING_INFO`, `D1_GF_STUDY_ABROAD`, `D1_GF_BREAKUP_INTENT`, `D1_KHANH_STORY_DISCOVERED`, `D1_GF_STORY_DISCOVERED`, `D1_KHANH_PROPOSAL_ENDING`, `D1_KHANH_OPEN_ENDING`. No new flag IDs without approval. *Extended by DL-215 (`D1_KHANH_CONNECTED`, from GDD §10.4).* | P1-26, P1-32 – P1-36 | P1-32 – P1-36; GDD §10.4 |
| DL-115 | Merit | Ledger by award ID. Each award applies once (no re-award on replay or re-investigation). Daily Merit = Total Earned − Total Lost. Investigate never awards Merit. Values: Báo seat given +1, Ending 1 +3, Ending 2 +1. *Superseded in part: the values are BASELINE FOR TESTING (DL-213), and the Ending 2 award timing is DL-214.* | P1-27, P1-33, P1-36, P1-41 | P1-27; GDD §11.1 – §11.3 |
| DL-116 | Reward eligibility | Threshold **7** Merit, never lowered. Normal Prototype 1 play reaches at most 4, so a debug/test mode must prove both outcomes. No specific reward is created. | P1-41, P1-43, P1-50 | P1-41; GDD §11.1 (CONFIRMED there), §11.4 |
| DL-117 | Báo event | Báo is always the first NPC to ask for a seat and the event runs once. Branch A give seat (+1 baseline, `D1_BAO_SEAT_GIVEN`); B refuse (0, `D1_BAO_SEAT_REFUSED`); C Investigate; Expose only after `D1_BAO_WATCH_FOUND`, Báo leaves, player keeps seat, `D1_BAO_EXPOSED`, Merit unchanged. Three spots with the exact thought texts given in P1-32 / GDD §8.1. *Trigger: DL-209.* | P1-32, P1-33, P1-48 | P1-32, P1-33; GDD §6.3, §8.1 |
| DL-118 | Ending rules | Ending 1 only when "Hãy cầu hôn cô ấy đi" is chosen (`D1_KHANH_PROPOSAL_ENDING`). Ending 2 only if Ending 1 has not triggered **and** at least one side was discovered; plays at An Phú (`D1_KHANH_OPEN_ENDING`). Never both. A story ending does not end the train journey. Ending 2 visuals: two characters facing each other, seen through the window, no dialogue/subtitles/revealing actions. *Superseded in part by DL-214: the Ending 2 Merit award timing.* | P1-35 – P1-38 | P1-36, P1-38; GDD §9.1 – §9.3 (§9.2 CONFIRMED there) |
| DL-119 | Journey | 14 stations in order: Bến Thành, Nhà hát Thành phố, Ba Son, Công viên Văn Thánh, Tân Cảng, Thảo Điền, An Phú, Rạch Chiếc, Phước Long, Bình Thái, Thủ Đức, Khu Công nghệ cao, Đại học Quốc gia, Bến xe Suối Tiên. An Phú is intermediate. The final station leads to Day End. | P1-40, P1-41 | P1-40; GDD §3.1 |
| DL-120 | Timer behaviour | Pauses during Dialogue, FocusView, Ending and mandatory transitions. Never negative, expires once. The handoff/GDD rule "starts at the player's first sit" is preserved, but with DL-206 its meaning is open: [GD-09](OPEN_QUESTIONS.md#gd-09). *Duration: DL-210.* | P1-39 | P1-39; GDD §12.2 |
| DL-121 | Stamina behaviour | Clamped 0–100. Movement still allowed at low stamina. No drain/regen during Dialogue, FocusView, Ending. *Numeric values are PROPOSED ([GD-07](OPEN_QUESTIONS.md#gd-07)).* | P1-15 | P1-15; GDD §12.1 |
| DL-122 | Data-driven tuning | Tunable values live in one shared config source and are not hard-coded across scripts. Each value carries its status. | P1-04 and consumers | P1-04 |
| DL-123 | Discovery flags | A side of Khánh's story counts as discovered when: **Khánh's side**: proposal plan **or** An Phú meeting info, i.e. `D1_KHANH_PROPOSAL_INFO` OR `D1_KHANH_MEETING_INFO` → `D1_KHANH_STORY_DISCOVERED`. **Girlfriend's side**: meeting, study abroad **or** breakup intent, i.e. `D1_GF_MEETING_INFO` OR `D1_GF_STUDY_ABROAD` OR `D1_GF_BREAKUP_INTENT` → `D1_GF_STORY_DISCOVERED`. Ending 2 condition: `D1_KHANH_PROPOSAL_ENDING = FALSE` and (`D1_KHANH_STORY_DISCOVERED` OR `D1_GF_STORY_DISCOVERED`). *Caveat: [ST-07](OPEN_QUESTIONS.md#st-07).* | P1-26, P1-34, P1-36, P1-49 | GDD §9.2 (CONFIRMED there) and §10.4 flag descriptions. Resolves [ST-02](OPEN_QUESTIONS.md#st-02) |

## 3. Prototype 1 design decisions: clarification round (user, 2026-11-18)

| ID | Topic | Decision | Status | Overrides / relation to sources | Affects |
|---|---|---|---|---|---|
| DL-201 | Gameplay seat row | Only **one** row of seats belongs to the gameplay Seat System. The opposite row is decorative scenery / NPC silhouettes representing other passengers, with **no** seat occupancy and **no** interaction. | CONFIRMED | Resolves GDD §3.3 ("mỗi dãy … về một phía của lối đi") vs Rev B (one row) for Prototype 1. Conflict C-01 | P1-02, P1-08, P1-09, P1-18, P1-19 |
| DL-202 | Movement | **No depth movement** and no depth-lane navigation. **A** = move left, **D** = move right. Rev B's three depth lanes are **not** player movement lanes. | CONFIRMED | Overrides GDD §4.1 (W/S move up/down), handoff P1-12 ("bốn hướng"), Rev B depth lanes. C-02, C-03 | P1-02, P1-03, P1-05, P1-12, P1-16 |
| DL-203 | Stand / sit controls | **W** = hold-to-stand: the player must hold W for a configurable duration before standing. **S** = sit down. The player must stand before moving along the carriage. | CONFIRMED (duration value: BASELINE 0.45 s from GDD §4.4, configurable) | Overrides GDD §4.1/§4.4 "Giữ phím mũi tên / w … tiếp tục di chuyển theo hướng đó". C-04. Details: [GD-10](OPEN_QUESTIONS.md#gd-10) | P1-03, P1-05, P1-13, P1-14 |
| DL-204 | Carriage dimensions | Rev B dimensions are the **temporary baseline** for the first greybox: grid 1u ≈ 0.5 m; inner car length 32u (sections 5 + 3 + 6.5 + 3 + 6.5 + 3 + 5); ceiling 4.4u; door width 3u; seat pitch 1u; seat surface 0.9u; seat back 1.95u; window band 2.0 – 3.8u; adult standing height ≈ 3.3u (scale reference). To be validated through playtesting; may change. *Rev B's camera frame (10.4 × 5.85u) is not a carriage dimension and remains PROPOSED ([GD-07](OPEN_QUESTIONS.md#gd-07)).* | BASELINE FOR TESTING | Rev B is itself "CHỜ GAME DESIGNER DUYỆT · CHƯA CHỐT"; GDD TBD-05 | P1-02, P1-04, P1-08, P1-09, P1-16 |
| DL-205 | Seat positions | Rev B seat positions are the initial reference: Zone A 01–02 and 11–12, Zone B benches 03–06 and 07–10, doors 1 / 2 (middle) / 3, so seats are numbered 01–12 from left to right. Car outer ends: T1 left and T4 right closed (Rev B assumption). | BASELINE FOR TESTING *(numbering and closed ends taken from Rev B as part of "seat positions as initial reference": INFERRED)* | Rev B Sheets 1–2 | P1-08, P1-09, P1-18 |
| DL-206 | Start state | The protagonist always starts at **Bến Thành**, already **seated at T1-04**. | CONFIRMED | Overrides GDD §2.1 "Nhân vật chính tìm được một ghế ngồi"; resolves Rev B's T1-04 confirmed/proposed inconsistency (C-11). Impact on Timer start: [GD-09](OPEN_QUESTIONS.md#gd-09) | P1-03, P1-10, P1-14, P1-18, P1-33, P1-39 |
| DL-207 | Seat occupancy | Most seats are occupied by NPCs according to the GDD/story requirements. A few seats in each carriage stay available so the protagonist can find another seat after giving theirs up. The exact number follows the GDD initially and is tuned through testing. | CONFIRMED (rule); count TBD: the GDD gives no number ([GD-13](OPEN_QUESTIONS.md#gd-13)) | Rev B: "Các ghế còn lại — trống cho hành khách nền" | P1-10, P1-18 |
| DL-208 | Seat transfer order | When giving up a seat, the **protagonist stands first**, and the NPC sits down afterwards. | CONFIRMED | Overrides the order listed in GDD §5.7 (NPC sits, then protagonist stands). Consistent with handoff P1-18 and Rev B. C-06 | P1-14, P1-18, P1-29, P1-33 |
| DL-209 | Báo trigger | Báo is always the **first NPC** the protagonist encounters. Báo **boards at the station immediately after Bến Thành** (Nhà hát Thành phố, station 2 in DL-119 *(INFERRED from the station order)*), proactively approaches the protagonist, and **automatically initiates** the introductory event. T1-04 is the intended location. | CONFIRMED | Replaces the handoff P1-28 trigger "PlayerFirstSit" for Báo. Consistent with GDD §6.1 D1-E01. C-05. Edge cases: [GD-11](OPEN_QUESTIONS.md#gd-11) | P1-28, P1-29, P1-33, P1-40 |
| DL-210 | Timer & journey | The Timer and the train journey run **in parallel**. The Timer duration stays **configurable**. Neither 3 nor 5 minutes is finalized before testing. | CONFIRMED (duration TBD; GDD's 3 min is only its first-trial proposal) | GDD §2.3, §12.2, TBD-01 | P1-04, P1-39, P1-40 |
| DL-211 | Journey after endings | After Ending 2 (as after Ending 1, DL-118), the train journey continues. | CONFIRMED | GDD §9.3 | P1-36, P1-38, P1-40 |
| DL-212 | Day End sequence | The GDD sequence is kept as the current source-based rule: **Timer reaches 0 → ongoing transitions finish → train reaches Bến xe Suối Tiên → Day End.** No additional timing behaviour is to be invented. | CONFIRMED (source rule kept) | GDD §9.3, §12.2. How it combines with DL-210: [GD-06](OPEN_QUESTIONS.md#gd-06) | P1-39, P1-40, P1-41 |
| DL-213 | Merit values | The Merit values are **initial testing baselines, not final balance**: Báo seat given +1, Báo refuse 0, Báo expose 0, Ending 1 +3, Ending 2 +1. The reward threshold of 7 is unchanged (DL-116). | BASELINE FOR TESTING | Supersedes the "values" part of DL-115. Matches GDD §11.2 ("mức đề xuất ban đầu để kiểm thử"); differs from handoff P1-27 "theo quyết định GD/PM". C-07 | P1-04, P1-27, P1-33, P1-36 |
| DL-214 | Ending 2 Merit timing | Ending 2's +1 Merit is awarded **when the player chooses "Thôi, đừng buồn"**. This holds even if the Ending 2 scene ultimately does not play. | CONFIRMED | Follows GDD §8.8 (Option A result "Cộng 1 Công đức"). Overrides handoff P1-27 AC / P1-36 ("khi thực sự kích hoạt"). Supersedes DL-118's award timing. C-08. Edge cases: [ST-06](OPEN_QUESTIONS.md#st-06) | P1-27, P1-35, P1-36, P1-49 |
| DL-215 | Connection flag | `D1_KHANH_CONNECTED` (GDD §10.4: "Đã kết nối hai nhân vật") is the intended flag for the Ending 1 connection condition. **What sets it is not decided.** | CONFIRMED (flag); trigger TBD ([ST-01](OPEN_QUESTIONS.md#st-01)) | Addresses handoff P1-35's undefined "biết bạn gái ở toa khác" and GDD §8.8/§9.1 wording. C-09 | P1-26, P1-34, P1-35, P1-36 |
| DL-216 | Ending 2 window view | Ending 2 uses a **fixed scripted window-view location**, not necessarily the player's current carriage. The exact carriage and point come from story/cinematic requirements. The sources do not specify them, so they are **TBD**. The player is **not** automatically moved to Carriage 4 or kept in the current carriage without source support. | CONFIRMED (approach); location TBD ([GD-12](OPEN_QUESTIONS.md#gd-12)) | GDD §9.2/§12.3 unspecific; Rev B proposes WE at door 2 of every car, Toa 4 "chính (ĐỀ XUẤT)". C-10 | P1-17, P1-38, P1-46 |
| DL-217 | Deferred presentation | **Dialogue Camera View** (GDD §12.3) and **audio implementation** (GDD §13.2) are deferred out of Prototype 1. | CONFIRMED | No P1 task covered them. C-15 | P1-16, P1-17, P1-52 |
| DL-218 | UI quality bar | Prototype 1 UI is a **functional prototype/mockup**. Readability and interaction take priority over visual polish. | CONFIRMED | Consistent with GDD §13.1 | P1-21 – P1-23, P1-31, P1-42, P1-43 |

## 4. Technical direction (user-approved, PROVISIONAL)

These are accepted starting directions. They are **not** frozen contracts and may be revisited. The concrete
contracts in [SHARED_INTERFACES.md](../Technical/SHARED_INTERFACES.md) remain DRAFT until approved separately.

| ID | Topic | Direction | Status | Resolves | Affects |
|---|---|---|---|---|---|
| DL-301 | Mode ownership | GameState is the central owner of game modes. | PROVISIONAL | [TA-10](OPEN_QUESTIONS.md#ta-10) (main part) | P1-06, P1-07, P1-13 – P1-15, P1-39 |
| DL-302 | System communication | C# events, with references wired in the Inspector. | PROVISIONAL | [TA-03](OPEN_QUESTIONS.md#ta-03) | P1-06 and all systems |
| DL-303 | Configurable data | ScriptableObjects for configurable gameplay data. | PROVISIONAL | [TA-04](OPEN_QUESTIONS.md#ta-04); bears on [TA-05](OPEN_QUESTIONS.md#ta-05) | P1-04, P1-24, P1-27, P1-40 |
| DL-304 | UI stack | uGUI + TextMeshPro for Prototype 1. | PROVISIONAL | [TA-06](OPEN_QUESTIONS.md#ta-06) (font still open) | P1-21 – P1-23, P1-31, P1-42, P1-43 |
