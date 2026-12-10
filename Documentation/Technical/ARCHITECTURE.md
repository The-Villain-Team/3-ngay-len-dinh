# Architecture

> **Current reference.** §1 describes what exists in the repository now; §2 the approved architecture rules (items marked
> **PROVISIONAL** / **BASELINE FOR TESTING** are user-approved, everything else is **PROPOSED**); §3 lists the open technical questions, then the settled ones (archived) for traceability.
> System contracts: [SHARED_INTERFACES.md](SHARED_INTERFACES.md). Decisions: [DECISION_LOG.md](../Design/DECISION_LOG.md).
>
> **History:** the task-by-task implementation records (P1-01 audit, P1-05 setup, P1-06 … the integrated slice) are in
> [Archive/ARCHITECTURE_HISTORY.md](../Archive/ARCHITECTURE_HISTORY.md), with their **original section numbers (§1.1, §1.3 – §1.15)**.
> A reference such as "ARCHITECTURE_HISTORY §1.9" written before 2026-11-21 means that archive. Read it only when the exact history of a
> system is needed (file lists, test counts, verification runs of a past task).
>
> **Update this file only when the architecture changes** (a new system, host, folder, scene role or dependency), not after every task.
>
> Guiding principle (PROPOSED): this is a small greybox prototype for one developer. Prefer plain MonoBehaviours and
> plain C# classes, Inspector wiring and C# events. Avoid frameworks, DI containers, and abstraction layers that no
> current task needs.

## Contents

