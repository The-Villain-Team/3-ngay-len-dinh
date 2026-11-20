# Shared Interfaces (P1-06)

> **Document status: v1.3, FROZEN (approved by the user, 2026-11-20, [DL-453](../Design/DECISION_LOG.md)).** v1.3 is an additive
> extension of **v1.2** (frozen 2026-11-20, [DL-450](../Design/DECISION_LOG.md); P1-24, merged into `main` via PR #8), which stays the
> previous frozen baseline. Earlier baselines: **v1.1** (DL-442; P1-26 / P1-27, PR #7) and **v1** (DL-433; P1-06 / P1-07, PR #6).
> Deliverable of [P1-06](../Planning/Prototype1/TASK_REFERENCE.md#p1-06) (original owner: Member B). The v1.3 additions come from the
> Dialogue & UI work package (branch `feature/p1-21-22-23-25-dialogue-system`, not yet committed or merged).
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
> - Open decisions that affect these contracts: [GD-05](../Design/OPEN_QUESTIONS.md#gd-05), [GD-06](../Design/OPEN_QUESTIONS.md#gd-06),
>   [GD-09](../Design/OPEN_QUESTIONS.md#gd-09), [GD-10](../Design/OPEN_QUESTIONS.md#gd-10), [GD-11](../Design/OPEN_QUESTIONS.md#gd-11),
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
  **Which seat S sits on, and whether clicking a seat also sits, are TBD ([GD-10](../Design/OPEN_QUESTIONS.md#gd-10)).**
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
- **Unresolved:** range value (1.5× width vs r ≈ 3.4u), obstacle check, overlap priority ([GD-05](../Design/OPEN_QUESTIONS.md#gd-05));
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
  ```
  `Advance`/`Choose` are not public runner methods: the runner reacts to the view's events. `IThoughtView` (v0.1) is left for P1-23/P1-30
  (close rule TBD, GD-08), since no P1-06 pair needs it. *(v1.3: `IThoughtView` added as a shared contract in §11; close rule
  DL-455.)*
- **Lifecycle rule (PROPOSED):** the runner exits its Dialogue mode in every end path: completion, `Abort`, an exception while running
  effects (`finally`), and its own `OnDisable`.
- **Concurrency:** one dialogue at a time is guaranteed by the runner (`StartDialogue` → `RejectedAlreadyRunning`), **not** by the mode
  stack, which allows the same mode twice. Clicks during a dialogue are already rejected by the router (input lock). **TBD:** what
  EventDirector does when `StartDialogue` returns `RejectedAlreadyRunning` (e.g. Báo's station event while another dialogue runs:
  wait for `DialogueEnded`, retry or skip). Decided in P1-28 / P1-33 with [GD-11](../Design/OPEN_QUESTIONS.md#gd-11); the contract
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
