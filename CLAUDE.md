# CLAUDE.md

Guidance for Claude Code (and human contributors) working in this repository.

## Project

- **Name:** 3 ngày lên đỉnh, a 2D narrative game for Windows PC
- **Team:** small student team; version control via GitHub (GitHub Desktop), IDE: Visual Studio Code
- **Game design:** the GDD and task tracking are maintained outside this repository. Do not invent gameplay details that are not in the repo or stated by the team.

## Repository layout

```
3-ngay-len-dinh/            ← repository root
├── .gitignore              ← OS/IDE rules only
├── .gitattributes          ← line-ending normalization (LF)
├── CLAUDE.md
├── README.md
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
