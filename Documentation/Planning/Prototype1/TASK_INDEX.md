# Prototype 1: Task Index

> **Reference index, not a tracker.** **Notion remains the authoritative source for live task status.**
> This file does not record completion. It records source metadata and a readiness assessment, last updated
> **2026-11-19 after the P1-01 audit / P1-05 baseline approval** (DECISION_LOG §3–5), and **2026-11-19 after the P1-05
> implementation** (DECISION_LOG §7; P1-08 / P1-12 readiness). Update the readiness column only when
> a blocking decision or dependency changes.
>
> - Full task text with added clarification notes: [TASK_REFERENCE.md](TASK_REFERENCE.md) (links in the ID column).
> - Execution order: [EXECUTION_ROADMAP.md](EXECUTION_ROADMAP.md). Question IDs (`GD-xx`, `ST-xx`, `TA-xx`, `CFG-xx`) are in
>   [OPEN_QUESTIONS.md](../../Design/OPEN_QUESTIONS.md). Decision IDs (`DL-xxx`) are in [DECISION_LOG.md](../../Design/DECISION_LOG.md).

## Column guide

| Column | Meaning | Status of the information |
|---|---|---|
| Name | English / Vietnamese name from the handoff Master Task Board | CONFIRMED (source) |
| Orig. owner | Member A / Member B from the handoff. **Under the temporary arrangement (DL-001) the user executes every task.** | CONFIRMED (source) |
| Label | Handoff label | CONFIRMED (source) |
| Original dependencies | Task IDs and sources listed in the task's "Dependencies / Notes" section, **unchanged** | CONFIRMED (source) |
| Readiness | **Ready** / **Partial** / **Blocked** (and by what) | INFERRED (assessment, 2026-11-18) |
| Prep now | Suitable for the current preparation stage: **Yes** / **Draft** (can be drafted; needs decisions/approval to finish) / **No** | INFERRED (assessment) |
| Phase | Phase number in [EXECUTION_ROADMAP.md](EXECUTION_ROADMAP.md) | PROPOSED |

All 52 tasks have source status "Not started" and deadline "Not set". Handoff counts: Member A = 25, Member B = 27.
No task has been added to or removed from the original list.

## Index

