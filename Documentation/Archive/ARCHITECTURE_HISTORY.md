# Architecture history (archived implementation records)

> **Archive, not the default reading path.** Task-by-task implementation records moved here from
> [ARCHITECTURE.md](../Technical/ARCHITECTURE.md) on 2026-11-21, text unchanged. The section numbers are the original ones, so older
> references such as "ARCHITECTURE §1.9" point here. The current architecture is in ARCHITECTURE.md; read this file only when the exact
> history of a task is needed (file lists, test counts, verification runs). Former §1.2 (engine and settings) is kept, updated, in
> ARCHITECTURE.md §1 "Engine and settings"; its P1-05 wording is preserved at the end of this file.

| § | Record |
|---|---|
| 1.1 | Repository |
| 1.3 | P1-01 audit record |
| 1.4 | P1-05 implementation record |
| 1.5 | P1-06 / P1-07 implementation record |
| 1.6 | P1-26 / P1-27 implementation record |
| 1.7 | P1-24 implementation record |
| 1.8 | Dialogue & UI work package record (P1-21, P1-22, P1-23, P1-25) |
| 1.9 | First playable train slice record (P1-02 – P1-04, P1-08 – P1-10, P1-12 – P1-20) |
| 1.10 | Báo First Event & Investigation package plan (P1-23, P1-28 – P1-33) |
| 1.11 | Báo package Phase 2 implementation record (P1-29, P1-28) |
| 1.12 | Báo package Phase 3 implementation record (P1-30) |
| 1.13 | Báo package Phases 4 – 5 implementation record (P1-31, P1-32) |
| 1.14 | Báo production flow, Khánh story data, Investigate window revision (P1-33, P1-34, P1-35 data; P1-31 revision) |
| 1.15 | Integrated slice: station time, Quân, the girl's seat change, seat-change confirmation |

