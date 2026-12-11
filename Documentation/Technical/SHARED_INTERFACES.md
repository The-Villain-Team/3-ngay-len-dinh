# Shared Interfaces (P1-06)

> **Contents** (find the § for a system, then read only that section): [P1-06 scope](#p1-06-scope-confirmed-from-the-handoff) · [Identifier conventions](#identifier-conventions-proposed--approved-in-v1-dl-433) · [Source-of-truth table](#source-of-truth-table-confirmed-rules) · [§1 Seat ownership, occupancy and Player stand/sit](#1-seat-ownership-occupancy-and-player-standsit) · [§2 Game state and InputLock](#2-game-state-and-inputlock) · [§3 Mode-change reactions](#3-mode-change-reactions) · [§4 Interaction](#4-interaction-player--interaction--handlers) · [§5 Dialogue data and runner communication](#5-dialogue-data-and-runner-communication) · [§6 Conditions, effects and commands](#6-conditions-effects-and-commands) · [§7 StoryState and flags](#7-storystate-and-flags) · [§8 Merit award IDs](#8-merit-award-ids) · [§9 Timer, Journey, Ending and Day End events](#9-timer-journey-ending-and-day-end-events) · [§10 Investigate ↔ Camera and other dependent contracts](#10-investigate--camera-and-other-dependent-contracts) · [§11 UI presentation](#11-ui-presentation-v13-approved-and-frozen-dl-453) · [§12 Báo package contracts](#12-báo-package-contracts-v14) · [Change log](#change-log)

> **Document status: v1.4, FROZEN (approved by the user, 2026-11-21, [DL-480](../Design/DECISION_LOG.md)).** v1.4 (§12) is an additive
> extension of **v1.3**, which stays the previous frozen baseline. The v1.3 status as written on 2026-11-20 follows unchanged:
> **v1.3, FROZEN (approved by the user, 2026-11-20, [DL-453](../Design/DECISION_LOG.md)).** v1.3 is an additive
> extension of **v1.2** (frozen 2026-11-20, [DL-450](../Design/DECISION_LOG.md); P1-24, merged into `main` via PR #8), which stays the
> previous frozen baseline. Earlier baselines: **v1.1** (DL-442; P1-26 / P1-27, PR #7) and **v1** (DL-433; P1-06 / P1-07, PR #6).
> Deliverable of [P1-06](../Planning/Prototype1/TASK_REFERENCE.md#p1-06) (original owner: Member B). The v1.3 additions come from the
> Dialogue & UI work package (branch `feature/p1-21-22-23-25-dialogue-system`, not yet committed or merged).
> *(Status note 2026-11-21, documentation only: that branch was merged into `main` via PR #9 (`835ed64`, merge `7a50210`); the train slice,
> which implements v1.3 without changing it, via PR #10 (`4e32de2`, merge `d8413ee`).)*
> - **v1.4 (approved and FROZEN, 2026-11-21, DL-480):** §12 adds the Báo package contracts (DL-468, DL-470): `INpcMover`,
>   `IInvestigateSession`, `SpotState`, `SpotResult`, `EventRunState`, plus usage rules on existing contracts (command queue, command IDs
>   DL-481, safety and recovery DL-479 / DL-484, Branch A outcome timing DL-483). **No v1 – v1.3 member, rule or label changed.** The C#
>   files are written in Phase 2 (none exists yet). *(Was a draft proposal earlier the same day: r1, then r2.)*
>   *(Status note 2026-11-21, documentation only: Phase 2 wrote `NPC/INpcMover.cs` (P1-29) and `Systems/EventRunState.cs` (P1-28) with
>   the frozen text, on the branch, not committed; `SpotState`, `SpotResult`, `IInvestigateSession` are written by P1-30 in Phase 3.
>   Implementation record: [ARCHITECTURE_HISTORY §1.11](../Archive/ARCHITECTURE_HISTORY.md#111-báo-package-phase-2-implementation-record-p1-29-p1-28).)*
>   *(Status note 2026-11-21, later, documentation only: Phase 2 was merged via PR #11. Phase 3 (P1-30) wrote `Interaction/SpotState.cs`,
>   `SpotResult.cs` and `IInvestigateSession.cs` with the frozen text (implemented by `InvestigateSession`), on branch
>   `feature/p1-30-investigate-logic`, not committed. All five v1.4 types now exist as C# files. Record:
>   [ARCHITECTURE_HISTORY §1.12](../Archive/ARCHITECTURE_HISTORY.md#112-báo-package-phase-3-implementation-record-p1-30).)*
> - **CONFIRMED** = a responsibility rule, data item or event name stated in a source, or decided by the user (DECISION_LOG).
> - **PROVISIONAL** = the user-approved technical direction: GameState owns modes (DL-301); C# events with Inspector wiring (DL-302);
>   ScriptableObjects for configurable data (DL-303); contract code placement and namespaces (DL-440).
> - **C# signatures, types and payloads:** each section's "C# (PROPOSED)" marker records their **origin**: a technical recommendation,
>   not a source requirement. Since v1 they are **approved and frozen** (DL-433; GameState/InputLock baseline DL-434 – DL-438). They exist as
>   compiling C# files (listed per section).
> - **Labels inside the contracts are unchanged by the freeze.** What is marked INFERRED, PROPOSED or TBD below stays so, in particular:
>   Cutscene = mandatory transition (**INFERRED**), Cutscene → `InputLockReason.Transition` (**PROPOSED**, DL-435), Stamina during
>   Cutscene (**TBD**, [TA-14](../Design/OPEN_QUESTIONS.md#ta-14) item 2), EventDirector's reaction to `RejectedAlreadyRunning` (**TBD**, §5).
> - Every change after v1 needs the user's approval and is recorded in the [change log](#change-log)
>   (P1-06 acceptance: "Mọi thay đổi contract sau khi thống nhất đều được trao đổi và ghi nhận"). Filling in a TBD detail is also a change.
> - **v1.1 (approved, DL-442):** condition syntax (§6) and the additive `IMeritLedger` members `TotalEarned`, `TotalLost`, `Breakdown`,
>   `HasAwarded` + `MeritEntry` (§8). No v1 member changed. Merit award ID strings approved (DL-444); values stay BASELINE FOR TESTING.
> - **v1.2 (approved, DL-450):** JSON dialogue format (DL-447), the dialogue schema and its validation rules (incl. DL-448), and the
>   read-only runtime types `DialogueDefinition`, `DialogueNode`, `DialogueChoice`, reusing the v1 `DialogueEffect` (§5). No v1.1 member
>   changed. The loader, its result/issue types, `DialogueLibrary` and the JSON mirror types are P1-24 implementation details, not
>   shared contracts.
> - **v1.3 (approved, DL-453):** shared UI presentation contracts `INotificationView` and `IThoughtView`, and the behavioural rule that
>   world picking ignores clicks over UI (§11). No v1.2 member changed; the runner and dialogue box implement the existing v1
>   `IDialogueRunner` / `IDialogueView` unchanged. `UiPointerGuard`, the views and `ToastState` are implementation details, not shared
>   contracts. Related approved behaviour: thought close (DL-455, resolves GD-08), click-anywhere advance (DL-456), all-hidden choices =
>   terminal node (DL-457), one toast at a time (DL-458).
> - Open decisions that affect these contracts: [GD-05](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05), [GD-06](../Design/OPEN_QUESTIONS.md#gd-06),
>   [GD-09](../Design/OPEN_QUESTIONS.md#gd-09), [GD-10](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10), [GD-11](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11),
>   [GD-12](../Design/OPEN_QUESTIONS.md#gd-12), [ST-01](../Design/OPEN_QUESTIONS.md#st-01), [ST-06](../Design/OPEN_QUESTIONS.md#st-06),
>   the deferred dialogue items of DL-451 (file location / catalog, thoughts after choices, tutorial text), and the remaining item of
>   [TA-14](../Design/OPEN_QUESTIONS.md#ta-14) (Stamina in Cutscene).

## P1-06 scope (CONFIRMED, from the handoff)

Interfaces between: Player ↔ Seat; Player ↔ Interaction; GameState ↔ control systems; Interaction ↔ Dialogue;
Dialogue ↔ StoryState/Merit; Dialogue ↔ EventDirector; Investigate ↔ Camera; Timer ↔ GameState.

Minimum shared data: player interaction origin / current seat; seat ID / state / occupant; interaction target;
dialogue ID / NPC context; condition / effect / command; Story Flag ID; Merit award ID; event payload.

Shared events: `ModeChanged`, `PlayerFirstSit`, `SeatChanged`, `InteractionRequested` / `InteractionRejected`,
`DialogueEnded` ("nếu cần").

### Coverage map (v1)

| Required pair | Contract (C#) | Section |
|---|---|---|
| Player ↔ Seat | `ISeatSystem`, `IPlayer.CurrentSeat`, `IPlayer.RequestStandUp`, `SeatOccupant`, `SeatChangedArgs` | §1 |
| Player ↔ Interaction | `IPlayer.InteractionOrigin`, `IPlayer.CurrentSeat`, `IInteractionRouter` | §1, §4 |
| GameState ↔ input/control systems | `IGameState`, `IInputLock`, handles, `ModeChangedArgs` | §2, §3 |
| Interaction ↔ Dialogue | `InteractionRequested` → `IDialogueRunner.StartDialogue` with `DialogueContext` | §4, §5 |
| Dialogue ↔ StoryState/Merit | `DialogueEffect`, `IConditionEvaluator`, `IStoryState`, `IMeritLedger` | §6 – §8 |
| Dialogue ↔ EventDirector | `ICommandRegistry`, `IDialogueRunner.StartDialogue` (source EventDirector), `DialogueEnded` | §5, §6 |
| Investigate ↔ Camera | `ICameraOverride` + `IGameState.EnterMode(FocusView)` | §10 |
| Timer ↔ GameState | `ITimer` + `IGameState.ModeChanged` | §3, §9 |

Events defined: `ModeChanged`, `SeatChanged`, `PlayerFirstSit` (semantics TBD, GD-09), `InteractionRequested`, `InteractionRejected`,
`DialogueEnded`, plus `FlagChanged`, `DailyMeritChanged` and `Timer.Expired`, which already have named consumers (debug view, HUD, Day End).
No `DialogueStarted` and no `LockStateChanged` event: no consumer needs them yet (consumers read `CurrentMode` / `IsLocked`).

## Identifier conventions (PROPOSED → approved in v1, DL-433)

- IDs are **ordinal, case-sensitive strings** wrapped in small serializable structs, so that a flag ID cannot be passed where an award ID
  is expected: `SeatId`, `NpcId`, `DialogueId`, `StoryFlagId`, `MeritAwardId`, `CommandId` (`Scripts/Core/Ids/`).
  `default` means "no ID" (`IsValid == false`); the constructor rejects null/empty/whitespace. They serialize in the Inspector and in ScriptableObjects.
- Formats: seat `T<car>-<seat>` such as `T1-04` (DL-109, DL-205 BASELINE). Flags use the approved names (DL-114, DL-215). Award IDs are the
  PROPOSED names in §8. NPC, dialogue and command ID strings are chosen by their owning tasks (P1-10/P1-24/P1-28).
- Constants for the approved IDs are kept in one place by the owning task, and loaders/validators catch typos (ARCHITECTURE §2.5).
- Runtime system state never references scene objects by name (P1-06 note); systems reference each other through these interfaces.

## Source-of-truth table (CONFIRMED rules)

| Data | Single owner | Others may |
|---|---|---|
| Game mode | GameState (P1-07; DL-301 PROVISIONAL) | read, enter/exit modes through handles |
| Input locks | InputLock (P1-07) | read, acquire/release their own handles |
| Seat state and occupant (**gameplay row only**, DL-201) | SeatSystem (P1-18) | request occupy/release/transfer, read |
| Player's current seat | Player holds a **reference** `CurrentSeat`, set from SeatSystem results | read |
| Player pose/state | Player (P1-13/14) | read |
| Stamina | Stamina (P1-15) | read |
| Story flags | StoryState (P1-26) | read, set via API/effects |
| Merit | MeritLedger (P1-27) | award by award ID, read totals |
| Event trigger state | EventDirector (P1-28) | – |
| Spot state, hold progress | Investigate logic (P1-30) | read (views) |
| Camera view | Camera (P1-16/17) | push/pop override through handles |
| Remaining time | Timer (P1-39) | read |
| Current station | Train Journey (P1-40) | read |
| Ending state | Ending logic (P1-36) | read |
| Day result / eligibility | Day End (P1-41) | read |

The decorative opposite seat row (DL-201) and background passenger silhouettes are scenery: they are not in any registry and not pickable.

---

## 1. Seat ownership, occupancy and Player stand/sit

- **Responsibility (CONFIRMED):** SeatSystem is the only writer of occupants. Player only signals that stand-up has completed.
  Transfer completes only after that signal. **Order: the protagonist stands first, then the NPC sits** (DL-208).
  Only the 12 gameplay seats per car are registered (DL-201). Initial state: protagonist on T1-04 (DL-206); most seats
  NPC-occupied, a few free per car (DL-207; layout TBD, GD-13).
- **Player controls (CONFIRMED, DL-202/DL-203):** W held for a configurable duration → stand up; S → sit; A/D → move, only while standing.
  **Which seat S sits on, and whether clicking a seat also sits, are TBD ([GD-10](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-10)).**
- **C# (PROPOSED):** `Train/ISeatSystem.cs`, `SeatState.cs`, `SeatOccupant.cs`, `SeatOccupantKind.cs`, `SeatRequestResult.cs`,
  `SeatChangedArgs.cs`; `Player/IPlayer.cs`.
  ```csharp
  enum SeatState { Free, OccupiedByPlayer, OccupiedByNpc, Reserved }          // states CONFIRMED (P1-18, GDD §5.5)
  readonly struct SeatOccupant { SeatOccupantKind Kind; NpcId Npc; }          // None | Player | Npc(id); no scene references
  enum SeatRequestResult { Accepted, RejectedUnknownSeat, RejectedOccupied, RejectedReserved,
                           RejectedAlreadySeated, RejectedNotOccupant }       // rejection = no state change

  interface ISeatSystem {
      event Action<SeatChangedArgs> SeatChanged;      // seat, old/new state, old/new occupant (or reservation holder)
      event Action<SeatId> PlayerFirstSit;            // once per run; whether the seated start counts: TBD (GD-09)
      bool IsRegistered(SeatId seat);
      SeatState GetState(SeatId seat);
      SeatOccupant GetOccupant(SeatId seat);
      bool TryGetAnchorPosition(SeatId seat, out Vector2 position);
      bool TryGetPlayerSeat(out SeatId seat);
      SeatRequestResult TryOccupy(SeatId seat, SeatOccupant who);
      SeatRequestResult Release(SeatId seat, SeatOccupant who);       // Free, or Reserved if a transfer is pending
      SeatRequestResult BeginTransfer(SeatId seat, SeatOccupant to);  // player must occupy the seat
      SeatRequestResult CompleteTransfer(SeatId seat, SeatOccupant to);
  }
  interface IPlayer {                                 // Player side (P1-12 – P1-14)
      SeatId? CurrentSeat { get; }                    // reference only; SeatSystem is the source of truth
      Vector2 InteractionOrigin { get; }              // Seat Anchor while seated, else player position
      void RequestStandUp();                          // for a transfer; Player then calls ISeatSystem.Release
  }
  ```
- **Transfer sequence (order CONFIRMED by DL-208; mechanism PROPOSED):** `BeginTransfer` records a pending reservation (the player still
  occupies the seat) → the orchestrator (EventDirector command, P1-28/P1-33) calls `IPlayer.RequestStandUp` → Player finishes standing and
  calls `Release` → the seat becomes `Reserved` for the NPC → NPC Mover (P1-29) arrives → `CompleteTransfer` → `OccupiedByNpc`.
  The "stand-up completed" signal is the player's `Release` call itself; no separate `NotifyStandUpCompleted` method (v0.1) is needed.
- **Unresolved:** S seat selection and click-to-sit (GD-10); the standing point after giving up the seat and what happens when the
  player is not at T1-04 (GD-11); `PlayerFirstSit` for the initial seat (GD-09). Whether `RequestStandUp` during an active dialogue waits
  for the dialogue to end: decided in P1-33 (GD-11).

## 2. Game state and InputLock

- **Source requirements (CONFIRMED, P1-07 / GDD §4.5 / DL-111 / DL-301):** one module owns the modes (Gameplay, Dialogue, FocusView,
  Cutscene/Ending, plus the transitions needed) and reason-based locks. Example reasons: Dialogue, FocusView, StandingUp, Ending; GDD §4.5
  adds "mandatory transition event" and "no new NPC click while another interaction has not finished". Several systems can lock at once
  without overriding each other; releasing one lock keeps the others. Closing an interface restores the previous mode and never leaves
  input locked permanently. `ModeChanged` lets Timer, Stamina and Player react. No Báo/Khánh content; no Story Flag decisions. Player only
  reads the lock and requests locks through the API; it never implements a second InputLock.
- **Mode model (baseline chosen by the user, 2026-11-20; approved in v1, DL-434): handle stack.**
  - `EnterMode(mode, owner)` returns a unique `GameModeHandle`. The current mode is the mode of the most recently entered active request,
    or `Gameplay` when there is none. `Gameplay` is the base and cannot be entered.
  - Exiting (or disposing) a handle restores the previous active mode. Handles may be exited **in any order**; exiting a lower request
    removes it without changing the current mode and without an event.
  - Exiting a released, null or foreign handle returns `false` and changes nothing.
  - **No transition matrix.** No source rule forbids a combination, and the two source rules that restrict actions are already covered:
    "no new NPC click during an interaction" is the router's lock check (§4), and one dialogue at a time is the runner's
    `RejectedAlreadyRunning` (§5). Entering the same mode twice is allowed (two independent requests); `ModeChanged` fires only when the
    current mode value changes.
  - Adjustments made for this game: (1) each mode request carries its own input lock (below); (2) `ExitAllOwnedBy(owner)` removes several
    requests with **one** `ModeChanged`, so consumers never see intermediate modes; (3) subscribers are isolated (an exception in one is
    logged with `Debug.LogException` and the others still run), and the state is updated before the event, so a failing consumer cannot
    leave the game in Dialogue.
- **Mode → InputLock (technical recommendation, approved in v1, DL-435; the Cutscene → `Transition` mapping stays PROPOSED):
  GameState coordinates, InputLock stores.**
  - `IInputLock` is the **only** source of truth for "is gameplay input locked"; `IGameState` is the only source of truth for the mode.
    Neither is derived from the other, and Player keeps no copy.
  - Entering a mode acquires one lock owned by that mode request, released only when the request exits:
    Dialogue → `Dialogue`, FocusView → `FocusView`, Cutscene → `Transition`, Ending → `Ending`. Feature systems do not acquire these locks
    themselves, so a mode can never be active without its lock, and no system can forget to lock. *(All four modes lock input: CONFIRMED
    by GDD §4.5 for Dialogue, Focus View, Ending and mandatory transitions; Cutscene = mandatory transition is INFERRED.)*
  - Locks without a mode are acquired directly: **StandingUp** by Player (P1-13) for the stand-up duration. They are independent of modes:
    closing a dialogue never releases a StandingUp lock and vice versa.
  - Nested modes and locks combine as a union: input is locked while any lock exists, whatever the current mode is.
  - "Gameplay input" = movement, hold-to-stand, sit and world clicks (interaction). UI input (dialogue advance, choices, buttons) is never
    blocked by `IInputLock`; the dialogue UI receives its own input (DL-112, DL-417).
- **Lifecycle and recovery rules (technical recommendation, approved in v1, DL-436 – DL-438):**
  1. **Handles, not reasons, identify locks and modes.** Every request gets a new handle with a unique `Id`, its reason/mode and its owner.
     Two locks with the same reason, or even the same owner, are independent.
  2. **Release is idempotent.** `Release` / `ExitMode` / `Dispose` may be called any number of times; only the first call has an effect.
  3. **Out-of-order release is normal** and always safe.
  4. **Foreign or invalid handles** (null, already released, issued by another instance) return `false` and change nothing.
  5. **Owners clean up after themselves.** A component releases what it holds in its end path and at the latest in `OnDisable`
     (`ReleaseAllOwnedBy(this)` / `ExitAllOwnedBy(this)` or disposing its stored handles). Interrupted flows release in `finally` blocks or
     their abort path (e.g. `IDialogueRunner.Abort`).
  6. **No global "release everything"** during gameplay. Owner-scoped cleanup cannot touch another system's requests; mode locks are owned
     by the mode request, so `InputLock.ReleaseAllOwnedBy(dialogueRunner)` cannot release the Dialogue mode's lock behind GameState's back.
  7. **Safety net for leaks:** `GameStateHost` checks once per frame (`LateUpdate`) for requests whose owner is a **destroyed Unity object**,
     releases them and logs a warning naming the request. A warning means rule 5 was broken and must be fixed; it is a diagnostic, not a
     normal path. Requests with an owner that is not a Unity object are not affected. No timeouts.
  8. **Diagnosis:** `DescribeActiveLocks()` / `DescribeActiveModes()` list every active request (ID, reason/mode, owner) for debug views and
     leak hunting; `ToString()` of a handle gives the same line.
  9. Owners are required (not null, not destroyed). Undefined enum values and `EnterMode(Gameplay)` throw `ArgumentException`s.
- **C# (P1-07 implementation of these contracts):** `Core/GameMode.cs`, `InputLockReason.cs`, `IGameState.cs`, `IInputLock.cs`,
  `GameModeHandle.cs`, `InputLockHandle.cs`, `ModeChangedArgs.cs` (contracts) and `GameState.cs`, `InputLock.cs`, `GameStateHost.cs`,
  `OwnerUtility.cs` (implementation).
  ```csharp
  enum GameMode { Gameplay, Dialogue, FocusView, Cutscene, Ending }
  enum InputLockReason { Dialogue, FocusView, StandingUp, Ending, Transition }
  readonly struct ModeChangedArgs { GameMode Previous; GameMode Current; }    // Previous != Current

  interface IGameState {
      GameMode CurrentMode { get; }
      int ActiveModeCount { get; }
      IInputLock InputLock { get; }
      event Action<ModeChangedArgs> ModeChanged;      // after mode and lock are updated
      GameModeHandle EnterMode(GameMode mode, object owner);
      bool ExitMode(GameModeHandle handle);
      int ExitAllOwnedBy(object owner);               // one event at most
      string DescribeActiveModes();
  }
  interface IInputLock {
      bool IsLocked { get; }
      int ActiveLockCount { get; }
      bool IsLockedBy(InputLockReason reason);
      InputLockHandle Acquire(InputLockReason reason, object owner);
      bool Release(InputLockHandle handle);
      int ReleaseAllOwnedBy(object owner);
      string DescribeActiveLocks();
  }
  sealed class GameModeHandle : IDisposable { int Id; GameMode Mode; object Owner; bool IsActive; }
  sealed class InputLockHandle : IDisposable { int Id; InputLockReason Reason; object Owner; bool IsActive; }
  ```
  `GameState` and `InputLock` are plain C# classes (EditMode-testable). `GameStateHost` is a `MonoBehaviour` that creates one of each and
  exposes them as `IGameState` / `IInputLock` to components that reference it in the Inspector (DL-302); no singleton, no static state.
  It is not placed in any scene yet: placement is deferred to the first integration task that needs it (DL-439), which also adds the
  rule "exactly one GameStateHost per scene" and a check for it. The safety net (rule 7) runs in all builds (DL-438).
- **Not decided here:** whether Day End (DL-212) needs its own mode or lock reason (decided with P1-41 / GD-06; add through the change log).

## 3. Mode-change reactions

| Consumer | Reaction | Status |
|---|---|---|
| Timer (P1-39) | Paused while `CurrentMode != Gameplay` (Dialogue, FocusView, Ending, mandatory transitions = Cutscene); runs in Gameplay. A StandingUp lock alone does not pause it | Pause list CONFIRMED; "Cutscene = mandatory transition" INFERRED |
| Stamina (P1-15) | No drain/regen in Dialogue, FocusView, Ending | CONFIRMED; Cutscene: TBD ([TA-14](../Design/OPEN_QUESTIONS.md#ta-14) item 2) |
| Player (P1-12/13) | No movement, hold-to-stand or sit while `IInputLock.IsLocked`; a seated player stays seated through Dialogue/Investigate | CONFIRMED |
| Interaction router (P1-20) | Rejects world clicks while `IInputLock.IsLocked` (`RejectedInputLocked`), including during StandingUp | Rule CONFIRMED (GDD §4.5); lock check as the mechanism: accepted recommendation (v1); StandingUp blocks clicks: CONFIRMED (DL-437) |
| Camera (P1-17) | Restores the previous view when a FocusView/Ending override is popped. No Dialogue camera view in P1 (DL-217) | CONFIRMED |

Consumers subscribe to `IGameState.ModeChanged` (C# event, DL-302 PROVISIONAL) or read `CurrentMode` / `IsLocked` when they need it.

## 4. Interaction (Player ↔ Interaction ↔ handlers)

- **Responsibility (CONFIRMED):** picking finds the exact target under the pointer and shows hover; interactive NPCs are highlighted,
  cameo/background NPCs and the decorative row are not. The router checks the lock and range (from the player, or the Seat Anchor when
  seated) and then dispatches or requests the Too Far toast "Nhân vật đang ở quá xa." No auto-target, no auto-walk, no E key.
  No new NPC click while an interaction runs (GDD §4.5). No interaction through large obstacles (GDD §5.3).
- **Layers (PROVISIONAL, DL-418):** interaction raycasts include **`NPC`** (clickable NPCs stay on their own layer) and **`Interactable`**
  (gameplay seats, clickable props). `Decorative`, `World` and `Player` are never pick targets (`World` may still act as an obstacle for a line-of-sight check, GD-05).
- **C# (PROPOSED):** `Interaction/IInteractable.cs`, `InteractableKind.cs`, `IInteractionRouter.cs`, `InteractionRequest.cs`, `InteractionResult.cs`.
  ```csharp
  enum InteractableKind { Npc, Seat, Prop }
  interface IInteractable {                         // describes itself only; no OnInteract logic in targets
      InteractableKind Kind { get; }
      bool IsInteractable { get; }                  // cameo/background = false
      NpcId Npc { get; }                            // when Kind == Npc
      SeatId Seat { get; }                          // when Kind == Seat
      Vector2 Position { get; }
  }
  enum InteractionResult { Accepted, RejectedInputLocked, RejectedNotInteractable, RejectedTooFar, RejectedBlocked }
  readonly struct InteractionRequest { IInteractable Target; Vector2 Origin; SeatId? PlayerSeat; InteractionResult Result; }
  interface IInteractionRouter {
      event Action<InteractionRequest> InteractionRequested;   // accepted
      event Action<InteractionRequest> InteractionRejected;    // UI shows the Too Far toast for RejectedTooFar
      InteractionResult TryInteract(IInteractable target);     // called by picking (P1-19) with the exact clicked target
  }
  ```
- **Interaction → Dialogue (PROPOSED):** a handler subscribed to `InteractionRequested` starts the NPC's dialogue with
  `IDialogueRunner.StartDialogue(dialogueId, new DialogueContext(npc, PlayerInteraction))`. The NPC → `DialogueId` mapping is data (P1-24).
  The v0.1 `INotificationService` is not included: the toast is a UI reaction to `InteractionRejected` (P1-21).
- **Unresolved:** range value (1.5× width vs r ≈ 3.4u), obstacle check, overlap priority ([GD-05](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-05));
  what a seat click does (GD-10). Pick priority is left out of the interface until GD-05 defines a rule.

## 5. Dialogue data and runner communication

- **Responsibility (CONFIRMED):** the runner starts/advances/chooses/ends. On start it stores the NPC context and previous state and locks input.
  It filters choices by StoryState conditions, runs effects only when a choice is picked, and on end releases the lock and restores state (including seated).
  The UI only displays and forwards input. EventDirector handles world actions, not dialogue text. **Báo's dialogue is started by
  EventDirector, not by a click** (DL-209).
- **Mapping to GameState (PROPOSED):** "stores previous state and locks input" = `EnterMode(Dialogue, runner)`; "releases the lock and
  restores state" = disposing that handle. The runner keeps no copy of the previous mode.
- **Data schema (fields CONFIRMED by P1-24; storage format: **JSON TextAssets**, one dialogue per file, DL-447):**
  ```jsonc
  { "dialogueId": "<id>", "nodes": [
      { "id": "n1", "speaker": "<speaker>", "text": "<approved GDD text>", "next": "n2" },
      { "id": "n2", "speaker": "<speaker>", "text": "<approved GDD text>",
        "choices": [ { "text": "<approved GDD text>", "condition": "<expr or empty>",
                       "effects": [ { "type": "SetFlag", "flag": "<flag id>", "value": "true" },
                                    { "type": "AwardMerit", "awardId": "<award id>" },
                                    { "type": "Command", "command": "<registered command>", "args": "<string>" } ],
                       "next": null } ] } ] }
  ```
  Placeholders only, **not** real content. Real text comes verbatim from GDD §8.1, §8.8, §8.9, §9.1 (data tasks P1-32, P1-34).
- **Schema and validation rules (v1.2, approved and frozen, DL-450; implemented by P1-24 `DialogueLoader`):**
  - Read with Unity's built-in `JsonUtility`; files are UTF-8. Text is never trimmed, re-encoded or Unicode-normalized.
  - The first node is the start node. `speaker` and `text` are required on every node; `text` on every choice.
  - A node has `next` **or** `choices` or neither (end), never both. Every `next` must name an existing node. Loops are allowed.
    A node that cannot be reached from the start node is a warning.
  - `condition`: §6 syntax, validated at load time (syntax and approved flags). Empty = always available.
  - **SetFlag `value` is required and explicit** (DL-448): `"true"` or `"false"` (the JSON literals `true` / `false` are read the same
    way). Missing, `null`, empty or anything else (`"True"`, `"yes"`, `1`) is an error. No default. Reason: with `JsonUtility` a
    missing bool cannot be told apart from `false`, so the field is read as text.
  - SetFlag `flag` must be an approved, non-composite flag. AwardMerit `awardId` must exist in the shared `MeritConfig`.
  - **Command `args` is one optional string** (DL-448), matching `ICommandRegistry.Execute(CommandId, string)`. No dictionaries or
    nested objects (`JsonUtility` cannot read them). Command IDs are only checked for presence (list TBD, P1-28).
  - Any text field given an object or array (`JsonUtility` would silently read it as `""`) is an error.
  - Fields that an effect type does not use are warnings. Effect `type` is case-sensitive.
  - Errors reject the file; each issue reports the file, `dialogueId` and field path, e.g.
    `[Error] Bao (D1_X): nodes[3].choices[1].next: Unknown node 'n9'.`
- **C# shared contract (v1.2, approved and frozen, DL-450; additive, no v1.1 member changed):** `Scripts/Dialogue/`, the read-only
  runtime model the runner (P1-25) consumes. Effects reuse the v1 `DialogueEffect` struct.
  ```csharp
  sealed class DialogueDefinition { DialogueId Id; IReadOnlyList<DialogueNode> Nodes; DialogueNode StartNode;
                                    bool TryGetNode(string nodeId, out DialogueNode node); }
  sealed class DialogueNode   { string Id; string Speaker; string Text; string Next /*null = none*/;
                                IReadOnlyList<DialogueChoice> Choices; bool HasChoices; bool IsEnd; }
  sealed class DialogueChoice { string Text; string Condition; IReadOnlyList<DialogueEffect> Effects; string Next /*null = end*/; }
  ```
- **P1-24 implementation details (not shared contracts, DL-450; may change inside P1-24's scope without a contract change unless a
  later task explicitly makes them shared):** `DialogueLoader` (`new DialogueLoader(flagCatalog, meritAwards)`,
  `DialogueLoader.CreateDefault(MeritConfig)`, `Load(json, source)`), `DialogueLoadResult`, `DialogueIssue`, `DialogueLibrary`
  (dialogues by `DialogueId` from TextAssets), and the `JsonUtility` mirror types `DialogueFileData`, `DialogueNodeData`,
  `DialogueChoiceData`, `DialogueEffectData`. Deferred (DL-451): where the game's dialogue files live and how the runner discovers them
  (catalog / loading strategy).
- **C# (PROPOSED):** `Dialogue/IDialogueRunner.cs`, `IDialogueView.cs`, `DialogueContext.cs`, `DialogueStartSource.cs`,
  `DialogueStartResult.cs`, `DialogueEndedArgs.cs`, `DialogueEndReason.cs`, `DialogueEffect.cs`, `DialogueEffectKind.cs`.
  ```csharp
  readonly struct DialogueContext { NpcId Npc; DialogueStartSource Source; }  // PlayerInteraction | EventDirector
  enum DialogueStartResult { Started, RejectedAlreadyRunning, RejectedUnknownDialogue }
  enum DialogueEndReason { Completed, Aborted }
  readonly struct DialogueEndedArgs { DialogueId Dialogue; DialogueContext Context; DialogueEndReason Reason; }

  interface IDialogueRunner {
      bool IsRunning { get; }
      event Action<DialogueEndedArgs> DialogueEnded;  // after the Dialogue mode has been exited
      DialogueStartResult StartDialogue(DialogueId dialogue, DialogueContext context);   // not "Start": Unity message clash
      void Abort();                                   // early end, no effects; no-op when idle
  }
  // Runner ↔ view contract (resolves the P1-22 ↔ P1-25 cycle):
  interface IDialogueView {
      event Action AdvanceRequested;                  // click / Space / Enter (DL-112, DL-417)
      event Action<int> ChoiceSelected;               // left click
      void ShowLine(string speaker, string text);
      void ShowChoices(IReadOnlyList<string> choiceTexts);
      void Hide();
  }
  // Optional, additive (DL-567, user-approved 2026-12-11): a view that also implements this gets one station cost per shown
  // choice right after ShowChoices (runner property ChoiceStationCost; null = not called).
  interface IDialogueChoiceCostView { void ShowChoiceCosts(IReadOnlyList<int> stationCosts); }
  ```
  `Advance`/`Choose` are not public runner methods: the runner reacts to the view's events. `IThoughtView` (v0.1) is left for P1-23/P1-30
  (close rule TBD, GD-08), since no P1-06 pair needs it. *(v1.3: `IThoughtView` added as a shared contract in §11; close rule
  DL-455.)*
- **Lifecycle rule (PROPOSED):** the runner exits its Dialogue mode in every end path: completion, `Abort`, an exception while running
  effects (`finally`), and its own `OnDisable`.
- **Concurrency:** one dialogue at a time is guaranteed by the runner (`StartDialogue` → `RejectedAlreadyRunning`), **not** by the mode
  stack, which allows the same mode twice. Clicks during a dialogue are already rejected by the router (input lock). **TBD:** what
  EventDirector does when `StartDialogue` returns `RejectedAlreadyRunning` (e.g. Báo's station event while another dialogue runs:
  wait for `DialogueEnded`, retry or skip). Decided in P1-28 / P1-33 with [GD-11](../Archive/OPEN_QUESTIONS_RESOLVED.md#gd-11); the contract
  already returns the result and raises `DialogueEnded`.
- **P1-25 implementation (`Scripts/Dialogue/DialogueRunner.cs`; implements the v1 `IDialogueRunner` unchanged, no new contract):**
  plain C#, constructed with `DialogueLibrary`, `IGameState`, `IDialogueView`, `IStoryState`, `IConditionEvaluator`, `IMeritLedger`,
  `ICommandRegistry`. Advance/Choose come only from the view's events, as stated above. Effects run in data order; a failing effect is
  logged and the others still run. A command that aborts or restarts the dialogue stops the old flow cleanly. A second click on the
  same choice list is ignored. `Dispose()` aborts and detaches (owner's `OnDisable`). **Approved (DL-457):** a node whose choices are
  all hidden by conditions is a terminal node (its line is shown; Advance ends the dialogue; a warning is logged). An unknown dialogue
  ID logs a warning (implementation detail).

## 6. Conditions, effects and commands

- **CONFIRMED:** conditions are AND/OR/NOT expressions over Story Flags, evaluated by StoryState. Effects: set a Story Flag,
  award Merit by award ID, call a registered command.
- **C# (PROPOSED):** `Dialogue/DialogueEffect.cs`, `DialogueEffectKind.cs`; `Systems/IConditionEvaluator.cs`, `ICommandRegistry.cs`, `CommandResult.cs`.
  ```csharp
  struct DialogueEffect { DialogueEffectKind Kind; StoryFlagId Flag; bool FlagValue; MeritAwardId Award;
                          CommandId Command; string CommandArgument; }      // serializable; fields used per Kind
  interface IConditionEvaluator { bool Evaluate(string condition); }        // empty = true; invalid → false + error log
  interface ICommandRegistry {                                              // owned by EventDirector (P1-28)
      bool Register(CommandId command, Action<string> handler);             // false if invalid or already registered
      bool Unregister(CommandId command, Action<string> handler);
      CommandResult Execute(CommandId command, string argument);            // Executed | UnknownCommand | Failed (exception logged)
  }
  ```
  Effect execution: SetFlag → `IStoryState.Set`; AwardMerit → `IMeritLedger.Award`; Command → `ICommandRegistry.Execute`.
- **Expression syntax (v1.1, approved and frozen, DL-442; implemented by P1-26 `ConditionEvaluator`):** operands are approved flag IDs;
  operators `!` (NOT), `&&` (AND), `||` (OR); precedence NOT > AND > OR; parentheses group; whitespace ignored. Empty = true. A syntax
  error or unknown flag makes the whole condition false and logs an error. Word operators (`AND`/`OR`/`NOT`) and `= FALSE` are not
  accepted (one syntax only). Example, GDD §9.2: `!D1_KHANH_PROPOSAL_ENDING && (D1_KHANH_STORY_DISCOVERED || D1_GF_STORY_DISCOVERED)`.
  `ConditionEvaluator.TryValidate(condition, out error)` (implementation member, not on the interface) lets the dialogue loader (P1-24)
  reject typos at load time.
- **Unresolved:** the list of command IDs and the meaning of each command's single string argument (P1-28/P1-33/P1-35). The JSON
  dialogue format (DL-447) holds the §6 syntax as a plain string; `DialogueLoader` validates it at load time (P1-24).

## 7. StoryState and flags

- **CONFIRMED:** single source of truth; Get/Set; Changed event; only approved flag IDs: DL-114 plus `D1_KHANH_CONNECTED` (DL-215);
  session-only storage for P1; debug view. Composite flags (DL-123):
  `D1_KHANH_STORY_DISCOVERED` = `D1_KHANH_PROPOSAL_INFO` OR `D1_KHANH_MEETING_INFO`;
  `D1_GF_STORY_DISCOVERED` = `D1_GF_MEETING_INFO` OR `D1_GF_STUDY_ABROAD` OR `D1_GF_BREAKUP_INTENT`.
- **C# (PROPOSED):** `Systems/IStoryState.cs`, `StoryFlagChangedArgs.cs`.
  ```csharp
  interface IStoryState {
      event Action<StoryFlagChangedArgs> FlagChanged;   // only on an actual change; payload: flag, old, new
      bool IsKnown(StoryFlagId flag);
      bool Get(StoryFlagId flag);                       // false for unknown flags
      bool Set(StoryFlagId flag, bool value);           // false + error log for unknown flag IDs
  }
  ```
  INFERRED: all flags are booleans.
- **P1-26 implementation (no interface change):** `Systems/StoryState.cs`, `StoryFlags.cs` (14 ID constants + catalogue),
  `StoryFlagDefinition.cs`, `StoryFlagCategory.cs`, `ConditionEvaluator.cs`.
  - Composite flags are **computed** from their sources and read-only: `Set` on them returns `false` and logs an error. When a source
    change flips a composite flag, `FlagChanged` is raised for the source first, then for the composite.
  - Categories (PROPOSED grouping, P1-26 "phân biệt flag khám phá với flag kết quả ending"): `EventOutcome` (Báo), `Discovery` (Khánh /
    girlfriend info + composites), `Connection` (`D1_KHANH_CONNECTED`), `EndingResult` (`D1_KHANH_PROPOSAL_ENDING`, `D1_KHANH_OPEN_ENDING`).
    Ending flags are never derived from discovery flags.
  - Not in the catalogue: GDD §10.4 flags of characters outside P1 (Quân, the girl, the worker, Chương; DL-102); any flag for "biết bạn
    gái đang ở toa khác" (TBD; see `D1_KHANH_CONNECTED`, ST-01).
  - Debug view: `StoryState.DescribeFlags()` (one line per flag, grouped by category, composite sources shown).
- **Unresolved:** what sets `D1_KHANH_CONNECTED` ([ST-01](../Design/OPEN_QUESTIONS.md#st-01)); [ST-07](../Design/OPEN_QUESTIONS.md#st-07).
  Where each flag is set belongs to the story tasks (P1-32 – P1-36).

## 8. Merit award IDs

- **CONFIRMED rules:** each award ID applies once; Daily Merit = Earned − Lost; Investigate never awards; the threshold of 7 belongs to Day End.
  **Ending 2's +1 is awarded when "Thôi, đừng buồn" is chosen**, even if the scene never plays (DL-214). It is therefore a dialogue choice
  effect, not an Ending trigger effect *(INFERRED consequence)*.
- **Award IDs approved by the user (DL-444); values BASELINE FOR TESTING (DL-213).** No source defines the ID strings; they are a user
  decision, not a source requirement:

  | Award ID (approved, DL-444) | Baseline value | Awarded by |
  |---|---|---|
  | `D1_MERIT_BAO_SEAT_GIVEN` | +1 | Báo branch A choice effect (P1-33) |
  | `D1_MERIT_KHANH_ENDING_1` | +3 | Ending 1 choice "Hãy cầu hôn cô ấy đi" (P1-35/P1-36) |
  | `D1_MERIT_KHANH_ENDING_2` | +1 | Choice "Thôi, đừng buồn" (P1-35; DL-214); the call belongs to P1-35 |

  The values shown here are documentation only. Their single source is `Assets/_Project/Data/MeritConfig.asset`, referenced by
  `TuningConfig.asset` (DL-443), each with status `BaselineForTesting`. Values are not in code.
- **C# (PROPOSED):** `Systems/IMeritLedger.cs`, `MeritAwardResult.cs`; v1.1 adds `MeritEntry.cs`.
  ```csharp
  enum MeritAwardResult { Awarded, AlreadyAwarded, UnknownAward }
  readonly struct MeritEntry { MeritAwardId Award; int Value; }                 // v1.1
  interface IMeritLedger {
      int TotalEarned { get; }                         // v1.1: sum of positive values
      int TotalLost { get; }                           // v1.1: sum of |negative values|
      int DailyMerit { get; }                          // TotalEarned − TotalLost
      IReadOnlyList<MeritEntry> Breakdown { get; }     // v1.1: in award order, one entry per award ID
      event Action<int> DailyMeritChanged;             // only when Daily Merit changes
      bool HasAwarded(MeritAwardId award);             // v1.1
      MeritAwardResult Award(MeritAwardId award);      // = AwardOnce
  }
  ```
  **v1.1 (approved and frozen, DL-442):** the members marked v1.1 were added by P1-27 ("API AwardOnce/Total/Breakdown hoặc tương
  đương"), as v1 anticipated. No v1 member changed. How Merit is *lost* is not defined by any source; the ledger only supports negative
  table values generically (none exist in P1).
- **P1-27 implementation (not part of the contract):** `Systems/MeritLedger.cs` (`new MeritLedger(MeritConfig)` for game use; an
  explicit-table constructor for tests; holds no values), `MeritConfig.cs` (ScriptableObject with the award table),
  `MeritAwardDefinition.cs` (table row: award ID, value, `ConfigValueStatus`), `MeritAwards.cs` (the three approved ID constants);
  root `Core/TuningConfig.cs` (field `Merit`). An unknown award ID returns `UnknownAward` and logs an error; a zero-value award is
  recorded without changing Merit. Debug: `MeritLedger.DescribeLedger()`.
- **Unresolved:** Ending 2 played without the choice; choice made but An Phú not reached; Ending 1 after the choice ([ST-06](../Design/OPEN_QUESTIONS.md#st-06)).

## 9. Timer, Journey, Ending and Day End events

- **CONFIRMED:** the Timer and the journey run **in parallel** (DL-210); duration configurable. The Timer pauses per §3, never goes negative,
  expires once. The journey has 14 stations in order (DL-119). **Arrival at the station after Bến Thành triggers Báo** (DL-209). At An Phú,
  Ending logic evaluates Ending 2 (DL-118, DL-123); the journey continues after any ending (DL-211). Day End sequence (DL-212):
  **Timer 0 → ongoing transitions finish → train reaches Bến xe Suối Tiên → Day End**, which stops new events, computes Daily Merit and eligibility (threshold 7).
- **C# for Timer ↔ GameState (PROPOSED):** `Systems/ITimer.cs`.
  ```csharp
  interface ITimer {
      float RemainingSeconds { get; } bool IsRunning { get; } bool IsPaused { get; }
      event Action Expired;                            // fires once
  }
  ```
  The Timer subscribes to `IGameState.ModeChanged` and is paused while the mode is not Gameplay (§3). Start moment TBD (GD-09).
- **Not yet C# (outside the eight P1-06 pairs; PROPOSED pseudocode kept for P1-36/P1-40/P1-41):**
  ```csharp
  interface ITrainJourney {
      int CurrentStationIndex { get; } string CurrentStationName { get; }
      event Action<int> StationArrived;                // index 1 = Nhà hát Thành phố → EventDirector starts Báo (DL-209)
      event Action ArrivedAtAnPhu;
      event Action ArrivedAtFinalStation;
  }
  enum KhanhAdvice { DontBeSad /* "Thôi, đừng buồn" → Ending 2 direction */, AdviseProposal /* "Hãy cầu hôn cô ấy đi" → Ending 1 */ }
  enum StoryEndingId { KhanhEnding1, KhanhEnding2 }
  interface IEndingController {
      void SubmitAdvice(KhanhAdvice advice);           // from P1-35 choice effects (Merit is awarded by the choice itself)
      event Action<StoryEndingId> EndingTriggered;     // → staging (P1-37/38): EnterMode(Ending) + camera override
      void NotifyStagingFinished(StoryEndingId id);
  }
  struct DayResult { int DailyMerit; int Threshold /*7*/; bool Eligible; }
  interface IDayEnd { event Action<DayResult> DayEnded; }
  ```
- **Unresolved:** when the Timer starts ([GD-09](../Design/OPEN_QUESTIONS.md#gd-09)); how Timer expiry and final-station arrival line up, and
  station timing ([GD-06](../Design/OPEN_QUESTIONS.md#gd-06)). No timing behaviour is invented here.

## 10. Investigate ↔ Camera and other dependent contracts

- **Investigate ↔ Camera (C#, PROPOSED):** `Systems/ICameraOverride.cs`, `CameraView.cs`.
  ```csharp
  readonly struct CameraView { Vector2 Center; float OrthographicSize; }   // size <= 0 keeps the current size
  interface ICameraOverride { IDisposable Push(CameraView view, object owner); }   // dispose = pop this override only
  ```
  Same handle rules as §2 (newest active override wins; pop in any order; idempotent). Investigate (P1-30) opens Focus View by
  `EnterMode(FocusView, this)` **and** `Push(view, this)`, and disposes both on exit. The camera never decides when Focus View or an Ending
  happens (CONFIRMED responsibility). Ending 2 pushes a fixed configured viewpoint (DL-216; location GD-12). What Focus View frames: TBD (P1-30/P1-31).
- **Not yet C# (PROPOSED pseudocode, owned by later tasks):**
  ```csharp
  // Investigate (P1-30; Start/BeginHold/Cancel/Complete/Exit "hoặc tương đương" CONFIRMED;
  // spot states Unseen/Available/Investigated/Connected CONFIRMED). The view contract resolves the P1-30 ↔ P1-31 cycle.
  interface IInvestigateSession {
      void Start(NpcId npc); void BeginHold(string spotId); void CancelHold(); void Exit();
      event Action<string, SpotState> SpotStateChanged;
      event Action<string, float> HoldProgressChanged;      // 0..1
      event Action<string, string> SpotCompleted;           // spotId, thought text
      event Action Exited;
  }
  // NPC mover (P1-29; MoveTo/Stop/OnArrived "hoặc tương đương" CONFIRMED). Horizontal along the aisle (INFERRED from DL-202).
  interface INpcMover { void MoveTo(NpcId npc, Vector2 target); void Stop(NpcId npc); event Action<NpcId> Arrived; }
  // EventDirector (P1-28; event ID, trigger, condition, state not-run/running/done, command handler CONFIRMED).
  // Báo's trigger = ITrainJourney.StationArrived(1) (DL-209), not PlayerFirstSit.
  enum EventRunState { NotRun, Running, Done }
  ```

## 11. UI presentation (v1.3, approved and frozen, DL-453)

- **Responsibility (CONFIRMED, P1-21 – P1-23):** UI shows what logic systems send and forwards player input. It never computes range,
  flags, Merit or dialogue flow (DL-112, DL-218, P1-21/P1-23 boundaries). Text is shown exactly as received: rich text and escape parsing
  are off on every text that shows approved or caller-supplied text.
- **C# shared contracts (v1.3; additive):** `Scripts/UI/`. Each has callers in more than one other system, which is why it is shared.
  ```csharp
  interface INotificationView { void Show(string message); }       // one active toast; a new message replaces it and restarts its duration (DL-458)
  interface IThoughtView {
      bool IsShowing { get; }
      event Action Closed;                                          // player closed it (not raised by Hide)
      void ShowThought(string text);                                // exact text, no speaker name, never a choice
      void Hide();                                                  // caller ends it early, no Closed
  }
  ```
  - **Consumers / ownership:** presentation is Member A's (P1-21 – P1-23). `INotificationView`: the interaction router's Too Far handling
    (P1-20) and later result messages (P1-30, P1-33). `IThoughtView`: Dialogue (P1-25 / P1-32, trigger mechanism deferred, DL-451),
    Investigate (P1-30) and EventDirector (P1-28).
  - **Thought close (CONFIRMED, DL-455, resolves GD-08):** the player closes a thought with a click anywhere, Space or Enter (the Player
    `Advance` action); **no automatic timer**. The caller owns any game mode around a thought and restores it after `Closed`; the view
    never touches GameState.
- **Shared rule (CONFIRMED by P1-21 acceptance "Click vào UI không xuyên xuống NPC/ghế"; part of v1.3):** world picking (P1-19) must
  ignore a click whose screen position is over a UI raycast target. Together with the input lock (DL-437) this keeps UI clicks from
  reaching NPCs/seats. How P1-19 checks it is its own implementation choice; P1-21 provides `UiPointerGuard.IsOverUi(Vector2)` for that.
- **Implementations (not shared contracts):** `UiPointerGuard` (static helper; raycasts the UI explicitly, safe in Input System
  callbacks), `DialogueBoxView` (implements the v1 `IDialogueView`; advance = **click anywhere on the dialogue overlay** when no choices
  are shown [CONFIRMED, DL-456], Space or Enter; choices = left click only; Space/Enter never pick a choice), `ToastView` (duration from
  `TuningConfig.Ui`, value 1.2 s still PROPOSED; unscaled time; never blocks clicks), `ThoughtView`, `ToastState`, `UiMessages.TooFar`
  (exact GDD §5.1 text). Prefabs `Assets/_Project/Prefabs/UI/` (`UiRoot`, `DialogueBox`, `Toast`, `ThoughtPanel`). Vietnamese font:
  Liberation Sans (DL-454).

## 12. Báo package contracts (v1.4)

> **Status: v1.4 approved and FROZEN (user, 2026-11-21, DL-480).** Additive only (DL-470): no member, type, rule or label of v1 – v1.3
> changes. The types below are the approved contract; their "PROPOSED" origin markers record where they came from, as in v1 (DL-433).
> Nothing is implemented yet; the C# files are written in Phase 2. These types replace the matching §10 pseudocode (`INpcMover`,
> `IInvestigateSession`, `EventRunState`); §10 stays as the historical sketch. Later changes need the user's approval and a change-log entry.
> *History: draft r1 and r2 (2026-11-21, superseded); frozen text = r2 plus the DL-483 correction (Branch A outcome timing).*
> **Revision r2 (2026-11-21, after the user's Phase 1 review):** `SpotState.Connected` removed; `SpotResult.ConsumedAttempt` defined
> exactly; `INpcMover.Arrived` stale-event rules made explicit; `IInvestigateSession.CanInvestigate` added and the attempt rules aligned
> with DL-478; no Merit dependency stated; command and event safety (DL-476, DL-479) added below. The first draft (r1) is superseded; its
> differences are listed in the change log.
> *(Status note 2026-11-21, documentation only; the contract text above and below is unchanged: "Nothing is implemented yet" is
> superseded for two types. `INpcMover` (P1-29, implemented by `NpcMover`) and `EventRunState` (P1-28, used by `EventDirector`) exist as
> C# files on the branch, not committed; the real `ICommandRegistry` (`CommandRegistry`) and the command queue mechanism below (DL-473 / DL-476:
> record, run after `Completed`, discard on `Aborted`; once-per-run) are implemented by the EventDirector; the Báo command handlers, safety
> steps and recovery belong to P1-33. `SpotState`, `SpotResult` and `IInvestigateSession` follow in Phase 3 (P1-30). Record:
> [ARCHITECTURE_HISTORY §1.11](../Archive/ARCHITECTURE_HISTORY.md#111-báo-package-phase-2-implementation-record-p1-29-p1-28).)*
> *(Status note 2026-11-21, later, documentation only; contract text unchanged: `SpotState`, `SpotResult` (a constructor added, no member
> changed) and `IInvestigateSession` exist as C# files (P1-30, on its branch, not committed), implemented by `InvestigateSession` with the
> spot loader `SpotSetLoader`. Focus View (P1-31), Báo's spot data (P1-32) and the Báo flow (P1-33) are not built. Record:
> [ARCHITECTURE_HISTORY §1.12](../Archive/ARCHITECTURE_HISTORY.md#112-báo-package-phase-3-implementation-record-p1-30).)*
> *(Status note 2026-11-21, later, documentation only; contract text unchanged: Focus View (P1-31) renders `IInvestigateSession` without
> learning which spot is the clue, and Báo's dialogue and spot data (P1-32) use the DL-481 command IDs as written above; same branch, not
> committed. The Báo flow (P1-33) is not built. Record:
> [ARCHITECTURE_HISTORY §1.13](../Archive/ARCHITECTURE_HISTORY.md#113-báo-package-phases-4--5-implementation-record-p1-31-p1-32).)*

**Why these five and nothing else.** Each type is used by more than one system (the v1.3 rule for "shared"):
- `INpcMover`: implemented by P1-29, called by the Báo flow (P1-33) and read by the Investigate host for the camera target (P1-30).
- `IInvestigateSession`, `SpotState`, `SpotResult`: implemented by P1-30, rendered by Focus View (P1-31), started by the Báo flow (P1-33);
  the thought text goes to the v1.3 `IThoughtView` (P1-23).
- `EventRunState`: owned by the EventDirector (P1-28); read by the Báo flow, the debug log / test harness (P1-28 deliverable "Debug log
  trạng thái event") and tests. Writing stays with the EventDirector (source-of-truth table: "Event trigger state").

**Deliberately not added** (implementation details or no second caller yet): an `IEventDirector` interface (only the scene host and tests
use it), `ITrainJourney` (P1-40; until then the stub of DL-474 calls an EventDirector implementation method), the spot data / loader types
(P1-30 / P1-32 implementation, like `DialogueLoader` in v1.2), a Focus View interface (the view only subscribes to `IInvestigateSession`; the
session never calls the view), an NPC seated-pose API (the NPC's look follows `ISeatSystem.SeatChanged`), and `SeatRegistry.CancelTransfer`
(implementation-only, DL-472).

```csharp
// ---- NPC/INpcMover.cs (P1-29), namespace CongQuaExpress.NPC ----
// Moves greybox NPCs horizontally along the aisle (DL-202 INFERRED for NPCs). Never decides WHEN an NPC moves (EventDirector does)
// and never changes seat occupancy (ISeatSystem does). One mover for all scene NPCs, looked up by NpcId.
public interface INpcMover
{
    // Arrived: raised only for the NPC's CURRENT move, once, after its position has reached targetX.
    // A move is cancelled by a newer MoveTo, Stop, Place or Remove for the same NPC; a cancelled move NEVER raises Arrived later
    // (no stale event). Arrived is never raised inside MoveTo itself, even when the NPC is already at targetX: it comes on a later
    // update, so the caller can finish its own bookkeeping first. A handler may call MoveTo again (that starts a new move).
    event Action<NpcId> Arrived;
    bool IsMoving(NpcId npc);
    bool TryGetPosition(NpcId npc, out Vector2 position);   // false for unknown or removed NPCs
    bool Place(NpcId npc, Vector2 position);      // snap there and make the NPC present; cancels a running move. false = unknown NPC
    bool MoveTo(NpcId npc, float targetX);        // walk on the floor line at the configured speed, clamped to the train's inner extent;
                                                  // cancels and replaces a running move. false = unknown or not present (nothing changes)
    void Stop(NpcId npc);                         // cancels the running move; the NPC stays where it is; no-op if not moving
    bool Remove(NpcId npc);                       // hide the NPC (left the area); cancels a running move. false = unknown NPC
}

// ---- Interaction/SpotState.cs (P1-30), namespace CongQuaExpress.Interaction ----
// Handoff P1-30 / GDD §10.3 name four states. Only the three this package uses are in v1.4: Unseen → Available → Investigated.
// "Connected" (linking clues, e.g. Quân / the girl) is out of scope (DL-468) and is NOT included; a later version may append it
// as a new last member, which is an additive change.
public enum SpotState { Unseen, Available, Investigated }

// ---- Interaction/SpotResult.cs (P1-30) ----
// Outcome of one completed investigation. Display data only: the spot's flags and the attempt counter are already updated when
// this is raised.
public readonly struct SpotResult
{
    public string SpotId { get; }
    public bool IsClue { get; }            // true = correct investigation: reveals its intended clue (Báo: Đồng hồ). DL-478
    public string InfoText { get; }        // optional factual line shown by Focus View before the thought (Báo watch:
                                           // "300m trong ngày hôm nay."); "" = none. DL-477
    public string ThoughtText { get; }     // verbatim protagonist thought from the data; "" = none; shown through IThoughtView
    public bool ConsumedAttempt { get; }   // true ONLY when this completed investigation was incorrect (IsClue == false) AND it used one
                                           // attempt of a limited budget. Always false for a correct investigation and when the budget
                                           // is unlimited (RemainingAttempts == -1). DL-478
}

// ---- Interaction/IInvestigateSession.cs (P1-30) ----
// One investigate session at a time. Owns spot states, hold timing (InvestigateConfig spot hold, 0.4 s PROPOSED), the attempt counter
// (DL-478) and spot effects (SetFlag through IStoryState only). It has NO IMeritLedger dependency: Investigate never changes Merit
// (DL-115, DL-478); spot data with an AwardMerit effect is rejected when loaded. Start = EnterMode(FocusView, this) +
// ICameraOverride.Push(view, this) (§10); Exit disposes both, so the previous mode, camera view and the player's seat/pose are restored
// (P1-30 AC 4). Whether a spot is a clue is NOT exposed before it is completed (the view must not reveal the answer).
public interface IInvestigateSession
{
    bool IsActive { get; }
    NpcId Npc { get; }                             // default when inactive (the view uses it to find the spot layout data)
    IReadOnlyList<string> SpotIds { get; }         // spots of the active set; empty when inactive
    SpotState GetSpotState(string spotId);         // Unseen for unknown IDs
    bool CanInvestigate(string spotId);            // true when BeginHold would currently be accepted for this spot (Available, no
                                                   // hold running, and not blocked by the attempt rule). Lets Focus View grey out spots
                                                   // without knowing the rules. Changes are signalled by SpotStateChanged,
                                                   // RemainingAttemptsChanged and HoldProgressChanged
    string HeldSpotId { get; }                     // null when nothing is held
    float HoldProgress { get; }                    // 0..1 for HeldSpotId, else 0
    int RemainingAttempts { get; }                 // incorrect attempts left for this NPC's set in this run; -1 = no limit.
                                                   // Báo baseline 2 (InvestigateConfig, BASELINE FOR TESTING, configurable for QA)

    event Action<NpcId> Started;                   // after the FocusView mode and the camera override are in place
    event Action<string, SpotState> SpotStateChanged;
    event Action<string, float> HoldProgressChanged;    // 0..1; 0 after a cancel or completion
    event Action<SpotResult> SpotCompleted;        // once per spot, after its flags and the attempt counter are updated
    event Action<int> RemainingAttemptsChanged;    // only when the value changes
    event Action<NpcId> Exited;                    // after the FocusView mode and the camera override are released

    bool Start(NpcId npc);         // false: a session is already active, or the NPC has no investigate set
    bool BeginHold(string spotId); // false when CanInvestigate(spotId) is false (inactive, unknown, not Available, a hold is running,
                                   // or the spot is not a clue and RemainingAttempts == 0). The clue spot is never blocked by attempts
    void CancelHold();             // early release or pointer left the spot: no effect, no attempt used (INT-09); no-op without a hold
    void Exit();                   // cancels a running hold, then releases mode and camera; no-op when inactive
}
// Attempt rule (DL-478): completing a non-clue spot uses one attempt (if the budget is limited); completing the clue spot uses none;
// an Investigated spot can never be held again; at RemainingAttempts == 0 only non-clue spots are blocked, nothing else is locked.
// Note: at 0 the remaining enabled spot is necessarily the clue, so the display then hints the answer; with Báo's baseline of 2 and
// two non-repeatable non-clue spots this state cannot occur (INFERRED, DL-478 item 6).
// Completion is internal: when the hold time reaches the configured duration the session completes the spot (handoff
// "Start/BeginHold/Cancel/Complete/Exit hoặc tương đương": Complete is not a public call, so the view cannot complete a spot itself).

// ---- Systems/EventRunState.cs (P1-28), namespace CongQuaExpress.Systems ----
// Per event, per run. NotRun → Running → Done; never back (exactly once, P1-28 AC 1). A trigger that arrives while the event cannot
// start yet (GD-11 proposal 1) leaves the state NotRun; the waiting is logged, not a fourth state.
public enum EventRunState { NotRun, Running, Done }
```

**Changes from the §10 pseudocode (all PROPOSED):** `INpcMover.MoveTo` takes `float targetX` instead of `Vector2` (horizontal only, so the
y value had no meaning); `Place`, `Remove`, `IsMoving`, `TryGetPosition` added because Báo has to appear at a door and leave (P1-29
"di chuyển … hoặc rời khỏi khu vực theo lệnh"). `IInvestigateSession`: `Start` / `BeginHold` return `bool` instead of `void` (rejections are
visible, like `ISeatSystem`); `SpotCompleted(string, string)` becomes `SpotCompleted(SpotResult)` (info text, clue flag, attempt use);
read-only state members so Focus View can render its first frame without waiting for events; `CanInvestigate` so the view needs no rule
knowledge; `RemainingAttempts` / `RemainingAttemptsChanged` for DL-471 / DL-478; `Exited` carries the `NpcId`. `SpotState` has three members,
not the four of the handoff (Connected is out of scope).

**Is `IInvestigateSession` the minimum Focus View needs? (review, r2)** Focus View (P1-31) must: show itself and the spots (`Started`,
`IsActive`, `Npc`, `SpotIds`), show state and highlight (`GetSpotState`, `SpotStateChanged`), show which spots can be held
(`CanInvestigate`), draw the hold bar (`HeldSpotId`, `HoldProgress`, `HoldProgressChanged`), show the info line (`SpotCompleted`), show the
attempt number (`RemainingAttempts`, `RemainingAttemptsChanged`), forward input (`BeginHold`, `CancelHold`, `Exit`) and hide (`Exited`).
Every member has one of these uses or is needed by the Báo flow (`Start`, `Exited`). **Not exposed:** hold duration, clue status of
uncompleted spots, flags, the spot data, thought handling (done by the Investigate host through `IThoughtView`) and any Merit access.

**Fit with the existing contracts (checked against code at `d8413ee`):**
| Existing piece | Relation | Duplication avoided |
|---|---|---|
| `IGameState` / `IInputLock` (v1) | Session enters `FocusView` through the existing handle API; the mode carries the lock (DL-435) | No second lock or mode store |
| `ICameraOverride` / `CameraRig.Overrides` (v1, P1-17) | Session pushes its view and disposes it on Exit, exactly as ARCHITECTURE_HISTORY §1.9 documents | No camera code in Investigate or Focus View |
| `IThoughtView` (v1.3, P1-23) | Investigate host shows `SpotResult.ThoughtText`; holds are ignored while `IsShowing`; the session's mode stays FocusView meanwhile (DL-455: the caller owns the mode) | Thought presentation stays in P1-23 |
| `IStoryState` (v1) | Spot effects call `Set`; `D1_BAO_WATCH_FOUND` opens Expose through the dialogue condition (P1-32) | Session holds no flag copy |
| `IMeritLedger` (v1.1) | Not referenced by the session, the spot loader or Focus View. Báo's only Merit change is `D1_MERIT_BAO_SEAT_GIVEN`, awarded **by the Báo flow after `CompleteTransfer` returns `Accepted`** (DL-483), not by a dialogue choice effect | Investigate never changes Merit (DL-115, DL-478); no premature Merit write |
| `InvestigateConfig` (P1-04) | Spot hold duration; later the Focus View size and the incorrect-attempt budget (2, BASELINE FOR TESTING, DL-478) | No hard-coded timing or budget |
| `NpcActor` (P1-10/P1-19) | Stays the pick target and NPC identity; the mover only moves its transform | Mover owns position, not interactability |
| `ISeatSystem` / `SeatRegistry` (v1, P1-18) | Báo flow: `BeginTransfer` → `IPlayer.RequestStandUp` → player `Release` → mover `MoveTo` anchor → `Arrived` → `CompleteTransfer` (§1, DL-208) | Mover never writes occupancy |
| `ICommandRegistry` / `IDialogueRunner.DialogueEnded` (v1) | Command queue of DL-473 (below) | No runner change |

**Behaviour rules that use existing contracts (no new type; recorded here so callers agree):**
- **Command queue (DL-473, CONFIRMED requirement):** a command whose effect is a transition (seat transfer, NPC leaving, opening Investigate,
  showing a thought) is only recorded when `ICommandRegistry.Execute` is called during a choice; the EventDirector runs the recorded requests
  in order after `IDialogueRunner.DialogueEnded` **with reason `Completed`**. **With reason `Aborted` the recorded requests are discarded,
  not executed (DL-476)**, and the event recovery below runs. `SetFlag` / `AwardMerit` choice effects still apply at choice time, **except
  for Branch A**: option A carries no SetFlag / AwardMerit effect; its outcome is written by the Báo flow after the transfer succeeds
  (DL-483, next bullet). This answers §1's "Whether `RequestStandUp` during an active dialogue waits for the dialogue to end": **it waits**.
  **Command IDs (DL-481):** `BAO_GIVE_SEAT`, `BAO_LEAVE`, `OPEN_INVESTIGATE` (argument: NPC ID), `SHOW_THOUGHT` (argument: verbatim
  thought text). The §5 TBD (EventDirector's reaction to `RejectedAlreadyRunning`) is decided for Báo by DL-482: wait for `DialogueEnded`,
  then start again.
- **Branch A outcome timing (DL-483, CONFIRMED):** choosing option A records `BAO_GIVE_SEAT` as a pending request only. `D1_BAO_SEAT_GIVEN`
  (`IStoryState.Set`) and `D1_MERIT_BAO_SEAT_GIVEN` (`IMeritLedger.Award`) are written **only when `CompleteTransfer` returns `Accepted`**.
  A failed transfer or an abort before that writes neither. No rollback system exists or is needed: nothing is written early. **This
  overrides, for `D1_MERIT_BAO_SEAT_GIVEN`, the "Awarded by: Báo branch A choice effect (P1-33)" column of §8** (frozen v1.1 text, kept
  unchanged). Branch B and Expose keep their flags as choice effects (their outcome, the player keeping the seat, cannot fail).
- **Command and event safety (requirements CONFIRMED by DL-476 / DL-479; steps approved, DL-484, PROVISIONAL; timeouts configurable):**
  - **Idempotency:** the EventDirector runs the Báo event at most once per run (`EventRunState`, never back to `NotRun`). Within a run,
    `BAO_GIVE_SEAT`, `BAO_LEAVE` and each `SHOW_THOUGHT` are executed at most once; a repeated request is ignored with a warning.
    `OPEN_INVESTIGATE` may run again after each return to `D1_BAO_REQUEST`, but never while a session is active. Every step checks the
    Seat System's current state before acting (for example `CompleteTransfer` only while the seat is `Reserved` for `NPC_BAO`), so a
    repeated callback cannot apply a change twice.
  - **`BAO_GIVE_SEAT`** (the event holds a `Cutscene` mode handle for the whole sequence, DL-482 (4)). Until step 5 succeeds, the
    choice exists only as this pending request; no outcome flag and no Merit are written in steps 1 – 4 or on any failure:

    | Step | Success condition | On failure |
    |---|---|---|
    | 1. Check: the player's seat (`TryGetPlayerSeat`) is the requested seat, it is `OccupiedByPlayer`, no transfer pending, Báo present | all true | Nothing changed yet → **recovery**; the player keeps the seat |
    | 2. `BeginTransfer(seat, Báo)` | `Accepted` | Nothing changed → **recovery** |
    | 3. `IPlayer.RequestStandUp()`, wait for `SeatChanged` showing the seat `Reserved` for Báo (the player's `Release`) | seen within a safety timeout (configurable, PROPOSED) | Timeout with the transfer still pending → `SeatRegistry.CancelTransfer` (DL-472) → **recovery**. The player keeps the seat; if a stand-up was already running it finishes and its `Release` then frees the seat (no pending holder any more), so the player ends standing with no seat, a valid state |
    | 4. `INpcMover.MoveTo(Báo, anchor x)`, wait for `Arrived` | `Arrived` within a safety timeout | `MoveTo` rejected or timeout → `Place(Báo, anchor)` (the player has already stood up, so the transfer is finished rather than undone) |
    | 5. `CompleteTransfer(seat, Báo)` | `Accepted` → seat `OccupiedByNpc(NPC_BAO)`; **only now is the transfer done** (DL-479). **Then** `IStoryState.Set(D1_BAO_SEAT_GIVEN, true)` and `IMeritLedger.Award(D1_MERIT_BAO_SEAT_GIVEN)` (DL-483; the ledger's award-once rule applies) | Rejected → `Release(seat, Báo)` so the seat is `Free` (never left `Reserved`), Báo **leaves** (as `BAO_LEAVE`), error logged, **recovery**. Neither the flag nor the Merit is written (the player is standing; the seat is free to sit on again) |
    | 5b. If `Set` or `Award` reports an error after an accepted transfer (unknown ID / config) | – | Error logged; the transfer stays done (the world is consistent; the missing write is a configuration bug) |
    | 6. Release the `Cutscene` handle; run the queued `SHOW_THOUGHT` (Branch A thought) | – | Thought view missing → warning, skip |
    | 7. Event `Done` | – | – |
  - **`BAO_LEAVE`:** `MoveTo(Báo, nearest connector x)`, then `Remove` on `Arrived`. If `MoveTo` is rejected or times out, `Remove` at once.
    No seat or player change. Báo is never seated in this branch, so no seat can be left `Reserved`. Then event `Done`.
  - **`OPEN_INVESTIGATE`:** `IInvestigateSession.Start(NPC_BAO)`; if it returns `false`, warning and `D1_BAO_REQUEST` starts again. On
    `Exited`, `D1_BAO_REQUEST` starts again.
  - **Recovery (abort or failure; DL-476):** (1) discard the queued commands; (2) if a transfer is pending, `CancelTransfer`; if the seat is
    `Reserved` for Báo, `Release(seat, Báo)`; a stand-up already running is left to finish (Player owns its StandingUp lock and its
    `Release`), so the player ends standing with no seat, which is valid; (3) `IInvestigateSession.Exit()` if active; (4) `IThoughtView.Hide()`
    if it shows the event's thought; (5) dispose the event's own mode and lock handles (`ExitAllOwnedBy` / `ReleaseAllOwnedBy`, DL-436;
    the `GameStateHost` safety net, DL-438, stays the last resort); (6) `Stop` and `Remove` Báo; (7) event `Done` with the outcome logged
    as aborted/failed (no retry: a second run could repeat choice effects). **No StoryState / Merit rollback** (DL-483): Branch A's outcome
    is never written before the transfer succeeds, and Branch B / Expose flags match what happened (the player keeps the seat).
    ~~Flags and Merit applied at choice time are not rolled back; see TA-19 item 11.~~ *(r2 wording, superseded by DL-483.)*
    The recovery also runs from the event component's `OnDisable` (DL-436 rule 5).
- **Station-arrival stub (DL-474, PROVISIONAL):** until P1-40 exists, a DevTools stub reports station index 1 to the EventDirector
  (configurable delay or debug key). P1-40 later raises `StationArrived(int)` (§9 pseudocode) and the EventDirector host subscribes to it
  instead; the Báo condition (index 1) does not change.
- **Seat-transfer cancel (DL-472):** `SeatRegistry.CancelTransfer(seat, npc)` is an implementation member, not on `ISeatSystem`. Proposed
  behaviour: accepted only while the transfer is pending (player still seated, pending holder = `npc`); it clears the pending holder and frees
  the NPC to take another seat; no `SeatChanged` (state and occupant do not change). After the player's `Release` the seat is `Reserved`
  for the NPC, and the NPC gives it up through the existing `Release(seat, npc)`.

## Change log

| Version | Date | Change | Approved by |
|---|---|---|---|
| v0 (draft) | 2026-11-18 | Initial proposal from P1-06 scope and handoff responsibility rules | not approved |
| v0.1 (draft) | 2026-11-18 | Applied the clarification round: gameplay row only; stand-first transfer with a proposed `CompleteTransfer`; W/S/A/D player contract; Báo triggered by station arrival (`StationArrived`); `D1_KHANH_CONNECTED`; composite flags; Merit values as baselines; Ending 2 +1 as a choice effect; Timer/journey parallel; Day End sequence; fixed Ending 2 viewpoint; no Dialogue camera. Direction marked PROPOSED (DL-301 – DL-303) | direction approved (PROVISIONAL); contracts not approved |
| v0.1 (draft, edit) | 2026-11-19 | Comments only, no signature change. `IDialogueView.AdvanceRequested`: click / Space / Enter (DL-417; this replaces a same-day edit based on DL-406). §4: interaction raycasts include layers `NPC` and `Interactable` (DL-418) | contracts not approved |
| v0.2 (draft) | 2026-11-20 | Contracts written as compiling C# (P1-06 work package with P1-07, branch `feature/p1-06-07-core-foundation`). Handle-stack modes (user-chosen baseline) with mode-owned locks; `Transition` reason kept (GDD §4.5 mandatory transitions; used by Cutscene); `DayEnd` reason removed (no source requires it yet); `LockStateChanged` removed (no consumer). Typed IDs. Seat: `OccupantRef` → `SeatOccupant`; `NotifyStandUpCompleted` replaced by Player's `Release`; `RejectedLocked` removed (lock checks belong to Player/router); added `IsRegistered`, `TryGetPlayerSeat`, `RejectedAlreadySeated`/`RejectedNotOccupant`/`RejectedUnknownSeat`. Player: `IPlayer` (`CurrentSeat`, `InteractionOrigin`, `RequestStandUp`). Interaction: targets describe themselves (no `OnInteract`), `PickPriority` deferred to GD-05, one `InteractionResult` enum, `INotificationService` dropped. Dialogue: `StartDialogue` (not `Start`), `Abort`, `DialogueEndedArgs` with reason, `DialogueStarted` dropped, effects as a serializable struct. Merit: `Award` returns a result; totals/breakdown deferred. Camera: `Push` returns an `IDisposable` handle. Journey/Ending/DayEnd/Investigate/NPC mover stay pseudocode | contracts not approved; review items in [TA-14](../Design/OPEN_QUESTIONS.md#ta-14) |
| v0.2 (draft, edit) | 2026-11-20 | Comments only, no signature change (read-only audit findings). `GameMode.Cutscene`: "Cutscene = mandatory transition" labeled INFERRED and its mapping to `InputLockReason.Transition` labeled PROPOSED. `ITimer`: Cutscene removed from the CONFIRMED pause list and labeled INFERRED | approved by the user |
| **v1 (frozen)** | 2026-11-20 | **Contracts frozen** (v0.2 content including the comment edit; no signature change). Documentation only: status header; v1 decisions referenced (DL-433 – DL-440); §2 host placement deferred (DL-439) and safety net in all builds (DL-438); §3 StandingUp blocks clicks (DL-437); §5 dialogue concurrency note with the EventDirector `RejectedAlreadyRunning` reaction kept TBD. INFERRED / PROPOSED / TBD labels unchanged | **approved by the user (DL-433)** |
| **v1.1 (frozen)** | 2026-11-20 | From the P1-26 / P1-27 work package (branch `feature/p1-26-27-story-state-merit`). **Additive only, no v1 member changed.** (1) §6: condition expression syntax filled in (`!`, `&&`, `||`, parentheses; precedence NOT > AND > OR); `IConditionEvaluator` comment updated. (2) §8: `IMeritLedger` gains `TotalEarned`, `TotalLost`, `Breakdown`, `HasAwarded`; new `MeritEntry`. (3) §7: implementation notes (computed composite flags, categories, debug view); no interface change. Award ID strings approved (DL-444). v1 remains the previous frozen baseline | **approved by the user (DL-442; TA-15)** |
| **v1.2 (frozen)** | 2026-11-20 | From P1-24 (branch `feature/p1-24-dialogue-data-loader`). **Additive; no v1.1 member changed.** §5: storage format JSON TextAssets (DL-447, decided); schema rules (first node = start; `next` xor `choices`; required fields; loops allowed; unreachable = warning); SetFlag `value` required and explicit, read as text (`"true"`/`"false"`), no default (DL-448); Command `args` stays one optional string (DL-448); objects/arrays in text fields rejected. New types `DialogueDefinition`, `DialogueNode`, `DialogueChoice`, `DialogueLoader`, `DialogueLoadResult`, `DialogueIssue`, `DialogueLibrary` (+ JSON mirror types). **At approval the shared contract was limited to the schema, its validation rules and `DialogueDefinition` / `DialogueNode` / `DialogueChoice` (reusing `DialogueEffect`); `DialogueLoader`, `DialogueLoadResult`, `DialogueIssue`, `DialogueLibrary` and the JSON mirror types are P1-24 implementation details.** v1.1 remains the previous frozen baseline | **approved by the user (DL-450; TA-16)** |
| **v1.3 (frozen)** | 2026-11-20 | From the P1-21 / P1-22 / P1-23 / P1-25 work package (branch `feature/p1-21-22-23-25-dialogue-system`). **Additive; no v1.2 member changed.** New §11: `INotificationView`, `IThoughtView` (close PROPOSED, GD-08 open), `UiPointerGuard.IsOverUi` and the P1-19 rule to ignore world clicks over UI. §5: P1-25 runner implementation notes (implements v1 `IDialogueRunner` and is driven by v1 `IDialogueView` events; no contract change). **At approval the scope was reviewed: `UiPointerGuard` was taken out of the shared contract and kept as a P1-21 implementation detail; v1.3 keeps the rule "world picking ignores clicks over UI". Thought close confirmed (DL-455, GD-08 resolved).** v1.2 remains the previous frozen baseline | **approved by the user (DL-453; TA-17)** |
| v1.4 (draft) | 2026-11-21 | From Phase 1 of the Báo package (branch `feature/p1-28-33-bao-first-event-investigation`, DL-468). **Additive proposal only; no v1 – v1.3 member, rule or label changed.** New §12: `INpcMover`, `SpotState`, `SpotResult`, `IInvestigateSession`, `EventRunState` (refined from the §10 pseudocode, differences listed in §12); usage rules for the command queue after `DialogueEnded` (DL-473), the station-arrival stub (DL-474) and the implementation-only `SeatRegistry.CancelTransfer` (DL-472). Header: v1.4 status line and a status note that PR #9 / PR #10 are merged (documentation only). No C# file yet | **not approved** (direction approved, DL-470; freeze pending, TA-19 item 1) |
| v1.4 (draft r2) | 2026-11-21 | After the user's Phase 1 review (DL-475 – DL-479). **Still additive; v1 – v1.3 unchanged.** §12 r1 superseded: `SpotState.Connected` removed (out of scope; may be appended later); `SpotResult.ConsumedAttempt` = true only for an incorrect investigation that used an attempt of a limited budget; `INpcMover.Arrived` only for the current move, never stale, never raised inside `MoveTo`; `IInvestigateSession.CanInvestigate` added; `BeginHold` blocks only non-clue spots at zero attempts (DL-478; r1 blocked every spot); no Merit dependency stated; Focus View minimum-surface review; command queue: `Aborted` discards pending transitions (DL-476); command and event safety steps and recovery (DL-479, PROPOSED steps) | **not approved** (freeze pending, TA-19 item 1) |
| **v1.4 (frozen)** | 2026-11-21 | Final Phase 1 approval. **Additive; no v1 – v1.3 member, rule or label changed.** Frozen text = draft r2 plus the required correction: Branch A's `D1_BAO_SEAT_GIVEN` and `D1_MERIT_BAO_SEAT_GIVEN` are written only after `CompleteTransfer` returns `Accepted` (DL-483; overrides the §8 "Awarded by" entry for that award, §8 text unchanged); command IDs filled in (DL-481, §6 TBD for Báo); `RejectedAlreadyRunning` reaction decided for Báo (DL-482, §5 TBD); safety steps approved, timeouts configurable (DL-484). Header: document status v1.4. §12 heading shortened (link anchor `#12-báo-package-contracts-v14`). v1.3 remains the previous frozen baseline | **approved by the user (DL-480; TA-19)** |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no contract change.** Phase 2 of the Báo package (P1-29, P1-28) wrote the v1.4 C# files `INpcMover.cs` and `EventRunState.cs` with the frozen text (on the branch, not committed). Status notes added to the header and to §12 (the "nothing is implemented yet" wording is kept and annotated). Record: ARCHITECTURE_HISTORY §1.11 | not needed (no contract change) |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no contract change.** Phase 3 of the Báo package (P1-30) wrote the v1.4 C# files `SpotState.cs`, `SpotResult.cs` (with a constructor; members as frozen) and `IInvestigateSession.cs` (branch `feature/p1-30-investigate-logic`, not committed). Status notes added to the header and to §12. Record: ARCHITECTURE_HISTORY §1.12 | not needed (no contract change) |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no contract change.** P1-31 (Focus View) and P1-32 (Báo dialogue and spot data) built on branch `feature/p1-30-investigate-logic`, not committed; they use `IInvestigateSession` and the DL-481 command IDs unchanged. Status note added to §12. Record: ARCHITECTURE_HISTORY §1.13 | not needed (no contract change) |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no contract change.** P1-33 implemented the §12 usage rules (command queue, step table, recovery, Branch A outcome timing) in `BaoEventFlow` and `StorySystemsHost`, with the implementation-only `SeatRegistry.CancelTransfer` (DL-472). Record: ARCHITECTURE_HISTORY §1.14 | not needed (no contract change) |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no contract change.** The integrated slice (DL-488 – DL-493) uses the frozen interfaces unchanged (`IStoryState`, `IMeritLedger`, `ISeatSystem`, `INpcMover`, `IInvestigateSession`, `IDialogueRunner`, `IPlayer`, `GameMode`, `SeatRequestResult`) and adds only implementation classes. **Not updated, pending approval ([ST-10](../Design/OPEN_QUESTIONS.md#st-10) item 7):** the §7 sentence on approved flag IDs and the §8 award table, which do not yet list the five Quân / girl flags (DL-489) or `D1_MERIT_QUAN_SEAT_GIVEN` / `D1_MERIT_GIRL_WARNED`. §9 `ITrainJourney` stays PROPOSED pseudocode; `TrainJourney` is an implementation class, not that contract. Record: ARCHITECTURE_HISTORY §1.15 | not needed (no contract change); the §7 / §8 text update needs approval |
| v1.4 (status note) | 2026-11-21 | **Documentation only; no member change.** DL-495 (user) replaces the §12 attempt rule (DL-471 / DL-478) with one daily budget of 3 completed investigations shared by every NPC; clues use it and are blocked at 0; `RemainingAttempts` is the day's remaining budget, also while inactive; `ConsumedAttempt` is true for every limited completion. The §12 text and the comments in `IInvestigateSession.cs` / `SpotResult.cs` still describe the old rule and are **not edited** (frozen); their update waits for approval ([ST-11](../Design/OPEN_QUESTIONS.md#st-11) item 1). Record: ARCHITECTURE_HISTORY §1.15 (feedback round) | the §12 text update needs approval |
| v1.4 (additive note) | 2026-12-11 | **Additive; no member changed.** DL-567: optional `IDialogueChoiceCostView` (§5) beside `IDialogueView` for the "-1 ga" choice mark; `IDialogueView` unchanged | approved by the user (DL-567) |