| ID | Name (EN / VI) | Orig. owner | Label | Original dependencies | Readiness | Prep now | Phase | Notes |
|---|---|---|---|---|---|---|---|---|
| [P1-01](TASK_REFERENCE.md#p1-01) | Confirm engine & perform project audit / Xác nhận engine & Project Audit | A | Decision | GD/PM decision Q1; repo/project access → feeds P1-05, P1-06 | **Ready to close** | Yes | 1 | Engine/platform formally confirmed (DL-401). Audit record: [ARCHITECTURE §1.3](../../Technical/ARCHITECTURE.md#13-p1-01-audit-record). "Project opens" is supported by Editor log evidence only. Notion status to be updated by the user. Q1 unavailable ([SRC-03](../../Design/OPEN_QUESTIONS.md#src-03)) |
| [P1-02](TASK_REFERENCE.md#p1-02) | Confirm train-car layout & dimensions / Xác nhận layout & kích thước toa | A | Decision | GDD Part 3; Train Map Rev B; GD/PM confirmation | **Ready** | Yes | 1 | Largely decided: one gameplay row (DL-201), no depth movement (DL-202), Rev B dimensions/positions BASELINE (DL-204, DL-205). Open: [GD-14](../../Design/OPEN_QUESTIONS.md#gd-14) |
| [P1-03](TASK_REFERENCE.md#p1-03) | Confirm gameplay rules / Xác nhận quy tắc gameplay | B | Decision | GDD Part 4–6; P1-02 → feeds P1-12 – P1-20, P1-33 | **Partial** | Yes | 1 | Decided: DL-203, DL-206 – DL-209. Open: [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09), [GD-10](../../Design/OPEN_QUESTIONS.md#gd-10), [GD-11](../../Design/OPEN_QUESTIONS.md#gd-11), [GD-05](../../Design/OPEN_QUESTIONS.md#gd-05) |
| [P1-04](TASK_REFERENCE.md#p1-04) | Define temporary tuning parameters / Thông số tuning tạm | B | Decision | P1-01, P1-02, P1-03 | **Partial** | Yes (catalogue) | 1 → 2 | Baselines: DL-203, DL-204, DL-213. Timer configurable (DL-210). Format: ScriptableObjects (DL-303, PROVISIONAL). Movement speed missing ([GD-07](../../Design/OPEN_QUESTIONS.md#gd-07)) |
| [P1-05](TASK_REFERENCE.md#p1-05) | Project & scene setup / Project & Scene setup | A | Integration | P1-01; P1-02 – P1-04 → P1-06 needs the structure | **Ready** (working baseline approved) | Yes | 2 | Baseline DL-403 – DL-423: `Main.unity` / `Prototype1_Test.unity`, `CongQuaExpress` assemblies, `Tests/EditMode`, input (A/D/←/→, hold W/↑, S/↓, **Space + Enter Advance**, Esc Cancel, mouse; UI Submit without Enter; no E; Keyboard&Mouse only), layers + assignment rules, sorting order (`Default` at the back), camera 2.925 (seated view, 16:9). Minor remainder [TA-11](../../Design/OPEN_QUESTIONS.md#ta-11) resolved (DL-431). Branch `feature/prototype1-foundation` (DL-402), *superseded: implemented on `feature/p1-05-project-setup` (DL-424)*. **Implementation record (2026-11-19): [ARCHITECTURE §1.4](../../Technical/ARCHITECTURE.md#14-p1-05-implementation-record).** Local checks passed; **fresh-clone check pending** (needs a commit/push), so P1-05 stays partially open. Branch/commit convention open ([CFG-06](../../Design/OPEN_QUESTIONS.md#cfg-06)). Notion status to be updated by the user |
| [P1-06](TASK_REFERENCE.md#p1-06) | Shared interfaces / Shared Interfaces | B | Integration | P1-01, P1-05; references P1-07, P1-12, P1-18 – P1-20, P1-24 – P1-30 | **Partial** | Draft | 3 | **Main dependency gate.** Direction PROVISIONAL (DL-301, DL-302). Draft v0.1 in [SHARED_INTERFACES.md](../../Technical/SHARED_INTERFACES.md). Not frozen |
| [P1-07](TASK_REFERENCE.md#p1-07) | GameState & InputLock | B | Gameplay | P1-06 | Blocked: P1-06 | No | 3 | GameState owns modes (DL-301). Small, EditMode-testable |
| [P1-08](TASK_REFERENCE.md#p1-08) | Build a standard carriage greybox / Greybox toa chuẩn | A | Environment | P1-02, P1-04, P1-05 | Partial: P1-04 config assets (P1-05 setup exists, §1.4) | No | 4 | Layout no longer blocks: 12 gameplay seats in one row + decorative row (DL-201), Rev B BASELINE dimensions (DL-204) |
| [P1-09](TASK_REFERENCE.md#p1-09) | Assemble the four-car train / Lắp đoàn tàu 4 toa | A | Environment | P1-08 | Blocked: P1-08 | No | 4 | IDs `T1-01` … `T4-12`, numbered left to right (DL-109, DL-205 BASELINE) |
| [P1-10](TASK_REFERENCE.md#p1-10) | Place NPC markers & gameplay points / Marker NPC & điểm gameplay | A | Environment | P1-02, P1-08, P1-09 | Blocked: P1-09 | No | 4 | Start T1-04 (DL-206). Open: post-transfer standing point ([GD-11](../../Design/OPEN_QUESTIONS.md#gd-11)), Ending 2 viewpoint ([GD-12](../../Design/OPEN_QUESTIONS.md#gd-12)), free-seat layout ([GD-13](../../Design/OPEN_QUESTIONS.md#gd-13)) |
| [P1-11](TASK_REFERENCE.md#p1-11) | Place static markers for Tan & Anh Duong (optional) / Marker tĩnh Tân & Ánh Dương (tùy chọn) | A | Environment | P1-09; P1-02/P1-10 decision | Blocked: P1-09, [ST-04](../../Design/OPEN_QUESTIONS.md#st-04) | No | 4 (optional) | **Optional.** Rev B proposes Tân T2-05, Ánh Dương T2-12 (PROPOSED) |
| [P1-12](TASK_REFERENCE.md#p1-12) | Player movement & collision | A | Player | P1-03, P1-04, P1-05, P1-06; P1-08/P1-09 | Blocked: P1-06, P1-07 (P1-05 setup exists) | No | 4 | **Horizontal only: A/D**, Left/Right arrows as alternative (DL-202, DL-406) |
| [P1-13](TASK_REFERENCE.md#p1-13) | Player state machine & hold-to-stand / State Machine & Hold to Stand | A | Player | P1-03, P1-04, P1-06, P1-12 | Blocked: P1-12 | No | 4 | W hold-to-stand (BASELINE 0.45 s), S sit, stand before moving (DL-203). Details GD-10 |
| [P1-14](TASK_REFERENCE.md#p1-14) | Player sitting / standing on seats / Player ngồi / đứng trên ghế | A | Player | P1-13, P1-06; integrates with P1-18 | Blocked: P1-13, P1-18, GD-10 | No | 4 | Starts seated (DL-206). Player stands first, then the NPC sits (DL-208). Never changes the occupant |
| [P1-15](TASK_REFERENCE.md#p1-15) | Stamina system / Stamina System | A | Player | P1-04, P1-07, P1-12, P1-13, P1-14 | Blocked: P1-14 | No | 4 | All values PROPOSED (GDD §12.1) |
| [P1-16](TASK_REFERENCE.md#p1-16) | Camera follow & bounds / Camera Follow & Bounds | B | Camera | P1-02, P1-04, P1-09, P1-12 | Blocked: P1-09, P1-12, [TA-08](../../Design/OPEN_QUESTIONS.md#ta-08) | No | 4 | Horizontal follow only. Dialogue camera view deferred (DL-217). Frame 10.4 × 5.85u PROPOSED |
| [P1-17](TASK_REFERENCE.md#p1-17) | Camera override / Camera Override | B | Camera | P1-16, P1-06, P1-10 | Blocked: P1-16 | No | 5 | Ending 2 fixed scripted window view (DL-216); location TBD (GD-12) |
| [P1-18](TASK_REFERENCE.md#p1-18) | Core seat system / Seat System core | B | Gameplay | P1-02, P1-06, P1-08/P1-09; coordinate with P1-14 | Blocked: P1-06; anchors need P1-08 | No | 4 | **Source of truth for occupants.** Gameplay row only (DL-201). Initial occupancy DL-206/DL-207 (counts GD-13). `PlayerFirstSit` meaning: [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09) |
| [P1-19](TASK_REFERENCE.md#p1-19) | Pointer picking & hover / Pointer Picking & Hover | B | Interaction | P1-06, P1-09/P1-10; may use test seats from P1-18 | Blocked: P1-06, CFG-04 | No | 5 | Raycasts include layers `NPC` + `Interactable` (DL-418). The decorative row and background NPCs are not pickable (DL-201, GDD §5.2) |
| [P1-20](TASK_REFERENCE.md#p1-20) | Interaction range, too-far feedback & click dispatch / Range, Too Far & Click | B | Interaction | P1-06, P1-07, P1-18, P1-19, P1-21 | Blocked: P1-19, P1-21, [GD-05](../../Design/OPEN_QUESTIONS.md#gd-05) | No | 5 | Range conflict: 1.5× width (GDD) vs r ≈ 3.4u (Rev B), both PROPOSED |
| [P1-21](TASK_REFERENCE.md#p1-21) | UI foundation & notifications / UI Foundation & Notification | A | UI | P1-05, P1-04; connects P1-20, P1-22, P1-23, P1-42/P1-43 | **Partial** | Yes (font test) | 5 | Functional UI (DL-218); uGUI + TMP (DL-304, PROVISIONAL); font open ([TA-06](../../Design/OPEN_QUESTIONS.md#ta-06)) |
| [P1-22](TASK_REFERENCE.md#p1-22) | Dialogue box & choice UI / Dialogue Box & Choice UI | A | UI | P1-21, P1-24, P1-25; coordinate with P1-07 | Blocked: P1-21, view contract | No | 5 | **Cycle with P1-25.** See roadmap §Cycles. Advance = click, Space or Enter, as in the source (DL-112, DL-417) |
| [P1-23](TASK_REFERENCE.md#p1-23) | Thought UI | A | UI | P1-21, P1-24/P1-25, P1-30/P1-32 | Blocked: P1-21, [GD-08](../../Design/OPEN_QUESTIONS.md#gd-08) | No | 5 | How it closes and how long it shows are TBD |
| [P1-24](TASK_REFERENCE.md#p1-24) | Dialogue data & loader / Dữ liệu hội thoại & Loader | B | Gameplay | P1-06, P1-05; coordinate with P1-25 – P1-28 | Blocked: [TA-05](../../Design/OPEN_QUESTIONS.md#ta-05) | Draft | 5 | Approved text now available (GDD §8.1, §8.8, §8.9, §9.1) |
| [P1-25](TASK_REFERENCE.md#p1-25) | Dialogue runner / Dialogue Runner | B | Gameplay | P1-06, P1-07, P1-22, P1-24; interfaces of P1-26/P1-27/P1-28 | Blocked: P1-07, P1-24 | No | 5 | **Cycle with P1-22.** Build against a stub view |
| [P1-26](TASK_REFERENCE.md#p1-26) | StoryState & flags / StoryState & Flags | B | Gameplay | P1-06; GDD flag list; integrates P1-24/P1-25/P1-34/P1-35/P1-36 | **Partial** | No | 5 | Flag list DL-114 + `D1_KHANH_CONNECTED` (DL-215). Composite flags DL-123. Trigger of CONNECTED open ([ST-01](../../Design/OPEN_QUESTIONS.md#st-01)) |
| [P1-27](TASK_REFERENCE.md#p1-27) | Merit ledger / Merit Ledger | B | Gameplay | P1-04/P1-06, P1-26; called by P1-33, P1-36, P1-41 | **Partial** | No | 5 | Values BASELINE (DL-213). Ending 2 +1 at "Thôi, đừng buồn" (DL-214). Edge cases [ST-06](../../Design/OPEN_QUESTIONS.md#st-06). Award ID strings undefined in sources |
| [P1-28](TASK_REFERENCE.md#p1-28) | EventDirector | B | Gameplay | P1-06, P1-07, P1-18, P1-25, P1-26/P1-27, P1-29 | Blocked: P1-25, P1-29 | No | 5 | Báo triggered at the station after Bến Thành (DL-209), not by `PlayerFirstSit`. Edge cases GD-11 |
| [P1-29](TASK_REFERENCE.md#p1-29) | NPC movement / NPC Mover | A | Gameplay | P1-09/P1-10, P1-06; called by P1-28/P1-33 | Blocked: P1-10 | No | 5 | Horizontal movement along the aisle *(INFERRED from DL-202)*; Báo entry point GD-11 |
| [P1-30](TASK_REFERENCE.md#p1-30) | Investigate logic / Investigate Logic | B | Gameplay | P1-06, P1-07, P1-23, P1-26, P1-31 | Blocked: P1-07, P1-26 | No | 5 | **Cycle with P1-31.** Spot hold 0.4 s (GDD) in config |
| [P1-31](TASK_REFERENCE.md#p1-31) | Focus view & investigate spots / Focus View & Spot | A | UI | P1-17, P1-21, P1-23, P1-30 | Blocked: P1-17, P1-30 | No | 5 | **Cycle with P1-30** |
| [P1-32](TASK_REFERENCE.md#p1-32) | Bao: dialogue data & investigate spots / Báo: dữ liệu & Spot | B | Story | P1-24, P1-26, P1-30, P1-31 | Blocked: P1-24 | No | 5 | GDD §8.1 text available; Quân lines out of scope |
| [P1-33](TASK_REFERENCE.md#p1-33) | Bao: event flow / Báo: Event Flow | B | Story | P1-18 – P1-20, P1-24 – P1-30, P1-32, P1-29; start condition needs P1-03 | Blocked: many; [GD-11](../../Design/OPEN_QUESTIONS.md#gd-11) | No | 5 | Start condition decided (DL-209). Transfer order DL-208 |
| [P1-34](TASK_REFERENCE.md#p1-34) | Khanh & girlfriend: dialogue data / Khánh & bạn gái: dữ liệu | B | Story | P1-24/P1-25/P1-26; GDD 8.8 – 8.9, 10.4 | Blocked: P1-24 | No | 5 | Text available. Composite flags DL-123. Non-blocking: [ST-07](../../Design/OPEN_QUESTIONS.md#st-07), [ST-08](../../Design/OPEN_QUESTIONS.md#st-08) |
| [P1-35](TASK_REFERENCE.md#p1-35) | Khanh: story connection & choices / Khánh: kết nối & ending | B | Story | P1-26, P1-34, P1-25 | Blocked: [ST-01](../../Design/OPEN_QUESTIONS.md#st-01), P1-34 | No | 5 | Uses `D1_KHANH_CONNECTED` (DL-215); trigger TBD |
| [P1-36](TASK_REFERENCE.md#p1-36) | Ending trigger logic / Ending Trigger Logic | B | Story | P1-26, P1-27, P1-35, P1-39, P1-40 | Blocked: P1-35, P1-40, ST-06 | No | 5 | **Linked with P1-39/P1-40.** Ending 2 +1 at choice (DL-214). Story ending ≠ Day End |
| [P1-37](TASK_REFERENCE.md#p1-37) | Stage Ending 1 / Dàn cảnh Ending 1 | A | Story | P1-10, P1-17, P1-29, P1-36, P1-46 | Blocked: P1-17, P1-36 | No | 5 | **Cycle with P1-46.** Content per GDD §9.1 (available). Post-ending behaviour [ST-03](../../Design/OPEN_QUESTIONS.md#st-03) |
| [P1-38](TASK_REFERENCE.md#p1-38) | Stage Ending 2 / Dàn cảnh Ending 2 | A | Story | P1-10, P1-17, P1-36, P1-40, P1-46 | Blocked: P1-17, P1-36, [GD-12](../../Design/OPEN_QUESTIONS.md#gd-12) | No | 5 | **Cycle with P1-46.** Fixed scripted window view (DL-216); no dialogue/subtitles |
| [P1-39](TASK_REFERENCE.md#p1-39) | Timer | B | Gameplay | P1-07, P1-18, P1-40/P1-41 | Blocked: P1-07, [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09) | No | 5 | Parallel with the journey; duration configurable (DL-210) |
| [P1-40](TASK_REFERENCE.md#p1-40) | Train journey / Train Journey | B | Gameplay | P1-04, P1-36, P1-39 | **Partial**: core (stations + arrival event) after P1-06; completion blocked by [GD-06](../../Design/OPEN_QUESTIONS.md#gd-06) | No | 5 | 14 stations (DL-119). Station 2 arrival triggers Báo (DL-209), so the core is built before P1-28/P1-33 (roadmap step 8, INFERRED ordering). Timestamps TBD |
| [P1-41](TASK_REFERENCE.md#p1-41) | Day end & reward eligibility / Day End & Reward Eligibility | B | Gameplay | P1-27, P1-39, P1-40, P1-43 | Blocked: P1-27, P1-39, P1-40 | No | 5 | **Cycle with P1-43.** Sequence DL-212; threshold 7; debug mode needed |
| [P1-42](TASK_REFERENCE.md#p1-42) | HUD | A | UI | P1-15, P1-21, P1-27, P1-39, P1-40 | Blocked: P1-21 + data sources | No | 5 | Functional UI; no gameplay logic in the HUD |
| [P1-43](TASK_REFERENCE.md#p1-43) | Day result screen / Day Result Screen | A | UI | P1-21, P1-27, P1-41, P1-42 | Blocked: P1-41 result contract | No | 5 | **Cycle with P1-41** |
| [P1-44](TASK_REFERENCE.md#p1-44) | Integrate environment, player, camera & stamina / Tích hợp Env + Player + Camera | A | Integration | P1-05, P1-08 – P1-16, P1-18 (seat anchors) | Blocked | No | 6 (M1) | Unity Editor work + manual playtest. First validation of the Rev B baseline (DL-204) |
| [P1-45](TASK_REFERENCE.md#p1-45) | Integrate seats, interaction, dialogue, Bao, StoryState & Merit / Tích hợp Seat, Interaction, Dialogue & Báo | A | Integration | P1-07, P1-14, P1-18 – P1-20, P1-22 – P1-29, P1-32/P1-33, P1-27 | Blocked | No | 6 (M2) | Branch C/Expose accepted only when P1-30 – P1-32 work |
| [P1-46](TASK_REFERENCE.md#p1-46) | Integrate investigate, Khanh, journey, endings, timer & day end / Tích hợp Investigate, Khánh, Journey & Ending | A | Integration | P1-17, P1-30 – P1-43, P1-44/P1-45 | Blocked | No | 6 (M3) | Full playable slice |
| [P1-47](TASK_REFERENCE.md#p1-47) | QA: core systems / QA: Core Systems | B | QA | P1-44/P1-45, P1-12 – P1-20 | Blocked | No | 7 | GDD Part 14 test IDs available; Quân/girl/worker/Chương cases not applicable to P1 *(INFERRED)* |
| [P1-48](TASK_REFERENCE.md#p1-48) | QA: Bao / QA: Báo | B | QA | P1-32/P1-33, P1-30/P1-31, P1-26/P1-27, P1-45 | Blocked | No | 7 | Uses SEAT-01/05, INV-01–04, MER-01/02 from GDD |
| [P1-49](TASK_REFERENCE.md#p1-49) | QA: Khanh & endings / QA: Khánh & Ending | B | QA | P1-34 – P1-38, P1-26/P1-27, P1-36, P1-40 | Blocked | No | 7 | END-01–08; TBD items must not become expected results |
| [P1-50](TASK_REFERENCE.md#p1-50) | QA: journey, HUD & day result / QA: Journey, HUD & Day Result | A | QA | P1-39 – P1-43, P1-46 | Blocked | No | 7 | MER-07/08/10/11, END-07/08 |
| [P1-51](TASK_REFERENCE.md#p1-51) | Bug triage & regression testing / Bug Triage & Regression | B | QA | P1-47 – P1-50 | Blocked | No | 7 | |
| [P1-52](TASK_REFERENCE.md#p1-52) | Build Prototype 1 / Build Prototype | A | Integration | P1-44 – P1-51, P1-01 | Blocked | No | 8 | Title "3 Ngày lên đỉnh" (DL-012); Player Settings follow-up [CFG-01](../../Design/OPEN_QUESTIONS.md#cfg-01). No audio (DL-217) |

## Count check

52 unique IDs (P1-01 – P1-52). Original owner: Member A = 25, Member B = 27 (matches handoff §2).
