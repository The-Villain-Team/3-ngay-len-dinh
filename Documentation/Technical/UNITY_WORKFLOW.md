# Unity and repository workflow (reference)

> Moved out of `CLAUDE.md` on 2026-11-22 to keep the always-loaded file small. `CLAUDE.md` keeps the short rules;
> this file has the full details. Read the section you need.

## Repository layout

```
3-ngay-len-dinh/            ← repository root
├── .gitignore              ← OS/IDE rules only
├── .gitattributes          ← line-ending normalization (LF)
├── .claude/skills/         ← start-task, finish-task workflows
├── CLAUDE.md
├── README.md
├── Documentation/          ← project documentation (see "Project documentation"; Archive/ = history, not read by default)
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
- Unity does **not** have to be closed for every external file operation. Follow
  [Unity Editor: open or closed?](#unity-editor-open-or-closed) below.
- Do not modify `Game/ProjectSettings/`, `Game/Packages/manifest.json`, or `Game/Packages/packages-lock.json`
  (package versions, added/removed packages) without explicit team approval.
- Avoid two people editing the same scene or prefab at the same time; Unity YAML merges are error-prone.

## Unity Editor: open or closed?

The goal is data safety without unnecessary restarts. **Unity and an external tool must never write the same file at
the same time.** Apart from that, Unity can usually stay open.

**Unity can stay open for:**
- Read-only work: project audits, `git status` / `diff` / `log`, reading files, reading `Editor.log` and other logs,
  verifying diffs after Editor changes.
- Documentation edits (everything outside `Game/`).
- C# source edits and other plain text files Unity only *reads*, such as `.cs`, `.asmdef`, `.asmref`, or JSON data
  files. Condition: Unity is not writing that file and the user is not editing it in the Editor at the same time.
  Unity detects the change and recompiles or reimports it when it regains focus. Check the Console afterwards.
- Any task that does not modify Unity-owned serialized project data.
- Git operations that only read or touch the index: `status`, `diff`, `log`, `add`, `commit`.

**Prefer the Unity Editor (Unity open; done by the user, or by Claude through Unity MCP) for:**
- Creating or editing Scenes and Prefabs.
- Changing Project Settings through the Editor UI (Tags & Layers, Editor settings, Build Profiles, Player Settings).
- Editing assets whose serialized state the Editor manages: ScriptableObject instances, materials, the Input Actions
  asset in the Input Actions editor.
- Running Play Mode, the Test Runner, and builds.

After an Editor change, use **File → Save Project** (and save open scenes) so the change reaches the disk, then Claude
verifies the Git diff with Unity still open. Changes made through Unity MCP are saved through Editor APIs and verified the same way.

### Unity Editor control through Unity MCP

Set up in P1-05 (DL-425): Unity's official CLI integration, the Claude Code `unity` plugin, the user-scope MCP server
`unity-editor-mcp`, and the `com.unity.pipeline` package in `Game/`. No third-party Unity MCP servers.

- **Capability:** when the connection is available, Claude can inspect and control the **already-running** Editor
  (scenes, settings, Console, Play Mode, Test Runner, builds). Claude cannot assume it can launch the Editor itself.
- **Verify once per session, re-check only on a reason:** before the **first** Editor operation of a session, confirm the
  MCP connection, the active project path (this repository's `Game/`), the Unity version (`6000.6.9f1`) and that the
  Editor is ready (for example `unity status` or the MCP `editor.status` tool). Do not repeat this before every call.
  Verify again only if a call fails or reports a disconnect, or after Unity was closed, restarted or reopened.
- **If Unity MCP is unavailable** (no running Editor, not connected, wrong project), report the limitation and give the
  user a manual Editor workflow instead. Do not fall back to editing serialized files externally while Unity is open.
- **Results:** do not claim an Editor action succeeded until the tool confirms it. Read values back, then check the Git diff.
- **Same rules as manual Editor work:** every approval requirement still applies (Project Settings, packages, Build
  Settings, scenes). Editor-side changes go through Editor APIs, never by writing Unity-managed files from outside.
  Builds and saves can rewrite other settings files; review their diffs.

**Unity must be closed before:**
- Claude (or another external tool) directly edits `ProjectSettings/` files, such as `TagManager.asset` or
  `EditorSettings.asset`.
- Claude directly edits Scene (`.unity`) or Prefab (`.prefab`) files, or other `.asset` files, outside the Editor.
- An external operation replaces, deletes, or checks out files that Unity may currently hold or write.
- A Git operation would overwrite or remove project files Unity manages: switching branches, `pull`/`merge`/`rebase`
  that change Unity assets, `stash`, `restore`/`checkout -- <path>`, `reset`. A pull that changes only `.cs` files or
  docs does not require closing Unity.
- Running Unity in batch mode (for example `-runTests`). Only one Unity instance can open the project.

"Closed" means **fully exited**: no `Unity.exe` (Editor or import worker) in Task Manager.
`Game/Temp/UnityLockfile` normally disappears on exit. A leftover lockfile with no Unity process running is stale:
report it, don't delete it without asking.

**Special case: the Input Actions asset (`.inputactions`).** Unity writes it when the Input Actions editor saves.
Edit it externally only while that editor window is closed, or with Unity closed. Changing the project-wide actions can
log one-time Input System assertions ("… count in old and new state must be the same"). If they don't come back after a
Unity restart, they were stale runtime state (seen in P1-05).

**Batch external serialized-file edits:**
1. Collect **all** approved changes that need Unity closed (for example all ProjectSettings edits for the task).
2. The user closes Unity **once**. Claude confirms that no Unity process is running.
3. Claude applies the complete batch and validates the diff (values, `git diff --check`, no unrelated changes).
4. The user reopens Unity **once** to import and verify in the Editor.

Do not close and reopen Unity between individual files or substeps. If an operation is not clearly covered above,
inspect the specific file and operation before deciding, and ask the user if it is still unclear.
