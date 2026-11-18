# CLAUDE.md

Guidance for Claude Code (and human contributors) working in this repository.

## Project

- **Name:** official title **"3 Ngày lên đỉnh"** (DL-012), a 2D narrative game for Windows PC. The source documents
  (handoff, GDD, Rev B layouts) call the game **"CÔNG QUẢ EXPRESS"**. Keep their content and filenames unchanged.
- **Team:** small student team; version control via GitHub (GitHub Desktop), IDE: Visual Studio Code
- **Current arrangement (temporary):** the user is the sole developer and decision-maker for all 52 Prototype 1 tasks.
  Original Member A/B ownership in the handoff is source information only.
- **Game design:** source copies of the GDD (Draft v0.95) and the Rev B carriage layouts are in `Documentation/Source/`
  (never edit them). Live task status is tracked in Notion. Do not invent gameplay details that are not in the repo or stated by the user.

## Project documentation

Read the relevant document before working; don't re-read the Word file unless needed.

| Need | Source of truth |
|---|---|
| Project overview, scope | `Documentation/Project/PROJECT_BRIEF.md` |
| Task list, original owners, dependencies, readiness | `Documentation/Planning/Prototype1/TASK_INDEX.md` |
| Full task definitions (verbatim from the handoff) + clarification notes | `Documentation/Planning/Prototype1/TASK_REFERENCE.md` (original: `Documentation/Source/Prototype1_Notion_Handoff.docx`) |
| Execution order, phases, milestones | `Documentation/Planning/Prototype1/EXECUTION_ROADMAP.md` |
| Decisions (confirmed, provisional, baselines for testing) | `Documentation/Design/DECISION_LOG.md` |
| Unresolved questions and source conflicts | `Documentation/Design/OPEN_QUESTIONS.md` |
| Approved dialogue text, flags, design rules, QA test IDs | `Documentation/Source/GDD - Ngày 1.docx` (subject to DECISION_LOG) |
| Carriage layout reference (Rev B, baseline only) | `Documentation/Source/CarriageLayouts/index.html` |
| Technical state and proposed architecture | `Documentation/Technical/ARCHITECTURE.md` |
| Contracts between systems (P1-06) | `Documentation/Technical/SHARED_INTERFACES.md` |
| Live task status | Notion (external), not the repository |

Workflow: begin a task with `/start-task P1-xx`, end it with `/finish-task P1-xx` (`.claude/skills/`).

## Documentation and information rules

- Label information as **CONFIRMED** (stated in a source or decided by the user), **PROVISIONAL** (approved direction,
  open to review, not frozen), **BASELINE FOR TESTING** (approved starting value, expected to change, keep configurable),
  **PROPOSED** (suggested, not approved), **TBD** (missing/unresolved) or **INFERRED** (derived, not explicitly confirmed).
  Never upgrade a label silently.
- Only decisions actually made (CONFIRMED / PROVISIONAL / BASELINE FOR TESTING) go into `DECISION_LOG.md`. Conflicts between
  sources are recorded in `OPEN_QUESTIONS.md`, and the user decides. For Prototype 1: user decision > handoff > GDD > Rev B.
- Do not edit the verbatim text in `TASK_REFERENCE.md`; add clearly marked `[Added note – STATUS, date]` blocks instead.
- **Ask the user before any design or architecture decision** (gameplay rules, story content, contracts, scene/code structure,
  packages, project settings). Present options and a labeled recommendation.
- Before editing any file: run `git status`, check the current branch, and look at existing changes.
- Clearly mark work that needs the **Unity Editor** (scenes, prefabs, Inspector, assets, settings, Play Mode, builds).
  Claude Code cannot open Unity; never claim an Editor/Play Mode check passed unless it was actually run and reported.

## Repository layout

```
3-ngay-len-dinh/            ← repository root
├── .gitignore              ← OS/IDE rules only
├── .gitattributes          ← line-ending normalization (LF)
├── .claude/skills/         ← start-task, finish-task workflows
├── CLAUDE.md
├── README.md
├── Documentation/          ← project documentation (see "Project documentation")
└── Game/                   ← Unity project root (open this folder in Unity Hub)
    ├── .gitignore          ← Unity rules (official GitHub Unity template)
    ├── .vscode/            ← shared VS Code workspace configuration
    ├── .vsconfig           ← Visual Studio workload hint (Game development with Unity)
    ├── Assets/
    ├── Packages/
    └── ProjectSettings/
```

