# Prototype 1: Execution Roadmap (solo)

> **Status of this document: PROPOSED.** Written 2026-11-18 and revised the same day after the design
> clarification round (DECISION_LOG §3–4). The phase order is a planning recommendation.
> It does **not** change any original task definition, owner, or dependency. Those stay as written in
> [TASK_REFERENCE.md](TASK_REFERENCE.md). Live task status is tracked in Notion.
>
> **Execution arrangement (CONFIRMED, DL-001):** one developer (the user) executes all 52 tasks sequentially, working
> with Claude Code and the Unity Editor. Original Member A/B ownership is kept as source information only. The plan
> assumes no parallel work. If a team joins later, revise this file.
>
> No dates, durations, or effort estimates are given. None exist in the sources.

## How to use this roadmap

1. Pick the next step from the [Sequential order](#sequential-order) list.
2. Run `/start-task P1-xx` ([skill](../../../.claude/skills/start-task/SKILL.md)). It checks prerequisites and open questions first.
3. Finish with `/finish-task P1-xx` ([skill](../../../.claude/skills/finish-task/SKILL.md)). Commit through GitHub Desktop when satisfied.
4. When a question in [OPEN_QUESTIONS.md](../../Design/OPEN_QUESTIONS.md) is answered, record it in
   [DECISION_LOG.md](../../Design/DECISION_LOG.md) and re-check the "Blocked" items here and in [TASK_INDEX.md](TASK_INDEX.md).

## Who does what

| Work | Where | Notes |
|---|---|---|
| C# scripts, EditMode tests, data files, documentation, diff review, code analysis | **Claude Code / VS Code** | Claude can write and read files. It cannot launch the Unity Editor itself. *Since P1-05 (DL-425):* when the official Unity MCP connection to an already-running Editor is available and verified, Claude can inspect and drive that Editor (see CLAUDE.md). It never reports a manual gameplay test as passed. |
| Scenes, GameObjects, components, prefabs, Inspector wiring (DL-302), ScriptableObject asset instances (DL-303), layers/tags, input-actions editing, Build Settings, Player Settings, package changes | **Unity Editor** (user) | Claude gives step-by-step instructions and checks the resulting YAML diff afterwards (Unity can stay open for that check). It does not hand-edit scenes or prefabs. With explicit approval, simple serialized settings (for example `ProjectSettings/` values) can instead be applied by Claude in one batch while Unity is closed (see below). |
| Compiling, running EditMode/PlayMode tests | **Unity Editor** (Test Runner) by default | Batch mode only if the user approves and the Editor is closed ([TA-09](../../Design/OPEN_QUESTIONS.md#ta-09)). |
| Feel, camera, collision, UI readability, full play-throughs, validating BASELINE values | **Manual gameplay testing** (user) | Claude writes checklists. It never reports a manual test as passed. |
| Commits, pushes, PRs, merges | **GitHub Desktop / GitHub** (user) | Claude never commits, pushes, merges or rebases without explicit approval. |

**When Unity must be open or closed:** the full rules are in
[CLAUDE.md § Unity Editor: open or closed?](../../../CLAUDE.md#unity-editor-open-or-closed). Summary:
- **Unity can stay open** for read-only checks (Git inspection, logs, diff verification), documentation, C# and other
  plain-text files Unity only reads (`.cs`, `.asmdef`, JSON data), and Git `status`/`diff`/`log`/`add`/`commit`.
- **Prefer the Unity Editor** for scenes, prefabs, Project Settings, Editor-managed assets, Play Mode, tests and builds.
- **Unity must be closed** only before external edits to `ProjectSettings/`, scenes, prefabs or other `.asset` files,
  external operations that replace, delete or check out files Unity manages, Git operations that overwrite them
  (branch switch, pull/merge of Unity assets, reset, restore), and batch-mode runs.
- **Never let Unity and an external tool write the same file at the same time.** Batch all closed-Unity edits:
  close once, apply everything, validate the diff, reopen once.

This replaces earlier, stricter wording ("close Unity before every external file operation in `Game/`").

## Phase overview

| Phase | Name | Tasks | Gate to leave the phase |
|---|---|---|---|
| 0 | Current readiness | – | (state snapshot) |
| 1 | Essential decisions | P1-01, P1-02, P1-03, P1-04 (catalogue) | Remaining blocking questions answered or explicitly accepted as provisional |
| 2 | Foundation & technical setup | P1-05, P1-04 (config) | Scenes, input, layers, config and test build exist |
| 3 | Shared architecture & interfaces | P1-06, P1-07 | Contracts approved ("frozen v1"); GameState/InputLock implemented and tested |
| 4 | Core gameplay | P1-08 – P1-16, P1-18 (P1-11 optional) | **M1 = P1-44** |
| 5 | Story & interaction | P1-17, P1-19 – P1-43 | **M2 = P1-45**, then **M3 = P1-46** |
| 6 | Integration milestones | P1-44, P1-45, P1-46 | Run inside phases 4–5 (see Phase 6) |
| 7 | QA & regression | P1-47 – P1-51 | No open blocker bugs |
| 8 | Final build | P1-52 | Windows build smoke-tested |

**Deferred out of Prototype 1 (DL-217):** Dialogue Camera View and audio implementation. They appear in no phase.

---

## Phase 0: Current readiness (2026-11-18)

| Area | State |
|---|---|
| Unity project | Unity 6000.6.9f1, URP 2D, New Input System, Force Text. Merged into `main` (PR #1). |
| Git | `Game/.gitignore` covers generated folders. LF normalization. No LFS. Docs on `docs/project-foundation` (uncommitted). |
| Content | Template `SampleScene` only. No scripts, prefabs, data, asmdefs, layers or tags. |
| Input | Template actions asset, including `Interact` on **E** (forbidden). |
| Sources | Handoff, GDD Draft v0.95 and Rev B layouts are all in `Documentation/Source/` (DL-013). The Q1 list is missing. |
| Design | Clarification round done: layout, controls, start state, Báo trigger, Merit status, Ending 2 Merit timing (DL-201 – DL-218). Technical direction PROVISIONAL (DL-301 – DL-304). P1-05 working baseline approved and finalized 2026-11-19 (DL-401 – DL-423), not yet applied. |
| Tasks | None implemented. P1-01 audit done and engine formally confirmed (DL-401; record in [ARCHITECTURE_HISTORY §1.3](../../Archive/ARCHITECTURE_HISTORY.md#13-p1-01-audit-record)); its status is updated in Notion by the user. P1-05 has repository groundwork only. |
| Branch | P1-05 work happens on `feature/prototype1-foundation` (DL-402). *Superseded: P1-05 was implemented on `feature/p1-05-project-setup` (DL-424).* |

---

## Phase 1: Essential decisions

- **Objective:** remove the remaining design uncertainty that would force rework.
- **Tasks:** P1-01, P1-02, P1-03, P1-04 (parameter catalogue part).
- **Already decided:** layout baseline and one gameplay row (DL-201, DL-204, DL-205), horizontal movement and W/S
  behaviour (DL-202, DL-203), start state (DL-206, DL-207), transfer order (DL-208), Báo trigger (DL-209), Timer/journey (DL-210 – DL-212),
  Merit status (DL-213, DL-214).
- **Still to answer:** ~~CFG-02~~ (resolved 2026-11-19, DL-401: P1-01 can be closed); [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09),
  [GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10), [GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11), [GD-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05) (P1-03);
  [GD-07](../../Design/OPEN_QUESTIONS.md#gd-07) (P1-04 values, especially movement speed); [GD-14](../../Design/OPEN_QUESTIONS.md#gd-14) (non-blocking for P1-02).
- **Deliverables:** P1-01 confirmation record; P1-02 layout record (DECISION_LOG already holds it); P1-03 rule list (Confirmed/Proposed/TBD);
  P1-04 catalogue with units, status (BASELINE / PROPOSED / TBD) and source.
- **Verification:** every answer has a DECISION_LOG entry; nothing PROPOSED is relabelled without approval.
- **Claude Code:** drafts the P1-03 rule list and the P1-04 catalogue from DECISION_LOG + GDD.
- **Unity Editor / manual:** none (optionally open the project once for P1-01).
- **Blockers:** user answers only.

## Phase 2: Foundation & technical setup

- **Objective:** a project where every later task has a place to live, and input is correct from the start.
- **Tasks:** P1-05 (remainder), P1-04 (config implementation as ScriptableObjects, DL-303).
- **Prerequisites:** the P1-05 working baseline is approved and finalized (DL-403 – DL-423): scenes, namespace/assemblies, script folders
  and responsibilities, test folder, input, layers and assignment, sorting order, unit scale/camera size, editor settings, build list.
  The one minor remainder (keep the empty UI `Navigate` action?) is in [TA-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-11) and is decided during P1-05.
  *Decided 2026-11-19: keep it without bindings (DL-431).*
  Project-settings changes still need explicit approval at the time they are made (CLAUDE.md).
- **Deliverables:**
  - `Assets/_Project/Scenes/Main/Main.unity` and `Assets/_Project/Scenes/Test/Prototype1_Test.unity`; Build Settings: Main first,
    SampleScene removed from the list (asset kept) (DL-403, DL-415). Camera orthographic size 2.925 as the seated-interaction baseline at 16:9
    (DL-412, DL-423).
  - Input actions per DL-406 – DL-409, DL-417, DL-419:
    - A/D + Left/Right horizontal.
    - W + Up stand (same hold rule, timed in code).
    - S + Down sit.
    - **Space + Enter Advance.**
    - UI: Point, Click, Cancel = Escape, Submit without Enter.
    - Only the Keyboard&Mouse scheme; unused actions and devices removed.
    - **No E.** `InputActionReference` wiring.
  - Layers per DL-410/DL-418 and sorting layers per DL-422 (`Default` at the back).
  - Script folders and responsibilities (DL-405, DL-420), `Assets/_Project/Tests/EditMode/` (DL-421), `CongQuaExpress.Game` /
    `CongQuaExpress.Tests.EditMode` assemblies, LF line endings and root namespace (DL-404, DL-413).
  - Global gravity unchanged (DL-416); product name unchanged (DL-414).
  - Tuning ScriptableObject type plus asset(s) holding BASELINE/PROPOSED values.
  - A test Windows build.
- **Verification:** project opens with no console errors; test build runs outside the Editor; no `<Keyboard>/e` binding; `git status` clean of generated folders.
- **Claude Code:** config classes, asmdef files, folder plan, Editor step lists, diff review.
- **Unity Editor / manual:** scenes, input actions, layers, Build Settings, config asset instances, test build.
- **Blockers:** approvals for ProjectSettings changes.
- **P1-05 result (2026-11-19, branch `feature/p1-05-project-setup`):** all P1-05 deliverables above are applied (the tuning
  ScriptableObjects belong to P1-04 and are still to do). Verified on the user's machine: Main in Play Mode with no Console errors, Windows test build
  succeeded and the executable ran, no `<Keyboard>/e` binding. **Not verified yet:** a fresh clone opening and running the project
  (needs a commit/push), so P1-05 stays **partially open**; the branch/commit convention (CFG-06) is also still open. Deferred: post-processing shader warnings in the player log ([TA-13](../../Design/OPEN_QUESTIONS.md#ta-13)).
  Record: [ARCHITECTURE_HISTORY §1.4](../../Archive/ARCHITECTURE_HISTORY.md#14-p1-05-implementation-record); decisions DL-424 – DL-430.
- **P1-05 fresh-clone result (2026-11-20):** committed as `6f2689f` and pushed. A fresh clone from GitHub passed:
  - Import had no errors, Pipeline 1.0.0 resolved, and the Console showed 0 errors and 0 warnings.
  - Main opened and passed Play Mode. The Test scene opened.
  - The Windows scene list contains Main only.

  Status:
  - Functional / project setup acceptance: **PASS**.
  - Fresh-clone functional acceptance: **PASS**.
  - Branch/commit naming convention (CFG-06): **open**, tracked separately; not a blocker for the completed technical setup.
  - DL-432 normalization follow-up commit: **pending**. The one expected import diff, `UniversalRenderPipelineGlobalSettings.asset`
    normalized to an empty runtime list, is accepted as canonical.
  - Notion status update: **pending** (the user).
- **Tooling added in P1-05 (DL-425):** Claude Code can now drive the running Unity Editor through Unity's official MCP integration
  (scenes, settings, Play Mode, builds, Console). The rules are in CLAUDE.md; Editor changes made this way are still reported for
  review, and manual gameplay testing stays with the user.

## Phase 3: Shared architecture & interfaces

- **Objective:** agree the contracts so each later module can be built and tested in isolation.
- **Tasks:** P1-06, then P1-07.
- **Prerequisites:** Phase 2 structure. Direction already PROVISIONAL: GameState owns modes, C# events + Inspector wiring
  (DL-301, DL-302). Open items that touch contracts: [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09) (`PlayerFirstSit`, Timer start),
  [GD-06](../../Design/OPEN_QUESTIONS.md#gd-06) (Timer/journey events), [ST-01](../../Design/OPEN_QUESTIONS.md#st-01), [ST-06](../../Design/OPEN_QUESTIONS.md#st-06). These parts stay marked TBD in the contract.
- **Deliverables:** [SHARED_INTERFACES.md](../../Technical/SHARED_INTERFACES.md) approved as v1, plus the matching C# interface/type/event files;
  GameState + InputLock module with EditMode tests (P1-07).
- **Verification:** contracts compile. EditMode tests cover the P1-07 acceptance criteria.
- **Claude Code:** most of this phase. **Unity Editor / manual:** compile and run tests (Test Runner).
- **Blockers:** user approval to freeze the contracts.

## Phase 4: Core gameplay

- **Objective:** a player who can walk all four cars horizontally, stand up and sit on gameplay seats, with camera and stamina.
- **Tasks, in order:**
  1. P1-08 standard carriage (one gameplay row of 12 seats + decorative row, Rev B BASELINE dimensions) → P1-09 four-car train
     → P1-10 markers (P1-11 optional, may be deferred).
  2. P1-18 Seat System core: registry logic first with EditMode tests (gameplay row only; initial occupancy data per DL-206/DL-207), then bound to anchors.
  3. P1-12 horizontal movement (A/D) → P1-13 state machine with W hold-to-stand and S sit → P1-14 sit/stand on seats (starts seated at T1-04).
  4. P1-16 camera horizontal follow & bounds.
  5. P1-15 stamina.
  6. **M1 → P1-44** (see Phase 6).
- **Prerequisites:** Phase 3 contracts. [GD-10](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10) (seat selection for S, click-to-sit; arrows resolved by DL-406) before P1-14;
  [GD-13](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-13) (free seats) for P1-18 data, otherwise a configurable placeholder layout;
  [TA-07](../../Design/OPEN_QUESTIONS.md#ta-07) (physics); [TA-08](../../Design/OPEN_QUESTIONS.md#ta-08) (camera).
- **Deliverables:** as listed in each task.
- **Verification:** task acceptance criteria. EditMode tests for SeatRegistry (one occupant per seat; transfer completes only after
  stand-up; initial state). Manual walk-through T1 → T4 → T1.
- **Claude Code:** P1-12 – P1-16 and P1-18 code, seat-ID validation helper, test checklists.
- **Unity Editor / manual:** geometry, colliders, anchors, prefabs, decorative row, camera framing, play testing of
  movement and of the Rev B baseline dimensions (DL-204).
- **Why P1-18 before P1-14 (INFERRED):** P1-14 depends on the SeatSystem contract and the source makes SeatSystem the only occupant owner.

## Phase 5: Story & interaction

- **Objective:** complete gameplay systems and both story lines on top of the core.
- **Tasks, in order (sub-phases):**
  - **5a Interaction:** P1-21 UI foundation & toast (functional UI, DL-218) → P1-19 picking & hover → P1-20 range / Too Far / dispatch.
  - **5b Dialogue & story state:** P1-26 StoryState (incl. `D1_KHANH_CONNECTED`, DL-215) → P1-27 Merit (BASELINE values, DL-213)
    → P1-24 data & loader → P1-25 runner (against a stub view) → P1-22 dialogue/choice UI → P1-23 thought UI.
  - **5c Events and journey core:** P1-40 *core only*: station list, station progression, `StationArrived`-style event
    (needed because Báo boards at the station after Bến Thành, DL-209) → P1-29 NPC mover → P1-28 EventDirector.
  - **5d Báo (A/B):** P1-32 (dialogue part) → P1-33 branches A and B (player stands first, DL-208) → **M2 → P1-45** (A/B accepted; C/Expose recorded as not yet ready).
  - **5e Investigate:** P1-17 camera override → P1-30 logic (stub view) → P1-31 focus view → P1-32 (three spots)
    → P1-33 branch C / Expose → re-run P1-45 C/Expose checks.
  - **5f Timer & day end:** P1-39 timer (parallel with the journey, DL-210) → P1-40 completion (An Phú / final station, GD-06) → P1-41 day end (sequence DL-212; stub result screen)
    → P1-42 HUD → P1-43 result screen.
  - **5g Khánh & endings:** P1-34 → P1-35 → P1-36 → P1-37 → P1-38 (fixed window view, DL-216) → **M3 → P1-46**.
- **Prerequisites:** [TA-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-05) (dialogue format), [TA-06](../../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-06) font, [GD-05](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05),
  [GD-06](../../Design/OPEN_QUESTIONS.md#gd-06), [GD-08](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-08), [GD-09](../../Design/OPEN_QUESTIONS.md#gd-09), [GD-11](../../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11),
  [GD-12](../../Design/OPEN_QUESTIONS.md#gd-12), [ST-01](../../Design/OPEN_QUESTIONS.md#st-01), [ST-06](../../Design/OPEN_QUESTIONS.md#st-06).
- **Verification:** EditMode tests for pure logic: condition evaluator, AwardOnce, Daily Merit, the Ending 2 Merit award at the choice (DL-214),
  the Ending 2 eligibility matrix (DL-123), timer pause/resume and single expiry, 14-station order, the Day End sequence (DL-212),
  eligibility below and at or above 7 via debug data. Manual checks for UI, hover, Focus View and staging.
- **Claude Code:** most logic; data files from the approved GDD text; stub views; tests; QA checklists.
- **Unity Editor / manual:** UI canvases and prefabs, font asset, Focus View layout, NPC placement, Ending staging, scene wiring, play testing.
- **Blockers:** ST-01 blocks P1-35 completion. GD-06 and GD-09 block P1-39 – P1-41 semantics. GD-12 blocks final P1-38 staging (a configurable placeholder point is fine).

## Phase 6: Integration milestones

Integration happens in three planned milestones. The main scene is the single integration point.

| Milestone | Task | Happens after | Must work |
|---|---|---|---|
| **M1: Movement slice** | P1-44 | Phase 4 steps 1–5 | Start seated at T1-04; W stands, S sits, A/D walk T1 ↔ T4; collision; camera; stamina in the **main scene**. First playtest of the Rev B baseline (DL-204) |
| **M2: Seat & Báo slice** | P1-45 | Phase 5a–5d (C/Expose after 5e) | Báo boards at station 2 and starts the event; click/range/Too Far; transfer with the player standing first and no double occupant; dialogue without stuck InputLock; Báo A/B flags + Merit |
| **M3: Full slice** | P1-46 | Phase 5e–5g | T1 → T4, Báo and Khánh lines, An Phú, valid Ending (Ending 2 at the fixed viewpoint), journey continues, Day End sequence, HUD/Timer/Day Result correct |

- **Claude Code:** integration checklists, scene/prefab diff review for missing references, code fixes.
- **Unity Editor / manual:** all scene assembly and every acceptance check (Play Mode).
- **Rule:** a milestone is not reported as passed until the user has played it. Partially integrated branches are recorded as "not accepted".

## Phase 7: QA & regression

- **Tasks:** P1-47 (after M1/M2), P1-48 (after M2 + 5e), P1-49 and P1-50 (after M3), then P1-51.
- **Test IDs:** GDD Part 14 (INT, SEAT, INV, MER, END, scenarios A–G) restricted to Prototype 1 scope. Cases about Quân, the girl,
  the worker or Chương don't apply *(INFERRED)*. TBD items never become expected results (P1-49).
- **Claude Code:** checklists from acceptance criteria and GDD test IDs, bug triage/de-duplication, code fixes, EditMode re-runs.
- **Manual:** all play-based tests.

## Phase 8: Final build

- **Task:** P1-52.
- **Deliverables:** Windows build, version/commit note, run instructions, controls (A/D or ←/→, hold W or ↑, S or ↓, mouse, Space or Enter to advance, Esc), known issues.
- **Claude Code:** release notes and known-issues list; check that no debug code is left.
- **Unity Editor / manual:** Player Settings (title per DL-012 / CFG-01), build, smoke test outside the Editor.

---

## Sequential order

A single ordered list for one developer. ★ marks the integration milestones.

1. P1-01 → P1-02 → P1-03 → P1-04 (catalogue)
2. P1-05 → P1-04 (config assets)
3. P1-06 → P1-07
4. P1-08 → P1-09 → P1-10 (→ P1-11 optional)
5. P1-18 → P1-12 → P1-13 → P1-14 → P1-16 → P1-15 → ★ P1-44
6. P1-21 → P1-19 → P1-20
7. P1-26 → P1-27 → P1-24 → P1-25 → P1-22 → P1-23
8. P1-40 (core: stations + arrival event) → P1-29 → P1-28 → P1-32 (dialogue) → P1-33 (A/B) → ★ P1-45 (A/B)
9. P1-17 → P1-30 → P1-31 → P1-32 (spots) → P1-33 (C/Expose) → P1-45 (C/Expose re-check) → P1-47 → P1-48
10. P1-39 → P1-40 (completion) → P1-41 → P1-42 → P1-43
11. P1-34 → P1-35 → P1-36 → P1-37 → P1-38 → ★ P1-46
12. P1-49 → P1-50 → P1-51 → P1-52

Steps 6–11 may be reordered if a decision arrives earlier for a later block.

**Change from the first version (INFERRED from DL-209):** P1-40's station progression is now needed before the Báo
flow, because Báo boards at a station. The original P1-33/P1-28 dependency lists in the source are unchanged; this
is an ordering adjustment only. P1-40 is split into a core part (step 8) and its completion (step 10), which still
satisfies its original dependencies on P1-36/P1-39 by step 10.

---

## Dependency cycles and how to resolve them

The original dependencies are **not** changed. Each cycle is broken by implementing a contract (P1-06) first,
then building one side against a temporary stub, and completing acceptance in a later pass. All approaches here are **PROPOSED**.

| Cycle (as written in the source) | Resolution |
|---|---|
| **P1-22 Dialogue UI ↔ P1-25 Dialogue Runner** | P1-06 defines a view contract (runner → view: show line, show choices, hide; view → runner: advance, choose). Build P1-25 against a stub view with EditMode tests, then P1-22 against the contract. Both are accepted together. |
| **P1-30 Investigate Logic ↔ P1-31 Focus View** | P1-30 publishes spot state and hold progress (0–1) and accepts begin/cancel/exit input. Build P1-30 with tests first; P1-31 renders state only. |
| **P1-36 Ending ↔ P1-39 Timer ↔ P1-40 Journey** | Timer and journey run in parallel (DL-210), so neither drives the other. Define the events first: `TimerExpired`, station arrival / `ArrivedAtAnPhu` / `ArrivedAtFinalStation`, ending triggered/finished. Build P1-40 core → P1-39 → P1-36. P1-40 reaches P1-36 at An Phú through an event. The Day End sequence (DL-212) is wired in P1-41. **How Timer expiry and final-station arrival line up is unresolved ([GD-06](../../Design/OPEN_QUESTIONS.md#gd-06)); no timing behaviour is invented.** |
| **P1-41 Day End ↔ P1-43 Result Screen** | P1-41 produces a result object (Daily Merit, threshold, eligible). Build P1-41 with a debug result display and tests, then P1-43 binds to the result. |
| **P1-37 / P1-38 Ending staging ↔ P1-46 Integration** | Stage each Ending in a test scene, triggered by a debug trigger that uses the same event P1-36 will send, then integrate in P1-46. Ending 2 uses a configurable fixed viewpoint until GD-12 is answered (DL-216). |

Other notable non-numeric orderings (INFERRED from the original dependencies and decisions):
- P1-20 depends on P1-21 (UI), so P1-21 comes first.
- P1-16 camera depends on P1-12 player; P1-15 stamina depends on P1-07 GameState.
- P1-31 depends on P1-17, so camera override is built in phase 5, not with P1-16.
- Báo needs station arrival (DL-209), so P1-40's core comes before P1-28/P1-33 (see Sequential order).

## Decisions to revisit when a team joins (out of scope now)

The handoff's ownership boundaries (for example "Member B does not edit the main scene") become relevant again with
more than one person. Single-owner files would then be: main scene(s), `InputSystem_Actions.inputactions`,
`TagManager.asset`, `EditorBuildSettings.asset`, and the P1-06 contract files.
