# CLAUDE.md

Guidance for Claude Code (and human contributors) working in this repository. Full procedures (documentation rules, task
execution, context budget, testing, progress tracking): `Documentation/Technical/CLAUDE_WORKFLOW.md`. Read its sections when
starting/finishing a task or updating project documents.

## Project

- **"3 Ngày lên đỉnh"** (DL-012), a 2D narrative game for Windows PC. Source documents call it **"CÔNG QUẢ EXPRESS"**; keep their
  content and filenames unchanged. Small student team; GitHub Desktop; VS Code.
- **The user is currently the sole developer and decision-maker** for all 52 Prototype 1 tasks (Member A/B ownership in the handoff
  is source information only). **The user is a beginner with Unity and Git:** keep explanations simple, give practical test steps.
- Do not invent gameplay details that are not in the repo or stated by the user. Source documents in `Documentation/Source/` are never edited.

## Where things are

Read `PROJECT_STATUS.md` first, then only the **sections** you need (the big files are 80–150 KB; use their contents tables).

| Need | Source of truth |
|---|---|
| Where the project stands now | `PROJECT_STATUS.md` |
| System map (§1), architecture rules (§2) | `Documentation/Technical/ARCHITECTURE.md` |
| How to change a system (APIs, hooks, gotchas, test/tool commands); read before opening code | `Documentation/Technical/DEV_NOTES.md` |
| Contracts between systems | `Documentation/Technical/SHARED_INTERFACES.md` (read only the § you need) |
| Unity/repo workflow details, MCP setup | `Documentation/Technical/UNITY_WORKFLOW.md` |
| Tasks: index / verbatim definitions / order | `Documentation/Planning/Prototype1/TASK_INDEX.md`, `TASK_REFERENCE.md`, `EXECUTION_ROADMAP.md` |
| Decisions / unresolved questions | `Documentation/Design/DECISION_LOG.md`, `OPEN_QUESTIONS.md` |
| GDD (dialogue, flags, QA IDs), Rev B layouts | `Documentation/Source/` (subject to DECISION_LOG) |
| Frontend (art, UI, fonts, animation, lighting): folders, naming, pipeline | `Documentation/Design/FRONTEND_GUIDE.md` + skills `.claude/skills/fe-*` (read `fe-common` first) |
| Project overview | `Documentation/Project/PROJECT_BRIEF.md` |
| History (not read by default) | `Documentation/Archive/` |

Workflow: `/start-task P1-xx` … `/finish-task P1-xx` (`.claude/skills/`). One task per session; `/clear` between tasks.

## Binding rules

- **Labels:** CONFIRMED · PROVISIONAL · BASELINE FOR TESTING · PROPOSED · TBD · INFERRED. Never upgrade a label silently.
  Priority for Prototype 1: user decision > handoff > GDD > Rev B.
- **Ask before any design or architecture decision** (gameplay, story content, contracts, scene/code structure, packages,
  project settings), with options and a labeled recommendation. Small reversible choices may ship as PROPOSED (configurable,
  recorded in OPEN_QUESTIONS). Don't change frozen contracts (`SHARED_INTERFACES.md`) or major architecture without approval.
- **Reuse existing systems** before adding abstractions. Inspect only relevant files; batch reads; don't re-read what is in context.
- **Tests:** targeted tests while implementing, the full relevant suite once at the end; never weaken a test without a decision;
  never claim Play Mode or Editor checks that did not actually run.
- **Docs:** update only the documents whose trigger happened (table in CLAUDE_WORKFLOW § Progress tracking); each fact once;
  `PROJECT_STATUS.md` is a short snapshot, not a history. Don't edit verbatim text in `TASK_REFERENCE.md` (add marked notes).
- **Reports:** concise (under ~200 words): Done · Tests · Needs the user · Git · Next. Exact scene path + short steps for manual tests.

## Unity essentials

- **Editor `6000.6.9f1`**, URP 2D Renderer, **New Input System only** (no `UnityEngine.Input`), Force Text, visible meta files,
  Domain Reload and Scene Reload enabled (don't change). Unity project root: `Game/`; team content in `Game/Assets/_Project/`.
- Always commit `.meta` with its asset; never hand-delete/regenerate a `.meta`; move/rename/delete assets only in the Editor; never
  edit or commit `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build(s)/`, `*.csproj`, `*.sln`, `*.slnx`.
  `ProjectSettings/` and `Packages/manifest.json` / `packages-lock.json` need team approval.
- **Unity may stay open** for reads, docs, `.cs` / JSON / `.asmdef` edits and `git status/diff/log/add/commit`.
- **Do in the Editor** (user, or Claude via Unity MCP): scenes, prefabs, ScriptableObject assets, materials, Project Settings,
  Input Actions, Play Mode, Test Runner, builds. Then **File → Save Project** and check the Git diff.
- **Unity must be fully closed** (no `Unity.exe`) before external edits of `.unity`, `.prefab`, `.asset` or `ProjectSettings/`
  files, batch-mode runs, and Git operations that rewrite Unity files (switch, pull/merge/rebase touching assets, stash, reset,
  restore). Batch such edits: close once, apply, reopen once. A leftover `Temp/UnityLockfile` without a process: report, don't delete.
- **Unity MCP:** Claude can drive an **already-running** Editor (DL-425), not launch it. Verify once per session (`unity status`:
  this repo's `Game/`, `6000.6.9f1`, ready). If unavailable, give the user manual steps; never edit serialized files while Unity is
  open. Read values back and check the Git diff. Command tips: `DEV_NOTES.md` § Tooling.

## Git workflow and safety

- Before editing: `git status`, branch, HEAD, relevant diffs. Preserve all uncommitted changes; never discard others' work.
- Work on the current branch; don't switch unless asked.
- **Never stage, commit, push, merge, rebase, switch or publish a branch, or create a PR without explicit authorization.**
  The user commits manually through GitHub Desktop.
- No temporary scripts, debug tools or values left in the project; restore temporary Editor/test settings. Scratch files go
  outside the repository. Generated folders must never be staged.
- Never use `git reset --hard`, `git clean`, `git push --force`, `git checkout -- <path>` without explicit approval.
- Line endings are LF (`.gitattributes`). Git LFS and Unity Smart Merge are intentionally **not** configured.