## Unity configuration

- **Editor version:** `6000.6.9f1` (see `Game/ProjectSettings/ProjectVersion.txt`). Everyone must use this exact version.
- **Render pipeline:** Universal 2D / URP (`com.unity.render-pipelines.universal`), with the 2D Renderer.
  Pipeline assets live in `Game/Assets/Settings/` (`UniversalRP.asset`, `Renderer2D.asset`).
- **Input:** the **New Input System** only (`com.unity.inputsystem`; Active Input Handling = Input System Package).
  Project-wide actions: `Game/Assets/Settings/InputSystem_Actions.inputactions`. Do not use the legacy `UnityEngine.Input` API.
- **Version control settings:** Visible Meta Files; Asset Serialization = Force Text.
- **Enter Play Mode:** Domain Reload is **ENABLED** and Scene Reload is **ENABLED**
  (`Game/ProjectSettings/EditorSettings.asset`: `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 0`).
  Do not change these options without team agreement.

## VS Code workspace (`Game/.vscode/`)

Shared, committed configuration for the team's IDE. Open the `Game/` folder in VS Code.

- `extensions.json`: recommends the Unity extension (`visualstudiotoolsforunity.vstuc`).
- `launch.json`: the "Attach to Unity" debugger configuration.
- `settings.json`: Explorer file exclusions, YAML associations for Unity files, `.csproj` file nesting,
  and `dotnet.defaultSolution: Game.slnx`.

The `files.exclude` entries (e.g. `*.asset`, `*.meta`, `*.unity`, `*.png`, `ProjectSettings/`) only **hide
files in the VS Code Explorer**. They do not affect Unity assets, the Unity Editor, or Git tracking; those
files are still part of the project and must still be committed. Keep these files free of personal absolute
paths, usernames, and credentials. `Game/.vsconfig` is also committed.

## Folder structure (Assets)

```
Game/Assets/
├── _Project/               ← all team-created content goes here
│   ├── Art/
│   │   ├── Characters/
│   │   └── Environments/
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   ├── Data/               ← ScriptableObject/data assets
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   └── UI/
├── Settings/               ← URP + Input System assets (kept in place by decision)
└── <Vendor>/               ← third-party / Asset Store packages stay in their own root folders
```

- Anything outside `_Project/` (except `Settings/`) is template or third-party content.
- `.gitkeep` files keep empty folders in Git (Unity ignores dot-files). Delete a `.gitkeep` once the folder has real content, or leave it; both are harmless.
- Add new subfolders only when they have a clear purpose. Don't create folders for systems that don't exist yet.

## Proposed conventions (NOT yet agreed by the team)

These are suggestions only. Treat them as defaults until the team confirms or replaces them:

- C# types and file names: `PascalCase`, one public type per file, file name = type name.
- Private fields: `_camelCase`; serialized private fields use `[SerializeField] private`.
- Asset names: `PascalCase` without spaces (e.g. `MetroCarInterior.png`).
- Scenes: descriptive `PascalCase` names placed in `_Project/Scenes/`.
- No root namespace or assembly definitions have been chosen yet.

## Unity files: rules

- **Always commit `.meta` files together with their asset.** Never delete or regenerate a `.meta` by hand: it holds the asset's GUID, and references break without it.
- **Move, rename, and delete assets only inside the Unity Editor** (Project window), never via Explorer, the shell, or `git mv`.
- **Never edit or commit Unity-generated folders/files:** `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build/`, `Builds/`, `*.csproj`, `*.sln`, `*.slnx`.
- Close the Unity Editor before performing file operations inside `Game/` from outside Unity.
- Do not modify `Game/ProjectSettings/`, `Game/Packages/manifest.json`, or `Game/Packages/packages-lock.json`
  (package versions, added/removed packages) without explicit team approval.
- Avoid two people editing the same scene or prefab at the same time; Unity YAML merges are error-prone.

## Git workflow and safety

- Work only on the currently checked-out branch. Do not switch branches unless asked.
- **Never commit, push, merge, rebase, publish a branch, or create a Pull Request without explicit approval.**
- Before staging, run `git status` and confirm only intended files are included. Generated folders must never appear.
- Never use destructive commands (`git reset --hard`, `git clean`, `git push --force`, `git checkout -- <path>`)
  without explicit approval.
- Do not overwrite or discard other people's uncommitted changes.
- Line endings are normalized to LF by `.gitattributes`. Git LFS and Unity Smart Merge are intentionally **not** configured.
