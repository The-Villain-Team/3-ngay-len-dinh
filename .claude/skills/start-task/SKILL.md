---
name: start-task
description: Start work on a Prototype 1 task (P1-01 … P1-52) or a work package. Reads PROJECT_STATUS and only the task's own sections, checks prerequisites, open questions and Git state, and presents one plan with all decisions needed. Makes no substantial change until the user approves. Use when the user says "start task P1-xx", "/start-task P1-xx", or asks to begin a numbered Prototype 1 task.
argument-hint: "P1-xx"
---

# Start a Prototype 1 task

Task requested: `$ARGUMENTS`

Steps 1–5 are read-only. Read **targeted sections**, not whole documents (`Documentation/Technical/CLAUDE_WORKFLOW.md` § Context budget).
Do not re-read anything already in the current context. Never read `Documentation/Archive/` unless history is explicitly needed.

## 1. Orient
- If no valid ID (`P1-01` … `P1-52`) or work package was given, ask the user and stop.
- Read `PROJECT_STATUS.md` (root). If the conversation already contains an unrelated finished task, suggest `/clear` first.
- Read the task's section in `Documentation/Planning/Prototype1/TASK_REFERENCE.md` (anchor `#p1-xx`, all of it, including added notes)
  and its row in `TASK_INDEX.md`. Open `EXECUTION_ROADMAP.md` only if the task is in a dependency cycle or the order is unclear.

## 2. Prerequisites and decisions
- For each dependency, use PROJECT_STATUS and the TASK_INDEX row; check code only where they are unclear.
- Grep `Documentation/Design/OPEN_QUESTIONS.md` for the task ID (it lists only unresolved questions) and
  `DECISION_LOG.md` for the task ID. Read only the matching entries.
- **A blocking unresolved question stops implementation:** present options and a labeled recommendation; do not pick the answer.
- PROPOSED/TBD values stay PROPOSED/TBD and go into config, never hard-coded as final.

## 3. Architecture and contracts
- Use the ARCHITECTURE.md §1 "Systems map" to find the systems involved, their folders and SHARED_INTERFACES sections.
- Read only those SHARED_INTERFACES sections (see its Contents line). A change to a frozen contract needs user approval.

## 4. Git state
- `git status --short | wc -l`, `git branch --show-current`, and the short status of the paths the task touches.
  Report unrelated uncommitted work briefly; never discard it. Do not switch branches.

## 5. Inspect the code
- Open only the scripts, data and tests the task touches. Prefer `grep`/targeted reads over whole folders.

## 6. Present one plan (concise)
- **Task and "done":** the acceptance criteria as a short list.
- **Prerequisites:** satisfied / missing / stubbed.
- **Decisions needed:** every open design or architecture question in **one** list, each with options and a labeled recommendation.
  Small reversible choices: propose them as PROPOSED (configurable) instead of asking.
- **Plan:** files to change, tests to write, Unity Editor steps (via Unity MCP or by the user), what the user should play-test.
  Mark steps that need Unity closed and batch them (CLAUDE.md § Unity essentials).
- **Docs to update:** only those the update rules require (CLAUDE_WORKFLOW.md § Progress tracking).

## 7. Wait
Stop until the user approves or answers. Never commit, push, merge or rebase.
