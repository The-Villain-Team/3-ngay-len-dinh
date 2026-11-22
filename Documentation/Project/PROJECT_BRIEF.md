# Project Brief

> Status labels used in all project documentation: **CONFIRMED**, **PROVISIONAL**, **BASELINE FOR TESTING**,
> **PROPOSED**, **TBD**, **INFERRED**. Definitions:
> [CLAUDE_WORKFLOW.md](../Technical/CLAUDE_WORKFLOW.md#documentation-rules). Last reviewed: 2026-11-18
> (after the design clarification round).

## 1. Identity

| Item | Value | Status |
|---|---|---|
| **Official game title** | **3 Ngày lên đỉnh** | CONFIRMED (user, DL-012) |
| Name used in the source documents | "CÔNG QUẢ EXPRESS" (handoff, GDD, Rev B layouts) | CONFIRMED (sources). Source files and their content are kept unchanged. When a source says "Công Quả Express" it refers to this game. |
| Repository / Unity product name | `3-ngay-len-dinh` / `productName: 3 Ngay Len Dinh` | CONFIRMED (repo). Player Settings follow-up: [CFG-01](../Design/OPEN_QUESTIONS.md#cfg-01) |
| Genre | 2D narrative / exploration / investigation game | CONFIRMED (GDD cover; README) |
| Platform / controls | Windows PC, keyboard + mouse | CONFIRMED (GDD cover; handoff P1-01/P1-52) |
| Language | Vietnamese. Approved dialogue is preserved character for character. | CONFIRMED (handoff; GDD Part 8) |

## 2. Concept (only what the sources state)

The player is a third-year IT university student riding a metro train on **Day 1**. The route is modelled on Ho Chi Minh City Metro Line 1:
14 stations from Bến Thành to Bến xe Suối Tiên. On board, the player meets passengers, talks to them, investigates unusual
details, uncovers their stories and makes moral decisions that earn or lose **Công đức (Merit)**, all under time pressure.
At the end of the day, Daily Merit is compared with a reward threshold of 7.
*(CONFIRMED: GDD Parts 1–3, 7, 11. The GDD describes MVP 1.0 Day 1. Prototype 1 is a smaller slice, see §7.)*

## 3. Engine and current technical setup (verified in the repository, 2026-11-18; updated after P1-05, 2026-11-19)

- Unity **6000.6.9f1**, Universal 2D / URP with 2D Renderer, target Windows PC: formally confirmed by the user (DL-401, P1-01 audit).
  Unity project root is `Game/`. The P1-05 setup baseline (scenes, input, layers, assemblies) is **applied** on branch
  `feature/p1-05-project-setup`:
  - The initial implementation was committed as `6f2689f` and pushed.
  - Fresh-clone functional acceptance passed (2026-11-20).
  - Still pending: the DL-432 URP Global Settings normalization commit and the formal Notion status update.

  Record: [ARCHITECTURE_HISTORY §1.4](../Archive/ARCHITECTURE_HISTORY.md#14-p1-05-implementation-record).
- New Input System only. The project-wide actions asset now holds the P1-05 actions (no E binding; DL-406 – DL-409, DL-417, DL-419).
- Force Text serialization, visible meta files, Domain Reload + Scene Reload enabled.
- Packages of note: Input System 1.20.1, URP 17.6.0, uGUI 2.6.0 (includes TextMeshPro), Test Framework 1.8.0, Timeline 6.6.0,
  Unity Pipeline 1.0.0 (Editor automation, DL-425). Cinemachine is not installed.
- Content: `Main.unity` and `Prototype1_Test.unity` (camera + global 2D light only), layers and sorting layers, the
  `CongQuaExpress` assemblies and script folders. No C# scripts, prefabs or data yet. SampleScene kept, not in the build.
- Technical direction (PROVISIONAL, DL-301 – DL-304): GameState owns game modes; C# events with Inspector wiring;
  ScriptableObjects for configurable gameplay data; uGUI + TextMeshPro. Details: [ARCHITECTURE.md](../Technical/ARCHITECTURE.md).

## 4. Prototype 1 objective (CONFIRMED, handoff §1)

> Mục tiêu Prototype 1: Một Greybox Playable Slice trên PC: bốn toa tàu kết nối, Player/Camera/Seat/Interaction,
> Dialogue/StoryState/Merit, sự kiện Báo, câu chuyện Khánh và bạn gái với hai Ending,
> Timer/Train Journey/Stamina/HUD/Day Result, Integration và QA.

Greybox and functional UI only: readability and interaction come before visual polish (DL-104, DL-218).

## 5. Core gameplay loop for Prototype 1

| Step | Description | Status |
|---|---|---|
| 1 | The day starts at **Bến Thành**. The protagonist is already **seated at T1-04** in Toa 1 | CONFIRMED (DL-206) |
| 2 | The train journey and the Timer run in parallel. Timer duration is configurable | CONFIRMED (DL-210). When the Timer starts: TBD ([GD-09](../Design/OPEN_QUESTIONS.md#gd-09)) |
| 3 | At the next station Báo boards, walks to the protagonist and automatically starts the seat request: give the seat, refuse, or Investigate and expose | CONFIRMED (DL-209, DL-117) |
| 4 | The player explores four connected cars: **A/D** (or ←/→) move left/right, **W** (or ↑, hold) stands up, **S** (or ↓) sits down. The player must stand before moving. No depth movement, no E key. Left-click interacts with NPCs; click, Space or Enter advance dialogue | CONFIRMED (DL-202, DL-203, DL-105, DL-106, DL-112); arrow keys PROVISIONAL (DL-406, DL-419). Which seat S takes, and click-to-sit: TBD ([GD-10](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)) |
| 5 | Talking, choosing and investigating set Story Flags. Merit is awarded once per award (values are baselines for testing) | CONFIRMED rules (DL-115); values BASELINE FOR TESTING (DL-213) |
| 6 | Khánh (Toa 3) and his girlfriend (Toa 4): connecting both sides allows Ending 1 (proposal). Otherwise Ending 2 (open ending) plays at An Phú if at least one side was discovered | CONFIRMED (DL-118, DL-123, DL-214, DL-215) |
| 7 | The journey continues after any story ending | CONFIRMED (DL-211) |
| 8 | Timer reaches 0 → ongoing transitions finish → train reaches Bến xe Suối Tiên → Day End: Daily Merit, eligibility (≥ 7), Day Result | CONFIRMED source rule (DL-212). Interplay with the parallel journey: TBD ([GD-06](../Design/OPEN_QUESTIONS.md#gd-06)) |

## 6. Main systems (task IDs)

| Area | Tasks |
|---|---|
| Decisions & setup | P1-01 – P1-07 |
| Environment (4 cars, one gameplay seat row, anchors, markers) | P1-08 – P1-11 |
| Player (horizontal movement, stand/sit, stamina) | P1-12 – P1-15 |
| Camera (horizontal follow/bounds, override) | P1-16, P1-17 |
| Seats & interaction | P1-18 – P1-20 |
| UI (functional: foundation, dialogue, thought, focus view, HUD, result) | P1-21 – P1-23, P1-31, P1-42, P1-43 |
| Dialogue, StoryState, Merit, EventDirector, NPC mover, Investigate | P1-24 – P1-30 |
| Story content: Báo, Khánh & girlfriend, Endings | P1-32 – P1-38 |
| Timer, Train Journey, Day End | P1-39 – P1-41 |
| Integration, QA, Build | P1-44 – P1-52 |

## 7. Scope and exclusions

**In scope:** the handoff §1 objective above (CONFIRMED).

**Out of scope for Prototype 1:**
- Quân and the followed girl, Chương, the worker, extra interactive cameos, and the full NPC Event Schedule. Tân and Ánh Dương at most as
  static markers; P1-11 is optional (handoff §1, DL-102). These remain part of the GDD's MVP 1.0.
- **Dialogue Camera View** and **audio implementation** are deferred (DL-217).
- Final art and polish (DL-104, DL-218). Specific rewards (DL-116, TBD in all sources). Mid-day save (GDD §13.3).

Also CONFIRMED: normal Prototype 1 play reaches at most 4 Merit while the threshold stays at **7**, so eligibility is
proven with debug/test data (DL-116). No deadlines, durations or effort estimates exist, and none are invented.

## 8. Current development status (2026-11-18)

- The Unity project is initialized and merged to `main` (PR #1). Documentation work is on branch `docs/project-foundation`.
- No Prototype 1 gameplay task has been implemented. Live task status is tracked in **Notion**.
- Design clarification round completed (DECISION_LOG §3). Remaining open questions:
  [OPEN_QUESTIONS.md](../Design/OPEN_QUESTIONS.md#priority-overview-open-items-only).
- **Temporary arrangement (CONFIRMED, DL-001):** the user executes all 52 tasks alone with Claude Code. Original Member A/B
  ownership is kept only as source information.

## 9. Source documents (all in `Documentation/Source/`, unchanged)

| Source | Location | Status of the document itself |
|---|---|---|
| Prototype 1 Notion Handoff (VI, detailed): 52 tasks | [`Prototype1_Notion_Handoff.docx`](../Source/Prototype1_Notion_Handoff.docx) | **Primary source for task definitions** |
| GDD Day 1 (MVP 1.0), Draft v0.95 | [`GDD - Ngày 1.docx`](<../Source/GDD - Ngày 1.docx>) | "Pending Final GD/PM Review". Source of dialogue, flags, rules, QA test IDs |
| Carriage Layouts, Rev B (14/11/2026), 8 sheets | [`CarriageLayouts/index.html`](../Source/CarriageLayouts/index.html) + `sheets/` | "CHỜ GAME DESIGNER DUYỆT · CHƯA CHỐT". Baseline reference only (DL-204, DL-205) |
| Q1 decision list (referenced by P1-01) | not available | Not reconstructed ([SRC-03](../Design/OPEN_QUESTIONS.md#src-03)) |
| Notion Task Board | external | Authoritative for live status |

Precedence for Prototype 1: explicit user decision > handoff task text > GDD > Rev B (DECISION_LOG header).
Conflicts are listed in [OPEN_QUESTIONS.md § Source conflicts](../Design/OPEN_QUESTIONS.md#source-conflicts).

## 10. Documentation map

- [TASK_INDEX.md](../Planning/Prototype1/TASK_INDEX.md): all 52 tasks at a glance
- [TASK_REFERENCE.md](../Planning/Prototype1/TASK_REFERENCE.md): full task definitions (verbatim) + added clarification notes
- [EXECUTION_ROADMAP.md](../Planning/Prototype1/EXECUTION_ROADMAP.md): solo execution order
- [DECISION_LOG.md](../Design/DECISION_LOG.md): confirmed, provisional and baseline decisions
- [OPEN_QUESTIONS.md](../Design/OPEN_QUESTIONS.md): unresolved questions and source conflicts
- [ARCHITECTURE.md](../Technical/ARCHITECTURE.md): verified state and proposed architecture
- [SHARED_INTERFACES.md](../Technical/SHARED_INTERFACES.md): system contracts (P1-06 draft)
