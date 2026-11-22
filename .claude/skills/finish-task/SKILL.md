---
name: finish-task
description: Finish and verify a Prototype 1 task (P1-01 … P1-52) or work package. Reviews the task's changes, checks the acceptance criteria, runs one final regression, cleans up debug code, updates only the documents the update rules require, and gives a short handoff. Never commits or pushes. Use when the user says "finish task P1-xx", "/finish-task P1-xx", or asks to wrap up or verify a task.
argument-hint: "P1-xx"
---

# Finish a Prototype 1 task

Task: `$ARGUMENTS` (if missing, infer it from the conversation and confirm with the user)

Use what is already in the current context; do not re-read documents or files you already have.

## 1. Review the changes
- Ask the user to **File → Save Project** if Editor changes were made (Unity can stay open).
- `git status --short` and `git diff --stat`; read diffs only for the task's files, not the whole working tree.
- Flag: files unrelated to the task, generated folders (`Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.sln*`),
  assets without `.meta` (or the reverse), and any change to `Game/ProjectSettings/`, `Game/Packages/`, input actions or Build
  Settings (needs explicit approval; confirm it was given).

## 2. Acceptance criteria
- Use the TASK_REFERENCE section already read at the start (re-read only if it is no longer in context).
- For each criterion: **Met (verified, how)** · **Implemented, not verified (what to check)** · **Not met**.
  Never mark a criterion verified from code alone.

## 3. Final checks (once)
- Run the full relevant regression **once** (normally the whole EditMode suite through Unity MCP, if the connection is verified).
  Targeted tests already ran during implementation; do not repeat them.
- Play Mode: only if the task changed scene, input, UI, camera or movement behaviour and it was not already verified after the last
  relevant change. Screenshots only when the question is visual.
- Report only checks that actually ran. If nothing ran, say "Not compiled/tested in this session."

## 4. Clean-up
- Remove temporary debug values, `Debug.Log` spam, scratch scripts and test-only scene objects; restore temporary Editor/test settings.
- Tunable values come from the shared config; PROPOSED/TBD values are not hard-coded as final.

## 5. Documentation (only what changed; `Documentation/Technical/CLAUDE_WORKFLOW.md` § Progress tracking)
- `PROJECT_STATUS.md`: always, replace the snapshot (state, tests, open issues, next task).
- `TASK_INDEX.md`: only if a task's status, dependencies or scope changed.
- `DECISION_LOG.md`: only for decisions the user actually made. `OPEN_QUESTIONS.md`: only if a question was created, answered
  (move it to the archive) or changed.
- `ARCHITECTURE.md`: only if the architecture changed (new system, host, folder, scene role or dependency): update §1, no task diary.
- `SHARED_INTERFACES.md`: only if an approved contract changed (with a change-log row).
- Write each fact once, in its owning document; link instead of copying.

## 6. Handoff (short; default under ~200 words)
1. **Done:** up to 5 bullets.
2. **Tests:** suite name and passed/failed counts; only relevant failures.
3. **Needs the user:** decisions, Unity Editor or play-test steps (scene path + short steps).
4. **Git:** branch, number of changed files, nothing staged. Suggested commit message.
5. **Next:** the recommended next task, and "use `/clear` before starting it".

Never commit, push, merge, rebase or open a PR without explicit approval. Remind the user to update Notion.