## 1. Implementation records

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
| P1-06 contract document | [SHARED_INTERFACES.md](../Technical/SHARED_INTERFACES.md) **v1**: all eight required pairs, IDs, payloads, results, source-of-truth rules | **Frozen v1, approved (DL-433)**. Inner INFERRED / PROPOSED / TBD labels unchanged |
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
Decisions: [TA-15](OPEN_QUESTIONS_RESOLVED.md#ta-15) →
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
[TA-16](OPEN_QUESTIONS_RESOLVED.md#ta-16)), DL-451 (deferred items).

**Approved dialogue data architecture:** dialogue content is JSON TextAssets, one dialogue per file, read with `JsonUtility` (DL-447).
`DialogueLoader` validates each file against the frozen schema rules and builds the read-only shared model `DialogueDefinition` →
`DialogueNode` → `DialogueChoice` (effects = `DialogueEffect`), which is the only part other systems (P1-25) depend on (DL-450).
The loader, its result/issue types, `DialogueLibrary` and the JSON mirror types are P1-24 internals. Deferred (DL-451): the game's
dialogue file location and loading/discovery strategy, thoughts after choices (GD-08), the Investigate tutorial text, and the real
Báo/Khánh data (P1-32/P1-34).

| Deliverable | Result | Status |
|---|---|---|
| Schema / format documentation | [SHARED_INTERFACES §5](../Technical/SHARED_INTERFACES.md#5-dialogue-data-and-runner-communication): JSON schema, schema and validation rules, error format | **Frozen in v1.2 (DL-450)** |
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
~~Not committed.~~ *Merged into `main` via PR #9 (`835ed64`, merge `7a50210`); status corrected 2026-11-21.* Decisions (after the user's manual test of `DialogueUI_Test`): [TA-17](OPEN_QUESTIONS_RESOLVED.md#ta-17) →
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
committed; record in [§1.11](#111-báo-package-phase-2-implementation-record-p1-29-p1-28). Phases 3 – 7 are not started.)*
*(Status note 2026-11-21, later: Phase 2 was merged into `main` via PR #11 (`c2330b3`, merge `4d4e338`). Phase 3 (P1-30) is built on
branch `feature/p1-30-investigate-logic`, not committed; record in [§1.12](#112-báo-package-phase-3-implementation-record-p1-30).
Phases 4 – 7 are not started.)* *(Status note 2026-11-21, later: Phases 4 and 5 (P1-32 data, P1-31 Focus View, the P1-23 caller
integration for Investigate) are built on the same branch together with Phase 3, not committed, with the test scene
`Scenes/Test/BaoInvestigate_Test.unity`; record in [§1.13](#113-báo-package-phases-4--5-implementation-record-p1-31-p1-32). Phases 6 – 7
are not started.)* Branch `feature/p1-28-33-bao-first-event-investigation`
(from `d8413ee` = `main`). Decisions: DL-468 – DL-474, review decisions DL-475 – DL-479, final approval DL-480 – DL-484. **No open
Phase 1 item:** [TA-19](OPEN_QUESTIONS_RESOLVED.md#ta-19), [GD-11](OPEN_QUESTIONS_RESOLVED.md#gd-11) and [GD-16](OPEN_QUESTIONS_RESOLVED.md#gd-16)
are resolved; what is deliberately left for later is listed under "Deferred" below. Contract: [SHARED_INTERFACES §12](../Technical/SHARED_INTERFACES.md#12-báo-package-contracts-v14)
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
| 2 | P1-29 NPC mover, P1-28 EventDirector + CommandRegistry + station stub, v1.4 C# contract files, EditMode tests | **Merged via PR #11** (§1.11). v1.4 C# files of this phase: `INpcMover`, `EventRunState`; `SpotState`, `SpotResult`, `IInvestigateSession` follow in Phase 3 |
| 3 | P1-30 Investigate session + spot data loader, EditMode tests | **Built on branch `feature/p1-30-investigate-logic`, not committed** (§1.12); v1.4 C# files `SpotState`, `SpotResult`, `IInvestigateSession` |
| 4 | P1-32 Báo dialogue and spot data, data tests (verbatim GDD §8.1; option A without SetFlag / AwardMerit, DL-483) | **Built on branch `feature/p1-30-investigate-logic`, not committed** (§1.13) |
| 5 | P1-31 Focus View prefab and view, P1-23 caller integration (Unity Editor work) | **Built on the same branch, not committed** (§1.13); test scene `BaoInvestigate_Test.unity` (the final `BaoEvent_Test.unity` stays Phase 7) |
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
  idempotency and the recovery list are in [SHARED_INTERFACES §12](../Technical/SHARED_INTERFACES.md#12-báo-package-contracts-v14). Key points: a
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
`feature/p1-28-33-bao-first-event-investigation` (HEAD `355522a`). **Not committed or merged.** *(Status note 2026-11-21: committed as
`c2330b3` and merged into `main` via PR #11, merge `4d4e338`.)* Phase 2 of the plan in §1.10, built on the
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

### 1.12 Báo package Phase 3 implementation record (P1-30)

Record for [P1-30](../Planning/Prototype1/TASK_REFERENCE.md#p1-30) (original owner: Member B), 2026-11-21, branch
`feature/p1-30-investigate-logic` (from `4d4e338` = `main` after PR #11). **Not committed or merged.** Phase 3 of the plan in §1.10. Contract:
v1.4 (SHARED_INTERFACES §12), **unchanged**. No new decision was needed; rules from DL-471, DL-477, DL-478, DL-484. **The Investigate logic
is complete and meets the four acceptance criteria; it is not yet connected to a screen (P1-31), to Báo's data (P1-32) or to Báo's event
and a production host (P1-33).**

| Deliverable | Result | Status |
|---|---|---|
| v1.4 C# contract files | `Scripts/Interaction/SpotState.cs`, `SpotResult.cs` (with a constructor), `IInvestigateSession.cs`, text as frozen in §12 | Complete (on branch) |
| Investigate logic module | `Scripts/Interaction/InvestigateSession.cs` (plain C#, implements `IInvestigateSession`, `IDisposable`; the owner calls `Tick(dt)` every frame). **Start:** `EnterMode(FocusView, this)` (the mode carries the input lock, DL-435), camera override pushed on the NPC (position from `INpcMover`, size and vertical offset from config), `Started`, then every Unseen spot becomes Available ("Highlight các Spot", GDD §10.1). **Hold:** one hold at a time; progress events; completion is internal when the held time reaches the configured duration (never inside `BeginHold`); on completion: state Investigated, SetFlag effects through `IStoryState`, attempt counter, then `HoldProgressChanged(0)` → `SpotStateChanged` → `RemainingAttemptsChanged` (only when it changed) → `SpotCompleted`. **Cancel:** no effect, no attempt (INT-09). **Exit:** cancels the hold, disposes camera and mode (previous mode, camera, seat and pose restored), then `Exited`; `Dispose` exits. Spot states and the attempt counter persist per NPC set for the run. Implementation members: `HasSet`, `DescribeSession()` | Complete (on branch) |
| Attempt rules (DL-471, DL-478) | Non-clue spot uses one attempt of a limited budget, the clue none; at 0 only non-clue spots are blocked (state stays Available, `CanInvestigate` false); an Investigated spot can never be held again; negative budget = no limit (`RemainingAttempts` = -1, `ConsumedAttempt` always false). Budget read from config once per NPC per run. No Merit: no ledger dependency; AwardMerit rejected by the loader | Complete (on branch) |
| Spot data and loader (DL-477) | `SpotSetLoader.cs` (`Load`, `LoadAll`; `JsonUtility`; findings reuse `DialogueIssue`, effects reuse `DialogueEffectData` / `DialogueEffect`), read-only model `InvestigateSet.cs`, `SpotDefinition.cs`, JSON mirror `SpotSetFileData.cs`, `SpotData.cs`, `SpotRegionData.cs`. Format: `npcId`; per spot `id`, `region` (NPC-local x, y, width, height), `clue` ("true"/"false", required), optional `info` and `thought`, SetFlag `effects`. Errors: empty / malformed JSON, object or array in a text field, missing `npcId` / spots / `id`, duplicate spot IDs, invalid region, invalid `clue`, AwardMerit, Command, unknown effect type, unknown or composite flag, invalid flag value, **effects on a non-clue spot**; a second set for the same NPC (`LoadAll`). Warning: a spot with neither info nor thought | Complete (on branch). No real data: Báo's file `Data/Investigate/` is P1-32 |
| Configuration (DL-122, DL-484) | `InvestigateConfig` gains `IncorrectAttemptBudget` **2, BASELINE FOR TESTING** (DL-478), `FocusViewSize` **1.5, PROPOSED**, `FocusViewOffsetY` **1.2, PROPOSED** (each with a source; set through Editor APIs in `Data/InvestigateConfig.asset`). Spot hold 0.4 s unchanged (PROPOSED) | Complete (on branch) |
| EditMode tests | `Tests/EditMode/InvestigateSessionTests.cs` (32: lifecycle, event order, hold / cancel / completion, clue and neutral results, attempts at 2, 1, 0 and unlimited, persistence across sessions, Exit and Dispose cleanup, re-entrant Exit, isolated subscribers, separate sets, shared config values), `SpotSetLoaderTests.cs` (22). The Báo-like spots are test fixtures only (placeholder text). `TrainSliceAssetTests` count of tuned values updated 23 → 26 | **54 new; full suite 352 / 352 passed** (Unity Test Runner via Unity MCP, 2026-11-21). Baseline before Phase 3: 298 / 298 |

- **Play Mode check (2026-11-21, `TrainSlice_Test`, temporary objects created at runtime only, nothing saved):** a session built with the
  scene's real `GameStateHost` and `CameraRig.Overrides` and a temporary NPC at x 20 entered FocusView with input locked; the real camera
  moved from (10.75, 2.20) size 2.925 to (20.00, 1.20) size 1.500; the player stayed `Sitting` on T1-04; a cancelled hold changed nothing; a
  non-clue completion used one attempt, the clue set `D1_BAO_WATCH_FOUND` and used none; the investigated spot could not be held again;
  after Exit the mode was Gameplay, the lock released, and the camera back at (10.75, 2.20) size 2.925 with the player still seated.
- Compiled with 0 errors. No scenes, prefabs, ProjectSettings, packages or frozen contract text changed. Unity generated all `.meta` files.
- **Assumptions (INFERRED, simplest reading of the approved rules):** (1) spots become Available when a session starts (GDD §10.1 "Highlight
  các Spot"); (2) states and attempts are kept per NPC set for the whole run; (3) a spot marked not a clue may carry no effects (DL-471:
  an incorrect investigation gives no clue), enforced by the loader; (4) `RemainingAttempts` is -1 while no session is active; (5) if the NPC
  has no position or no camera/mover is given, the session still starts and keeps the current camera view (logged), so Start keeps the
  contract's two rejection reasons only; (6) if a handler exits the session during a step, the remaining events of that step are skipped
  (the data is already updated).
- **Not in P1-30 / not verified yet:** Focus View screen, spot highlight and hold input, ESC handling and "holds ignored while a thought is
  open" (P1-31, DL-477); showing `SpotResult.ThoughtText` / `InfoText` (P1-31 / P1-23 caller); Báo's real spot file (P1-32); building and
  ticking the session in a production host and `OPEN_INVESTIGATE` (P1-33, DL-477); the first-use tutorial banner (P1-31).
- **Known limitations:** Focus View size and offset are PROPOSED placeholders (review with P1-31); the NPC-local spot regions are validated
  but not used by the logic; the session does not decide what the NPC looks like during Focus View.
- *(Status note 2026-11-21, later: the Focus View screen, Báo's spot data and the thought display now exist (§1.13). The framing values
  were changed with P1-31 to `FocusViewSize` **1.9** and `FocusViewOffsetY` **1.65** (still PROPOSED) so a standing greybox NPC
  (3.3 u) fits head to feet; the Play Mode numbers above were measured with the earlier 1.5 / 1.2.)*

### 1.13 Báo package Phases 4 – 5 implementation record (P1-31, P1-32)

Record for [P1-31](../Planning/Prototype1/TASK_REFERENCE.md#p1-31) (original owner: Member A) and
[P1-32](../Planning/Prototype1/TASK_REFERENCE.md#p1-32) (original owner: Member B), with the Investigate part of the
[P1-23](../Planning/Prototype1/TASK_REFERENCE.md#p1-23) caller integration, 2026-11-21, on branch `feature/p1-30-investigate-logic` together
with P1-30 (§1.12), **not committed**. Contracts unchanged (v1 – v1.4); no new decision was needed (DL-471, DL-475, DL-477, DL-478,
DL-481, DL-483). **Both tasks are implemented and verified by EditMode tests and a scripted Play Mode run; the user's manual test is still
pending, and the production use (Báo flow, story host, `OPEN_INVESTIGATE`, return to the choices) belongs to P1-33.**

| Deliverable | Result | Status |
|---|---|---|
| P1-31 Focus View (the Investigate screen) | `Scripts/UI/FocusView.cs` + `Prefabs/UI/FocusView.prefab` (screen-space overlay on the session's camera override). Generic and data-driven: one highlight per spot of the active set, placed every frame from the spot's NPC-local region (the only spot field the view reads, so the clue is not revealed) and the NPC position (`INpcMover`). States: Available, hovered, held (bar = `HoldProgress`), Investigated, blocked by the attempt rule (`CanInvestigate`); Unseen hidden. Left-button hold through the project actions (Player/Point, Player/Click); release or leaving the spot cancels; a press over other UI (`UiPointerGuard`) or while a thought is open is ignored; the smallest spot under the pointer wins. Result: the info line (`SpotResult.InfoText`) on the screen, the thought in the existing Thought UI (`ThoughtView`, P1-23). ESC (UI/Cancel): closes an open thought first, otherwise `Exit` (mode, camera, seat and pose restored by the session). Tutorial banner on the first session of the run (DL-477). Attempt counter and controls hint (labels PROPOSED, `UiMessages`). The view never measures time, completes spots or writes StoryState / Merit | Implemented (on branch) |
| P1-32 Báo dialogue data (DL-475) | `Data/Dialogue/D1_BAO_INTRO.json` (GDD §8.1 lines 1 – 2), `Data/Dialogue/D1_BAO_REQUEST.json` (line 3 + choices A "Được thôi...", B "Không, tôi cũng mệt mà.", C "Investigate", Expose "Anh chỉ mới chạy 300m thôi mà..." with condition `D1_BAO_WATCH_FOUND`, and their outcome lines; speaker `NVC`). Effects: A = `BAO_GIVE_SEAT` + `SHOW_THOUGHT` (Branch A thought), **no SetFlag / AwardMerit** (DL-483); B = `D1_BAO_SEAT_REFUSED` + `BAO_LEAVE`; C = `OPEN_INVESTIGATE` `NPC_BAO`; Expose = `D1_BAO_EXPOSED` + `BAO_LEAVE`. Every text checked against the GDD source | Implemented (on branch) |
| P1-32 Báo spot data (DL-477, DL-478) | `Data/Investigate/BAO.json`: `BAO_OUTFIT` (Trang phục, not a clue), `BAO_FACE_TAPE` (Băng keo trên mặt, not a clue), `BAO_WATCH` (Đồng hồ, clue, info "300m trong ngày hôm nay.", SetFlag `D1_BAO_WATCH_FOUND`), thoughts verbatim; regions in NPC-local units for the greybox (standing NPC 0.8 × 3.3 u: torso, face, right wrist), not overlapping | Implemented (on branch) |
| Test scene and harness | `Scenes/Test/BaoInvestigate_Test.unity` (copy of `TrainSlice_Test` made through Editor APIs; the train-slice harness removed; Báo greybox `NPC_BAO` at `MK_BAO_STOP` x 13.6, standing, not clickable (DL-482 (5)), with watch and face-tape markers; `NpcMoverHost`; `FocusView` and `ThoughtPanel` under `UiRoot`) and `Scripts/DevTools/InvestigateTestHarness.cs` (real StoryState, MeritLedger, EventDirector + CommandRegistry, DialogueRunner with Báo's files, InvestigateSession with Báo's spot file). Keys: **F6** Báo's choices (choosing Investigate runs `OPEN_INVESTIGATE` after the dialogue ends), **F7** Investigate directly, **F8** Báo's intro. The other Báo commands are only logged (P1-33). Not in the build list | Test-only |
| Configuration | `InvestigateConfig.FocusViewSize` 1.9, `FocusViewOffsetY` 1.65 (PROPOSED, sources updated) | Updated |
| EditMode tests | `BaoDataTests.cs` (11: dialogue text and order, effects of A / B / C / Expose, no Merit, spot file and classification, regions, the real data in the session with the shared budget, Expose shown by the real runner only after the watch), `FocusViewTests.cs` (13, real prefabs: highlights from data, tutorial once, hover, press / release / leave, one hold, info line and thought, holds ignored during a thought, ESC order, no re-investigation, exit hides the thought), `UiFoundationTests` font check extended to the FocusView prefab | **25 new; full suite 377 / 377 passed** (Unity Test Runner via Unity MCP, 2026-11-21). Before: 352 |

- **Play Mode run (2026-11-21, `BaoInvestigate_Test`, input simulated with Input System state events):** F6 path: `D1_BAO_REQUEST` showed
  three choices; choosing Investigate started the session on the next Tick (FocusView, input locked, camera (13.60, 1.65) size 1.90,
  3 highlights, tutorial, "Lượt điều tra còn lại: 2"); a mouse hold on the outfit completed it with its thought and the counter at 1; a press
  on the watch while the thought was open was ignored; ESC closed only the thought; holding the watch showed "300m trong ngày hôm nay." and
  its thought, counter still 1, `D1_BAO_WATCH_FOUND` set; the watch could not be held again; ESC left Investigate: Gameplay, unlocked,
  player `Sitting` on T1-04, camera back at (10.75, 2.20) size 2.93. F6 again showed four choices (Expose). A second session had no
  tutorial and kept the states. Hover highlight confirmed with a real pointer move. Console: 0 errors, 0 warnings. Screenshots were checked
  (the tutorial banner was moved below the debug text after the first one).
- **Assumptions (INFERRED):** the info line stays on the Focus View screen while the thought opens over it ("shown before the thought",
  DL-477); the hold time is the one configured value for every spot (GDD 0.4 s; the spot file has no per-spot time, although the P1-32 task
  text lists "thời gian giữ"); the tutorial appears on the first Investigate session of the run (DL-477) and is not in the spot data;
  Báo's greybox regions and markers are layout data for the greybox, to be adjusted with real art; the attempt and hint labels are PROPOSED
  texts (no source).
- **Not done here:** the Báo flow (Phase 6: entering through the event, handlers of `BAO_GIVE_SEAT` / `BAO_LEAVE` / `SHOW_THOUGHT`, returning to
  `D1_BAO_REQUEST` after Investigate, the story systems host), `BaoEvent_Test.unity` and the user's manual test (Phase 7), the Main scene
  (P1-44 / P1-45). Background dimming in Focus View ("có thể") is not added.
- **Open item for the user:** the new scene and prefab contain Unity's own trailing spaces on empty YAML values (`m_Name: `), as the committed
  scenes and prefabs do (`TrainSlice_Test.unity` 68 lines, `ThoughtPanel.prefab` 7); `git diff --check` reports them. Removing them needs
  Unity closed and the next Editor save writes them again, so it was not done. The new `.meta` files were cleaned.

**Revision after the user's manual test (2026-11-21, same branch, not committed).** Two findings, both fixed; the record above is kept as
history, and where it differs this revision applies.
- **Dialogue sequence.** Root cause: the test harness's F6 started `D1_BAO_REQUEST` directly, skipping `D1_BAO_INTRO` (only F8 played the
  intro). The data was complete and verbatim; GDD §8.1 has no protagonist line before the choices. Fix (test harness only, P1-33 does the
  real chaining): **F6** plays `D1_BAO_INTRO` (lines 1 – 2) and, when it ends with Completed, `D1_BAO_REQUEST` (line 3 and the choices) on
  the next frame; **F8** plays only `D1_BAO_REQUEST`, as the game does after returning from Investigate (DL-475); **F7** opens Investigate
  directly.
- **Investigate is now a separate full-screen screen** (the user's design; the earlier version zoomed the gameplay camera and the train
  stayed visible). Architecture: `Scripts/UI/InvestigateStage.cs`, an isolated **inspection stage** far outside the train
  (`InvestigateStage` at y −1000 in the test scene) with **its own camera** (copied from the gameplay camera, priority one higher, solid
  dark background, enabled only while Investigate is open). On Start the stage copies only the investigated NPC's visible sprites (a
  visual copy: no collider or interaction; the real NPC stays in the train) and frames them from their bounds: the NPC fills
  `StageNpcHeightFraction` of the screen height (0.8) with its centre at `StageNpcScreenX` (0.3), both new PROPOSED values in
  `InvestigateConfig`. The train, the player and other passengers are never in this camera's view. Focus View now maps the spot regions
  through the stage camera relative to the copied NPC (still data-driven, any body shape). The session (P1-30) is unchanged: it still owns
  the FocusView mode, the input lock and its own camera override on the gameplay camera, which it restores on Exit.
  Alternatives considered: a new rendering layer with a culling mask (needs a TagManager / ProjectSettings change and still shares the
  train's space), a RenderTexture (extra render target, resolution handling and spot remapping through the image), an additive scene (load
  and unload for one screen). The stage needs none of these and keeps the gameplay camera untouched.
- **Layout:** NPC left of centre; on the right: attempt counter, info line and the thought (Focus View now has **its own Thought UI**, a
  nested `ThoughtPanel` prefab instance placed beside the NPC, so results never cover the character); tutorial banner at the top; controls
  hint at the bottom. Spot highlights: light tint plus a solid outline per state (cyan available, light cyan hovered, yellow held with a
  hold bar, green investigated, grey blocked), so the character's details stay visible. The harness hides its debug text while
  Investigate is open. The scene's separate `ThoughtPanel` under `UiRoot` is no longer used by Investigate (kept for the P1-33 thoughts).
- **Tests:** `FocusViewTests` rewritten for the stage (17: separate screen with only the NPC copy, framing from config, cleanup on Exit,
  results beside the NPC, plus the earlier interaction cases); `TrainSliceAssetTests` tuned-value count 26 → 28. **Full suite 381 / 381
  passed**; compile 0 errors, 0 warnings.
- **Play Mode run (`BaoInvestigate_Test`, input simulated with Input System events, screenshots checked):** F6 → "Này cậu bận gì đó ơi…"
  → "Chuyện là tôi vừa tham gia cuộc thi chạy bộ…" → "Nên là giờ tay chân tôi bủn rủn hết rồi." with 3 choices; Investigate → separate
  screen (stage camera on, only Báo, large, size 2.06), 3 spots, tutorial, counter 2; mouse hold on the outfit → thought on the right,
  counter 1; ESC → thought closed only; hold on the watch → "300m trong ngày hôm nay." and its thought, counter 1, `D1_BAO_WATCH_FOUND`; the
  watch could not be held again; ESC → stage off, Gameplay, unlocked, `Sitting` on T1-04, camera back at (10.75, 2.20); F8 → 4 choices
  (Expose). Console 0 errors, 0 warnings.
- **Limitations:** greybox visuals (spot styling and the stage background are placeholders); the copy shows the NPC's sprites as they are
  in the train (pose, sorting), so final art may want a dedicated portrait pose later; with a seated NPC the copy is the seated sprite.

**Second revision: user corrections (2026-11-21, same branch, not committed; DL-485, DL-486).** Supersedes the full-screen presentation
of the first revision.
- **Typo (DL-485):** Báo's first line is now "Này cậu **bạn** gì đó ơi, có thể cho tôi xin ngồi ghế được không?" in `D1_BAO_INTRO.json`
  and `BaoDataTests` (the GDD source copy is unchanged). Earlier records above that quote "cậu bận" describe the text before the fix.
- **Centred inspection window over the blurred gameplay scene (DL-486).** The train stays visible behind the window. The stage camera no
  longer draws over the screen: it renders the NPC copy into a texture (`InvestigateStage.Texture`, sized to the picture) shown in the
  window's NPC picture (`FocusView` `NpcView`), framed from the sprite bounds (`StageNpcHeightFraction` 0.85, `StageNpcScreenX` 0.5,
  PROPOSED, now relative to the picture). Spots map through the stage camera's viewport into the picture's screen rectangle (still
  data-driven). Prefab layers, back to front: `Backdrop` (blurred snapshot, tinted), `Dim` (dark overlay), `Window` (1240 × 760, centred,
  opaque panel with a thin frame; NPC picture on the left), spots, tutorial banner above the window, and in the window's right column the
  attempt counter, the info line, the thought (the Focus View's own Thought UI) and the controls hint. None of these layers block the
  pointer.
- **Blur technique (PROPOSED, lightweight):** when the window opens, the window is kept transparent for one frame, the gameplay screen
  is captured at the end of that frame (`ScreenCapture.CaptureScreenshotIntoRenderTexture`), downsampled to 1/16 in halving steps and
  upsampled to 1/4 with bilinear filtering (`Graphics.Blit`, no custom shader, no pipeline or post-processing change), and shown tinted
  behind the window; flipped on graphics APIs whose texture origin is at the top. Compromise: a still image of the moment Investigate
  opened (gameplay input is locked meanwhile) and a soft box-style blur, not a live Gaussian blur. Rejected: URP Depth of Field (needs
  post-processing on the camera and a Volume profile; its Gaussian blur is weak) and a custom blur shader (needs custom rendering setup in
  URP 2D).
- **Tests:** `FocusViewTests` updated (18: window centred, backdrop behind the window and dimmed, NPC rendered into the picture, spots inside
  the picture, texts in the right column, cleanup of the picture texture); `BaoDataTests` text. **Full suite 382 / 382 passed**; compile 0
  errors, 0 warnings.
- **Play Mode run (`BaoInvestigate_Test`, screenshots checked):** F6 showed "Này cậu bạn gì đó ơi, …", then line 2, then line 3 with three
  choices; Investigate opened the centred window over the blurred, darkened train (backdrop 480 × 268, upright); Báo enlarged in the
  picture with all three spots inside it; a real mouse hold on the outfit gave its thought and counter 1; the watch gave "300m trong ngày
  hôm nay." and its thought, counter unchanged; ESC closed the thought, then left: Gameplay, unlocked, `Sitting` on T1-04, camera back at
  (10.76, 2.20), stage texture and backdrop released. No errors were logged during the run.
- **Incident:** during this pass the Editor was found in Play Mode (not started by Claude) with the player loop paused while unfocused;
  a test run then waited until its 600 s timeout. Play Mode was stopped afterwards (runtime state only; nothing saved during it).

### 1.14 Báo production flow, Khánh story data, Investigate window revision (P1-33, P1-34, P1-35 data; P1-31 revision)

2026-11-21, branch `feature/p1-30-investigate-logic`, **not committed**. Contracts unchanged (v1 – v1.4). Decisions used: DL-472 – DL-487;
assumptions and gaps: [ST-01](../Design/OPEN_QUESTIONS.md#st-01) (implemented as a proposal), [ST-09](../Design/OPEN_QUESTIONS.md#st-09).

| Deliverable | Result | Status |
|---|---|---|
| P1-33 Báo event | `Scripts/Systems/BaoEventFlow.cs` (+ `BaoEventStep.cs`): registers `D1-E01` (station 1; waits until the player is seated, mode Gameplay, nothing locked, no dialogue, Investigate closed) and the four DL-481 command handlers. Approach in Cutscene from the nearest door of the player's car to seat anchor + `BaoStopOffsetX`; `D1_BAO_INTRO` then `D1_BAO_REQUEST` (started on the next Tick, retried while another dialogue runs). `BAO_GIVE_SEAT` = SHARED_INTERFACES §12 step table: check → `BeginTransfer` → `IPlayer.RequestStandUp` → wait for the seat `Reserved` for Báo (timeout → `CancelTransfer` → recovery) → walk (timeout → snap) → `CompleteTransfer`; **only when Accepted** `D1_BAO_SEAT_GIVEN` + `D1_MERIT_BAO_SEAT_GIVEN` (DL-483), then the queued Branch A thought; rejected → release, Báo leaves. `BAO_LEAVE`: walk to the nearest connector of the car, hide (timeout → hide). `OPEN_INVESTIGATE`: session start; on Exit `D1_BAO_REQUEST` again (DL-475). `SHOW_THOUGHT`: each text once per run, held during a transfer. Recovery (Aborted dialogue or failure): discard requests, cancel/release the transfer, close Investigate and the event's thought, release own handles, hide Báo, event Done | Implemented and verified (EditMode + Play Mode); awaiting the user's playthrough |
| Seat-transfer cancel (DL-472) | `SeatRegistry.CancelTransfer` (implementation member; not on `ISeatSystem`) | Implemented |
| Story systems host (DL-477) | `Scripts/Systems/StorySystemsHost.cs`: builds StoryState, MeritLedger, EventDirector + CommandRegistry, DialogueLibrary/Runner (dialogue box), InvestigateSession (spot files) bound to the Focus View, stage and the normal Thought UI, Báo's flow (when the scene has `NPC_BAO`) and an `NpcDialogueHandler` (NPC click → dialogue map: Khánh, girlfriend); ticks them; `NotifyStationArrived(int)` for station reports | Implemented |
| Configuration | `EventConfig`: `BaoStopOffsetX` 2.85 (BASELINE, from `MK_BAO_STOP` − T1-04 anchor, DL-482), `StandUpTimeoutSeconds` 5, `ArrivalTimeoutSeconds` 10 (PROPOSED, DL-484) | Set through Editor APIs |
| Investigate window revision (DL-487) | Focus View prefab: no own thought panel and no right column; window 1100 × 1010 centred over the blurred train; NPC picture 1070 × 930 (`StageNpcHeightFraction` 0.85 of it); attempt counter and hint in a thin top strip; tutorial and info line as captions over the picture; thoughts in the game's normal `ThoughtView` (`UiRoot`) | Implemented |
| P1-34 Khánh and girlfriend data | `Data/Dialogue/D1_KHANH.json`, `D1_KHANH_GIRLFRIEND.json`: GDD §8.8 / §8.9 verbatim (60 texts checked against the source), menus with returns, flags `D1_KHANH_PROPOSAL_INFO` ("Thời gian..."), `D1_KHANH_MEETING_INFO` ("Địa điểm..."), `D1_GF_MEETING_INFO`, `D1_GF_STUDY_ABROAD`, `D1_GF_BREAKUP_INTENT`; the confirmation exchange only after Khánh's appointment is known; NPC clicks start them through the host | Implemented (data + click wiring); awaiting the user's playthrough |
| P1-35 connection and ending choices (data) | "Tôi nghĩ anh nên biết một chuyện..." (four facts, `D1_KHANH_CONNECTED` per the ST-01 proposal) → "Thôi, đừng buồn" (`D1_KHANH_OPEN_ENDING`, +1 `D1_MERIT_KHANH_ENDING_2`, DL-214) / "Hãy cầu hôn cô ấy đi" (`D1_KHANH_PROPOSAL_ENDING`, +3 `D1_MERIT_KHANH_ENDING_1`) | Data only; ST-01 proposal; ending scenes not built (ST-09) |
| Test scene | `Scenes/Test/BaoEvent_Test.unity` (DL-469): copy of `BaoInvestigate_Test` with the production `StorySystemsHost`; Báo hidden until he boards; DevTools `StationArrivalStub` (8 s or F5) wired to `StorySystemsHost.NotifyStationArrived`; DevTools `StoryDebugStatus` text. `BaoInvestigate_Test` kept (harness now uses the normal Thought UI) | Test-only |
| EditMode tests | `BaoEventFlowTests` (15: trigger waiting, approach, sequence, give seat with DL-483 order, stand-up timeout, rejected completion, refuse, Investigate → Expose, Investigate without the clue, aborted intro / request, run once, approach timeout, dialogue already running), `KhanhStoryTests` (7), `FocusViewTests` (18, normal Thought UI, no side column) | **Full suite 404 / 404 passed** (Unity Test Runner via Unity MCP) |

- **Play Mode run (`BaoEvent_Test`, scripted input, screenshots checked):** the stub fired at 8 s → Báo entered at the door in Cutscene,
  walked to x 13.6, the intro started by itself ("Này cậu bạn gì đó ơi, …"), line 2, the request with 3 choices; Investigate → revised
  window (Báo large, no side column, counter "2", tutorial caption); outfit → thought in the normal Thought UI, counter 1; a press during the
  thought was ignored; ESC closed only the thought; watch → info caption "300m trong ngày hôm nay." + thought, counter 1, `D1_BAO_WATCH_FOUND`;
  ESC twice → Gameplay and back to the request with 4 choices; Expose → `D1_BAO_EXPOSED`, Báo walked to the connector and was hidden, event
  Done, player seated on T1-04, Merit 0. Second run, choice A: transfer pending, player StandingUp in Cutscene, nothing written; then seat
  `OccupiedByNpc(NPC_BAO)`, `D1_BAO_SEAT_GIVEN` + Merit 1, Branch A thought shown, player standing at x 10.75, Gameplay, unlocked. Console
  0 errors, 0 warnings. Khánh's click path was not driven in Play Mode (he is in car 3, out of range from the start seat).
- **Not built / blocked:** Ending 1 and Ending 2 scenes, ending trigger logic, Timer, Train Journey and Day End (P1-36 – P1-41: ST-06, GD-06,
  GD-09, GD-12), Khánh's Investigate (no entry point), Days 2 – 3 (no source). See ST-09.
- **Limitations:** no seated look for NPCs (Báo stands at the seat anchor, overlapping the player who stays where the stand-up ended);
  `SHOW_THOUGHT` is handled by Báo's flow, so a scene without Báo shows no command thoughts; greybox visuals; Main scene not integrated (P1-45).
- **Incidents:** the Editor was twice found in Play Mode not started by Claude (paused while unfocused); Play Mode was stopped (runtime state
  only). A leftover background wait was stopped by Claude Code for low memory (no effect on the work).

### 1.15 Integrated slice: station time, Quân, the girl's seat change, seat-change confirmation

*Implemented 2026-11-21 at the user's request (DL-488 – DL-493), on `feature/p1-30-investigate-logic`, **not committed**. Not one of the 52
tasks: it touches P1-33 – P1-35, P1-39 / P1-40 (station time only) and adds Quân / the girl (DL-489). Open items: [GD-17](../Design/OPEN_QUESTIONS.md#gd-17),
[ST-10](../Design/OPEN_QUESTIONS.md#st-10).*

**Station time (`Systems/TrainJourney.cs`, `JourneySpendResult.cs`).** Plain C#, owned by `StorySystemsHost`. 14 GDD stations (DL-119),
index 0 = Bến Thành.
- `Spend(stations, reason, onceKey)` is the **only** way gameplay advances the train. It raises `StationArrived(int)` once per station
  reached, in order, and the host forwards it to `EventDirector.NotifyStationArrived`.
- A once-key blocks a second charge. A charge made from an arrival handler is queued, never recursive. The train never passes the final
  station.
- `AdvanceTo(index)` is the scripted opening departure: the DL-474 stub → `StorySystemsHost.NotifyStationArrived(1)`. It is not counted
  as spent time.
- `SpendCommand(arg)` handles the deferred dialogue command `SPEND_STATIONS "<count>[:<onceKey>]"`. It runs only after the dialogue
  completed (DL-473), so an abort costs nothing.

**Who charges** (all after the outcome completed; costs in `EventConfig`, 0 disables a charge):

| Action | Where | Cost |
|---|---|---|
| Báo refusal | `BaoEventFlow` after Báo has left, key `D1-E01` | 1 (user rule) |
| Báo Expose | same place | 1 (PROPOSED) |
| Quân refusal | `QuanEventFlow` once he reached his standing point, key `D1-E02` | 1 (PROPOSED) |
| The girl's seat change and confrontation | `GirlSeatChangeFlow` after the confrontation completed, key `D1-I04` | 1 (PROPOSED) |
| Sitting down after giving a seat away | `SeatChangeConfirmation.Confirm`, only if the sit was Accepted | 1 (user rule) |
| Khánh "Có dịp gì quan trọng sao?" | data command `SPEND_STATIONS "1:D1_KHANH_ASK_OCCASION"` | 1 (user rule, mapping PROPOSED) |

Giving the seat to Báo or Quân, Investigate, its spots, reading, walking, UI and waiting are free.

**Quân (`QuanEventFlow`, `QuanEventStep`, `NpcSeatTransfer`).** Registered as `D1-E02` at station 2. `canStart` = Báo's event Done
plus Gameplay, unlocked, no dialogue, Investigate closed. At start it checks GDD §6.4:
- **Request:** the player refused or exposed Báo and still sits on the original seat (the seat held when the host started) with the girl
  seated. Otherwise **cameo**: Quân is placed at his standing point.
- **Approach:** in Cutscene, from the nearest door to the stop point (seat anchor + `QuanStopOffsetX`). Then `D1_QUAN_INTRO` →
  `D1_QUAN_REQUEST`.
- **Commands:** `QUAN_GIVE_SEAT` runs the step-table transfer through the new reusable **`NpcSeatTransfer`**. Báo keeps his reviewed
  copy of the same steps. `QUAN_STEP_ASIDE` walks Quân to the standing point.
- **Investigate:** `OPEN_INVESTIGATE NPC_QUAN` goes through the shared handler. The flow follows the session's `Started` / `Exited`
  events and restarts the request on exit. A choice that led nowhere (Investigate failed to open) restarts the request too.
- **Recovery:** as for Báo. Discard requests, cancel the transfer, exit Investigate, hide Quân, event Done, no time.

**The girl (`GirlSeatChangeFlow`, `GirlSeatChangeStep`).** `GIRL_CONFRONT_QUAN` (argument: the closing thought) is recorded by the
warning choice and triggers `D1-I04`. Once startable:
1. **Seat move:** release her seat, Reserve the target (EventConfig `QuanStandSeat`, else the nearest Free seat within 6 u of Quân, else
   none). Walk there in Cutscene; on timeout she is placed. `TryOccupy` on arrival.
2. **Confrontation:** `D1_GIRL_CONFRONT`, then the closing thought on the normal Thought UI, then Done and the station charge.
3. **Failures** (she is not seated, Quân is absent, an aborted confrontation) charge nothing. Seat ownership stays consistent: she holds at
   most one seat, and none is left Reserved.

**Seat-change confirmation.**
- `Systems/SeatChangeConfirmation.cs` holds the logic. The UI is `UI/IConfirmPromptView.cs` and `UI/ConfirmPromptView.cs`, a generic
  yes/no prompt with Esc = cancel; prefab `Prefabs/UI/ConfirmPrompt.prefab`, all texts from `UiMessages`.
- `PlayerController.SitConfirmation` (hook) and `RequestSit(seat)` give one gate for both the S key and seat clicks.
  `SeatClickHandler` now takes `Func<SeatId, SeatRequestResult?>`, where null means the hook took the request.
  `PlayerController.TrySit` itself is unchanged.
- The prompt is used only when a seat was given away (`D1_BAO_SEAT_GIVEN || D1_QUAN_SEAT_GIVEN`) and the target is Free.

**Báo changes (DL-483 kept).** The `BaoEventFlow` constructor gains an optional `TrainJourney`. `ChargeStationTime` runs after
`Complete`, for outcome "left" only. The shared `OPEN_INVESTIGATE` handler no longer touches Báo's step for other NPCs.

**Data and config.**
- Dialogue (GDD verbatim): `D1_QUAN_INTRO`, `D1_QUAN_REQUEST`, `D1_PINK_HAIR_GIRL` (the "…" opening line as for Khánh, ST-09 item 1),
  `D1_GIRL_CONFRONT`; Khánh A2 gains `SPEND_STATIONS`.
- Spot sets: `QUAN.json` (phone gallery → `D1_QUAN_GALLERY_FOUND`) and `PINK_HAIR_GIRL.json` (hair clip →
  `D1_QUAN_IDENTITY_CONFIRMED`).
- IDs: `StoryFlags` gains the 5 GDD §10.4 Quân / girl flags. `MeritAwards` and `MeritConfig.asset` gain −2 / +3. `NpcIds.Quan`;
  `CommandIds` +4; `EventIds` +3.
- `EventConfig` gains five station costs, `QuanStopOffsetX` (−1.85), `QuanStandSeat` (T1-09) and `QuanStandOffsetX` (−0.9), each with
  status and source.

**Test scene (`Scenes/Test/BaoEvent_Test.unity`, extended, no new scene).**
- New `NPC_QUAN` greybox (inactive until his event; blue, with a phone).
- The girl is now interactable, with a hair-clip greybox.
- Both are registered with the `NpcMoverHost`.
- A `ConfirmPrompt` sits under `UiRoot`. The host has the 4 new dialogue files, 2 spot files and the girl's NPC → dialogue entry.
- Báo's greybox label is fixed (it read "NPC_CHUONG").
- `StoryDebugStatus` shows the station, all three events and the slice flags.

**Verification.**
- **EditMode, 443 / 443:** new `TrainJourneyTests` (18) and `JourneySliceTests` (21, real systems and data). Four existing tests that
  pinned the old flag and award sets were updated.
- **Play Mode, two scripted runs in `BaoEvent_Test`** (screenshots checked):
  - Run 1, refuse Báo → +1 station after he left → Quân's request → Investigate (photos) → refuse → +1 after he stood aside → the girl:
    Investigate (clip) → warning +3 → she moved T1-05 → T1-09 → confrontation → thought → +1.
  - Run 2, give the seat (0 stations) → seat click and S key both show the prompt → Esc cancels (nothing changes) → confirm sits on
    T1-09 (+1) → Quân cameo → Khánh A2 (+1 only after the dialogue).
  - Console: 0 errors.
- **Not covered:** clicking Khánh at range (car 3; his dialogue was started directly in Play Mode).

**Feedback round after the user's Play Mode test (2026-11-21; DL-494 – DL-497).**
- **The girl's seat (DL-494):** `GirlSeatChangeFlow` now targets only `EventConfig.QuanStandSeat` (T1-09) and fails cleanly ("failed: …",
  nothing changed, no confrontation, no time) when that seat is not Free or the girl / Quân are not where expected.
  - The old seat is released only after that check. T1-09 is Reserved during the walk and occupied on arrival; if occupying fails, she
    returns to her old seat when it is Free.
  - New optional constructor arguments (`ICameraOverride`, view centre y): the camera frames T1-09 and Quân during the walk and the
    confrontation, then releases.
  - Diagnosis: the user's run logged the girl on T1-09. The camera stayed on the player about 10 u away, so the move was off screen.
- **Daily Investigate budget (DL-495):** new `Interaction/InvestigateBudget.cs` (Limit, Remaining, Day, `TryConsume`, `StartNewDay`,
  `Changed`), created by `StorySystemsHost` from `InvestigateConfig.DailyInvestigateBudget` (3; the field is renamed from
  `_incorrectAttemptBudget` with `FormerlySerializedAs`) and passed to `InvestigateSession`.
  - The session no longer keeps a counter per NPC set; every completion uses one, and at 0 `CanInvestigate` is false for every spot.
  - The `RemainingAttemptsChanged` order inside a completion is unchanged; a day reset is forwarded at once.
  - A hold whose budget ran out meanwhile ends without an investigation.
  - `StorySystemsHost.BeginNewDay()` is the day-transition hook; `StoryDebugStatus` shows "Investigate today" and maps F9 to it (test
    scene only).
  - `FocusView` shows "Lượt điều tra còn lại hôm nay: n" / "Đã hết lượt điều tra hôm nay".
  - No `IInvestigateSession` member changed (ST-11 item 1).
- **Spots and props (DL-496, DL-497):**
  - `QUAN.json`: student ID, pink watch, shirt pocket (the clue).
  - `PINK_HAIR_GIRL.json`: necklace, pink watch, hair clip (the clue).
  - `NPC_QUAN` greybox: the phone is removed; a card with lanyard, a pink watch and a pocket with photos are added.
  - The girl: a necklace and a pink watch are added; the clip is a stronger pink.
- **Pacing (DL-497):** `D1_GIRL_CONFRONT` has 8 lines; the GDD reveal line is split into shock, a pause beat ("..."), then the reveal.
- **Verification:**
  - **EditMode, 454 / 454.** New: `InvestigateSessionTests` daily-budget block; `FocusViewTests` exhausted state; `JourneySliceTests`
    strict destination and failure, pacing, Quân's and the girl's three spots, shared budget, stations, new day.
  - **Play Mode** (`BaoEvent_Test`, real mouse and keyboard events through the Input System): Quân's three spots (ID → 2, pocket clue →
    1); the budget carried across Quân → the girl and across a station charge; the girl's clip → 0, then the necklace blocked with the
    exhausted counter. Her move to T1-09 is on camera (T1-05 Free, T1-09 `OccupiedByNpc`); the confrontation beats are in order; F9
    → 3/3, day 2. Console: no warnings or errors from the run.


### Former §1.2 Engine and settings (P1-05 wording, superseded by ARCHITECTURE.md §1)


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
