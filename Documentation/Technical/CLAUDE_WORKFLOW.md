# Claude workflow details

> Moved out of `CLAUDE.md` (2026-11-22) to keep the always-loaded file small. `CLAUDE.md` keeps the binding one-line rules;
> this file holds the full procedures. Read the section you need: when starting a task (`/start-task`), when finishing one
> (`/finish-task`), or before updating project documents.

Contents: [Documentation rules](#documentation-rules) · [Task execution](#task-execution) ·
[Context budget](#context-budget) · [Efficient testing](#efficient-testing) · [Progress tracking](#progress-tracking) ·
[Communication](#communication)

<a id="documentation-rules"></a>
## Documentation and information rules

- Label information as **CONFIRMED** (stated in a source or decided by the user), **PROVISIONAL** (approved direction,
  open to review, not frozen), **BASELINE FOR TESTING** (approved starting value, expected to change, keep configurable),
  **PROPOSED** (suggested, not approved), **TBD** (missing/unresolved) or **INFERRED** (derived, not explicitly confirmed).
  Never upgrade a label silently.
- Only decisions actually made (CONFIRMED / PROVISIONAL / BASELINE FOR TESTING) go into `DECISION_LOG.md`. Conflicts between
  sources are recorded in `OPEN_QUESTIONS.md`, and the user decides. For Prototype 1: user decision > handoff > GDD > Rev B.
- Do not edit the verbatim text in `TASK_REFERENCE.md`; add clearly marked `[Added note – STATUS, date]` blocks instead.
- **Ask the user before any design or architecture decision** (gameplay rules, story content, contracts, scene/code structure,
  packages, project settings). Present options and a labeled recommendation. Small, reversible choices needed to finish a task
  may be implemented as PROPOSED (configurable, recorded in OPEN_QUESTIONS); major or irreversible ones need the user's answer first.
- Clearly mark work that needs the **Unity Editor** (scenes, prefabs, Inspector, assets, settings, Play Mode, builds).
  Never claim an Editor or Play Mode check passed unless it was actually run and its result was reported by the tool or the user.

<a id="task-execution"></a>
## Task execution, in order

1. Inspect the current state (`git status`, branch, HEAD, relevant diffs) and the relevant documentation.
2. Identify the smallest set of relevant files.
3. Implement using existing systems (follow `ARCHITECTURE.md` and the frozen contracts in `SHARED_INTERFACES.md`).
4. Run targeted tests while implementing.
5. Run the full relevant regression suite once before finishing.
6. Remove or restore temporary test/debug values and scripts.
7. Update the documents the [update rules](#progress-tracking) require, without waiting to be asked.
8. Report concisely: summary, test results, remaining issues, items needing approval, Git state.

<a id="context-budget"></a>
## Context budget

Every model call re-sends the whole conversation, so a long session makes every later step expensive.

1. **One independent task or milestone per session.** After a task is finished (and ideally committed), the user runs `/clear`
   before the next one. Small follow-ups (PR text, one doc fix, a new feedback round) also start fresh with the task ID.
   Never ask for `/clear` in the middle of an unfinished task. If an unrelated finished task is still in context, suggest `/clear`.
2. **Read in this order:** `PROJECT_STATUS.md` → the task's TASK_REFERENCE section and TASK_INDEX row → only the ARCHITECTURE,
   SHARED_INTERFACES, DECISION_LOG and OPEN_QUESTIONS **sections** the task needs (grep the task ID / system name first)
   → the `DEV_NOTES.md` blocks of the systems involved → only the code files still needed. Don't read `Documentation/Archive/`
   unless history is explicitly needed.
3. **Batch reads:** combine several greps / section reads in one tool call; don't read a file in many small slices.
4. **Don't re-read** a document or file already in the current context; re-read only a part that changed.
5. **One decision round:** collect every design or architecture question in the start plan, with options and a labeled
   recommendation. The user answers once; then implement without further approval rounds unless something new and major appears.
6. **Before a full test run:** grep the tests for hard-coded values you changed (counts, texts, IDs) and fix them first; validate
   edited data (JSON parses, node IDs unique) in the same script that writes it.
7. **Unity MCP economy:** verify the connection once per session. Prefer EditMode and PlayMode tests over long chains of ad-hoc
   `script_eval` calls. Read only test summaries and failure messages (run tests through the `unity command test …` CLI and filter
   the output). Read the Console with `since`/`tail` and a level filter. Screenshot only when the question is visual; don't poll
   Editor status in loops. For a long scripted Play Mode verification, consider a subagent.
8. **Concise output:** short progress notes; no file dumps, full diffs or test logs in replies.
9. **Handoff at completion** (default under ~200 words): Done (≤ 5 bullets) · Tests (name + passed/failed) · Needs the user ·
   Git (branch, changed-file count, nothing staged) · Next recommended task.

<a id="efficient-testing"></a>
## Efficient testing

1. While implementing, run only the targeted tests of the changed system (filter by fixture or name).
2. After the integrated task is complete, run the full relevant regression suite **once** (normally the whole EditMode suite).
3. Verify real Unity gameplay behaviour (scenes, input, UI, camera, movement) with the **PlayMode tests** (DL-500,
   `Assets/_Project/Tests/PlayMode/`). New checks become new tests there, not one-off scripted MCP runs; use ad-hoc `script_eval`
   or screenshots only for what a test cannot check. Visual and feel checks are the user's playthrough.
4. Do not rerun unchanged tests without a specific reason.
5. If a test fails, investigate and fix the cause before rerunning. Never weaken a test to make it pass unless the rule it checks
   has changed by a decision, and say so.
6. Never claim Play Mode coverage when only EditMode tests ran. Report skipped tests and limitations honestly.

<a id="progress-tracking"></a>
## Progress tracking

Project context must survive `/clear`, `/compact` and new sessions. Use the existing documents; do not create duplicates.
**Update a document only when its trigger happens.**

| Document | Responsibility | Update when |
|---|---|---|
| `PROJECT_STATUS.md` (root) | Concise snapshot (target ≤ 4 KB): branch and HEAD, current work and its status, latest test results, unresolved issues, the exact next recommended task. Replace outdated content; **no history** (no "earlier results", no finished-work diaries) | At meaningful milestones and at task completion |
| `TASK_INDEX.md` | Status of each P1 task, dependencies, pending work | A task's status, dependencies or scope changes |
| `DECISION_LOG.md` | Decisions actually made and their rationale | A meaningful design or technical decision is made |
| `OPEN_QUESTIONS.md` | Unresolved decisions and PROPOSED items that need the user's approval | A question is created, answered (move the entry to `Archive/OPEN_QUESTIONS_RESOLVED.md`) or changed |
| `ARCHITECTURE.md` | Current system map (§1) and architecture rules (§2) | The actual architecture changes. No per-task implementation records |
| `SHARED_INTERFACES.md` | Frozen contracts | An approved contract change (with a change-log row) |
| `DEV_NOTES.md` | How to change each system (APIs, hooks, gotchas, tool commands) | A system's public API, hooks or gotchas change, or a new tool lesson is learned |

- Write each fact **once**, in the document that owns it, and link to it elsewhere. File lists, test counts and verification
  runs belong in PROJECT_STATUS (current) and in commit/PR descriptions, not in ARCHITECTURE or DECISION_LOG.
- Record only durable, useful information; never copy conversations or test logs.
- Always distinguish: **Implemented and tested** · **Implemented, not fully tested** (say what is missing) · **Proposed, not
  approved** · **Not implemented**. Never mark anything complete on assumptions.

<a id="communication"></a>
## Communication

- Keep reports concise (routine final report under ~200 words); do not repeat documented architecture, requirements or test logs.
- Explain important technical decisions in beginner-friendly language; clearly list everything that needs the user's approval.
- For manual testing, give the exact Unity scene path and short, practical steps.
