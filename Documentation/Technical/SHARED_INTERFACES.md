# Shared Interfaces (P1-06)

> **Document status: DRAFT v0.1, NOT FROZEN.** Preparation for [P1-06](../Planning/Prototype1/TASK_REFERENCE.md#p1-06).
> - **CONFIRMED** = a responsibility rule, data item or event name stated in a source, or decided by the user (DECISION_LOG).
> - **PROVISIONAL** = the user-approved technical direction: GameState owns modes (DL-301); C# events with Inspector wiring (DL-302);
>   ScriptableObjects for configurable data (DL-303). This is a direction, not a frozen contract.
> - Every **signature, type and payload** below is **PROPOSED** pseudocode. **No C# files exist yet.**
> - The contracts become "v1 frozen" only after the user approves them. After that, every change is recorded in the
>   [change log](#change-log) (P1-06 acceptance: "Mọi thay đổi contract sau khi thống nhất đều được trao đổi và ghi nhận").
> - Open decisions that affect these contracts: [GD-05](../Design/OPEN_QUESTIONS.md#gd-05), [GD-06](../Design/OPEN_QUESTIONS.md#gd-06),
>   [GD-09](../Design/OPEN_QUESTIONS.md#gd-09), [GD-10](../Design/OPEN_QUESTIONS.md#gd-10), [GD-11](../Design/OPEN_QUESTIONS.md#gd-11),
>   [GD-12](../Design/OPEN_QUESTIONS.md#gd-12), [ST-01](../Design/OPEN_QUESTIONS.md#st-01), [ST-06](../Design/OPEN_QUESTIONS.md#st-06).

## P1-06 scope (CONFIRMED, from the handoff)

Interfaces between: Player ↔ Seat; Player ↔ Interaction; GameState ↔ control systems; Interaction ↔ Dialogue;
Dialogue ↔ StoryState/Merit; Dialogue ↔ EventDirector; Investigate ↔ Camera; Timer ↔ GameState.

Minimum shared data: player interaction origin / current seat; seat ID / state / occupant; interaction target;
dialogue ID / NPC context; condition / effect / command; Story Flag ID; Merit award ID; event payload.

Shared events: `ModeChanged`, `PlayerFirstSit`, `SeatChanged`, `InteractionRequested` / `InteractionRejected`,
`DialogueEnded` ("nếu cần").

## Source-of-truth table (CONFIRMED rules)

| Data | Single owner | Others may |
|---|---|---|
| Game mode, input locks | GameState / InputLock (P1-07; DL-301 PROVISIONAL) | read, acquire/release locks via API |
| Seat state and occupant (**gameplay row only**, DL-201) | SeatSystem (P1-18) | request occupy/release/transfer, read |
| Player's current seat | Player holds a **reference** `CurrentSeat`, set from SeatSystem results | read |
| Player pose/state | Player (P1-13/14) | read |
| Stamina | Stamina (P1-15) | read |
| Story flags | StoryState (P1-26) | read, set via API/effects |
| Merit | MeritLedger (P1-27) | award by award ID, read totals |
| Event trigger state | EventDirector (P1-28) | – |
| Spot state, hold progress | Investigate logic (P1-30) | read (views) |
| Camera view | Camera (P1-16/17) | push/pop override |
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
- **PROPOSED API:**
  ```csharp
  enum SeatState { Free, OccupiedByPlayer, OccupiedByNpc, Reserved }   // states CONFIRMED (P1-18, GDD §5.5)
  readonly struct SeatId { string Value; }                             // "T1-04"; 01–12 left→right (DL-109, DL-205 BASELINE)

  interface ISeatSystem {
      SeatState GetState(SeatId seat);
      OccupantRef GetOccupant(SeatId seat);           // null when Free
      Vector2 GetAnchorPosition(SeatId seat);
      SeatRequestResult TryOccupy(SeatId seat, OccupantRef who);
      SeatRequestResult Release(SeatId seat, OccupantRef who);
      // Transfer from the seated player to an NPC (DL-208):
      // 1) BeginTransfer → seat marked Reserved for `to`; Player is asked to stand.
      // 2) Player calls NotifyStandUpCompleted → player leaves the seat.
      // 3) NPC Mover moves `to` to the anchor; CompleteTransfer → OccupiedByNpc.
      SeatRequestResult BeginTransfer(SeatId seat, OccupantRef to);
      void NotifyStandUpCompleted(OccupantRef who);   // called by Player (P1-14)
      void CompleteTransfer(SeatId seat, OccupantRef to);
      event Action<SeatChangedArgs> SeatChanged;      // seat, oldState, newState, oldOccupant, newOccupant
      event Action<SeatId> PlayerFirstSit;            // once per run; semantics with seated start TBD (GD-09)
  }
  enum SeatRequestResult { Accepted, RejectedOccupied, RejectedReserved, RejectedInvalid, RejectedLocked }

  interface IPlayerSeating {                          // Player side (P1-13/P1-14)
      SeatId? CurrentSeat { get; }
      event Action StandUpCompleted;                  // after W hold + stand-up duration
      void SitOn(SeatId seat);                        // called after SeatSystem accepted the request
  }
  ```
- **Unresolved:** the `Reserved` step during transfer is a PROPOSED mechanism; S seat selection and click-to-sit (GD-10); the
  standing point after giving up the seat (GD-11); `PlayerFirstSit` for the initial seat (GD-09).

## 2. Game state and InputLock

- **Responsibility (CONFIRMED + PROVISIONAL DL-301):** one module owns modes (Gameplay, Dialogue, FocusView, Cutscene/Ending, plus
  transitions) and reason-based locks. Several systems can lock at once without overriding each other. Closing a UI restores the
  previous gameplay mode and never leaves input locked. No story content here. The Player state machine reacts to `ModeChanged` and
  does not set global modes *(INFERRED from DL-301)*.
- **Example reasons (CONFIRMED):** Dialogue, FocusView, StandingUp, Ending (GDD §4.5 adds mandatory transitions).
- **PROPOSED API:**
  ```csharp
  enum GameMode { Gameplay, Dialogue, FocusView, Cutscene, Ending }
  enum InputLockReason { Dialogue, FocusView, StandingUp, Ending, Transition, DayEnd }

  interface IGameState {
      GameMode Mode { get; }
      void EnterMode(GameMode mode, object owner);   // previous mode restored on ExitMode
      void ExitMode(GameMode mode, object owner);
      event Action<GameMode, GameMode> ModeChanged;  // (previous, current)
  }
  interface IInputLock {
      LockHandle Acquire(InputLockReason reason, object owner);
      void Release(LockHandle handle);               // other locks stay active
      bool IsLocked { get; }
      bool IsLockedBy(InputLockReason reason);
      event Action<bool> LockStateChanged;
  }
  ```
- **Unresolved:** modes as a stack vs derived from locks (implementation detail for P1-07).

## 3. Mode-change reactions

| Consumer | Reaction | Status |
|---|---|---|
| Timer (P1-39) | Pause in Dialogue, FocusView, Ending and mandatory transitions; resume in gameplay | CONFIRMED |
| Stamina (P1-15) | No drain/regen in Dialogue, FocusView, Ending | CONFIRMED |
| Player (P1-12/13) | No movement or hold-to-stand while input is locked; a seated player stays seated through Dialogue/Investigate | CONFIRMED |
| Camera (P1-17) | Restores the previous view when a FocusView/Ending override is popped. No Dialogue camera view in P1 (DL-217) | CONFIRMED |

All consumers subscribe to `ModeChanged` (C# event, DL-302 PROVISIONAL).

## 4. Interaction (Player ↔ Interaction ↔ handlers)

- **Responsibility (CONFIRMED):** picking finds the exact target under the pointer and shows hover; interactive NPCs are highlighted,
  cameo/background NPCs and the decorative row are not. The router checks the lock and range (from the player, or the Seat Anchor when
  seated) and then dispatches or requests the Too Far toast "Nhân vật đang ở quá xa." No auto-target, no auto-walk, no E key.
  No new NPC click while an interaction runs (GDD §4.5). No interaction through large obstacles (GDD §5.3).
- **Layers (PROVISIONAL, DL-418):** interaction raycasts include **`NPC`** (clickable NPCs stay on their own layer) and **`Interactable`**
  (gameplay seats, clickable props). `Decorative`, `World` and `Player` are never pick targets (`World` may still act as an obstacle for a line-of-sight check, GD-05).
- **PROPOSED API:**
  ```csharp
  enum InteractableKind { Npc, Seat, Other }
  interface IInteractable {
      string Id { get; }
      InteractableKind Kind { get; }
      bool IsInteractable { get; }                  // cameo/background = false
      int PickPriority { get; }                     // NPC above seat (rule TBD, GD-05)
      Vector2 Position { get; }
      void OnInteract(InteractionContext ctx);
  }
  struct InteractionContext { Vector2 Origin; SeatId? PlayerSeat; }
  event Action<IInteractable> HoverChanged;
  event Action<IInteractable> InteractionRequested;
  event Action<IInteractable, RejectReason> InteractionRejected;  // TooFar, Locked, NotInteractable, Blocked
  interface INotificationService { void Show(string messageKey); }
  ```
- **Unresolved:** range value (1.5× width vs r ≈ 3.4u), seat-click rules, overlap priority ([GD-05](../Design/OPEN_QUESTIONS.md#gd-05)); whether seats are clickable at all (GD-10).

## 5. Dialogue data and runner communication

- **Responsibility (CONFIRMED):** the runner starts/advances/chooses/ends. On start it stores the NPC context and previous state and locks input.
  It filters choices by StoryState conditions, runs effects only when a choice is picked, and on end releases the lock and restores state (including seated).
  The UI only displays and forwards input. EventDirector handles world actions, not dialogue text. **Báo's dialogue is started by
  EventDirector, not by a click** (DL-209).
- **Data schema (fields CONFIRMED by P1-24; storage format TBD, [TA-05](../Design/OPEN_QUESTIONS.md#ta-05)):**
  ```jsonc
  { "dialogueId": "<id>", "nodes": [
      { "id": "n1", "speaker": "<speaker>", "text": "<approved GDD text>", "next": "n2" },
      { "id": "n2", "speaker": "<speaker>", "text": "<approved GDD text>",
        "choices": [ { "text": "<approved GDD text>", "condition": "<expr or empty>",
                       "effects": [ { "type": "SetFlag", "flag": "<flag id>", "value": true },
                                    { "type": "AwardMerit", "awardId": "<award id>" },
                                    { "type": "Command", "command": "<registered command>", "args": {} } ],
                       "next": null } ] } ] }
  ```
  Placeholders only, **not** real content. Real text comes verbatim from GDD §8.1, §8.8, §8.9, §9.1.
- **Runner ↔ view contract (PROPOSED; resolves the P1-22 ↔ P1-25 cycle):**
  ```csharp
  interface IDialogueView {
      void ShowLine(string speaker, string text);
      void ShowChoices(IReadOnlyList<string> choiceTexts);
      void Hide();
      event Action AdvanceRequested;          // click / Space / Enter (DL-112, DL-417)
      event Action<int> ChoiceSelected;       // left click
  }
  interface IThoughtView { void ShowThought(string text); event Action Closed; }   // close rule TBD (GD-08)
  interface IDialogueRunner {
      bool IsRunning { get; }
      void Start(string dialogueId, DialogueContext ctx);
      void Advance(); void Choose(int index); void End();
      event Action<string> DialogueStarted;
      event Action<string> DialogueEnded;
  }
  ```

## 6. Conditions and effects

- **CONFIRMED:** conditions are AND/OR/NOT expressions over Story Flags, evaluated by StoryState. Effects: set a Story Flag,
  award Merit by award ID, call a registered command.
- **PROPOSED:**
  ```csharp
  interface IConditionEvaluator { bool Evaluate(string expression); }   // e.g. "D1_BAO_WATCH_FOUND && !D1_BAO_EXPOSED"
  interface ICommandRegistry {
      void Register(string commandId, Action<CommandArgs> handler);
      void Execute(string commandId, CommandArgs args);
  }
  ```
- **Unresolved:** expression syntax; list of command IDs (P1-28/P1-33/P1-35).

## 7. StoryState and flags

- **CONFIRMED:** single source of truth; Get/Set; Changed event; only approved flag IDs: DL-114 plus `D1_KHANH_CONNECTED` (DL-215);
  session-only storage for P1; debug view. Composite flags (DL-123):
  `D1_KHANH_STORY_DISCOVERED` = `D1_KHANH_PROPOSAL_INFO` OR `D1_KHANH_MEETING_INFO`;
  `D1_GF_STORY_DISCOVERED` = `D1_GF_MEETING_INFO` OR `D1_GF_STUDY_ABROAD` OR `D1_GF_BREAKUP_INTENT`.
- **PROPOSED:**
  ```csharp
  interface IStoryState {
      bool Get(string flagId);
      void Set(string flagId, bool value);   // rejects unknown flag IDs (logs an error)
      event Action<string, bool> FlagChanged;
  }
  ```
  INFERRED: all flags are booleans.
- **Unresolved:** what sets `D1_KHANH_CONNECTED` ([ST-01](../Design/OPEN_QUESTIONS.md#st-01)); composite flags stored vs computed (implementation detail);
  [ST-07](../Design/OPEN_QUESTIONS.md#st-07).

## 8. Merit award IDs

- **CONFIRMED rules:** each award ID applies once; Daily Merit = Earned − Lost; Investigate never awards; the threshold of 7 belongs to Day End.
  **Ending 2's +1 is awarded when "Thôi, đừng buồn" is chosen**, even if the scene never plays (DL-214). It is therefore a dialogue choice
  effect, not an Ending trigger effect *(INFERRED consequence)*.
- **BASELINE FOR TESTING values (DL-213)** with **PROPOSED award IDs** (no source defines the ID strings):

  | Proposed award ID | Baseline value | Awarded by |
  |---|---|---|
  | `D1_MERIT_BAO_SEAT_GIVEN` | +1 | Báo branch A choice effect (P1-33) |
  | `D1_MERIT_KHANH_ENDING_1` | +3 | Ending 1 choice "Hãy cầu hôn cô ấy đi" (P1-35/P1-36) |
  | `D1_MERIT_KHANH_ENDING_2` | +1 | Choice "Thôi, đừng buồn" (P1-35; DL-214) |

  Values live in a ScriptableObject (DL-303), not in code.
- **PROPOSED API:**
  ```csharp
  interface IMeritLedger {
      bool AwardOnce(string awardId);                 // false if already awarded or unknown
      int TotalEarned { get; } int TotalLost { get; }
      int DailyMerit { get; }
      IReadOnlyList<MeritEntry> Breakdown { get; }
      event Action<int> DailyMeritChanged;
  }
  ```
- **Unresolved:** Ending 2 played without the choice; choice made but An Phú not reached; Ending 1 after the choice ([ST-06](../Design/OPEN_QUESTIONS.md#st-06)).

## 9. Timer, Journey, Ending and Day End events

- **CONFIRMED:** the Timer and the journey run **in parallel** (DL-210); duration configurable. The Timer pauses per §3, never goes negative,
  expires once. The journey has 14 stations in order (DL-119). **Arrival at the station after Bến Thành triggers Báo** (DL-209). At An Phú,
  Ending logic evaluates Ending 2 (DL-118, DL-123); the journey continues after any ending (DL-211). Day End sequence (DL-212):
  **Timer 0 → ongoing transitions finish → train reaches Bến xe Suối Tiên → Day End**, which stops new events, computes Daily Merit and eligibility (threshold 7).
- **PROPOSED events and API:**
  ```csharp
  interface ITimer {
      float RemainingSeconds { get; } bool IsRunning { get; }
      event Action TimerStarted; event Action TimerPaused; event Action TimerResumed;
      event Action TimerExpired;                       // fires once
  }
  interface ITrainJourney {
      int CurrentStationIndex { get; } string CurrentStationName { get; }
      event Action<int> StationArrived;                // index 1 = Nhà hát Thành phố → EventDirector starts Báo (DL-209)
      event Action<int> StationChanged;
      event Action ArrivedAtAnPhu;
      event Action ArrivedAtFinalStation;
  }
  enum KhanhAdvice { DontBeSad /* "Thôi, đừng buồn" → Ending 2 direction */, AdviseProposal /* "Hãy cầu hôn cô ấy đi" → Ending 1 */ }
  enum StoryEndingId { KhanhEnding1, KhanhEnding2 }
  interface IEndingController {
      void SubmitAdvice(KhanhAdvice advice);           // from P1-35 choice effects (Merit is awarded by the choice itself)
      event Action<StoryEndingId> EndingTriggered;     // → staging (P1-37/38), Camera override
      void NotifyStagingFinished(StoryEndingId id);
  }
  struct DayResult { int DailyMerit; int Threshold /*7*/; bool Eligible; }
  interface IDayEnd { event Action<DayResult> DayEnded; }
  ```
- **Unresolved:** when the Timer starts ([GD-09](../Design/OPEN_QUESTIONS.md#gd-09)); how Timer expiry and final-station arrival line up, and
  station timing ([GD-06](../Design/OPEN_QUESTIONS.md#gd-06)). No timing behaviour is invented here.

## 10. Other contracts named by P1-06 / dependent tasks

```csharp
// Camera override (P1-17; "PushOverride/PopOverride hoặc cơ chế tương đương" CONFIRMED).
// Ending 2 pushes a FIXED scripted window viewpoint from config (DL-216); the point itself is TBD (GD-12).
interface ICameraOverride { OverrideHandle Push(CameraTarget target); void Pop(OverrideHandle handle); }

// Investigate (P1-30; Start/BeginHold/Cancel/Complete/Exit "hoặc tương đương" CONFIRMED;
// spot states Unseen/Available/Investigated/Connected CONFIRMED). The view contract resolves the P1-30 ↔ P1-31 cycle.
interface IInvestigateSession {
    void Start(string npcId); void BeginHold(string spotId); void CancelHold(); void Exit();
    event Action<string, SpotState> SpotStateChanged;
    event Action<string, float> HoldProgressChanged;      // 0..1
    event Action<string, string> SpotCompleted;           // spotId, thought text
    event Action Exited;
}

// NPC mover (P1-29; MoveTo/Stop/OnArrived "hoặc tương đương" CONFIRMED). Horizontal along the aisle (INFERRED from DL-202).
interface INpcMover { void MoveTo(string npcId, Vector2 target); void Stop(string npcId); event Action<string> Arrived; }

// EventDirector (P1-28; event ID, trigger, condition, state not-run/running/done, command handler CONFIRMED).
// Báo's trigger = ITrainJourney.StationArrived(1) (DL-209), not PlayerFirstSit.
enum EventRunState { NotRun, Running, Done }
```

## Change log

| Version | Date | Change | Approved by |
|---|---|---|---|
| v0 (draft) | 2026-11-18 | Initial proposal from P1-06 scope and handoff responsibility rules | not approved |
| v0.1 (draft) | 2026-11-18 | Applied the clarification round: gameplay row only; stand-first transfer with a proposed `CompleteTransfer`; W/S/A/D player contract; Báo triggered by station arrival (`StationArrived`); `D1_KHANH_CONNECTED`; composite flags; Merit values as baselines; Ending 2 +1 as a choice effect; Timer/journey parallel; Day End sequence; fixed Ending 2 viewpoint; no Dialogue camera. Direction marked PROVISIONAL (DL-301 – DL-303) | direction approved (PROVISIONAL); contracts not approved |
| v0.1 (draft, edit) | 2026-11-19 | Comments only, no signature change. `IDialogueView.AdvanceRequested`: click / Space / Enter (DL-417; this replaces a same-day edit based on DL-406). §4: interaction raycasts include layers `NPC` and `Interactable` (DL-418) | contracts not approved |
