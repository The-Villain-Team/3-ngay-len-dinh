---
name: finish-task
description: Finish and verify a Prototype 1 task (P1-01 … P1-52). Reviews all changed files, checks them against the task's acceptance criteria, runs the checks that are actually available, lists what still needs Unity Editor or play testing, looks for leftover debug code, updates docs, and reports. Never commits or pushes. Use when the user says "finish task P1-xx", "/finish-task P1-xx", or asks to wrap up or verify a task.
argument-hint: "P1-xx"
---

# Finish a Prototype 1 task

Task: `$ARGUMENTS` (if missing, infer it from the conversation and confirm with the user)

## 1. Review the changes
- This review is read-only: Unity can stay open. Ask the user to **File → Save Project** first so Editor changes are
  on disk (CLAUDE.md § "Unity Editor: open or closed?").
- Run `git status` and `git diff` (plus `git diff --stat`). Check untracked files too.
- List every changed or new file. Flag anything unrelated to the task, generated folders (`Library/`, `Temp/`,
  `Logs/`, `UserSettings/`, `*.csproj`, `*.sln*`), assets missing their `.meta`, or `.meta` files without an asset.
- Flag any change to `Game/ProjectSettings/`, `Game/Packages/`, input actions, or Build Settings. These need
  explicit user approval. Confirm it was given.

## 2. Check acceptance criteria
- Re-read the task in `Documentation/Planning/Prototype1/TASK_REFERENCE.md`.
- For **each** acceptance criterion and deliverable, mark one of:
  - **Met (verified):** say how (test name, code reference, user-reported result).
  - **Implemented, not yet verified:** needs Unity or play testing. Say exactly what to check.
  - **Not met / partial:** say what is missing.
- Never mark a criterion verified based only on code you wrote.

## 3. Run the available checks
- Only claim results from checks that actually ran in this session. Possible checks:
  - VS Code diagnostics for the changed C# files (if the IDE tool is available).
  - EditMode tests: the user runs them in Unity Test Runner, or Claude runs Unity batch mode **only** if the user
    approved it and the Editor is closed (see OPEN_QUESTIONS TA-09).
  - Data validation (e.g. dialogue JSON loader checks) if a runnable validator exists.
- If nothing could be run, say so plainly: "Not compiled/tested in this session."

## 4. List the Unity Editor and manual steps still needed
- Inspector wiring, prefab or scene changes, asset creation, Play Mode checks, build checks. For each, give the
  scene/GameObject/component/field and the expected observable result.

## 5. Clean-up check
- Search the diff for temporary debug values, hard-coded test numbers, `Debug.Log` spam, commented-out experiments,
  TODO hacks, test-only scene objects, and scratch/handoff scripts.
- Confirm tunable values come from the shared config (DL-122) and PROPOSED/TBD values are not hard-coded as final.
- Confirm that temporary test values were restored.

## 6. Update the documentation (only what changed)
- `SHARED_INTERFACES.md`: if a contract changed, add a change-log row (the change must have been approved).
- `ARCHITECTURE.md`: move items from "Proposed" to "Verified current state" only when they now exist.
- `DECISION_LOG.md` / `OPEN_QUESTIONS.md`: record decisions the user made during the task.
- `TASK_INDEX.md`: update the readiness notes of downstream tasks if a blocker was removed. Do **not** record
  completion status there; Notion is the tracker.

## 7. Report
- Files changed (grouped: code / tests / data / docs / Unity assets).
- Acceptance-criteria table from step 2.
- Checks run and their real results, plus checks not run.
- Remaining Unity Editor or manual verification.
- Risks, known issues, follow-ups, and the next task suggested by EXECUTION_ROADMAP.md.
- Suggested commit message (for the user to use in GitHub Desktop).

## 8. Stop
**Never commit, push, merge, rebase or open a PR without explicit approval.** Ask the user to update the task status in Notion.
