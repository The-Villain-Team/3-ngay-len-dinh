# Architecture

> Three clearly separated parts:
> **§1 Verified current state** (facts from the repo; re-verified for the P1-01 audit and updated after the P1-05 implementation, 2026-11-19) ·
> **§2 Intended architecture**: items marked **PROVISIONAL** / **BASELINE FOR TESTING** are user-approved
> (DL-301 – DL-304; P1-05 working baseline DL-403 – DL-423), everything else is **PROPOSED**. The P1-05 project setup
> (scenes, input, layers, folders, assemblies, editor settings, build list) now exists, see §1.4; the gameplay systems built so far are recorded in §1.5 – §1.9;
> §1.10 is the **plan** of the Báo package; its Phase 2 code (P1-28, P1-29) is recorded in §1.11 ·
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
    │   ├── _Project/             Art/{Characters,Environments}, Audio/{Music,SFX}, Data, Prefabs, UI (empty, .gitkeep)
    │   │   ├── Scenes/Main/Main.unity, Scenes/Test/Prototype1_Test.unity   (P1-05)
    │   │   ├── Scripts/          CongQuaExpress.Game.asmdef; Core, Dialogue, Interaction, NPC, Player,
    │   │   │                     Systems, Train, UI (empty, .gitkeep; no C# yet)
    │   │   └── Tests/EditMode/   CongQuaExpress.Tests.EditMode.asmdef (no test scripts yet)
    │   ├── Scenes/SampleScene.unity   template scene, kept as a file, not in the build list
    │   └── Settings/             UniversalRP, Renderer2D, URP global settings, DefaultVolumeProfile,
    │                             InputSystem_Actions.inputactions (P1-05 actions), scene templates
    ├── Packages/manifest.json    + com.unity.pipeline 1.0.0 (DL-425)
    └── ProjectSettings/          + SceneTemplateSettings.json (DL-429)
    (Builds/ is created by local builds and ignored by Game/.gitignore)
```

*Update 2026-11-21:* the tree above is the P1-05 state. Since then `Scripts/` holds the code of §1.5 – §1.9 (folders `Core` (+ `Ids`), `Player`,
`Train`, `NPC`, `Interaction`, `Dialogue`, `Systems`, `UI`, `DevTools`), `Tests/EditMode/` holds the EditMode tests (247 at the train slice),
`Data/` the configuration assets, `Prefabs/` the UI and carriage prefabs, `Scenes/Test/` also `DialogueUI_Test.unity` and `TrainSlice_Test.unity`,
and `Assets/TextMesh Pro/` TMP's essential resources. `main` = `d8413ee` (PR #10). Per-package file lists: §1.5 – §1.9.

### 1.2 Engine and settings

| Item | Value | Evidence |
|---|---|---|
| Unity | 6000.6.9f1 (8c45277fb9c5) | `ProjectSettings/ProjectVersion.txt` |
| Rendering | URP 17.6.0, 2D Renderer | `manifest.json`, `Assets/Settings/` |
| Input | Input System 1.20.1, `activeInputHandler: 1` (new only) | `ProjectSettings.asset` |
| Input actions | **P1-05 actions (DL-406 – DL-409, DL-417, DL-419).** Player map: Move (1D axis: A/D, Left/Right), Stand (W, Up), Sit (S, Down), Advance (Space, Enter, numpad Enter), Point (mouse position), Click (left button). UI map: Navigate (no bindings), Submit (no bindings), Cancel (Escape), Point, Click. Only the Keyboard&Mouse scheme. **No E binding, no `Interact` action.** Same asset and GUID (`2bcd2660…`), registered as project-wide actions (`EditorBuildSettings.asset` `m_configObjects`); `generateWrapperCode: 0`. *Before P1-05: Unity template with Interact = E.* | `InputSystem_Actions.inputactions` (+ `.meta`) |
| Serialization | Force Text (`m_SerializationMode: 2`) | `EditorSettings.asset` |
| Enter Play Mode | options enabled, Domain + Scene Reload on (`m_EnterPlayModeOptions: 0`) | `EditorSettings.asset` |
| Physics 2D | gravity (0, −9.81) (default); queries hit triggers; queries start in colliders = on; full layer collision matrix; FixedUpdate simulation, fixed timestep 0.02 s | `Physics2DSettings.asset`, `TimeManager.asset` |
| Editor settings | new-script line endings **Unix/LF** (`m_LineEndingsForNewScripts: 1`); root namespace **`CongQuaExpress`** (DL-413, set in P1-05) | `EditorSettings.asset` |
| Main camera (Main, Prototype1_Test) | orthographic, size **2.925** (DL-412, DL-423); SampleScene keeps size 5 | the scene files |
| Build platform | only the Windows Standalone module is installed with the Editor; the active Build Profile is stored per machine under `Library/` (binary, not versioned) | Editor install folder, `Library/BuildProfiles/` |
| Tags / layers / sorting layers | Tags: built-ins only. User layers 6 `Player`, 7 `NPC`, 8 `World`, 9 `Interactable`, 10 `Decorative` (layer 3 empty). Sorting layers back to front: `Default` (id 0), `Background`, `Environment`, `DecorativeSeats`, `Characters`, `Foreground` (DL-410, DL-422) | `TagManager.asset` (serializedVersion 3 after Unity's re-save) |
| Build scenes | `Assets/_Project/Scenes/Main/Main.unity` only, index 0 (DL-415). SampleScene and Prototype1_Test are not in the list | `EditorBuildSettings.asset` |
| Player settings | `productName: 3 Ngay Len Dinh`, `companyName: DefaultCompany`, 1920×1080, fullscreen mode 1 | `ProjectSettings.asset` (official title "3 Ngày lên đỉnh", DL-012; follow-up [CFG-01](../Design/OPEN_QUESTIONS.md#cfg-01)) |
| Other packages | uGUI 2.6.0 (TextMeshPro), Test Framework 1.8.0, Timeline 6.6.0, 2D Animation/Aseprite/PSD/SpriteShape/Tilemap, Visual Scripting 1.9.13, IDE packages, **Unity Pipeline 1.0.0** (Editor automation, DL-425; resolves Newtonsoft JSON 3.2.2) | `manifest.json`, `packages-lock.json` |
| Not installed | Cinemachine | `manifest.json` |
| Code | **No C# scripts yet.** Assemblies `CongQuaExpress.Game` (references Input System, TextMeshPro, uGUI) and `CongQuaExpress.Tests.EditMode` (Editor-only test assembly; references `CongQuaExpress.Game` and the test runner; `UNITY_INCLUDE_TESTS`). Both are registered but not compiled, because they contain no scripts | `Assets/_Project/` |
| Unity Connect | `m_Enabled: 0` (DL-428). Unity may switch it to 1 during a build or sign-in | `UnityConnectSettings.asset` |

### 1.3 P1-01 audit record

Written record for [P1-01](../Planning/Prototype1/TASK_REFERENCE.md#p1-01). The audit was read-only (2026-11-18/19); nothing was changed during it.

| P1-01 item | Result |
|---|---|
| Engine and version | Unity **6000.6.9f1** (8c45277fb9c5). **Formally confirmed by the user, 2026-11-19 (DL-401)** |
| Build platform | **Windows PC** (DL-401). Only the Windows Standalone module is installed |
| Repository | `The-Villain-Team/3-ngay-len-dinh` (GitHub) |
| Working branch | `feature/prototype1-foundation` (local, from `b0fea4f`, no upstream; DL-402). *Superseded: P1-05 was implemented on `feature/p1-05-project-setup` (DL-424).* |
| Project path | `Game/` (open this folder in Unity Hub) |
| Project opens | Last Editor session (2026-11-18 14:15): no compiler errors, no exceptions, 0 compiler warnings in `Logs/Editor.log`. *Log evidence only; not re-opened during the audit* |
| Reusable content | URP 2D pipeline assets, the 2D scene template, the `_Project/` folder skeleton, Git/IDE configuration |
| Missing for Prototype 1 | Project input actions (template still binds E), scenes, layers/sorting layers, asmdefs/namespace, test build. These are the P1-05 scope |
| Risks | Shared settings files (`TagManager.asset`, `EditorBuildSettings.asset`, `EditorSettings.asset`, the project-wide input actions asset); template bindings that conflict with the agreed controls; default gravity (−9.81); CRLF line endings for new scripts. Details are in the P1-05 plan review |
| Not verifiable from the repo | The active Build Profile (binary, per machine); whether a second machine can open the project |

### 1.4 P1-05 implementation record

Record for [P1-05](../Planning/Prototype1/TASK_REFERENCE.md#p1-05), 2026-11-19, branch `feature/p1-05-project-setup` (DL-424).
Editor work was done through the connected Unity Editor (Unity MCP, DL-425) and saved by Unity. Committed as `6f2689f` and pushed to
`origin/feature/p1-05-project-setup`. The DL-432 asset normalization (2026-11-20) is not committed yet.

**Applied**

| Area | Result | Decisions |
|---|---|---|
| Folders and assemblies | Script folders, `Tests/EditMode/`, `CongQuaExpress.Game` and `CongQuaExpress.Tests.EditMode` asmdefs (see §1.1, §1.2) | DL-404, DL-405, DL-420, DL-421 |
| Input | Project-wide actions replaced in place (same GUID); no E | DL-406 – DL-409, DL-417, DL-419 |
| Tags & layers, sorting layers | As in §1.2 | DL-410, DL-411, DL-418, DL-422 |
| Editor settings | LF line endings, root namespace `CongQuaExpress`; Enter Play Mode settings unchanged (Domain + Scene Reload on) | DL-008, DL-413 |
| Scenes | `Main.unity` and `Prototype1_Test.unity`, both from the **Lit 2D (URP)** scene template (`Assets/Settings/Lit2DSceneTemplate.scenetemplate`). Each contains only `Main Camera` (orthographic, size 2.925) and `Global Light 2D`; no EventSystem, no gameplay objects | DL-403, DL-412, DL-423 |
| Build list | `Main.unity` only, index 0; SampleScene asset kept | DL-415 |
| Packages | `com.unity.pipeline` 1.0.0 (+ Newtonsoft JSON 3.2.2 indirect) | DL-425 |
| Build-generated / Unity-written files | URP prefiltering data in `UniversalRP.asset` kept; `UniversalRenderPipelineGlobalSettings.asset` in its Editor-canonical state with an empty `m_RuntimeSettings` list (DL-432 supersedes that part of DL-426); `ProjectSettings.asset` clean (no preloaded entry); `UnityConnectSettings` `m_Enabled: 0`; `SceneTemplateSettings.json` kept | DL-426 – DL-429, DL-432 |
| Unchanged | Physics 2D gravity and collision matrix, Player Settings (product name, Mono, .NET Standard 2.0), Enter Play Mode settings, SampleScene | DL-414, DL-416 |

**Verified on the user's machine (2026-11-19)**

| Check | Result |
|---|---|
| Settings read back through the Editor | Layers, sorting layers (order + unique IDs), Editor settings, build list: as listed above |
| Main scene in Play Mode | Entered and exited cleanly; about 1,665 frames in 5.8 s; 0 Console errors or warnings |
| Test scene | Opens on its own; same contents as Main |
| Test assembly | Registered in the Editor; no tests listed (no test scripts yet). Not a compile failure |
| Windows build | `StandaloneWindows64`, Mono, scene list = Main: **Succeeded**, 0 errors, 1 warning (empty `CongQuaExpress.Game` assembly), about 105 MB, output `Game/Builds/P1-05/3 Ngay Len Dinh.exe` (ignored by Git) |
| Executable | Launched; window "3 Ngay Len Dinh" responding; closed normally. `Player.log`: no errors or exceptions; post-processing shader warnings ([TA-13](../Design/OPEN_QUESTIONS.md#ta-13)) |
| No E binding | No `<Keyboard>/e` path and no `Interact` action in the input asset |

**Fresh-clone acceptance (2026-11-20)**

A new clone from GitHub, opened in the Unity Editor and checked through Unity MCP. It was a separate clone on the user's machine,
not a second machine. This is the check that the handoff criterion "Cả hai thành viên có thể pull project và mở/chạy scene khởi động"
maps to under DL-001 *(INFERRED adaptation)*.

| Check | Result |
|---|---|
| Clone, branch, commit | `C:\Users\Admin\Desktop\3ndl`, `feature/p1-05-project-setup`, commit `6f2689f`; the connected Editor's project path was this clone's `Game/` |
| Unity version | 6000.6.9f1 |
| Import | No asset import errors and no path-length errors (`Editor.log`) |
| Packages | Unity Pipeline 1.0.0 resolved |
| Console | 0 errors, 0 warnings, no compilation failure |
| Main scene | Opened: `Main Camera` (orthographic, size 2.925) and `Global Light 2D`. Entered and exited Play Mode with no Console errors |
| Test scene | `Prototype1_Test.unity` opened: `Main Camera` and `Global Light 2D` |
| Windows scene list | `Main.unity` only, index 0; SampleScene and the Test scene not included |
| Working tree after import | **Not clean: one expected diff.** Unity rewrote `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, changing `m_RuntimeSettings.m_List` from 14 entries to `[]`. All 38 settings entries, all 38 `RefIds` objects and `m_AssetVersion: 11` are unchanged. This is the Editor-canonical state (DL-432). No other file changed; `UniversalRP.asset` unchanged |

No build was run during the fresh-clone check; the Windows build was verified on the user's main working copy (above).

**P1-05 status (2026-11-20)**

| Item | Status |
|---|---|
| Functional / project setup acceptance | **PASS** |
| Fresh-clone functional acceptance | **PASS** |
| Branch/commit naming convention ([CFG-06](../Design/OPEN_QUESTIONS.md#cfg-06)) | **OPEN** (partly resolved), tracked separately. The source task lists it in its description and under the "quy tắc cộng tác" deliverable, not among its three acceptance criteria. It does not block the completed technical setup |
| DL-432 normalization follow-up commit (`UniversalRenderPipelineGlobalSettings.asset`) | **Pending** (needs the user's approval) |
| Notion status update | **Pending** (the user) |

**Not verified**
- EditMode tests: none exist yet.

**Known issues / technical debt**
- Post-processing shader warnings in the player log: deferred, [TA-13](../Design/OPEN_QUESTIONS.md#ta-13) (DL-430).
- `CongQuaExpress.Game` / `CongQuaExpress.Tests.EditMode` are not compiled until they contain scripts; the build logs a warning for the
  empty game assembly.
- Unity may set `UnityConnectSettings.m_Enabled` back to 1 (DL-428). A build can also rewrite `UniversalRP.asset`,
  `UniversalRenderPipelineGlobalSettings.asset` and `ProjectSettings.asset` (preloaded assets); review those diffs after each build.
  In `UniversalRenderPipelineGlobalSettings.asset`, the committed `m_RuntimeSettings.m_List` must stay `[]` (DL-432). A populated list
  is a build-time snapshot saved by accident. Do not commit it.
- Machine-local: the Windows platform Build Profile lives in `Game/Library/BuildProfiles/` and is not shared. A fresh clone shares only
  the scene list (`EditorBuildSettings.asset`) and may need Windows selected once in Build Profiles.
- The URP `ComputeBuffer` garbage-collection warning appears once at player shutdown (`Player.log`). Not investigated.

### 1.5 P1-06 / P1-07 implementation record

Record for [P1-06](../Planning/Prototype1/TASK_REFERENCE.md#p1-06) and [P1-07](../Planning/Prototype1/TASK_REFERENCE.md#p1-07)
(original owner of both: Member B), 2026-11-20, branch `feature/p1-06-07-core-foundation` (from `63dbeee` = `main`). The two tasks were
executed as one sequential work package and stay separate deliverables (DL-441). **Complete; committed as `8680e0f` and merged into
`main` via PR #6 (merge commit `439e504`).** Approved technical baseline: DL-433 – DL-440.

| Deliverable | Result | Status |
|---|---|---|
| P1-06 contract document | [SHARED_INTERFACES.md](SHARED_INTERFACES.md) **v1**: all eight required pairs, IDs, payloads, results, source-of-truth rules | **Frozen v1, approved (DL-433)**. Inner INFERRED / PROPOSED / TBD labels unchanged |
| P1-06 C# contracts | 44 files in `Scripts/Core` (contracts part), `Core/Ids`, `Train`, `Player`, `Interaction`, `Dialogue`, `Systems`: interfaces, enums, payload structs, typed IDs. No implementations except P1-07's | Compile with 0 errors / 0 warnings (Unity 6000.6.9f1, via Unity MCP) |
| P1-07 module | `Core/GameState.cs`, `InputLock.cs` (plain C#), `GameStateHost.cs` (MonoBehaviour host, not in any scene), `OwnerUtility.cs` | Implemented; baseline approved (DL-434 – DL-438) |
| P1-07 EditMode tests | `Tests/EditMode/GameStateTests.cs` (22 tests), `InputLockTests.cs` (16 tests) | **38 / 38 passed** (Unity Test Runner via Unity MCP, 2026-11-20). The run logs 2 warnings and 1 exception on purpose; each is asserted with `LogAssert.Expect` |

- No scenes, prefabs, assets, ProjectSettings or packages were changed. Unity generated the `.meta` files of the new scripts.
- Not verified: Play Mode behaviour of `GameStateHost` (no scene uses it yet; placement deferred, DL-439).
- After the test run, two comments were relabeled (`GameMode.Cutscene`, `ITimer`; no code change). Tests were not rerun for this, by
  decision; Unity recompiles the two files on its next import.
- Follow-up for the first integration task (DL-439): enforce exactly one `GameStateHost` per scene (audit finding, 2026-11-20).

### 1.6 P1-26 / P1-27 implementation record

Record for [P1-26](../Planning/Prototype1/TASK_REFERENCE.md#p1-26) and [P1-27](../Planning/Prototype1/TASK_REFERENCE.md#p1-27)
(original owner of both: Member B), 2026-11-20, branch `feature/p1-26-27-story-state-merit` (from `439e504` = `main`). Executed as one
sequential work package; separate deliverables. **Committed as `425717e` and merged into `main` via PR #7 (merge commit `f29f195`).**
Decisions: [TA-15](../Design/OPEN_QUESTIONS.md#ta-15) →
DL-442 – DL-445.

| Deliverable | Result | Status |
|---|---|---|
| P1-26 StoryState + Flag ID catalogue | `Scripts/Systems/StoryState.cs`, `StoryFlags.cs` (14 approved IDs: DL-114 + DL-215), `StoryFlagDefinition.cs`, `StoryFlagCategory.cs`. Session-only; composite flags computed (DL-123); categories separate discovery from ending results; `DescribeFlags()` debug view | Complete (on branch) |
| P1-26 condition evaluator + change event | `Scripts/Systems/ConditionEvaluator.cs` (`!`, `&&`, `||`, parentheses; cached parse; `TryValidate`). `FlagChanged` from `StoryState` | Complete (on branch). Syntax = contract v1.1 (DL-442) |
| P1-27 Merit Ledger + API | `Scripts/Systems/MeritLedger.cs` (award-once, Earned/Lost/Daily Merit, Breakdown, `DescribeLedger()`; `new MeritLedger(MeritConfig)`), `MeritEntry.cs`, `MeritAwardDefinition.cs` (with `ConfigValueStatus`), `MeritAwards.cs` (3 approved IDs, DL-444); `IMeritLedger` v1.1 (DL-442) | Complete (on branch) |
| P1-27 award ID / value table | `Assets/_Project/Data/MeritConfig.asset` (`Scripts/Systems/MeritConfig.cs`): `D1_MERIT_BAO_SEAT_GIVEN` 1, `D1_MERIT_KHANH_ENDING_1` 3, `D1_MERIT_KHANH_ENDING_2` 1, each `BaselineForTesting` (DL-213). Created and assigned through Unity MCP with Editor APIs (`ScriptableObject.CreateInstance`, `SerializedObject`, `AssetDatabase.CreateAsset/SaveAssets`) and read back | Complete (on branch) |
| P1-04 minimal prerequisite (P1-04 stays **Partial**) | `Assets/_Project/Data/TuningConfig.asset` (`Scripts/Core/TuningConfig.cs`, field `Merit` → `MeritConfig.asset`); `Scripts/Core/ConfigValueStatus.cs` (status per value, DL-122). Option (b), DL-443. No other sections created | Merit section only |
| EditMode tests | `Tests/EditMode/StoryStateTests.cs` (16), `ConditionEvaluatorTests.cs` (24), `MeritLedgerTests.cs` (10), `MeritConfigTests.cs` (4: loads `TuningConfig.asset` with `AssetDatabase`, checks the 3 awards and their BASELINE status, awards each once through a ledger built from the shared config, rejects duplicates, compares totals with the configured values) | **54 / 54 passed**; full suite **92 / 92** (one run, Unity Test Runner via Unity MCP, 2026-11-20). Expected error/exception logs are asserted with `LogAssert.Expect` |

- Compiled with 0 errors / 0 warnings (Unity 6000.6.9f1). No scenes, prefabs, ProjectSettings or packages changed; no MonoBehaviour,
  no singleton. The only new assets are the two config assets above. Unity generated all `.meta` files.
- Single source of truth: the award values exist only in `MeritConfig.asset`. `MeritLedger` and the tests read them from there;
  `MeritLedgerTests` uses test-only IDs and values. The values in documentation are for reference only.
- Dependency note: `Core.TuningConfig` references `Systems.MeritConfig` (same assembly). The root config knows each section type by design.

### 1.7 P1-24 implementation record

Record for [P1-24](../Planning/Prototype1/TASK_REFERENCE.md#p1-24) (original owner: Member B), 2026-11-20, branch
`feature/p1-24-dialogue-data-loader` (from `f29f195` = `main`). **Complete; committed as `db0c8d7` and merged into `main` via PR #8
(merge commit `23c878e`).** Decisions:
DL-447 (JSON format, resolves TA-05), DL-448 (explicit SetFlag value, single-string args), DL-450 (contract v1.2 frozen, resolves
[TA-16](../Design/OPEN_QUESTIONS.md#ta-16)), DL-451 (deferred items).

**Approved dialogue data architecture:** dialogue content is JSON TextAssets, one dialogue per file, read with `JsonUtility` (DL-447).
`DialogueLoader` validates each file against the frozen schema rules and builds the read-only shared model `DialogueDefinition` →
`DialogueNode` → `DialogueChoice` (effects = `DialogueEffect`), which is the only part other systems (P1-25) depend on (DL-450).
The loader, its result/issue types, `DialogueLibrary` and the JSON mirror types are P1-24 internals. Deferred (DL-451): the game's
dialogue file location and loading/discovery strategy, thoughts after choices (GD-08), the Investigate tutorial text, and the real
Báo/Khánh data (P1-32/P1-34).

| Deliverable | Result | Status |
|---|---|---|
| Schema / format documentation | [SHARED_INTERFACES §5](SHARED_INTERFACES.md#5-dialogue-data-and-runner-communication): JSON schema, schema and validation rules, error format | **Frozen in v1.2 (DL-450)** |
| Dialogue data loader | Shared model (v1.2): `Scripts/Dialogue/DialogueDefinition.cs`, `DialogueNode.cs`, `DialogueChoice.cs` (effects reuse `DialogueEffect`). P1-24 internals: `DialogueLoader.cs` (`JsonUtility`; validates against the approved flag catalogue, the condition evaluator and the shared `MeritConfig`), `DialogueLoadResult.cs`, `DialogueIssue.cs`, `DialogueLibrary.cs` (dialogues by ID from TextAssets, duplicate IDs rejected), JSON mirror types `DialogueFileData.cs`, `DialogueNodeData.cs`, `DialogueChoiceData.cs`, `DialogueEffectData.cs` | Complete (on branch) |
| Validation / error reporting rules | Errors: malformed JSON, object/array in a text field, missing required fields, duplicate node IDs, missing node references, `next` + `choices`, invalid conditions, unknown/composite flags, missing or invalid SetFlag value, unknown award IDs, missing command ID, unknown effect type. Warnings: unreachable nodes, fields ignored by an effect type. Format `[Error] <file> (<dialogueId>): <path>: <message>` | Complete (on branch); rules frozen in v1.2 |
| Sample test data | `Tests/EditMode/TestData/SampleDialogue.json`: placeholder text only (no story content), Vietnamese diacritics, `...` and `…`, all three effect types, a condition | Test-only |
| EditMode tests | `Tests/EditMode/DialogueLoaderTests.cs` (47), `DialogueLibraryTests.cs` (5) | **52 / 52 passed**; full suite **144 / 144** (one run, Unity Test Runner via Unity MCP, 2026-11-20) |

- `JsonUtility` behaviour was checked in the Editor before the schema was fixed (Unity 6000.6.9f1): a missing string field reads as `null`;
  `"true"`/`"false"` and the literals `true`/`false` read as `"true"`/`"false"`; JSON `null` reads as `""`; an object or array in a string
  field reads as `""` (hence the raw-text check); malformed JSON throws `ArgumentException`; a non-object root throws.
- Compiled with 0 errors / 0 warnings. No scenes, prefabs, ProjectSettings, packages or game assets changed; no MonoBehaviour.
  The loader does not log; callers decide how to report `DialogueLoadResult.Issues`.
- Not in P1-24: the runner (P1-25), UI (P1-22), real Báo/Khánh data (P1-32/P1-34), the game's dialogue catalog (DL-451).
- After the test run only documentation changed (TA-16 decisions); the 144 tests were not rerun for that, by decision.

### 1.8 Dialogue & UI work package record (P1-21, P1-22, P1-23, P1-25)

Record for [P1-21](../Planning/Prototype1/TASK_REFERENCE.md#p1-21), [P1-22](../Planning/Prototype1/TASK_REFERENCE.md#p1-22),
[P1-23](../Planning/Prototype1/TASK_REFERENCE.md#p1-23) (original owner: Member A) and [P1-25](../Planning/Prototype1/TASK_REFERENCE.md#p1-25)
(original owner: Member B), plus the minimum P1-04 UI configuration (Member B), 2026-11-20, branch `feature/p1-21-22-23-25-dialogue-system`
(from `23c878e` = `main`). One sequential work package executed by the user across both tracks; formal ownership unchanged (DL-452).
~~Not committed.~~ *Merged into `main` via PR #9 (`835ed64`, merge `7a50210`); status corrected 2026-11-21.* Decisions (after the user's manual test of `DialogueUI_Test`): [TA-17](../Design/OPEN_QUESTIONS.md#ta-17) →
DL-453 (contract v1.3 frozen), DL-454 (Liberation Sans), DL-455 (thought close, resolves GD-08), DL-456 (click-anywhere advance),
DL-457 (all-hidden choices = terminal node), DL-458 (one toast at a time; duration value still PROPOSED), DL-459 (DevTools / test scene,
PROVISIONAL).

**Approved architecture (DL-453 – DL-459; the toast duration value stays PROPOSED):** `DialogueRunner` (plain C#, implements the frozen v1 `IDialogueRunner`) is wired to one
`IDialogueView` (`DialogueBoxView`) and to the owners of state (`IGameState`, `IStoryState`, `IConditionEvaluator`, `IMeritLedger`,
`ICommandRegistry`). The view only displays and forwards Advance / choice input (DL-112). The Dialogue mode handle locks gameplay input
and restores the previous mode on every end path. UI lives under one Screen Space – Overlay `UiRoot` canvas (1920×1080 reference, match
0.5); text uses the Vietnamese TMP font with rich text off. Clicks over UI are kept out of the world by full-screen raycast targets while
dialogue / thought are open, and world picking must ignore clicks over UI (v1.3 rule; P1-21 provides the helper `UiPointerGuard`, an
implementation detail). Shared contracts added in v1.3: `INotificationView`, `IThoughtView`.

| Task / deliverable | Result | Status |
|---|---|---|
| **P1-21** UI root/layout | `Prefabs/UI/UiRoot.prefab` (Canvas Overlay, CanvasScaler 1920×1080 match 0.5, GraphicRaycaster); EventSystem with `InputSystemUIInputModule` on the project-wide UI actions (in the test scene) | **Complete** (on branch) |
| **P1-21** Notification / Toast | `Scripts/UI/ToastView.cs`, `ToastState.cs`, `INotificationView.cs` (v1.3 contract, DL-453), `UiMessages.TooFar` = "Nhân vật đang ở quá xa."; `Prefabs/UI/Toast.prefab` (never blocks clicks); duration from `TuningConfig.Ui` (`Data/UiConfig.asset`: 1.2 s, **PROPOSED**); one toast at a time (DL-458) | **Complete** (on branch) |
| **P1-21** Vietnamese font test | `Assets/TextMesh Pro/` (TMP essential resources imported through the Editor); `UI/Fonts/LiberationSans-Vietnamese SDF.asset` (static atlas, 240 characters); EditMode glyph test; Play Mode screenshot check | **Complete** (on branch); font approved (DL-454) |
| **P1-21** UI click leakage | `Scripts/UI/UiPointerGuard.cs` (implementation detail; the rule is v1.3, DL-453); full-screen raycast targets under dialogue/thought | **Complete** (on branch); verified in Play Mode and by the user |
| **P1-22** Dialogue box & choices | `Scripts/UI/DialogueBoxView.cs` (implements v1 `IDialogueView`), `Prefabs/UI/DialogueBox.prefab`: speaker, text, advance indicator, choice list; advance = click anywhere on the overlay (DL-456), Space or Enter; choices = left click | **Complete** (on branch) |
| **P1-23** Thought UI | `Scripts/UI/ThoughtView.cs`, `IThoughtView.cs` (v1.3 contract, DL-453), `Prefabs/UI/ThoughtPanel.prefab` (italic, light panel, no speaker name); close = click / Space / Enter, no timer (DL-455) | Component complete; **task Partial** (see below) |
| **P1-25** Dialogue Runner | `Scripts/Dialogue/DialogueRunner.cs`: start/advance/choose/abort; NPC context; Dialogue mode handle; condition filtering; effects via StoryState / MeritLedger / `ICommandRegistry`; one dialogue at a time; `DialogueEnded`; all-hidden choices = terminal node (DL-457) | **Complete** (on branch) |
| **P1-04** (minimum) | `Scripts/UI/UiConfig.cs`, `Data/UiConfig.asset`, `TuningConfig.Ui` | Toast duration only; **P1-04 stays Partial** |
| Test scene and tools | `Scenes/Test/DialogueUI_Test.unity` (copy of the approved test-scene setup + EventSystem, `GameSystems`/`GameStateHost`, `UiRoot` with the three views, dev buttons, `WorldClickProbe`); `Scripts/DevTools/` (`DialogueUiTestHarness`, `WorldClickProbe`, `LoggingCommandRegistry` test double for P1-28). Not in the build list | Test-only; placement PROVISIONAL (DL-459) |
| EditMode tests | `Tests/EditMode/DialogueRunnerTests.cs` (26, stub view), `UiFoundationTests.cs` (12: toast timing, Too Far text, UI config, font coverage, prefab wiring, toast click-through); test asmdef now also references `Unity.TextMeshPro`, `UnityEngine.UI` | **38 / 38 new passed; full suite 182 / 182** (one run, Unity MCP) |

**Play Mode verification (one focused session in `DialogueUI_Test`, Unity MCP, 2026-11-20):**
- Start → first line shown, mode Dialogue, input locked; a second start → `RejectedAlreadyRunning`.
- **Real Space key** (Input System event) advanced to the next node; Space while choices were shown did nothing.
- Choice filtering: only the unconditioned choice was shown. A pointer click at the choice's screen position hit the **choice button
  first** (not the overlay) and selected it: flag set, Merit +1 **read from `MeritConfig`**, test command logged, next node shown.
- A click on an empty area (top hit: dialogue overlay) advanced the last node and ended the dialogue: mode Gameplay, no locks, no modes.
- Leakage: during dialogue, `UiPointerGuard` reported the world probe's screen position as UI and the probe counted the click as
  blocked by UI; after the dialogue the same click reached the world object.
- Toast showed exactly "Nhân vật đang ở quá xa." and hid itself; thought showed the caller's text and a **real Enter key** closed it
  (`Closed` raised). Screenshots confirmed Vietnamese diacritics, `…` and `—` render correctly.
- **Limitation:** synthetic hardware mouse events were not delivered to the unfocused Game view, so mouse clicks were verified through the
  uGUI event path (EventSystem raycast + pointer click), not through the physical mouse device. A manual click-through by the user is
  recommended. No errors or warnings during the session; Play Mode used a temporary run-in-background override, not saved to settings.
- **Manual test by the user (2026-11-20):** the user ran the manual test of `DialogueUI_Test` (including real mouse clicks) and
  accepted the tested UI and dialogue flow.

**Status by task:**
- **P1-21, P1-22, P1-25: complete** (merged into `main` via PR #9, `835ed64` / merge `7a50210`): EditMode 182/182, the focused Play Mode session and the
  user's manual test; TA-17 decisions DL-453 – DL-458. Remaining notes: P1-21 "UI hiển thị đúng trong game window/build" was verified in
  the Game view, **no player build was made**; the toast duration value (1.2 s) stays PROPOSED.
- **P1-23: Partial.** Done: component, API (`IThoughtView`, v1.3), exact caller text, no speaker name, distinct look, close behaviour
  (DL-455, GD-08 resolved). **Deferred until the callers exist:** the open/close integration from Dialogue (trigger mechanism, DL-451
  item 3), Investigate (P1-30) and EventDirector (P1-28), and the acceptance criterion "đóng xong trả người chơi về mode/state trước đó",
  which is the caller's job and can only be verified with those callers.
- **Code comment cleanup completed (2026-11-20):** the XML doc comments in `INotificationView.cs`, `IThoughtView.cs`, `ThoughtView.cs`,
  `DialogueBoxView.cs`, `UiPointerGuard.cs`, `DialogueRunner.cs` and `UiConfig.cs` now reflect DL-453 – DL-458 (`UiPointerGuard` described
  as an implementation detail, not a shared contract). Comment-only change: no runtime behaviour, API or signature changed. The toast
  duration (1.2 s) is still marked PROPOSED.
- P1-25 "không làm mất ghế": the runner never touches seats; full verification needs the Seat System (P1-18) and integration (P1-45).
- Deferred: Too Far wiring to the router (P1-20), Main-scene integration (P1-44/P1-45), dialogue catalog (DL-451).
  *(Update 2026-11-20: the Too Far wiring now exists, §1.9.)*

### 1.9 First playable train slice record (P1-02 – P1-04, P1-08 – P1-10, P1-12 – P1-20)

Work package on branch **`feature/p1-02-20-first-playable-train-slice`** (from `7a50210` = `main` after PR #9), 2026-11-20, executed by the
user under the temporary arrangement (DL-001, DL-460); formal owners unchanged. ~~Not committed.~~ *Merged into `main` via PR #10 (`4e32de2`, merge `d8413ee`); status corrected 2026-11-21.* Contracts: SHARED_INTERFACES **v1.3
unchanged**: every new type is an implementation of an existing contract (`ISeatSystem`, `IPlayer`, `IInteractable`, `IInteractionRouter`,
`ICameraOverride`, `INotificationView`, `IDialogueRunner`) or an implementation detail. Labels below follow CLAUDE.md; **PROPOSED rules were
chosen by Claude for the greybox and are listed for review in [OPEN_QUESTIONS](../Design/OPEN_QUESTIONS.md) (GD-05, GD-09, GD-10, GD-13).**

**Files (all under `Game/Assets/_Project/`):**

| Area | Files |
|---|---|
| Config (P1-04) | `Scripts/Core/TunedFloat.cs`, `TunedBool.cs`, `TuningConfig.cs` (6 new sections); `Scripts/Player/PlayerConfig.cs`, `StaminaConfig.cs`; `Scripts/Interaction/InteractionConfig.cs`, `InvestigateConfig.cs`; `Scripts/Systems/CameraConfig.cs`, `TimerConfig.cs`; assets `Data/PlayerConfig.asset`, `StaminaConfig.asset`, `InteractionConfig.asset`, `CameraConfig.asset`, `InvestigateConfig.asset`, `TimerConfig.asset` (all referenced by `Data/TuningConfig.asset`) |
| Train (P1-08 – P1-10, P1-18) | `Scripts/Train/Carriage.cs`, `CarriageAnchor.cs`, `CarriageAnchorKind.cs`, `TrainLayout.cs`, `Seat.cs`, `SeatRegistry.cs`, `SeatSystemHost.cs`, `SeatSetupConfig.cs`, `SeatSetupEntry.cs`, `SeatSetupKind.cs`, `GameplayMarker.cs`, `GameplayMarkerKind.cs`; prefab `Prefabs/Train/Carriage.prefab`; data `Data/SeatSetup_Day1.asset`; sprite `Art/Placeholder/WhiteSquare.png` (1 × 1 u) |
| NPC placeholders (P1-10, P1-19) | `Scripts/NPC/NpcActor.cs`, `NpcIds.cs` |
| Player (P1-12 – P1-15) | `Scripts/Player/PlayerController.cs` (implements `IPlayer`), `PlayerPoseMachine.cs`, `PlayerPoseStep.cs`, `PlayerPose.cs`, `PlayerState.cs`, `PlayerStates.cs`, `StaminaModel.cs`, `StaminaSettings.cs`, `PlayerStamina.cs` |
| Camera (P1-16, P1-17) | `Scripts/Systems/CameraRig.cs`, `CameraOverrideStack.cs` (implements `ICameraOverride`), `CameraFollowMath.cs` |
| Interaction (P1-19, P1-20) | `Scripts/Interaction/PointerPicker.cs`, `PickRules.cs`, `HoverHighlight.cs`, `InteractionRouter.cs` (implements `IInteractionRouter`), `InteractionRouterHost.cs`, `TooFarToastRelay.cs`, `SeatClickHandler.cs`; `Scripts/Dialogue/NpcDialogueHandler.cs` |
| Core change | `Scripts/Core/GameStateHost.cs`: "exactly one GameStateHost per scene" check (DL-439) |
| Test scene and tools | `Scenes/Test/TrainSlice_Test.unity` (not in the build list); `Scripts/DevTools/TrainSliceTestHarness.cs` |
| EditMode tests | `Tests/EditMode/SeatRegistryTests.cs`, `PlayerPoseMachineTests.cs`, `StaminaModelTests.cs`, `InteractionTests.cs`, `CameraTests.cs`, `TrainSliceAssetTests.cs` |

**P1-02 geometry and anchor set (BASELINE FOR TESTING, DL-204 / DL-205; 1 Rev B unit = 1 Unity unit, DL-412).** Local x = inner left wall,
y = floor. Values were measured from Rev B Sheet 1 (seat pitch 38 px = 1 u) and live in the prefab's anchors, editable in the Editor.

| Item | Value |
|---|---|
| Inner car length / ceiling / window band / door top | 32 u / 4.4 u / 2.0 – 3.8 u / 4.0 u |
| Sections (left → right) | Zone A 0 – 5, door 1 5 – 8, bench 8 – 14.5, door 2 14.5 – 17.5, bench 17.5 – 24, door 3 24 – 27, Zone A 27 – 32 |
| Seat anchors 01 – 12 (x) | 1.5, 2.5, 9.75, 10.75, 11.75, 12.75, 19.25, 20.25, 21.25, 22.25, 29.5, 30.5 (all y = 0) |
| Door anchors D1 – D3 (x) | 6.5, 16, 25.5 (width 3 u) |
| Window markers W1 – W4 | behind seats 01–02, 03–06, 07–10, 11–12 (y 2.9) |
| Connector | 1.3 u stub on each car end (Rev B drawing, *INFERRED* from Sheet 1, PROPOSED); car pitch 34.6 u; train inner extent x 0 – 135.8 |
| Outer ends | T1 left and T4 right closed by an end wall (DL-205, *INFERRED* part of the baseline) |
| Seat colliders | 0.9 × 1.95 u trigger, layer `Interactable` (pick target only; seats are behind the aisle and do not block walking) |
| Decorative opposite row | 12 low shapes below the floor line, layer `Decorative`, sorting `DecorativeSeats`, no collider, no `Seat` component. Presentation PROPOSED ([GD-14](../Design/OPEN_QUESTIONS.md#gd-14)) |

**IDs (P1-08 / P1-09):** seats `T1-01` … `T4-12` (DL-109); door anchors `T<car>-D1..D3`, window markers `T<car>-W1..W4`, connector ends
`T<car>-C1` (left) / `C2` (right) (format PROPOSED). IDs are derived from the car index and the prefab numbers; `TrainLayout.Validate()` checks
uniqueness, 12 seats and 3 doors per car, order and overlap.

**P1-04 configuration catalogue** (every value: asset + status + source text in the asset; nothing duplicated in code):

| Parameter | Value | Status | Source |
|---|---|---|---|
| Move speed | 3.0 u/s | PROPOSED | no source value (GD-07, GDD TBD-12) |
| Hold-to-stand | 0.45 s | BASELINE FOR TESTING | GDD §4.4, DL-203 |
| Stand-up duration | 0.5 s | PROPOSED | GDD §4.4 |
| Sit reach (S key) | 0.6 u | PROPOSED | no source (GD-10 item 2) |
| Stamina max / start | 100 / 100 | PROPOSED | GDD §12.1 |
| Stamina moving / standing / seated | −0.8 / −0.2 / +1 per s | PROPOSED | GDD §12.1 |
| Speed bands | > 30 → 100 %, > 10 → 80 %, else 60 % | PROPOSED (boundary reading INFERRED) | GDD §12.1 |
| Stamina pauses in Cutscene | false | **TBD** | TA-14 item 2 |
| Character width / standing range | 1.0 u / 1.5 × width | PROPOSED | GDD §5.3, handoff P1-20 (GD-05) |
| Seated range (from Seat Anchor) | 3.4 u | PROPOSED | Rev B (GD-05, C-12) |
| Camera orthographic size | 2.925 | BASELINE FOR TESTING (seated view); use for follow PROPOSED | DL-412, DL-423, GD-15 |
| Camera centre y / smoothing | 2.2 u / 0.1 s | PROPOSED | half ceiling (DL-204) / no source |
| Spot hold | 0.4 s | PROPOSED | GDD §10.1, handoff P1-30 (C-21) |
| Timer duration | 180 s | PROPOSED (not finalized) | GDD §12.2, DL-210 |
| Toast duration | 1.2 s | PROPOSED | P1-21 (existing `UiConfig`) |
| Merit values | +1 / +3 / +1 | BASELINE FOR TESTING | DL-213 (existing `MeritConfig`) |

**Seat setup (`SeatSetup_Day1.asset`, P1-18):** player start **T1-04 (CONFIRMED, DL-206)**. Story NPC seats: pink-hair girl T1-05 (BASELINE,
Rev B), Tân T2-05, Khánh T3-05, girlfriend T4-12 (PROPOSED seat numbers, Rev B). **Free seats (PROPOSED, GD-13): T1-02, T1-09, T2-04, T2-06,
T3-04, T3-06, T4-03, T4-11** (2 per car; Rev B's kept-free seats where it names them). The other 35 seats hold background passengers
`BG_T<car>_<seat>` (silhouettes, no collider, no hover). "Initial seat counts as `PlayerFirstSit`" = **false, TBD (GD-09)**.

**Behaviour rules implemented (status):**
- Seat System: atomic `TryOccupy` / `Release` / `BeginTransfer` / `CompleteTransfer`; transfer = player stands first (DL-208); one occupant
  per seat and one seat per occupant; `SeatChanged` after every change; `PlayerFirstSit` once per run. `Reserve` and `PlaceInitial` are
  implementation members for the setup data. Debug: seat colours and labels in the scene, `SeatRegistry.DescribeSeats()`.
- Player pose machine (state diagram for P1-13): `Sitting --W/↑ held ≥ 0.45 s--> StandingUp --0.5 s--> Standing <--A/D--> Moving`,
  `Standing/Moving --S/↓ or seat click, accepted by the Seat System--> Sitting`. Dialogue / FocusView / Ending are reported from the GameState
  mode with the pose kept underneath (DL-301); Interacting is never entered (no enter/exit animation). Locked input: no hold counting, no
  movement, no sit. The stand-up holds the StandingUp lock (DL-437) and ends with `ISeatSystem.Release` (the "stand-up completed" signal).
  A move fully blocked by a wall counts as standing (stamina at the standing rate).
- **PROPOSED rules (pending review):** S sits on the nearest free seat whose anchor is within 0.6 u horizontally, nothing otherwise
  (GD-10 item 2); a click on a free seat in range sits the standing player by snapping to the anchor, no walking (GD-10 item 3); a seated
  player must stand before taking another seat; A/D held when the stand-up ends starts movement (GD-10 item 4); occupied/reserved seats are
  not interactable (no hover, a click does nothing) and an out-of-range seat click shows Too Far, like NPCs (GD-05 items 2–3); pick priority
  **NPC > Seat > Prop**, ties by distance to the pointer (GD-05 item 4); range measured horizontally; no line-of-sight check (no large
  obstacle in the greybox; GD-05). Hover is hidden while input is locked; the click in the first frame after a lock ends is dropped.
- Stamina: rates by pose (standing up = standing rate, INFERRED); clamp 0 – 100; three speed bands; paused in Dialogue, FocusView, Ending;
  Cutscene per the TBD switch. No other penalty.
- Camera: horizontal follow, clamped to the train's inner ends with the real aspect ratio; override stack (newest wins, pop in any order,
  idempotent, owner cleanup). **How callers use it (P1-17 deliverable):** `GameModeHandle mode = gameState.EnterMode(GameMode.FocusView, this);
  IDisposable view = cameraRig.Overrides.Push(new CameraView(target, size), this);` … on exit `view.Dispose(); mode.Dispose();` (Ending:
  same with `GameMode.Ending` and the Ending viewpoint marker). The test scene's F1 / F2 / F3 keys do exactly this with placeholder targets.
- Markers (P1-10): 15 `GameplayMarker`s coloured by status (green CONFIRMED, blue BASELINE, purple PROPOSED, red TBD): `MK_PLAYER_START`
  (CONFIRMED), `MK_NPC_PINK_HAIR_GIRL` (BASELINE), `MK_NPC_CHUONG` (PROPOSED, static only, DL-102), `MK_BAO_SPAWN` (TBD, GD-11),
  `MK_BAO_STOP` (point R, PROPOSED), `MK_PLAYER_AFTER_GIVE_SEAT` (TBD, GD-11 / C-20), `MK_NPC_TAN`, `MK_NPC_KHANH`, `MK_NPC_KHANH_GIRLFRIEND`
  (PROPOSED seats), `MK_WE_T1` – `MK_WE_T3` (PROPOSED), `MK_ENDING2_VIEW` (T4 door 2, TBD, GD-12), `MK_ENDING1_VIEW` (TBD, P1-37),
  `MK_FOCUS_TEST` (test only). NPC IDs (`NpcIds.cs`, PROPOSED strings): `NPC_PINK_HAIR_GIRL`, `NPC_CHUONG`, `NPC_BAO`, `NPC_TAN`, `NPC_KHANH`,
  `NPC_KHANH_GIRLFRIEND`. Interactive placeholders: Khánh and the girlfriend (dialogue data is P1-34; a click logs "no dialogue assigned");
  the girl's interactivity is TBD (set to false); Tân (cameo) and Chương are not interactive.

**Test scene `TrainSlice_Test.unity`:** four `Carriage` prefab instances under `Train` (`TrainLayout`), `GameSystems` (`GameStateHost`,
`SeatSystemHost`, `InteractionRouterHost`, `PointerPicker`), `Player`, `Main Camera` (`CameraRig`), `UiRoot` with the existing `DialogueBox`
and `Toast` prefabs plus a debug status text, the EventSystem copied from `DialogueUI_Test` (UI map, no Enter Submit), NPC placeholders,
markers and `TrainSliceTestHarness`. The harness (test only, DL-459 pattern) builds the existing dialogue stack (StoryState, MeritLedger,
logging command registry, `DialogueRunner` with `DialogueBoxView`), maps the test NPC `TEST_NPC_T1` (seated on T1-06) to the sample dialogue
`TEST_SAMPLE_DIALOGUE` (`Tests/EditMode/TestData/SampleDialogue.json`, placeholder text) through `NpcDialogueHandler`, and offers F1 Focus
View, F2 Ending view, F3 close, F4 Cutscene. `DialogueUI_Test.unity` was not modified.

**Evidence (2026-11-20):**
- **EditMode: 247 / 247 passed** (182 existing + 65 new: SeatRegistry 15, PlayerPoseMachine 10, Stamina 15, Interaction 11, Camera 9, assets 5).
  Compile: 0 errors, 0 warnings.
- **Play Mode (Unity MCP, real Input System device state injected per input update; the Editor's own keyboard state overwrote single
  queued events, so keys were re-applied every update):** start seated on T1-04 with 48 registered seats (8 free, 39 NPC, 1 player), no
  Console errors; hold W ≥ 0.45 s → one stand-up of 0.5 s under one StandingUp lock, T1-04 released; 0.3 s hold → no stand-up; D walks T1 → T4
  across all three connectors and stops at the T4 end wall (x 135.38), A stops at the T1 end wall (x 0.424); y stays 0; camera clamped at
  5.2 / 130.6 (= train ends ± half view width); stamina −0.8/s moving, −0.2/s standing (also against a wall), frozen in Focus View; hover shows on
  the test NPC (NPC wins over the seat collider under it), not on the non-interactive girl; mouse click on T4-11 from 2.08 u → toast "Nhân vật
  đang ở quá xa."; click on the girlfriend in range → accepted and dispatched (no dialogue assigned); click on the test NPC while seated
  (2 u, seated range) → sample dialogue started via `NpcDialogueHandler`, mode Dialogue, input locked; W + D held 1.5 s during the dialogue →
  no hold progress, no movement; Space advanced, the choice ended the dialogue (choice picked through `DialogueBoxView.ClickChoice`, the
  button's own click path; injected state did not reach the UI module, real UI clicks were verified in §1.8) → Gameplay, unlocked, player still
  Sitting on T1-04; click on the free T1-04 → sat, `PlayerFirstSit` fired once; stand + S → sat again; F1 → F2 → F3 → F3 restored the follow
  view each time, input locked and stamina paused in both modes.
- Scene check: 3,312 object references scanned, none missing or null; no missing scripts in the scene or the carriage prefab.
- **User manual playtest (2026-11-20, CONFIRMED by the user's report):** the user played `TrainSlice_Test.unity` in the Unity Editor (manual
  input; real keyboard/mouse *INFERRED* from "manual playtest"). **Reported result: the test was successful and no issues were encountered
  during the tested gameplay.** A step-by-step guide (sections 0 – 13: start state, hover, dialogue while seated, Too Far, hold-to-stand,
  sitting again, movement and stamina, four cars and camera, S on other seats, occupied seats and non-interactive NPCs, Too Far while standing,
  F1 – F4 overrides, Khánh / girlfriend) was given beforehand, but the report does not say which sections were performed, so **no individual
  case is recorded as passed by the manual test**; the per-case evidence remains the Claude Play Mode session above.
- **Not verified:** arrow-key alternatives separately (same actions as A/D/W/S); a player build; non-16:9 aspect ratios (GD-15).
- **Unintended change to review (audited 2026-11-20):** `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` is TMP's
  own essential-resources font (imported with the TMP essentials in `835ed64`), not a project-created asset; only `TMP Settings.asset`
  references it, no `_Project` asset does. Unity re-wrote it at 15:14 UTC while TMP world text was created by the scene build. The diff is a
  serialization upgrade only: `serializedVersion` 6 → 8 on the material, legacy fields (`m_fontInfo`, `hashCode`, `m_SourceFontFile_EditorRef`)
  replaced by `m_FaceInfo` / `m_CreationSettings` / atlas settings; **content unchanged**: 250 characters and 250 glyphs before and after,
  same atlas texture reference, same 3 serialized objects, same GUIDs. Recommended cleanup: discard it with Unity closed (TA-18 item 6).
  **Done (DL-467):** re-verified with Unity fully closed and restored to HEAD; `Assets/TextMesh Pro/` has no changes.
- **Unrelated package change found in the audit (not part of this work package):** `Packages/manifest.json` and `packages-lock.json` were
  modified at 15:47 UTC, after the work package's last change: `com.unity.ai.assistant` 2.22.0-pre.1 and `com.unity.ai.inference` 2.6.1
  added (with their dependencies in the lock file), and the `com.unity.pipeline` entry moved within the list. Package changes need explicit
  approval (CLAUDE.md); not touched (TA-18 item 8). At the Editor quit the packages also changed `ProjectSettings/EditorBuildSettings.asset`
  (app-ui config object), `ProjectSettings/ProjectSettings.asset` (scripting defines `SENTIS_ANALYTICS_ENABLED;APP_UI_EDITOR_ONLY`) and added
  `ProjectSettings/Packages/com.unity.ai.assistant/Settings.json`. All excluded from the train-slice commit (DL-467); removal plan pending.

**Review decisions (user, 2026-11-20, DL-462 – DL-467):** the GD-05 rules (range values, seat-click cases, NPC > Seat > Prop priority, no
line-of-sight check) → **BASELINE FOR TESTING (DL-462)**; the GD-10 rules (S sit reach, click-to-sit snap, stand before changing seat, A/D after
the stand-up) → **BASELINE FOR TESTING (DL-463)**; the free-seat layout (GD-13) → **BASELINE FOR TESTING (DL-464)**; GD-09 and TA-14 item 2
kept **TBD** (DL-465); TA-18 items 1 – 5 and 7 → **PROVISIONAL (DL-466)**; TMP font re-serialization discarded and AI package changes kept out of
the commit (DL-467). TA-07 / TA-08 were not part of these decisions: their implemented recommendations stay awaiting confirmation.
*Follow-up (not done in the documentation step, which did not touch assets or code):* the `ConfigValueStatus` fields that still say Proposed —
`InteractionConfig` (3 values), `PlayerConfig` sit reach and the 35 background-passenger entries of `SeatSetup_Day1.asset` — and the
"PROPOSED (GD-05 / GD-10)" wording in the XML comments of `InteractionConfig.cs`, `PickRules.cs`, `SeatClickHandler.cs`, `PlayerController.cs`
and `SeatSystemHost.cs` should be updated to BASELINE FOR TESTING (Editor change for the assets; comment-only change for the code).
**Done (2026-11-20):** status fields updated in the Editor, values unchanged: `InteractionConfig` 3 values and `PlayerConfig` sit reach →
BaselineForTesting; the 35 background entries of `SeatSetup_Day1.asset` → BaselineForTesting (story seat numbers for Tân, Khánh and the
girlfriend stay Proposed; the first-sit switch stays TBD). XML comments updated (comment-only) in `InteractionConfig.cs`, `PickRules.cs`,
`SeatClickHandler.cs`, `PlayerController.cs`, `SeatSystemHost.cs` and, for the same decisions, `InteractionRouter.cs`, `Seat.cs`,
`SeatSetupConfig.cs`, `PlayerPoseMachine.cs`, `CarriageAnchor.cs` and `NpcIds.cs` (DL-462 – DL-464, DL-466). The frozen v1 contract files
(`IInteractionRouter.cs`, `InteractableKind.cs`, `InteractionResult.cs`, `IPlayer.cs`, `ISeatSystem.cs`, `SeatState.cs`) still say "TBD (GD-05 /
GD-10)" or "PROPOSED" and were not changed: that needs a SHARED_INTERFACES change-log entry. AI package cleanup done (DL-467): the four tracked
files restored to HEAD and `ProjectSettings/Packages/com.unity.ai.assistant/` removed; after reopening Unity no AI package is registered, the
scripting defines are empty, and EditMode passed **247 / 247**.

**Status by task (evidence above; corrected by the 2026-11-20 audit; updated after DL-462 – DL-467):** P1-02 Complete · **P1-03 Complete**
(every listed point decided or explicitly kept TBD: GD-09 until P1-39, GD-11 for P1-33) · P1-04 Complete (every listed parameter exists with
status and source; values stay PROPOSED/BASELINE/TBD) · P1-08, P1-09, P1-10 Complete · P1-12, P1-13 Complete · **P1-14 Complete** (DL-463) ·
P1-15 Complete (Cutscene behaviour TBD switch, DL-465) · P1-16, P1-17 Complete (placeholder targets) · P1-18 Complete (layout DL-464;
initial-seat first-sit TBD, DL-465) · **P1-19, P1-20 Complete** (DL-462). Main-scene integration stays with P1-44 / P1-45.

### 1.10 Báo First Event & Investigation package plan (P1-23, P1-28 – P1-33)

**Plan.** Phase 1 (2026-11-21) changed documentation only. *(Status note 2026-11-21: Phase 2 (P1-29, P1-28) is built on the branch, not
committed; record in [§1.11](#111-báo-package-phase-2-implementation-record-p1-29-p1-28). Phases 3 – 7 are not started.)* Branch `feature/p1-28-33-bao-first-event-investigation`
(from `d8413ee` = `main`). Decisions: DL-468 – DL-474, review decisions DL-475 – DL-479, final approval DL-480 – DL-484. **No open
Phase 1 item:** [TA-19](../Design/OPEN_QUESTIONS.md#ta-19), [GD-11](../Design/OPEN_QUESTIONS.md#gd-11) and [GD-16](../Design/OPEN_QUESTIONS.md#gd-16)
are resolved; what is deliberately left for later is listed under "Deferred" below. Contract: [SHARED_INTERFACES §12](SHARED_INTERFACES.md#12-báo-package-contracts-v14)
(**v1.4, frozen**, DL-480). No task status changes because of this plan.

**Final approval (DL-480 – DL-484):** v1.4 frozen; command IDs `BAO_GIVE_SEAT`, `BAO_LEAVE`, `OPEN_INVESTIGATE`, `SHOW_THOUGHT`;
GD-11 staging and movement (Báo to the player's current seat, waits while the player stands, nearest door of the player's car, Cutscene
during approach and transfer, player stays where the stand-up ended, Báo leaves to a connector and is hidden); **Branch A outcome
(`D1_BAO_SEAT_GIVEN`, +1 Merit) written only after `CompleteTransfer` = `Accepted`, no rollback system** (DL-483); safety steps,
recovery and configurable timeouts (DL-484); attempt baseline 2, configurable (DL-478).

**Approved (DL-468 – DL-479):** scope = the Báo event and his investigation, each task trimmed to Báo; P1-32 = Báo data & spots (the
Investigate UI is P1-31); order below; test scene `Scenes/Test/BaoEvent_Test.unity`, no Main-scene integration; v1 – v1.3 unchanged and v1.4
additive and limited to five types; `SeatRegistry.CancelTransfer` implementation-only; transitions after `DialogueEnded`, discarded on
`Aborted` with safe recovery (DL-476); temporary station-arrival stub; two Báo dialogue files with speaker `NVC` (DL-475); Focus View rules,
tutorial banner, 300m info line, JSON spot data, `StorySystemsHost`, code placement (DL-477, PROVISIONAL); attempt rules (DL-478);
command and event safety requirements (DL-479).

**Phases (audited order, DL-468):**

| Phase | Content | Gate |
|---|---|---|
| 1 | Documentation, v1.4 (this record); r2 after the review (DL-475 – DL-479); final approval and freeze (DL-480 – DL-484) | **Complete (documentation only)** |
| 2 | P1-29 NPC mover, P1-28 EventDirector + CommandRegistry + station stub, v1.4 C# contract files, EditMode tests | **Built on the branch, not committed** (§1.11). v1.4 C# files of this phase: `INpcMover`, `EventRunState`; `SpotState`, `SpotResult`, `IInvestigateSession` follow in Phase 3 |
| 3 | P1-30 Investigate session + spot data loader, EditMode tests | – (DL-477, DL-478, DL-480) |
| 4 | P1-32 Báo dialogue and spot data, data tests (verbatim GDD §8.1; option A without SetFlag / AwardMerit, DL-483) | – (DL-475, DL-481, DL-483) |
| 5 | P1-31 Focus View prefab and view, P1-23 caller integration (Unity Editor work) | – (DL-477) |
| 6 | P1-33 Báo flow, story systems host, flow tests | – (DL-482 – DL-484) |
| 7 | `BaoEvent_Test.unity`, Play Mode session, the user's manual test, `/finish-task` per task | – |

**Planned runtime shape (PROPOSED unless marked):**
```
StationArrivalStub (DevTools, DL-474) ──station 1──▶ EventDirector (P1-28; EventRunState per event)
                                                     │ starts when the GD-11 conditions hold
                                                     ▼
BaoEventFlow (P1-33) ── INpcMover (P1-29): Place at door → MoveTo stop point ──Arrived──▶
                     ── IDialogueRunner: D1_BAO_INTRO → D1_BAO_REQUEST (P1-32 data)
                     ── CommandRegistry: choice commands recorded ──DialogueEnded(Completed)──▶ run in order (DL-473)
                                                                  ──DialogueEnded(Aborted)───▶ discard + recovery (DL-476)
                        ├─ A  BAO_GIVE_SEAT: BeginTransfer → IPlayer.RequestStandUp → player Release → MoveTo anchor → CompleteTransfer
                        │                     (done only when Accepted, DL-479) → Set D1_BAO_SEAT_GIVEN + Award D1_MERIT_BAO_SEAT_GIVEN
                        │                     (only now, DL-483) → SHOW_THOUGHT (Branch A thought) → Done
                        ├─ B / Expose  BAO_LEAVE: MoveTo connector → Remove → Done (player keeps the seat)
                        └─ C  OPEN_INVESTIGATE: IInvestigateSession.Start(NPC_BAO) (P1-30) ⇄ Focus View (P1-31) + IThoughtView (P1-23)
                              Exited → D1_BAO_REQUEST again (Expose visible once D1_BAO_WATCH_FOUND)
Recovery (abort or failure): CancelTransfer / Release(seat, Báo) → Investigate Exit → Hide thought → own handles disposed → Báo removed → Done.
```
- **Command queue (CONFIRMED requirement, DL-473; abort rule DL-476):** `DialogueRunner` (P1-25) runs Command effects during the choice,
  before it exits the Dialogue mode and hides the box (verified in `DialogueRunner.OnChoiceSelected` / `End`). Transition commands therefore
  only record a request; the EventDirector runs the requests after `DialogueEnded` with reason `Completed`, and discards them on `Aborted`.
  `SetFlag` / `AwardMerit` choice effects stay immediate, **except Branch A**, which has none (DL-483). The runner is unchanged.
- **Branch A outcome (DL-483, CONFIRMED):** the Báo flow, not the dialogue data, writes `D1_BAO_SEAT_GIVEN` and awards
  `D1_MERIT_BAO_SEAT_GIVEN`, and only after `CompleteTransfer` returns `Accepted`. A failure or an abort before that writes neither.
  Premature writes are prevented, so no StoryState / Merit rollback exists. A P1-32 data test checks that option A has no SetFlag /
  AwardMerit effect. Branch B and Expose flags stay choice effects (their outcome cannot fail).
- **Command and event safety (requirements DL-479; steps approved DL-484, PROVISIONAL; timeouts configurable):** step table, fallbacks,
  idempotency and the recovery list are in [SHARED_INTERFACES §12](SHARED_INTERFACES.md#12-báo-package-contracts-v14). Key points: a
  transfer is done only when `CompleteTransfer` returns `Accepted`; a seat is never left `Reserved` for Báo; the event's own mode and lock
  handles are always disposed; no retry after an abort. ~~Choice-time flags and Merit are not rolled back (open: TA-19 item 11).~~
  *(Superseded by DL-483: nothing is written early, so nothing needs rolling back.)*
- **Station stub (PROVISIONAL, DL-474):** `Scripts/DevTools/` component, present only in test scenes; fires station index 1 after a
  configurable delay (PROPOSED) or a debug key; calls an EventDirector implementation method. Replacement: P1-40's `StationArrived(int)`
  event (SHARED_INTERFACES §9), subscribed by the EventDirector host; the stub is removed; the Báo condition is unchanged.
- **Seat-transfer cancel (DL-472):** implementation member on `SeatRegistry`, reached through `SeatSystemHost.Registry`; not on
  `ISeatSystem`. Needed only while the transfer is pending, because a `Reserved` seat is already released by the NPC's
  `ISeatSystem.Release` (verified in `SeatRegistry.Release`).
- **Investigation attempts (rules DL-471, DL-478):** one counter of incorrect attempts per investigate set for the run (Báo: 2, BASELINE FOR
  TESTING, `InvestigateConfig`, configurable for QA); an incorrect completion (a spot marked "not a clue" in the data: Trang phục, Băng keo
  trên mặt) costs 1; the clue (Đồng hồ) costs 0; early release costs nothing (INT-09); an investigated spot cannot be investigated again;
  at 0 only non-clue spots are blocked and the clue stays investigable. Kept inside the session (`RemainingAttempts`, `CanInvestigate`);
  no separate turn system. With the baseline of 2 the limit never blocks Báo's spots (INFERRED; it matters only when QA lowers it).
  *(r1 text "at 0 no further hold starts" superseded by DL-478.)*
- **Story systems host (PROVISIONAL, DL-477):** until now only DevTools harnesses build StoryState, MeritLedger, DialogueRunner and the
  command registry (`DialogueUiTestHarness`, `TrainSliceTestHarness`); the package adds a production `StorySystemsHost` in `Scripts/Systems/`.

**Reused without change (verified at `d8413ee`):** `SeatRegistry` / `SeatSystemHost` (transfer, one occupant per seat, `Reserved` not
clickable, DL-462); `PlayerController.RequestStandUp` (the stand-up progresses while input is locked; Dialogue / Focus View never change the
pose); `GameState` / `InputLock`; `DialogueRunner`, `DialogueLoader`, `DialogueLibrary`, `DialogueBoxView`, `NpcDialogueHandler`;
`StoryState` (`D1_BAO_*` approved), `ConditionEvaluator`, `MeritLedger` / `MeritConfig` (`D1_MERIT_BAO_SEAT_GIVEN`); `CameraRig.Overrides`;
`ToastView`, `ThoughtView`, `UiPointerGuard`; markers `MK_BAO_SPAWN`, `MK_BAO_STOP`, `MK_PLAYER_AFTER_GIVE_SEAT`; door anchors; `NpcIds.Bao`;
`InvestigateConfig` (spot hold 0.4 s, PROPOSED).

**Known gaps the package fills:** no Báo NPC object in any scene; `TrainSlice_Test` has no `ThoughtPanel`; no production story host; no
cancel for a pending transfer; no real `ICommandRegistry` (only the `LoggingCommandRegistry` test double). *(Status note 2026-11-21:
the real `CommandRegistry` now exists, owned by the EventDirector, §1.11; the other gaps remain.)*

**Deferred (explicitly not decided in Phase 1):**
- **Configuration values** (PROPOSED starting values set, with status, in the phase that creates them; DL-484): Báo walk speed, station-stub
  delay, Báo stop offset (initial value from `MK_BAO_STOP`), Focus View camera size, the stand-up and arrival safety timeouts.
- **Train journey (P1-40)** replaces the station stub later (DL-474); station timing stays [GD-06](../Design/OPEN_QUESTIONS.md#gd-06).
- **`SpotState.Connected`**: out of scope; may be appended in a later additive contract version (SHARED_INTERFACES §12).
- **Khánh's dialogue file location and thoughts after choices** (DL-451 items 2 – 3 for P1-34): not decided for Khánh.
- **Cutscene → `Transition` lock mapping** stays PROPOSED (DL-435); **Stamina in Cutscene** stays TBD ([TA-14](../Design/OPEN_QUESTIONS.md#ta-14)
  item 2, DL-465); during Báo's Cutscene staging the current switch value (`false`) applies.
- **Main-scene integration** stays with P1-44 / P1-45 (DL-469); formal QA with P1-48.
- **Marker statuses** of `MK_BAO_SPAWN`, `MK_BAO_STOP`, `MK_PLAYER_AFTER_GIVE_SEAT` are updated in the Editor in Phase 7 (DL-482).

### 1.11 Báo package Phase 2 implementation record (P1-29, P1-28)

Record for [P1-29](../Planning/Prototype1/TASK_REFERENCE.md#p1-29) (original owner: Member A) and
[P1-28](../Planning/Prototype1/TASK_REFERENCE.md#p1-28) (original owner: Member B), 2026-11-21, branch
`feature/p1-28-33-bao-first-event-investigation` (HEAD `355522a`). **Not committed or merged.** Phase 2 of the plan in §1.10, built on the
user's instruction, followed by an independent audit (two fixes, see below). Contract: v1.4 (SHARED_INTERFACES §12), **unchanged**.
No new decision was needed; the implementation follows DL-472 – DL-484. **Both tasks are Partial:** the modules are complete, but
Báo's own event, its command handlers and the scene NPC belong to P1-33 (Phase 6) and the test scene (Phase 7).

| Deliverable | Result | Status |
|---|---|---|
| v1.4 C# contract files (this phase) | `Scripts/NPC/INpcMover.cs`, `Scripts/Systems/EventRunState.cs`, text as frozen in §12. `SpotState`, `SpotResult`, `IInvestigateSession` are written by P1-30 (Phase 3) | Complete (on branch) |
| P1-29 NPC mover | `Scripts/NPC/NpcMover.cs` (plain C#, implements `INpcMover`): horizontal only (y stays where the NPC was placed), speed read from config every tick, targets clamped to the train's inner extent; every MoveTo / Stop / Place / Remove gives the NPC a new version, and an arrival is delivered only if the version is unchanged and the move is still running, so `Arrived` comes once, only for the current move, never inside `MoveTo`, never stale (also when another NPC's `Arrived` handler cancels it in the same tick); subscribers isolated; implementation members `Register`, `SetBounds`, `IsKnown`, `IsPresent`, `NpcChanged`, `DescribeNpcs()`. `Scripts/NPC/NpcMoverHost.cs` (scene wrapper, `DefaultExecutionOrder(-90)`): builds the mover in `Awake` from the listed `NpcActor`s (inactive = not present), bounds from `TrainLayout`, ticks in `Update`, applies position and `SetActive` | Module complete (on branch). Not yet used in a saved scene |
| P1-28 EventDirector | `Scripts/Systems/EventDirector.cs` (plain C#, `IDisposable`): `Register(EventDefinition)`, `NotifyStationArrived(int)`, `Trigger`, `Complete`, `GetState` / `IsTriggered`, `EventStateChanged`, `DescribeEvents()`; NotRun → Running → Done, never back; a repeated trigger is ignored and logged; a triggered event waits (NotRun, logged once) until its flag condition (`IConditionEvaluator`) and gameplay precondition hold and is re-checked every `Tick`; a throwing start ends the event as Done ("failed to start"); an event with a condition but no evaluator is rejected at registration. `EventDefinition.cs`, `EventIds.cs` (`D1-E01` from GDD §8.1, station index 1) | Module complete (on branch). Báo's event is registered by P1-33 |
| P1-28 commands | `Scripts/Systems/CommandRegistry.cs` (the real v1 `ICommandRegistry`, owned by the EventDirector; replaces the `LoggingCommandRegistry` test double in gameplay), `CommandIds.cs` (the four DL-481 IDs). `EventDirector.RegisterDeferredCommand(id, handler, oncePerRun)`: executing the command only records a request; during a dialogue it waits for `DialogueEnded` (`Completed` → ready, `Aborted` → discarded, DL-473 / DL-476), outside a dialogue it is ready at once; ready requests run in order on the next `Tick`, only those ready when the Tick began; `DiscardRequests` (recovery) also stops requests already due in the current Tick. Once-per-run commands run at most once (DL-479); an identical request already queued is ignored with a warning; a throwing handler is logged and the others still run. The runner is bound with `BindDialogueRunner` after construction (the runner is built with `Commands`) | Mechanism complete (on branch). Handlers for the four IDs belong to P1-33 |
| Station-arrival stub (DL-474) | `Scripts/DevTools/StationArrivalStub.cs`: fires station index 1 once after the configured delay, debug key F5 fires again; reports through a C# event and a `UnityEvent<int>`. **No gameplay code references it**; the scene owner wires it to `EventDirector.NotifyStationArrived`. Replacement: P1-40's `StationArrived(int)` | Complete (on branch); temporary |
| Configuration (DL-443, DL-484) | New sections on the root `TuningConfig`: `Npc` → `Data/NpcConfig.asset` (`Scripts/NPC/NpcConfig.cs`), `Events` → `Data/EventConfig.asset` (`Scripts/Systems/EventConfig.cs`). Values (**PROPOSED**, each with status and source; created through Editor APIs): NPC walk speed **2 u/s** (no source value; slower than the player's 3.0), station-stub delay **8 s** (not a station timing; GD-06 open) | Complete (on branch) |
| EditMode tests | `Tests/EditMode/NpcMoverTests.cs` (21), `EventDirectorTests.cs` (21, fake runner), `EventDirectorDialogueRunnerTests.cs` (2, the **real** `DialogueRunner`: a chosen command runs only on the Tick after `Completed`, and is discarded on `Aborted`), `CommandRegistryTests.cs` (4), `BaoPhase2ConfigTests.cs` (3: config sections, statuses and sources; the stub fires once at station 1 through both hooks) | **51 new; full suite 298 / 298 passed** (Unity Test Runner via Unity MCP, 2026-11-21, after the audit fixes). Baseline before Phase 2: 247 / 247 |

- **Play Mode check (2026-11-21, before the audit fixes; `TrainSlice_Test` with temporary runtime objects, nothing saved):** the stub fired
  at 8.01 s and `D1-E01` went NotRun → Running; an NPC placed at x 6.5 became active; `MoveTo` 9.75 raised no synchronous `Arrived`; it
  arrived once at x 9.75 after 1.62 s (2 u/s) and the event went Done; a second stub report and a manual trigger were ignored; `BAO_LEAVE`
  requested twice ran once; `MoveTo` then `Remove` hid the NPC with no stale `Arrived`. The audit fixes (below) are pure logic and covered
  by EditMode tests; Play Mode was not rerun for them.
- **Audit fixes (2026-11-21):** (1) `EventDirector.Tick` no longer runs requests discarded by a handler in the same Tick (DL-476 recovery);
  (2) a NaN NPC speed no longer moves NPCs to a NaN position. Tests added for both. Trailing spaces removed from the two new `.asset.meta` files.
- Compiled with 0 errors. No scenes, prefabs, ProjectSettings, packages or frozen contract text changed. Unity generated all `.meta` files.
- **Not verified yet:** the F5 key with a real keyboard; `NpcMoverHost` in a saved scene with a real Báo object; the EventDirector in a
  scene host (built by `StorySystemsHost`, P1-33 / DL-477; no production host ticks it yet); the whole Báo flow (Phase 6 – 7).
- **Known limitations and follow-ups:**
  - Once-per-run applies per command ID. §12 also requires "each `SHOW_THOUGHT` at most once" per thought; the EventDirector only drops an
    identical request that is still queued, so P1-33's `SHOW_THOUGHT` handler must keep that rule (for example by tracking the shown texts).
  - The identical-request rule also applies to repeatable commands: the same command with the same argument twice before a Tick runs once.
  - `NpcMoverHost` with a `TrainLayout` that has no carriages gets bounds 0..0 (every move ends at x = 0); a scene set-up error only.
  - The NPC's seated look, the stop offset and the safety timeouts are not built (P1-33, DL-484).
  - Walk speed and stub delay are PROPOSED; review them in the Phase 7 playtest.

## 2. Intended architecture (P1-05 setup built, §1.4; P1-06/P1-07 code, §1.5; P1-26/P1-27 code, §1.6; P1-24 code, §1.7; dialogue & UI, §1.8; train slice, §1.9; Báo Phase 2, §1.11)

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
- Audio implementation (GDD §13.2). The empty `_Project/Audio/` folders stay as they are.

## 3. Unresolved technical decisions

| ID | Topic | Status |
|---|---|---|
| [TA-01](../Design/OPEN_QUESTIONS.md#ta-01) | Scene organization | PROVISIONAL (DL-403) |
| [TA-02](../Design/OPEN_QUESTIONS.md#ta-02) | Namespace, asmdefs, folders | PROVISIONAL (DL-404, DL-405, DL-413) |
| [TA-11](../Design/OPEN_QUESTIONS.md#ta-11) | P1-05 setup details (layer assignment, test folder, folder mapping, binding details) | PROVISIONAL (DL-417 – DL-421); remainder resolved: `Navigate` kept without bindings (DL-431) |
| [TA-13](../Design/OPEN_QUESTIONS.md#ta-13) | Post-processing shader warnings in the player | Open, deferred (DL-430) |
| [TA-12](../Design/OPEN_QUESTIONS.md#ta-12) | Folder for systems not named in DL-420 | Open, non-blocking for P1-05 (P1-06 contract files placed by DL-440) |
| [TA-14](../Design/OPEN_QUESTIONS.md#ta-14) | P1-06 / P1-07 contract review | Partly resolved (DL-433 – DL-440); Stamina in Cutscene open; host placement deferred (DL-439) |
| [GD-15](../Design/OPEN_QUESTIONS.md#gd-15) | Follow-camera framing, non-16:9 aspect ratios | Open, non-blocking for P1-05 |
| [TA-03](../Design/OPEN_QUESTIONS.md#ta-03) | System wiring and events | PROVISIONAL (DL-302) |
| [TA-04](../Design/OPEN_QUESTIONS.md#ta-04) | Tuning config format | PROVISIONAL (DL-303) |
| [TA-05](../Design/OPEN_QUESTIONS.md#ta-05) | Dialogue data format | Resolved: JSON TextAssets (DL-447, DL-448) |
| [TA-16](../Design/OPEN_QUESTIONS.md#ta-16) | P1-24 review (contract v1.2) | Resolved: v1.2 frozen (DL-450); deferred items (DL-451) |
| [TA-06](../Design/OPEN_QUESTIONS.md#ta-06) | UI stack and font | Stack PROVISIONAL (DL-304); font resolved: Liberation Sans (DL-454) |
| [TA-17](../Design/OPEN_QUESTIONS.md#ta-17) | Dialogue & UI review (v1.3, font, thought close, advance click, runner edge case, toast, tooling) | Resolved (DL-453 – DL-459) |
| [TA-07](../Design/OPEN_QUESTIONS.md#ta-07) | Movement physics | Partly resolved (horizontal only); recommendation (kinematic Rigidbody2D, cast against `World`) implemented in §1.9, awaiting confirmation |
| [TA-08](../Design/OPEN_QUESTIONS.md#ta-08) | Camera (custom vs Cinemachine) | Open; recommendation (small custom script, no package) implemented in §1.9, awaiting confirmation |
| [TA-18](../Design/OPEN_QUESTIONS.md#ta-18) | Train-slice review items (placement, ID formats, test tooling) | Resolved (DL-466, DL-467; item 8 closed 2026-11-21) |
| [TA-19](../Design/OPEN_QUESTIONS.md#ta-19) | Báo package proposals and the v1.4 contract freeze | Resolved (DL-475 – DL-484; v1.4 frozen, DL-480) |
| [GD-16](../Design/OPEN_QUESTIONS.md#gd-16) | Investigation attempt mechanism (rule DL-471) | Resolved (DL-478, 2026-11-21) |
| [TA-09](../Design/OPEN_QUESTIONS.md#ta-09) | Test execution | Open |
| [TA-10](../Design/OPEN_QUESTIONS.md#ta-10) | GameState modes vs Player states | PROVISIONAL (DL-301) |
| [CFG-03](../Design/OPEN_QUESTIONS.md#cfg-03), [CFG-04](../Design/OPEN_QUESTIONS.md#cfg-04), [CFG-05](../Design/OPEN_QUESTIONS.md#cfg-05) | Input actions, layers, build scenes | PROVISIONAL (DL-406 – DL-411, DL-415, DL-417 – DL-419, DL-422) |
