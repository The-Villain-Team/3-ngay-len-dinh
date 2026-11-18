# Architecture

> Three clearly separated parts:
> **§1 Verified current state** (facts from the repo, 2026-11-18) ·
> **§2 Intended architecture**: items marked **PROVISIONAL** are user-approved directions (DL-301 – DL-304),
> everything else is **PROPOSED**; nothing in §2 is built yet ·
> **§3 Unresolved technical decisions** (links to [OPEN_QUESTIONS.md](../Design/OPEN_QUESTIONS.md)).
> When something is built and approved, move it into §1. System contracts: [SHARED_INTERFACES.md](SHARED_INTERFACES.md) (draft).
>
> Guiding principle (PROPOSED): this is a small greybox prototype for one developer. Prefer plain MonoBehaviours and
> plain C# classes, Inspector wiring and C# events. Avoid frameworks, DI containers, and abstraction layers that no
> current task needs.

## 1. Verified current state

### 1.1 Repository

```
3-ngay-len-dinh/
├── .gitignore / .gitattributes   OS/IDE ignores; LF normalization (no LFS)
├── CLAUDE.md, README.md
├── .claude/skills/               start-task, finish-task
├── Documentation/                project docs
│   └── Source/                   unchanged sources: Prototype1_Notion_Handoff.docx, "GDD - Ngày 1.docx",
│                                 CarriageLayouts/ (index.html + sheets/*.svg, Rev B)
└── Game/                         Unity project root
    ├── .gitignore                Unity rules (Library, Temp, Logs, UserSettings, *.csproj, *.slnx …)
    ├── .vscode/, .vsconfig       shared IDE config
    ├── Assets/
    │   ├── _Project/             Art/{Characters,Environments}, Audio/{Music,SFX}, Data, Prefabs,
    │   │                         Scenes, Scripts, UI (all empty, .gitkeep only)
    │   ├── Scenes/SampleScene.unity   template scene: Main Camera + Global Light 2D
    │   └── Settings/             UniversalRP, Renderer2D, URP global settings, DefaultVolumeProfile,
    │                             InputSystem_Actions.inputactions (template), scene templates
    ├── Packages/manifest.json
    └── ProjectSettings/
```

### 1.2 Engine and settings

