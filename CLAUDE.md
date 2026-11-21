# CLAUDE.md

Guidance for Claude Code (and human contributors) working in this repository.

## Project

- **Name:** official title **"3 Ngày lên đỉnh"** (DL-012), a 2D narrative game for Windows PC. The source documents
  (handoff, GDD, Rev B layouts) call the game **"CÔNG QUẢ EXPRESS"**. Keep their content and filenames unchanged.
- **Team:** small student team; version control via GitHub (GitHub Desktop), IDE: Visual Studio Code
- **Current arrangement (temporary):** the user is the sole developer and decision-maker for all 52 Prototype 1 tasks.
  Original Member A/B ownership in the handoff is source information only.
- **Game design:** source copies of the GDD (Draft v0.95) and the Rev B carriage layouts are in `Documentation/Source/`
  (never edit them). The team tracks task status in Notion; for Claude sessions the repository records it too (`PROJECT_STATUS.md`,
  `TASK_INDEX.md`, see [Progress tracking](#progress-tracking)). Do not invent gameplay details that are not in the repo or stated by the user.
- **The user is a beginner with Unity and Git.** Keep explanations simple and always give practical testing steps.

## Project documentation

Read `PROJECT_STATUS.md` first, then only the **sections** you need (use each document's contents table or anchors;
the big files are 80–150 KB). Don't re-read the Word files unless needed.

| Need | Source of truth |
|---|---|
| **Where the project stands now** (read first in a new session) | `PROJECT_STATUS.md` (repository root) |
| Current systems, folders, hosts, scenes, data (system map) | `Documentation/Technical/ARCHITECTURE.md` §1 |
| Project overview, scope | `Documentation/Project/PROJECT_BRIEF.md` |
| Task list, original owners, dependencies, readiness | `Documentation/Planning/Prototype1/TASK_INDEX.md` |
| Full task definitions (verbatim from the handoff) + clarification notes | `Documentation/Planning/Prototype1/TASK_REFERENCE.md` (original: `Documentation/Source/Prototype1_Notion_Handoff.docx`) |
| Execution order, phases, milestones | `Documentation/Planning/Prototype1/EXECUTION_ROADMAP.md` |
| Decisions (confirmed, provisional, baselines for testing) | `Documentation/Design/DECISION_LOG.md` (contents table by DL range) |
| Unresolved questions and open source conflicts (only unresolved ones) | `Documentation/Design/OPEN_QUESTIONS.md` |
| Approved dialogue text, flags, design rules, QA test IDs | `Documentation/Source/GDD - Ngày 1.docx` (subject to DECISION_LOG) |
| Carriage layout reference (Rev B, baseline only) | `Documentation/Source/CarriageLayouts/index.html` |
| Architecture rules (scenes, folders, composition, data, UI, input) | `Documentation/Technical/ARCHITECTURE.md` §2 |
| Contracts between systems (P1-06) | `Documentation/Technical/SHARED_INTERFACES.md` (contents line at the top; read only the § you need) |
| **History** (not read by default): task-by-task implementation records, resolved questions and conflicts | `Documentation/Archive/ARCHITECTURE_HISTORY.md` (old "ARCHITECTURE §1.x" references), `Documentation/Archive/OPEN_QUESTIONS_RESOLVED.md` |
| Live task status | Notion (external, the team's tracker); mirrored for Claude sessions in `TASK_INDEX.md` and `PROJECT_STATUS.md` |

Workflow: begin a task with `/start-task P1-xx`, end it with `/finish-task P1-xx` (`.claude/skills/`); see
[Task workflow and context budget](#task-workflow-and-context-budget).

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
  Claude Code cannot launch the Unity Editor on its own, but it can inspect and control an **already-running** Editor
  through the official Unity MCP connection when that connection is available and verified
  (see [Unity Editor control through Unity MCP](#unity-editor-control-through-unity-mcp)). Never claim an Editor or
  Play Mode check passed unless it was actually run and its result was reported by the tool or the user.

## Development workflow

- Reuse existing architecture and systems before creating new abstractions. Follow `ARCHITECTURE.md` and the frozen
  contracts in `SHARED_INTERFACES.md`; do not change established interfaces or major architecture without the user's approval.
- Inspect only the files relevant to the task (start from `PROJECT_STATUS.md` and the task's documents).
- Prefer cohesive, integrated gameplay milestones over many tiny disconnected pieces.
- If an important design decision is missing, recommend the option most compatible with the existing architecture and explain it
  simply. Small, reversible choices needed to finish a task may be implemented as PROPOSED (configurable, recorded in
  OPEN_QUESTIONS); major or irreversible ones still need the user's answer first (see "Documentation and information rules").

**Task execution, in order:**
1. Inspect the current state (`git status`, branch, HEAD, relevant diffs) and the relevant documentation.
2. Identify the smallest set of relevant files.
3. Implement using existing systems.
4. Run targeted tests while implementing.
5. Run the full relevant regression suite once before finishing.
6. Remove or restore temporary test/debug values and scripts.
7. Update the documents the [update rules](#progress-tracking) require, without waiting to be asked.
8. Report concisely: summary, test results, remaining issues, items needing approval, Git state.

<a id="task-workflow-and-context-budget"></a>
## Task workflow and context budget

Every model call re-sends the whole conversation, so a long session makes every later step expensive. Keep context small.

1. **One independent task or milestone per session.** After a task is finished (and ideally committed), the user runs `/clear`
   before the next one. Small follow-ups (PR text, one doc fix, a new feedback round) also start fresh with the task ID.
   Never ask for `/clear` in the middle of an unfinished task. If an unrelated finished task is still in context, suggest `/clear`.
2. **Read in this order:** `PROJECT_STATUS.md` → the task's TASK_REFERENCE section and TASK_INDEX row → only the ARCHITECTURE,
   SHARED_INTERFACES, DECISION_LOG and OPEN_QUESTIONS **sections** the task needs (grep the task ID / system name first)
   → only the code files involved. Don't read `Documentation/Archive/` unless history is explicitly needed.
3. **Don't re-read** a document or file already in the current context; re-read only a part that changed.
4. **One decision round:** collect every design or architecture question in the start plan, with options and a labeled
   recommendation. The user answers once; then implement without further approval rounds unless something new and major appears.
5. **One cohesive task or milestone at a time**; do not start the next task in the same session.
6. **Tests:** targeted tests while implementing, the full relevant suite once at the end ([Efficient testing](#efficient-testing)).
7. **Unity MCP economy:** verify the connection once per session, not before every call
   ([rule](#unity-editor-control-through-unity-mcp)). Prefer EditMode and PlayMode tests (reusable test code) over long
   chains of ad-hoc `script_eval` calls. Read only test summaries and failure messages, never the full result list (the full
   EditMode result is ~100 KB): run tests through the `unity command test …` CLI and filter its JSON. Read the Console with
   `since`/`tail` and a level filter. Take a screenshot only when the question is visual, and don't poll Editor status in loops.
   For a long scripted Play Mode verification that a test cannot cover, consider a subagent so screenshots and logs stay out of
   the main context.
8. **Concise output:** short progress notes; no file dumps, full diffs or test logs in replies (counts and relevant failures only).
9. **Docs:** update only what the [update rules](#progress-tracking) require.
10. **Handoff at completion** (default under ~200 words): Done (≤ 5 bullets) · Tests (name + passed/failed) · Needs the user ·
    Git (branch, changed-file count, nothing staged) · Next recommended task.

## Efficient testing

1. While implementing, run only the targeted tests of the changed system (Test Runner filter by fixture or name).
2. After the integrated task is complete, run the full relevant regression suite **once** (normally the whole EditMode suite).
3. Verify real Unity gameplay behaviour (scenes, input, UI, camera, movement) with the **PlayMode tests** (DL-500,
   `Assets/_Project/Tests/PlayMode/`; how to run: ARCHITECTURE §1 "Tests"). New checks become new tests there, not one-off scripted
   MCP runs; use ad-hoc `script_eval` or screenshots only for what a test cannot check. Visual and feel checks are the user's playthrough.
4. Do not rerun unchanged tests without a specific reason.
5. If a test fails, investigate and fix the cause before rerunning the relevant tests. Never weaken a test to make it pass
   unless the rule it checks has changed by a decision, and say so.
6. Never claim Play Mode coverage when only EditMode tests ran.
7. Report skipped tests and limitations honestly.

<a id="progress-tracking"></a>
## Progress tracking

Project context must survive `/clear`, `/compact` and new sessions. Use the existing documents; do not create duplicates.

**Update rules: update a document only when its trigger happens.** Not every task touches every document.

| Document | Responsibility | Update when |
|---|---|---|
| `PROJECT_STATUS.md` (root) | Concise snapshot: branch and HEAD, current work and its status, modified systems, latest test results, unresolved issues, the exact next recommended task. Replace outdated content; do not append a history | At meaningful milestones and at task completion |
| `TASK_INDEX.md` | Status of each P1 task, dependencies, pending work | A task's status, dependencies or scope changes |
| `DECISION_LOG.md` | Decisions actually made (CONFIRMED / PROVISIONAL / BASELINE FOR TESTING) and their rationale | A meaningful design or technical decision is made |
| `OPEN_QUESTIONS.md` | Unresolved decisions and PROPOSED items that need the user's approval | A question is created, answered (move the entry to `Archive/OPEN_QUESTIONS_RESOLVED.md`) or changed |
| `ARCHITECTURE.md` | Current system map (§1) and architecture rules (§2) | The actual architecture changes (new system, host, folder, scene role, dependency). No per-task implementation records |
| `SHARED_INTERFACES.md` | Frozen contracts | An approved contract change (with a change-log row) |

- Write each fact **once**, in the document that owns it, and link to it elsewhere. File lists, test counts and verification
  runs belong in PROJECT_STATUS (current) and in commit/PR descriptions, not in ARCHITECTURE or DECISION_LOG.
- Record only durable, useful information; never copy conversations or test logs.
- Always distinguish: **Implemented and tested** · **Implemented, not fully tested** (say what is missing, e.g. the user's playthrough)
  · **Proposed, not approved** · **Not implemented**. Never mark anything complete on assumptions.

## Communication

- Keep reports concise (routine final report under ~200 words, format in
  [Task workflow and context budget](#task-workflow-and-context-budget) item 10); do not repeat architecture descriptions,
  requirements already documented, or test logs. Give more detail only when the user asks or a significant risk needs it.
- Explain important technical decisions in beginner-friendly language.
- Clearly list everything that needs the user's approval.
- For manual testing, give the exact Unity scene path and short, practical steps.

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

## Git workflow and safety

- Work only on the currently checked-out branch. Do not switch branches unless asked.
- Before editing, inspect `git status`, the branch, HEAD and the relevant diffs. Preserve all existing uncommitted changes.
- **Never stage, commit, push, merge, rebase, switch or publish a branch, or create a Pull Request without explicit
  authorization.** The user commits manually through GitHub Desktop.
- Do not leave temporary test scripts, debug tools or temporary values in the project unless explicitly requested; restore
  temporary test/debug settings (e.g. Editor auto-tick, Play Mode) before declaring a task complete. Scratch files belong
  outside the repository.
- Before staging, run `git status` and confirm only intended files are included. Generated folders must never appear.
- Never use destructive commands (`git reset --hard`, `git clean`, `git push --force`, `git checkout -- <path>`)
  without explicit approval.
- Do not overwrite or discard other people's uncommitted changes.
- Line endings are normalized to LF by `.gitattributes`. Git LFS and Unity Smart Merge are intentionally **not** configured.
