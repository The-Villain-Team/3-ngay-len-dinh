---
name: start-task
description: Start work on a Prototype 1 task (P1-01 … P1-52). Reads the task definition, checks prerequisites, open questions and Git state, inspects relevant files, and presents a plan. Makes no substantial change until the user approves. Use when the user says "start task P1-xx", "/start-task P1-xx", or asks to begin a numbered Prototype 1 task.
argument-hint: "P1-xx"
---

# Start a Prototype 1 task

Task requested: `$ARGUMENTS`

Follow these steps in order. Steps 1–6 are read-only.

## 1. Identify the task
- If no valid ID (`P1-01` … `P1-52`) was given, ask the user for one and stop.
- Read the task's section in `Documentation/Planning/Prototype1/TASK_REFERENCE.md` (anchor `#p1-xx`). Read **all** of it:
  Objective, Detailed Description, Deliverables, Acceptance Criteria, Dependencies / Notes, Responsibility Boundary.
- Read its row in `Documentation/Planning/Prototype1/TASK_INDEX.md` and its place in `EXECUTION_ROADMAP.md`.

## 2. Check prerequisites
- For every task ID in "Dependencies / Notes", ask whether it is done or at least has a usable contract or stub.
  The repo cannot tell you completion status (Notion is the tracker), so check the code and docs for evidence. If
  unclear, ask the user.
- If the task is part of a dependency cycle (see the roadmap's "Dependency cycles" section), say which side you will
  build first and what stub you will use.

## 3. Check decisions
- Search `Documentation/Design/OPEN_QUESTIONS.md` for questions listing this task under **Affects**, and
  `Documentation/Design/DECISION_LOG.md` for confirmed decisions about it.
- **If a question marked "Blocks: yes" for this task is unresolved, stop and ask the user before planning
  implementation.** Offer the options and recommendation from OPEN_QUESTIONS. Do not pick an answer yourself.
- Values the source marks PROPOSED/TBD stay PROPOSED/TBD. Put them in config, never hard-code them as final.

## 4. Check contracts
- Read the relevant sections of `Documentation/Technical/SHARED_INTERFACES.md` and `ARCHITECTURE.md`.
- If the task needs a contract that is still DRAFT/not frozen, say so. Any contract change needs user approval and a
  change-log entry.

## 5. Check Git state
- Run `git status` and `git branch --show-current`. Report the branch and any modified or untracked files.
- If there are uncommitted changes unrelated to this task, point them out and ask how to proceed. Never discard them.
- Do not switch branches. If the user wants a new branch, they create it (or explicitly ask you to).

## 6. Inspect relevant files
- Look at existing scripts, scenes, prefabs and data the task touches (`Game/Assets/_Project/...`).
  Read before proposing changes. Never assume something exists.

## 7. Present the plan
Report concisely:
- **Task:** ID and name, and what "done" means (the acceptance criteria, listed).
- **Prerequisites:** satisfied / missing / stubbed.
- **Open decisions:** blocking and non-blocking, each with its question ID.
- **Plan, split by tool:**
  - *Claude Code:* files to create or modify (paths), tests to write.
  - *Unity Editor (user):* exact manual steps (scene, GameObject, component, Inspector field, asset).
  - *Manual testing (user):* what to play and what to observe.
  - *Unity open/closed:* for each step, say whether Unity can stay open, following CLAUDE.md
    § "Unity Editor: open or closed?". Most steps (reading, docs, C#, `.asmdef`) need no restart. Group every
    external edit that needs Unity closed (ProjectSettings, scenes, prefabs, `.asset`) into **one** batch, so the
    user closes and reopens Unity only once.
- **Risks:** shared files, ProjectSettings/package changes (these need explicit approval), scene/prefab edits.

## 8. Wait
Stop and wait for the user's approval or changes. Do not create or edit project files before approval, except
trivial read-only checks. Never commit, push, merge or rebase.