- [1. Verified current state](#1-verified-current-state): [layout](#repository-and-unity-project-layout) · [engine and settings](#engine-and-settings) ·
  [systems map](#systems-map) · [composition](#composition-hosts-scenes-and-test-harnesses) · [data](#data-files) · [tests](#tests)
- [2. Intended architecture and rules](#2-intended-architecture-and-rules) (scenes, folders, composition, responsibilities, data, UI, movement, testing, input)
- [3. Technical questions: open and settled](#3-technical-questions-open-and-settled)

## 1. Verified current state

*Verified from the repository on 2026-11-21 (branch `feature/p1-30-investigate-logic`, uncommitted work included).*

### Repository and Unity project layout

```
3-ngay-len-dinh/
├── CLAUDE.md, README.md, PROJECT_STATUS.md
├── .claude/skills/               start-task, finish-task
├── Documentation/                Project/, Planning/Prototype1/, Design/, Technical/, Archive/ (history), Source/ (never edited)
└── Game/                         Unity project root (open in Unity Hub)
    ├── Assets/_Project/
    │   ├── Scripts/              CongQuaExpress.Game.asmdef (one assembly for all folders below)
    │   │   ├── Core/ (+ Ids/)    GameState, InputLock, TuningConfig, typed IDs
    │   │   ├── Player/           movement, pose, stand/sit, stamina
    │   │   ├── Train/            carriage, train layout, markers, seat registry; visual-only scenery scroll + SunlightFlicker (DL-549)
    │   │   ├── NPC/              NPC actors, NPC mover
    │   │   ├── Interaction/      picking, router, seat clicks, Investigate logic + budget + spot loader
    │   │   ├── Dialogue/         dialogue data, loader, library, runner
    │   │   ├── Systems/          story state, Merit, EventDirector, commands, event flows, journey, camera
    │   │   ├── UI/               views (dialogue, toast, thought, Focus View, confirm prompt), UiMessages
    │   │   └── DevTools/         test-scene harnesses and stubs (not used by gameplay)
    │   ├── Editor/               Editor-only tools, no asmdef (Assembly-CSharp-Editor): Tools > Áp ánh sáng cho nhân vật (DL-549)
    │   ├── Tests/EditMode/       CongQuaExpress.Tests.EditMode.asmdef + EditMode tests
    │   ├── Tests/PlayMode/       CongQuaExpress.Tests.PlayMode.asmdef + PlayMode scene tests (DL-500)
    │   ├── Data/                 config assets (*.asset), Dialogue/*.json, Investigate/*.json
    │   ├── Prefabs/              Train/Carriage.prefab; UI/ UiRoot, DialogueBox, Toast, ThoughtPanel, FocusView, ConfirmPrompt
    │   └── Scenes/               Main/Main.unity (build scene); Test/ (see "Composition")
    ├── Assets/Settings/          URP assets, InputSystem_Actions.inputactions (project-wide actions)
    ├── Assets/TextMesh Pro/      TMP essential resources
    ├── Packages/, ProjectSettings/
```

### Engine and settings

| Item | Value | Evidence |
|---|---|---|
| Unity | 6000.6.9f1 (8c45277fb9c5) | `ProjectSettings/ProjectVersion.txt` |
| Rendering | URP 17.6.0, 2D Renderer | `manifest.json`, `Assets/Settings/` |
| Input | Input System 1.20.1, new input only. Player map: Move (A/D, ←/→), Stand (W, ↑), Sit (S, ↓), Advance (Space, Enter), Point, Click. UI map: Point, Click, Cancel (Esc), Submit/Navigate without bindings. Keyboard&Mouse only; no E / Interact (DL-406 – DL-409, DL-417, DL-419, DL-431) | `InputSystem_Actions.inputactions` |
| Serialization / Play Mode | Force Text; Domain + Scene Reload on | `EditorSettings.asset` |
| Physics 2D | default gravity (0, −9.81); queries hit triggers; fixed timestep 0.02 s | `Physics2DSettings.asset`, `TimeManager.asset` |
| Editor | new scripts LF; root namespace `CongQuaExpress` (DL-413) | `EditorSettings.asset` |
| Camera | orthographic size **2.925** baseline (DL-412, DL-423) | scenes |
| Layers | 6 `Player`, 7 `NPC`, 8 `World`, 9 `Interactable`, 10 `Decorative`. Sorting: `Default`, `Background`, `Environment`, `DecorativeSeats`, `Characters`, `Foreground` (DL-410, DL-411, DL-418, DL-422) | `TagManager.asset` |
| Build | Windows only; build list = `Main.unity` (DL-415); productName `3 Ngay Len Dinh` ([CFG-01](../Design/OPEN_QUESTIONS.md#cfg-01)) | `EditorBuildSettings.asset`, `ProjectSettings.asset` |
| Packages | uGUI/TextMeshPro, Test Framework 1.8.0, 2D packages, **Unity Pipeline 1.0.0** (Unity MCP, DL-425). `testables`: `com.unity.inputsystem` (InputTestFixture, DL-500). No Cinemachine | `manifest.json` |
| Unity Connect | off (DL-428); Unity may re-enable it during a build or sign-in | `UnityConnectSettings.asset` |

### Systems map

Each system: a plain C# core (EditMode-testable) behind an interface, wrapped by a scene MonoBehaviour ("host") where it needs the scene.
Contract column = section of [SHARED_INTERFACES.md](SHARED_INTERFACES.md). History = section of [ARCHITECTURE_HISTORY](../Archive/ARCHITECTURE_HISTORY.md).

| System | Main types (folder) | Owns | Contract | Tasks · history |
|---|---|---|---|---|
| Game state, input lock | `GameState`, `InputLock`, `GameStateHost` (Core) | current mode (handle stack), gameplay input lock | §2, §3 | P1-07 · §1.5 |
| Tuning config | `TuningConfig` → one config asset per system, values `TunedFloat` / `TunedBool` with `ConfigValueStatus` (Core + each folder) | all tunable values with status and source (DL-443) | – | P1-04 · §1.6, §1.9 |
| IDs | `SeatId`, `NpcId`, `StoryFlagId`, `MeritAwardId`, `DialogueId`, `CommandId` (Core/Ids); string lists `NpcIds`, `StoryFlags`, `MeritAwards`, `EventIds`, `CommandIds` | ID strings in one place | Identifier conventions | P1-06 · §1.5 |
| Player | `PlayerController`, `PlayerPoseMachine`, `PlayerStamina` / `StaminaModel` (Player) | movement, pose, stand/sit, stamina; `RequestSit` + `SitConfirmation` hook | §1 | P1-12 – P1-15 · §1.9, §1.15 |
| Train and seats | `Carriage`, `TrainLayout`, `GameplayMarker`, `Seat`, `SeatRegistry`, `SeatSystemHost`, `SeatSetupConfig` (Train) | seat state and occupant (single source of truth) | §1 | P1-08 – P1-10, P1-18 · §1.9 |
| Camera | `CameraRig`, `CameraOverrideStack`, `CameraFollowMath` (Systems) | follow, bounds, override stack (no Cinemachine) | §10 | P1-16, P1-17 · §1.9 |
| Interaction | `PointerPicker`, `PickRules`, `HoverHighlight`, `InteractionRouter` / `InteractionRouterHost`, `SeatClickHandler`, `TooFarToastRelay` (Interaction) | pick target, range/lock check, dispatch | §4 | P1-19, P1-20 · §1.9 |
| Dialogue | `DialogueLoader`, `DialogueLibrary`, `DialogueRunner`, `NpcDialogueHandler` (Dialogue); JSON data | dialogue flow, choice filtering, effects through owners | §5, §6 | P1-24, P1-25 · §1.7, §1.8 |
| Story state | `StoryState`, `ConditionEvaluator`, `StoryFlags` (Systems) | Story Flags, conditions | §6, §7 | P1-26 · §1.6 |
| Merit | `MeritLedger`, `MeritConfig`, `MeritAwards` (Systems) | awards, Daily Merit | §8 | P1-27 · §1.6 |
| Events and commands | `EventDirector`, `CommandRegistry`, `EventDefinition`, `EventConfig` (Systems) | when events run, event state, dialogue commands | §6, §12 | P1-28 · §1.11 |
| NPC movement | `NpcMover`, `NpcMoverHost`, `NpcActor` (NPC) | NPC walking along the aisle | §12 | P1-29 · §1.11 |
| Investigate | `InvestigateSession`, `InvestigateBudget` (daily, shared, DL-495), `SpotSetLoader` (Interaction); `FocusView`, `InvestigateStage` (UI) | spot states, hold timing, results; Focus View presentation | §10, §12 | P1-30 – P1-32 · §1.12 – §1.15 |
| Story flows | `BaoEventFlow` (D1-E01), `QuanEventFlow` (D1-E02), `GirlSeatChangeFlow` (D1-I04), `WorkerEventFlow` (D1-E03, DL-501), `NpcSeatTransfer`, `SeatChangeConfirmation` (Systems) | per-event steps, recovery, station charges | §12 | P1-33 – P1-35, DL-501 · §1.14, §1.15 |
| Ambient cameo lines | `AmbientChatter` (NPC): world-space lines above a non-interactive cameo while the player is near (Tân) | none (no dialogue, no lock) | — | DL-501 |
| Station time | `TrainJourney` (Systems) | current station; `Spend` is the only way to advance (DL-488) | – | integrated slice · §1.15 |
| UI views | `DialogueBoxView`, `ToastView`, `ThoughtView`, `ConfirmPromptView`, `UiPointerGuard`, `UiMessages` (UI); `UiRoot` prefab | presentation only | §11 | P1-21 – P1-23 · §1.8 |
| Not built yet | Timer (P1-39; `ITimer`, `TimerConfig` only), Day End (P1-41), Ending logic and scenes (P1-35 – P1-38), Main-scene integration (P1-44 / P1-45) | | §9 | |

### Composition: hosts, scenes and test harnesses

- **Production host:** `StorySystemsHost` (Systems) builds, once per run, `StoryState`, `MeritLedger`, `DialogueRunner`, `EventDirector`
  (+ `CommandRegistry`), `TrainJourney`, `InvestigateBudget` + `InvestigateSession` and the three story flows plus `SeatChangeConfirmation`.
  It references in the Inspector: `GameStateHost`, `SeatSystemHost`, `NpcMoverHost`, `CameraRig`, `InteractionRouterHost` and the views
  (`DialogueBoxView`, `FocusView`, `ThoughtView`, `ConfirmPromptView`). `BeginNewDay()` is the day-transition hook.
- **Scenes** (`Assets/_Project/Scenes/`):

| Scene | Role | Wiring |
|---|---|---|
| `Main/Main.unity` | build scene; still camera + light only (integration P1-44 / P1-45) | – |
| `Test/BaoEvent_Test.unity` | **current integrated test scene** (Báo, Quân, the girl, Khánh, station time) | `StorySystemsHost` + `StoryDebugStatus` + `DevPanel` (F1) |
| `Test/BaoInvestigate_Test.unity` | Investigate / Focus View alone | `InvestigateTestHarness` |
| `Test/TrainSlice_Test.unity` | train slice (movement, seats, picking, camera) | `TrainSliceTestHarness` |
| `Test/DialogueUI_Test.unity` | dialogue UI | `DialogueUiTestHarness` |
| `Test/Prototype1_Test.unity` | P1-05 empty test scene | – |

- `DevTools/` harnesses and stubs (`StationArrivalStub`, DL-474; `LoggingCommandRegistry`; `WorldClickProbe`) exist only for test scenes.

### Data files

- Config assets in `Assets/_Project/Data/`: `TuningConfig` (root) → `PlayerConfig`, `StaminaConfig`, `InteractionConfig`, `CameraConfig`,
  `InvestigateConfig`, `TimerConfig`, `MeritConfig`, `UiConfig`, `NpcConfig`, `EventConfig`; seat setup `SeatSetup_Day1`.
- Dialogue: `Data/Dialogue/D1_*.json` (Báo intro/request, Quân intro/request, the girl, the girl's confrontation, Khánh, Khánh's girlfriend).
  Text verbatim from the GDD; schema in SHARED_INTERFACES §5.
- Investigate spot sets: `Data/Investigate/BAO.json`, `QUAN.json`, `PINK_HAIR_GIRL.json` (format DL-477, SHARED_INTERFACES §12).

### Tests

- EditMode tests in `Assets/_Project/Tests/EditMode/` (one fixture per system, plus `JourneySliceTests` with real systems and data).
  Latest count and result: see [PROJECT_STATUS.md](../../PROJECT_STATUS.md).
- PlayMode tests in `Assets/_Project/Tests/PlayMode/` (DL-500): `StorySceneFixture` (loads `BaoEvent_Test`, virtual keyboard/mouse via
  `InputTestFixture`, fails on any warning/error, prints a scene snapshot on timeout) and `BaoEventScenePlayTests`. Run them filtered by the
  assembly `CongQuaExpress.Tests.PlayMode` (the Test Runner also lists 4 Input System integration tests). Over Unity MCP they must run
  asynchronously: `unity command test run --mode playmode --filter CongQuaExpress.Tests.PlayMode --filter-type assembly --async-tests true`,
  then poll `unity command test status`.

## 2. Intended architecture and rules

*References to §1.4 – §1.15 in this section point to [ARCHITECTURE_HISTORY](../Archive/ARCHITECTURE_HISTORY.md).*

### 2.1 Scenes (PROVISIONAL, DL-403, DL-415)
- `Assets/_Project/Scenes/Main/Main.unity`: the single main gameplay scene. Intended content *(PROPOSED)*: the four-car train,
  the Player, the camera, a `GameSystems` root object/prefab with the system components, and the UI canvas.
- `Assets/_Project/Scenes/Test/Prototype1_Test.unity`: the approved test scene. Further sandbox scenes only if a task needs one.
- `Assets/Scenes/SampleScene.unity` stays as a file.
- Build Settings: `Main.unity` first; SampleScene removed from the build list once Main exists.
- *Built in P1-05 (§1.4):* both scenes exist with only a camera and the global 2D light; Main is the only build scene.

### 2.2 Scripts and folders
*Status: PROVISIONAL (DL-404, DL-405, DL-413).*
- **Approved:** root namespace `CongQuaExpress` (also the Editor root namespace). Game assembly `CongQuaExpress.Game`. EditMode test
  assembly `CongQuaExpress.Tests.EditMode`. Script folders `Core`, `Player`, `Train`, `NPC`, `Interaction`, `Dialogue`, `Systems`, `UI`.
  New scripts use LF line endings.
- The source (P1-05) suggests "Player, Environment, Gameplay/Systems, UI, Data/Dialogue, Tests … hoặc cấu trúc tương đương". The approved
  set is treated as that equivalent structure *(INFERRED)*.
- **Responsibility mapping: PROVISIONAL, revisable (DL-420).** Test location: PROVISIONAL (DL-421). Entries marked `[TA-12]` are
  systems the mapping does not name; their placement is a PROPOSED placeholder, decided at each task's `/start-task`
  ([TA-12](../Design/OPEN_QUESTIONS.md#ta-12)).

```
Assets/_Project/Scripts/                       (CongQuaExpress.Game.asmdef here, covering all subfolders)
├── Core/          GameState, bootstrap, global game modes                                 (P1-07)
│                  [TA-12] InputLock (part of the P1-07 module, INFERRED); root `TuningConfig` + `ConfigValueStatus` (P1-04, DL-443); shared contracts (P1-06)
│   └── Ids/       typed shared IDs (P1-06; DL-440 PROVISIONAL). Other P1-06 contracts sit in the folder of the owning system (§1.5)
├── Player/        player control, movement, standing and sitting                          (P1-12 – P1-14)
│                  [TA-12] stamina (P1-15)
├── Train/         carriage, seat system, stations                                         (P1-08 – P1-11, P1-18, P1-40)
├── NPC/           NPC control, boarding and NPC behaviour                                 (P1-29; Báo boarding in P1-33)
├── Interaction/   raycasting, target selection, interactable contracts                   (P1-19, P1-20)
│                  [TA-12] Investigate logic (P1-30)
├── Dialogue/      dialogue flow and choices                                               (P1-24, P1-25)
├── Systems/       timer, merit and day progression                                        (P1-27, P1-39, P1-41)
│                  StoryState + ConditionEvaluator (P1-26), MeritLedger + MeritConfig (P1-27): DL-445 PROVISIONAL
│                  [TA-12] EventDirector (P1-28), Ending logic (P1-35/36), camera follow/override (P1-16/17)
├── UI/            HUD, dialogue UI and UI controllers                                     (P1-21 – P1-23, P1-31, P1-42, P1-43)
│                  P1-21 – P1-23 views, UiConfig, UiPointerGuard (§1.8; DL-459 PROVISIONAL)
└── DevTools/      test-scene harnesses and test doubles, not used by gameplay (§1.8; DL-459 PROVISIONAL)
                   Báo package (§1.10; placement PROVISIONAL, DL-477): Systems/ EventDirector, CommandRegistry, Báo flow, story host;
                   NPC/ mover; Interaction/ Investigate logic + spot loader; UI/ Focus View; DevTools/ station-arrival stub (DL-474)
Assets/_Project/Tests/EditMode/   CongQuaExpress.Tests.EditMode.asmdef + EditMode tests   (DL-421)
Assets/_Project/Tests/PlayMode/   CongQuaExpress.Tests.PlayMode.asmdef + PlayMode scene tests   (DL-500)
Assets/_Project/Data/             ScriptableObject assets (tuning, Merit baselines, stations, seat setup), dialogue data
```

### 2.3 Runtime composition
- **PROVISIONAL (DL-302):** systems communicate through **C# events**; references are **wired in the Inspector**, once, from a
  single `GameSystems` object *(the single root object is PROPOSED)*.
- **PROVISIONAL (DL-301):** **GameState is the central owner of game modes.** Other systems react to `ModeChanged`.
- PROPOSED: logic with testable acceptance criteria lives in plain C# classes wrapped by MonoBehaviours: InputLock, SeatRegistry,
  StoryState + condition evaluator, MeritLedger, DialogueRunner core, Investigate hold logic, Timer core, Journey progression,
  Ending eligibility, Day End eligibility.
- Domain Reload is enabled, so static state resets on Play. Static state is still avoided except for constants.

### 2.4 System responsibilities (source-of-truth rules CONFIRMED; component shapes PROPOSED)

| System | Owns (source of truth) | Must not | Task |
|---|---|---|---|
| GameState / InputLock | current mode (DL-301), active locks | contain Báo/Khánh content or decide flags | P1-07 |
| Player | horizontal movement (A/D), stand (W hold) / sit (S) state, pose, `CurrentSeat` reference (DL-202, DL-203) | change seat occupancy; run its own InputLock; move while seated | P1-12 – P1-14 |
| Stamina | stamina value and speed multiplier | exist as a second copy in gameplay systems | P1-15 |
| Camera | horizontal follow, bounds, override stack | decide when Endings happen; (no Dialogue camera view in P1, DL-217) | P1-16, P1-17 |
| SeatSystem | state and occupant of the **gameplay seat row** (DL-201) | delegate occupant ownership to Player or Dialogue; register decorative seats | P1-18 |
| Picking | target under pointer, hover | check range, open dialogue, show Too Far; pick decorative/background objects | P1-19 |
| Interaction router | range, lock check, dispatch, Too Far request | auto-select another target; move the player | P1-20 |
| UI views (functional, DL-218) | presentation only | compute range, flags, Merit, timers | P1-21 – P1-23, P1-31, P1-42, P1-43 |
| Dialogue loader/runner | dialogue flow, choice filtering, executing effects through owners (incl. Merit choice effects, DL-214) | hold Báo/Khánh content in code | P1-24, P1-25 |
| StoryState | flags (DL-114 + `D1_KHANH_CONNECTED`), condition evaluation, composite flags (DL-123) | create unapproved flags | P1-26 |
| MeritLedger | awards, totals, Daily Merit (BASELINE values, DL-213) | own the reward threshold rule | P1-27 |
| EventDirector | when events happen (Báo at station 2, DL-209), event state, commands | contain movement/animation or dialogue text | P1-28 |
| NPC mover | NPC movement along the aisle and arrival | decide when NPCs move | P1-29 |
| Investigate | spot states, hold timing, results | award Merit; own UI | P1-30 |
| Ending logic | ending conditions, timing, ending flags | stage the scenes | P1-36 |
| Timer / Journey | remaining time; stations and arrival events, running in parallel (DL-210) | show UI | P1-39, P1-40 |
| Day End | end-of-day sequence (DL-212), eligibility result | create rewards; lower the threshold | P1-41 |

### 2.5 Data and configuration
- **PROVISIONAL (DL-303):** configurable gameplay data as **ScriptableObjects**: tuning (DL-122), Merit baselines (DL-213), station list,
  seat setup/initial occupancy (DL-207). Each value keeps its status label (BASELINE / PROPOSED) in the P1-04 catalogue.
- **Shared configuration structure (DL-443, option (b)):** one root `TuningConfig` asset (`Assets/_Project/Data/TuningConfig.asset`)
  references one configuration asset per system; each value carries a `ConfigValueStatus`. Sections are added only when a task needs
  them. Existing: `MeritConfig` (P1-27), `UiConfig` (P1-21), and since the train-slice work package `PlayerConfig`, `StaminaConfig`,
  `InteractionConfig`, `CameraConfig`, `InvestigateConfig`, `TimerConfig` (values as `TunedFloat` / `TunedBool` with status + source).
  Catalogue: §1.9. Seat setup / initial occupancy: `SeatSetup_Day1.asset` (§1.9).
- **Dialogue data format (DL-447, DL-448):** JSON TextAssets, one dialogue per file, read with `JsonUtility` and validated by
  `DialogueLoader` (§1.7). Text is copied verbatim from the GDD. Shared model frozen in v1.2 (DL-450). Location of the game's dialogue files and loading/discovery: deferred (DL-451).
- **IDs** (seat, flag, award, event, spot, marker) are stored as strings with constants in one place; loaders/validators catch typos.

### 2.6 UI
- **PROVISIONAL (DL-304):** uGUI + TextMeshPro. **Vietnamese font: Liberation Sans (CONFIRMED, DL-454)**, static TMP atlas.
- **CONFIRMED (DL-218):** functional prototype/mockup; readability and interaction over polish.
- One canvas in the main scene. UI raycasts must block gameplay clicks (P1-21, P1-22, P1-42 acceptance). Views subscribe to system events.
- **Built (§1.8; approved DL-453 – DL-459, toast duration value still PROPOSED):** `UiRoot` prefab (Overlay, 1920×1080 reference, match 0.5); views `DialogueBoxView`,
  `ToastView`, `ThoughtView`; shared contracts `INotificationView`, `IThoughtView` (v1.3); world picking ignores clicks over UI (helper `UiPointerGuard`). The Main
  scene does not contain the UI yet (integration P1-44 / P1-45).

### 2.7 Movement, layout and camera
- **CONFIRMED:** horizontal movement only (A/D); no depth lanes for the player (DL-202). One gameplay seat row; the opposite row is
  decorative (DL-201; presentation [GD-14](../Design/OPEN_QUESTIONS.md#gd-14)). Rev B dimensions and seat positions are BASELINE FOR TESTING (DL-204, DL-205).
- **BASELINE FOR TESTING (DL-412, DL-423):** 1 Rev B unit = 1 Unity unit. Orthographic size **2.925** is the greybox baseline for the
  **seated interaction view** (Rev B F1, 10.4 × 5.85u) at **16:9**. It is **not a follow-camera specification**. Follow-camera framing and
  other aspect ratios: [GD-15](../Design/OPEN_QUESTIONS.md#gd-15).
- **PROVISIONAL (DL-410, DL-418):** layers and assignment, one layer per GameObject:
  - `Player`: player objects and their colliders.
  - `NPC`: NPC objects and colliders, including clickable NPCs.
  - `Interactable`: clickable gameplay seats and generic clickable props.
  - `World`: train geometry and non-interactable world objects.
  - `Decorative`: decorative objects and the opposite seat row.
  - Interaction raycasts include **`NPC` and `Interactable`**.
- **PROVISIONAL (DL-411, DL-422):** sorting layers back to front: `Default`, `Background`, `Environment`, `DecorativeSeats`, `Characters`, `Foreground`.
- **CONFIRMED for P1-05 (DL-416):** global Physics 2D gravity unchanged. PROPOSED for P1-12: kinematic Rigidbody2D (or gravity scale 0)
  with a horizontal clamp ([TA-07](../Design/OPEN_QUESTIONS.md#ta-07)).
- PROPOSED: a small custom camera script for horizontal follow/clamp plus a push/pop override stack, without Cinemachine ([TA-08](../Design/OPEN_QUESTIONS.md#ta-08)).
  The Ending 2 override uses a fixed configured viewpoint (DL-216; location [GD-12](../Design/OPEN_QUESTIONS.md#gd-12)).

### 2.8 Testing
- **EditMode tests** (Unity Test Framework, installed) for the pure-logic classes in §2.3, mapped to acceptance criteria and to GDD Part 14
  test IDs where they apply to Prototype 1.
- **Debug tools** required by the handoff: seat state/occupant view (P1-18, optional), flag view (P1-26), event state log (P1-28),
  Merit debug data for eligibility ≥ 7 and < 7 (P1-41).
- **PlayMode tests** (DL-500) for integrated scene behaviour driven by real input; new Play Mode checks are added as tests, not as one-off
  scripted MCP runs.
- **Manual checklists** for Play Mode checks, including validation of BASELINE values.
- How tests are executed: [TA-09](../Design/OPEN_QUESTIONS.md#ta-09).

### 2.9 Input (PROVISIONAL, DL-406 – DL-409, DL-417, DL-419)
- **Player input:**
  - A/D, plus Left/Right arrows: horizontal movement.
  - W, plus Up arrow: stand. Both use exactly the same hold rule: measured in code against the configurable duration from the tuning
    config (BASELINE 0.45 s); no Input System Hold interaction.
  - S, plus Down arrow: sit.
  - **Space and Enter: Advance (dialogue)**, as in GDD §4.1 and handoff P1-05/P1-22. Left click also advances (GDD §4.1).
  - Mouse position and left click: pointer and click.
  - No E.
- **UI map:**
  - Point and Click.
  - Cancel bound explicitly to `<Keyboard>/escape`.
  - Submit kept for the UI input module, **without an Enter binding** (no keyboard binding).
  - Navigate kept, without any keyboard bindings (DL-431).
  - UI choices are mouse-driven.
- **Removed:**
  - The RightClick, MiddleClick, ScrollWheel and TrackedDevice* actions.
  - Joystick, Pen, Gamepad, Touch and XR bindings.
  - Every control scheme except Keyboard&Mouse.
- **Note (INFERRED):** the UI input module must use this asset's UI map (P1-21). Unity's default UI actions bind Submit to Enter, which
  would bring back the double handling that DL-417 avoids.
- **Wiring:** `InputActionReference` fields assigned in the Inspector. The generated C# class stays off.
- **The asset stays where it is** (`Assets/Settings/InputSystem_Actions.inputactions`, same GUID). It is registered as the project-wide actions asset.

### 2.10 Deferred (CONFIRMED, DL-217)
- Dialogue Camera View (GDD §12.3).
- Audio implementation (GDD §13.2), except the train music / rumble of DL-560 (`Train/TrainAmbience`; music file in `_Project/Audio/Resources/`).

## 3. Technical questions: open and settled

### Open or partly resolved (details in [OPEN_QUESTIONS.md](../Design/OPEN_QUESTIONS.md))

| ID | Topic | Status |
|---|---|---|
| [TA-13](../Design/OPEN_QUESTIONS.md#ta-13) | Post-processing shader warnings in the player | Open, deferred (DL-430) |
| [TA-12](../Design/OPEN_QUESTIONS.md#ta-12) | Folder for systems not named in DL-420 | Open, non-blocking for P1-05 (P1-06 contract files placed by DL-440) |
| [TA-14](../Design/OPEN_QUESTIONS.md#ta-14) | P1-06 / P1-07 contract review | Partly resolved (DL-433 – DL-440); Stamina in Cutscene open; host placement deferred (DL-439) |
| [GD-15](../Design/OPEN_QUESTIONS.md#gd-15) | Follow-camera framing, non-16:9 aspect ratios | Open, non-blocking for P1-05 |
| [TA-07](../Design/OPEN_QUESTIONS.md#ta-07) | Movement physics | Partly resolved (horizontal only); recommendation (kinematic Rigidbody2D, cast against `World`) implemented in [ARCHITECTURE_HISTORY §1.9](../Archive/ARCHITECTURE_HISTORY.md#19-first-playable-train-slice-record-p1-02--p1-04-p1-08--p1-10-p1-12--p1-20) (archived record), awaiting confirmation |
| [TA-08](../Design/OPEN_QUESTIONS.md#ta-08) | Camera (custom vs Cinemachine) | Open; recommendation (small custom script, no package) implemented in [ARCHITECTURE_HISTORY §1.9](../Archive/ARCHITECTURE_HISTORY.md#19-first-playable-train-slice-record-p1-02--p1-04-p1-08--p1-10-p1-12--p1-20) (archived record), awaiting confirmation |
| [TA-09](../Design/OPEN_QUESTIONS.md#ta-09) | Test execution | Open |

### Settled (PROVISIONAL or resolved; entries archived in [OPEN_QUESTIONS_RESOLVED.md](../Archive/OPEN_QUESTIONS_RESOLVED.md))

| ID | Topic | Status |
|---|---|---|
| [TA-01](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-01) | Scene organization | PROVISIONAL (DL-403) |
| [TA-02](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-02) | Namespace, asmdefs, folders | PROVISIONAL (DL-404, DL-405, DL-413) |
| [TA-11](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-11) | P1-05 setup details (layer assignment, test folder, folder mapping, binding details) | PROVISIONAL (DL-417 – DL-421); remainder resolved: `Navigate` kept without bindings (DL-431) |
| [TA-03](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-03) | System wiring and events | PROVISIONAL (DL-302) |
| [TA-04](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-04) | Tuning config format | PROVISIONAL (DL-303) |
| [TA-05](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-05) | Dialogue data format | Resolved: JSON TextAssets (DL-447, DL-448) |
| [TA-16](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-16) | P1-24 review (contract v1.2) | Resolved: v1.2 frozen (DL-450); deferred items (DL-451) |
| [TA-06](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-06) | UI stack and font | Stack PROVISIONAL (DL-304); font resolved: Liberation Sans (DL-454) |
| [TA-17](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-17) | Dialogue & UI review (v1.3, font, thought close, advance click, runner edge case, toast, tooling) | Resolved (DL-453 – DL-459) |
| [TA-18](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-18) | Train-slice review items (placement, ID formats, test tooling) | Resolved (DL-466, DL-467; item 8 closed 2026-11-21) |
| [TA-19](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-19) | Báo package proposals and the v1.4 contract freeze | Resolved (DL-475 – DL-484; v1.4 frozen, DL-480) |
| [GD-16](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-16) | Investigation attempt mechanism (rule DL-471) | Resolved (DL-478, 2026-11-21) |
| [TA-10](../Archive/OPEN_QUESTIONS_RESOLVED.md#ta-10) | GameState modes vs Player states | PROVISIONAL (DL-301) |
| [CFG-03](../Archive/OPEN_QUESTIONS_RESOLVED.md#cfg-03), [CFG-04](../Archive/OPEN_QUESTIONS_RESOLVED.md#cfg-04), [CFG-05](../Archive/OPEN_QUESTIONS_RESOLVED.md#cfg-05) | Input actions, layers, build scenes | PROVISIONAL (DL-406 – DL-411, DL-415, DL-417 – DL-419, DL-422) |