| Item | Value | Evidence |
|---|---|---|
| Unity | 6000.6.9f1 (8c45277fb9c5) | `ProjectSettings/ProjectVersion.txt` |
| Rendering | URP 17.6.0, 2D Renderer | `manifest.json`, `Assets/Settings/` |
| Input | Input System 1.20.1, `activeInputHandler: 1` (new only) | `ProjectSettings.asset` |
| Input actions | Unity template (Move, Look, Attack, **Interact = E**, Crouch, Jump, Previous, Next, Sprint; UI map) | `InputSystem_Actions.inputactions` |
| Serialization | Force Text (`m_SerializationMode: 2`) | `EditorSettings.asset` |
| Enter Play Mode | options enabled, Domain + Scene Reload on (`m_EnterPlayModeOptions: 0`) | `EditorSettings.asset` |
| Physics 2D gravity | (0, −9.81), the default | `Physics2DSettings.asset` |
| Tags / layers / sorting layers | none beyond built-ins | `TagManager.asset` |
| Build scenes | `Assets/Scenes/SampleScene.unity` only | `EditorBuildSettings.asset` |
| Player settings | `productName: 3 Ngay Len Dinh`, `companyName: DefaultCompany`, 1920×1080, fullscreen mode 1 | `ProjectSettings.asset` (official title "3 Ngày lên đỉnh", DL-012; follow-up [CFG-01](../Design/OPEN_QUESTIONS.md#cfg-01)) |
| Other packages | uGUI 2.6.0 (TextMeshPro), Test Framework 1.8.0, Timeline 6.6.0, 2D Animation/Aseprite/PSD/SpriteShape/Tilemap, Visual Scripting 1.9.13, IDE packages | `manifest.json` |
| Not installed | Cinemachine | `manifest.json` |
| Code | **no C# scripts, no asmdefs, no namespace** | `Assets/` |

## 2. Intended architecture (not built yet)

### 2.1 Scenes (PROPOSED, [TA-01](../Design/OPEN_QUESTIONS.md#ta-01) open)
- `_Project/Scenes/Main/` holds the single main gameplay scene: the four-car train, the Player, the camera, a
  `GameSystems` root object/prefab with all system components, and the UI canvas.
- `_Project/Scenes/Test/` holds small sandbox scenes per system (movement test floor, seat test, dialogue UI test, Ending staging).
- Build Settings: the main scene first. SampleScene removed from the build list ([CFG-05](../Design/OPEN_QUESTIONS.md#cfg-05)).

### 2.2 Scripts and folders (PROPOSED, [TA-02](../Design/OPEN_QUESTIONS.md#ta-02) open)
Folders by feature, matching the task groups. P1-05 suggests "Player, Environment, Gameplay/Systems, UI, Data/Dialogue,
Tests … hoặc cấu trúc tương đương". The existing `_Project/` layout is compatible *(INFERRED)*.

```
_Project/Scripts/
├── Core/          GameState, InputLock, config ScriptableObject types, shared IDs/events   (P1-04, P1-06, P1-07)
├── Environment/   carriage/anchor/marker components, seat-ID validation                    (P1-08 – P1-11)
├── Player/        horizontal movement, stand/sit state machine, stamina                    (P1-12 – P1-15)
├── Camera/        horizontal follow/bounds, override                                       (P1-16, P1-17)
├── Seats/         SeatSystem / SeatRegistry (gameplay row only)                            (P1-18)
├── Interaction/   picking, hover, range, dispatch                                          (P1-19, P1-20)
├── Dialogue/      data model, loader, runner                                               (P1-24, P1-25)
├── Story/         StoryState, conditions, Merit, EventDirector, Endings                    (P1-26 – P1-28, P1-33, P1-35, P1-36)
├── NPC/           NPC mover                                                                (P1-29)
├── Investigate/   investigate logic                                                        (P1-30)
├── Journey/       Timer, Train Journey, Day End                                            (P1-39 – P1-41)
└── UI/            toast, dialogue, thought, focus view, HUD, result views                  (P1-21 – P1-23, P1-31, P1-42, P1-43)
_Project/Tests/EditMode/   tests for the pure-logic classes
_Project/Data/             ScriptableObject assets (tuning, Merit baselines, stations, seat setup), dialogue data
```

Assemblies: one runtime asmdef plus one EditMode test asmdef. Names can follow the official title (DL-012); exact names TBD (TA-02).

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
- **Dialogue data format:** TBD ([TA-05](../Design/OPEN_QUESTIONS.md#ta-05)). Options: ScriptableObjects or JSON TextAssets. Text is copied verbatim from the GDD.
- **IDs** (seat, flag, award, event, spot, marker) are stored as strings with constants in one place; loaders/validators catch typos.

### 2.6 UI
- **PROVISIONAL (DL-304):** uGUI + TextMeshPro, with a Vietnamese-capable font ([TA-06](../Design/OPEN_QUESTIONS.md#ta-06): font still open).
- **CONFIRMED (DL-218):** functional prototype/mockup; readability and interaction over polish.
- One canvas in the main scene. UI raycasts must block gameplay clicks (P1-21, P1-22, P1-42 acceptance). Views subscribe to system events.

### 2.7 Movement, layout and camera
- **CONFIRMED:** horizontal movement only (A/D); no depth lanes for the player (DL-202). One gameplay seat row; the opposite row is
  decorative (DL-201; presentation [GD-14](../Design/OPEN_QUESTIONS.md#gd-14)). Rev B dimensions and seat positions are BASELINE FOR TESTING (DL-204, DL-205).
- PROPOSED: kinematic Rigidbody2D (or zero gravity) with a horizontal clamp, without changing global gravity ([TA-07](../Design/OPEN_QUESTIONS.md#ta-07)).
- PROPOSED: a small custom camera script for horizontal follow/clamp plus a push/pop override stack, without Cinemachine ([TA-08](../Design/OPEN_QUESTIONS.md#ta-08)).
  The Ending 2 override uses a fixed configured viewpoint (DL-216; location [GD-12](../Design/OPEN_QUESTIONS.md#gd-12)).

### 2.8 Testing
- **EditMode tests** (Unity Test Framework, installed) for the pure-logic classes in §2.3, mapped to acceptance criteria and to GDD Part 14
  test IDs where they apply to Prototype 1.
- **Debug tools** required by the handoff: seat state/occupant view (P1-18, optional), flag view (P1-26), event state log (P1-28),
  Merit debug data for eligibility ≥ 7 and < 7 (P1-41).
- **Manual checklists** for Play Mode checks, including validation of BASELINE values.
- How tests are executed: [TA-09](../Design/OPEN_QUESTIONS.md#ta-09).

### 2.9 Deferred (CONFIRMED, DL-217)
- Dialogue Camera View (GDD §12.3).
- Audio implementation (GDD §13.2). The empty `_Project/Audio/` folders stay as they are.

## 3. Unresolved technical decisions

| ID | Topic | Status |
|---|---|---|
| [TA-01](../Design/OPEN_QUESTIONS.md#ta-01) | Scene organization | Open |
| [TA-02](../Design/OPEN_QUESTIONS.md#ta-02) | Namespace, asmdefs, folders | Open |
| [TA-03](../Design/OPEN_QUESTIONS.md#ta-03) | System wiring and events | PROVISIONAL (DL-302) |
| [TA-04](../Design/OPEN_QUESTIONS.md#ta-04) | Tuning config format | PROVISIONAL (DL-303) |
| [TA-05](../Design/OPEN_QUESTIONS.md#ta-05) | Dialogue data format | Partly resolved |
| [TA-06](../Design/OPEN_QUESTIONS.md#ta-06) | UI stack and font | Stack PROVISIONAL (DL-304); font open |
| [TA-07](../Design/OPEN_QUESTIONS.md#ta-07) | Movement physics | Partly resolved (horizontal only) |
| [TA-08](../Design/OPEN_QUESTIONS.md#ta-08) | Camera (custom vs Cinemachine) | Open |
| [TA-09](../Design/OPEN_QUESTIONS.md#ta-09) | Test execution | Open |
| [TA-10](../Design/OPEN_QUESTIONS.md#ta-10) | GameState modes vs Player states | PROVISIONAL (DL-301) |
| [CFG-03](../Design/OPEN_QUESTIONS.md#cfg-03), [CFG-04](../Design/OPEN_QUESTIONS.md#cfg-04), [CFG-05](../Design/OPEN_QUESTIONS.md#cfg-05) | Input actions, layers, build scenes | Open / partly resolved |
