# Dev Notes: how to change the systems (cheat sheet)

> Working notes for whoever edits code (people and Claude). Goal: change a system without re-reading its source.
> **Rule:** when you change a system's public API, hooks or gotchas, update its block here in the same task. Wrong notes are
> worse than none. Keep each block short; the "why" lives in DECISION_LOG, contracts in SHARED_INTERFACES, the system map in
> ARCHITECTURE §1. Last checked: 2026-11-22 (DL-503).

Paths are relative to `Game/Assets/_Project/`. Namespace root: `CongQuaExpress.*`, one assembly (`Scripts/CongQuaExpress.Game.asmdef`).

## Contents
[Composition](#composition) · [Story flow recipe](#story-flow-recipe) · [EventDirector](#eventdirector) · [Dialogue](#dialogue) ·
[NPC clicks](#npc-clicks) · [Investigate](#investigate) · [Seats](#seats) · [Player](#player) · [NPCs](#npcs) ·
[Story state, Merit, time](#story-state-merit-time) · [Camera, thought, modes](#camera-thought-modes) · [HUD](#hud-temporary-dl-504) · [Adding content](#adding-content) ·
[Tests](#tests) · [Tooling](#tooling)

## Composition
- `Systems/StorySystemsHost.cs` (MonoBehaviour, execution order −50) builds **everything story-related** in `Build()`: StoryState,
  Merit, EventDirector, TrainJourney, DialogueRunner, InvestigateSession/Budget, `NpcDialogueHandler`, every `*EventFlow`,
  `SeatChangeConfirmation`. `Update()` ticks the director, then each flow's `Tick(dt)`. `OnDestroy` disposes in reverse.
- Flows are **plain C#** (constructor injection, `IDisposable`) so EditMode tests can build them without a scene.
- A flow is created only if its NPC exists in the scene (`FindActor(npcId)`; null otherwise, so other scenes keep working).
- Host Inspector arrays (scene data, edit in the Editor): `_dialogueFiles`, `_spotFiles`, `_npcDialogues` (NPC → click dialogue).
- Test scene: `Scenes/Test/BaoEvent_Test.unity` (the whole Day 1 slice).

## Story flow recipe
Pattern used by `BaoEventFlow`, `QuanEventFlow`, `GirlSeatChangeFlow`, `WorkerEventFlow`:
1. `public static readonly NpcId X`, `DialogueId`s; a `XxxStep` enum (append new values at the end).
2. Constructor: `director.Register(new EventDefinition(EventIds.Xxx, Begin, canStart: CanStart))`; optionally
   `director.RegisterDeferredCommand(new CommandId(CommandIds.Yyy), handler, oncePerRun)` (a dialogue `Command` effect triggers it
   after the dialogue ends); subscribe `runner.DialogueEnded`, `mover.Arrived`.
3. `CanStart()` usually = `GameMode.Gameplay && !InputLock.IsLocked && !runner.IsRunning && !investigate.IsActive` (+ other events Done).
4. `Begin()`: validate everything **before** changing state; on a problem call `Fail(reason)` (logs a warning, charges no time).
5. Walks: `mover.MoveTo(npc, x)` + timeout in `Tick` (`EventConfig.ArrivalTimeoutSeconds`), on timeout `mover.Place`.
6. Cutscenes: `_gameState.EnterMode(GameMode.Cutscene, this)` → handle; camera `ICameraOverride.Push(view, this)` → handle.
7. `Finish(outcome)`: release handles (`ExitAllOwnedBy(this)`, `InputLock.ReleaseAllOwnedBy(this)`), `director.Complete(id, outcome)`,
   then `journey.Spend(EventConfig.Stations(...), reason, EventIds.Xxx)`.
8. Wire it in `StorySystemsHost.Build()` + `Update()` + `OnDestroy()`; add a test in `Tests/EditMode/JourneySliceTests.cs`.

Mini games (`ClockMinigameFlow`, `GamerKidFlow`): a plain-C# model + an `IXxxView` built in code on the UI canvas; a dialogue
`Command` effect starts it after the dialogue (mode Cutscene), the view calls back once, the flow sets a flag and starts the result
dialogue. Walk-in scenes (`KhangScamFlow`, `GamerKidFlow`): `Tick()` starts the dialogue whose `firstNode` is the scene when the
player is within an `EventConfig` x range; the host keeps the NPC non-interactive until `IntroDone`. Phone game numbers:
`PhoneSwordGame` constants; dev panel (F1) "Game điện thoại (nhóc)".

## EventDirector
`Systems/EventDirector.cs`. `Register`, `Trigger(id)`, `Complete(id, outcome)`, `GetState(id)` (NotRun/Running/Done),
`NotifyStationArrived(i)`, `Tick()`. **Events are not exclusive:** several can be Running; each `CanStart` must exclude conflicts
(e.g. the worker waits while `GirlSeatChange` is Running). IDs: `Systems/EventIds.cs`, `Systems/CommandIds.cs`.

## Dialogue
- JSON in `Data/Dialogue/*.json`: `dialogueId`, `nodes[]` with `id`, `speaker`, `text`, `next`, or `choices[]`
  (`text`, `next`, `condition` = a story flag, `effects[]`). Effect types: `SetFlag` (`flag`, `value`), `AwardMerit`, `Command`
  (`command`, `args`, e.g. `OPEN_INVESTIGATE` + NPC id). A choice without `next` ends the dialogue.
- `DialogueRunner.StartDialogue(id, new DialogueContext(npc, DialogueStartSource.X))` → `Started` / `RejectedAlreadyRunning` / …;
  `DialogueEnded(args)` with `args.Dialogue`, `args.Reason` (`Aborted` = not completed); `Abort()`.
- The loader's "cannot be reached" check starts from **`nodes[0]`** (plus `firstNode` / openings): keep the `start` node first in the file, or every node after a `firstNode` chain warns (and `EveryDay2Dialogue_LoadsWithoutIssues` fails).
- Openings (DL-503, optional file fields): `firstNode` = node shown the first time the dialogue starts in a run (the runner
  remembers started IDs; not saved); `openings[]` = `{ "condition", "node" }`, later starts use the first that holds, else `nodes[0]`.
  Used for first-impression / "I know who you are" thoughts (speaker `NVC (nghĩ)`), each copying the start node's choices.
- Pictures (DL-526): a node may have `"image": "<KEY>"`; `UI/DialogueImageView` (created by the story host, reads `Runner.CurrentNode`)
  shows it above the box while that node is on screen. Keys are drawn in code (placeholder): `CHU_TRAN_NOTEBOOK`. Add a key = a new
  `Build…()` in the view (or a sprite once real art exists).
- Rules (DL-501): every interactive NPC menu offers "Investigate"; topics return to the menu. Leaving (DL-506): no "Mà thôi."
  choice; a node with `"clickOutsideToLeave": true` ends the dialogue (Completed) on a click on the overlay outside the choices
  (`DialogueBoxView.ClickOverlay` → `IDialogueLeaveSource.LeaveRequested` → `DialogueRunner.RequestLeave()`; tests call `RequestLeave()`).
  `DialogueBoxView` draws the choice text `Investigate` as a magnifier icon above the box's right edge (DL-505); the data is unchanged.
- Talk time (DL-505): `Systems/TalkTimeRule` (built by the host) listens to `DialogueRunner.ChoicePicked` and charges 1 station when a
  clicked conversation ends after ≥ 2 topics (topic = choice whose path reaches another choice list). Excluded: seat-request dialogues.

## NPC clicks
`InteractionRouter.TryInteract` (range + input lock checks; only `NpcActor.IsInteractable`) → `InteractionRequested` →
`Dialogue/NpcDialogueHandler`: first `Intercept(npc)` (an event may consume the click, e.g. `GirlSeatChangeFlow.TryListen`),
else the `_npcDialogues` map. Leaving Investigate reopens the NPC's click dialogue. `NpcActor.SetInteractable(bool)` switches
clickability at runtime (Quân during the girl's listen step).

## Investigate
`Interaction/InvestigateSession`: `Start(npc)`, `BeginHold(spotId)`, `CancelHold()`, `Exit()`, `Tick(dt)`, `IsActive`;
events `Started`, `SpotCompleted`, `Exited(npc)`. Spots: `Data/Investigate/<NPC>.json` (`npcId`, `spots[]`: `id`, `region`,
`clue`, `info`, `thought`, `effects`). Daily budget shared by all NPCs: `InvestigateBudget` (5/day, DL-503; value in `InvestigateConfig.asset`). UI: `UI/FocusView`, `UI/InvestigateStage`.

## Seats
`Train/SeatRegistry` (via `_seatSystem.Registry`). Seat IDs `T<car>-<nn>` (e.g. `T1-03`); `Seats` (ordered), `GetState`
(Free / Reserved / OccupiedByNpc / player), `GetOccupant`, `TryGetSeatOf(occupant)`, `TryGetPlayerSeat`, `TryGetAnchorPosition`.
Changes: `TryOccupy`, `PlaceInitial(seat, who, false)` (no first-sit event), `Reserve`, `Release`, `BeginTransfer`/`CompleteTransfer`/`CancelTransfer`
(NPC takes the player's seat). Occupants: `SeatOccupant.ForNpc(npcId)`. An NPC holds one seat at most; never leave a seat Reserved.
Initial seating: `Data/SeatSetup_Day1.asset` (car 1 full, cars 2–4 one free seat, DL-505); per day via `SeatSystemHost._setupsByDay` (day 2 = `SeatSetup_Day2`, DL-517; day 3 reuses it, DL-532), chosen by `DayCarryOver.PendingDay` in `Awake`.
Chained seat requests may set `SeatRequestSpec.SeatedFallbackSeconds` (Day 3 Chị Xuân 10 s, DL-532): seated waiting in a full car also brings them.
`ContinueTalkAfterSeat` restarts the request dialogue (its after-seat opening) once the NPC sits; `CompanionLapOffset` puts the companion
on the lap and raises `CompanionSeated` (the host draws it in front); `PlayerStepAsideOffsetX` + `StepPlayerAside` (host →
`PlayerController.WalkToX`, a scripted walk that ignores locks, cancelled by pointer walking / sitting). Chị Xuân + Bé Bi use all three.
Day 3 `Day3DungFindsFamily`: after `D3_ANH_DUNG` ends with `D3_DUNG_CONVINCED` (hòa giải) or `D3_DUNG_GOES_UNADVISED` (BAD END), Anh Dũng walks beside Chị Xuân and sets `D3_DUNG_WITH_FAMILY` (else leaves) (DL-532, DL-533). `D3_ANH_DUNG` / `D3_CHI_XUAN` pick the after-talk line by `openings` on those flags.
Seat requests (Báo, Quân, worker) require `SeatRequestRule.PlayerCarIsFull(seats)` (DL-505). Nhi stands beside Quân (no seat).

## Player
`Player/PlayerController`: `Pose` (Standing/Sitting/StandingUp), `CurrentSeat`, `RequestStandUp()`, `TrySit(seat)`, `RequestSit(seat)`;
`SitConfirmation` hook (used by `SeatChangeConfirmation`). Input = New Input System only.
Mouse-only control (DL-529): `PointerPicker.Press` decides per press (NPC / prop = interact; seated player = stand hold; seat = seat
hold → router; else walk toward the pointer's side of the player) with the plain-C# `Interaction/PointerGesture`, then feeds
`PlayerController.SetPointerInput(axis, standHeld)` every frame. `PointerPicker.Click` = immediate click for tools. PlayMode helpers:
`WalkTo`, `HoldOnPlayer`, `ClickSeat` (holds) in `StorySceneFixture`.

## NPCs
`NPC/NpcActor` = scene GameObject (`_npcId`, `_interactable`). **All NPCs are placed in the scene**; `NpcMoverHost` registers them at start;
there is no runtime spawning of real NPCs (DL-502 background passengers are plain sprites made by the host, `SpawnCrowd`).
`INpcMover`: `MoveTo(npc, x)`, `Place(npc, pos)`, `TryGetPosition`, `Arrived` event. IDs: `NPC/NpcIds.cs`. Ambient lines: `NPC/AmbientChatter`.
No seated pose yet.

## Story state, Merit, time
- Flags: `Systems/StoryFlags.cs` (catalog; unknown flags rejected; a new flag also goes into `StoryStateTests.Catalog_ContainsExactlyTheApprovedFlags`), `StoryState.Get/Set`, `FlagChanged`.
- Multi-flag clues (AND): `Systems/Day3StoryRules` (host-built, listens to `FlagChanged`; only `D3_DUNG_IS_BI_FATHER` since DL-528). Dialogue conditions also accept `&&` / `||` / `!` directly. Day Merit = `StorySystemsHost.DayMerit`. Composite flags are OR only.
- "Used" choices (DL-528 and earlier): a `SetFlag` effect on the choice plus `!FLAG` in its condition (e.g. "Cầu vồng", Bi's "Hỏi thăm"). A node whose choices can all be hidden logs a warning: give it an always-visible choice or a copy without choices.
- Merit: `Systems/MeritAwards.cs` IDs + values in `Data/MeritConfig.asset`; `MeritLedger.Award(id)`, `DailyMerit`.
- Time = stations, not seconds (DL-488): `TrainJourney.Spend(stations, reason, onceKey)`, `CurrentStationIndex`, `StationArrived`.
  9 stations a day (`TrainJourney.Day1Stations`, Thảo Điền → Bến xe Suối Tiên, DL-534). Day End: `DayEndFlow` (host `DayEnd`, ticked in
  `Update`) opens the Merit summary at the final station once free play resumes (+1.5 s), then `FinishDay` → `GoToNextDay` or the end screen.
  Costs live in `Data/EventConfig.asset` (`EventConfig.Stations(config, c => c.X, default)`). Worker (DL-503): triggered at
  construction, starts at a later station than Quân's end **or** after `EventConfig.WorkerSeatedDelaySeconds` of free seated
  gameplay (DL-526: without a Timer no station may ever pass), only while the player is seated and not at the final station; no cameo.

## Camera, thought, modes
`CameraRig.Overrides` (`ICameraOverride.Push`, dispose to pop); `ThoughtView.ShowThought(text)` (`IThoughtView`, `Closed`);
`IGameState.EnterMode(GameMode, owner)` / `CurrentMode` / `InputLock`. Always release by owner when finishing.
Opening system scene (DL-530): `Systems/OpeningSystemFlow` (text = `DefaultScript()`, step kinds Chime / Thought / Window / Activation / CloseWindow) + `UI/SystemWindowView` (built in code, overlay canvas order 940, click = finish typing / next) + `UI/SystemSounds` (synthesised). The host starts it in `Start` only on a fresh day 1 (`_playOpeningSystem`, no `DayCarryOver`); it holds Cutscene, so station events wait. `StartOpeningSystem()` (dev panel "Mở đầu Hệ thống"), `OpeningSystem.Skip()` (the PlayMode fixture skips it after loading).

## HUD (temporary, DL-504)
`UI/HudView` on `Prefabs/UI/UiRoot.prefab` (child `Hud`) builds its own children at `Awake` (no scene set-up); finds
`StorySystemsHost`, `GameStateHost` if not assigned. Stamina was removed (DL-505). Merit = `IMeritLedger.DailyMeritChanged` → `UI/MeritPopupQueue` (plain C#, tested). Layout fields are on the component.
Don't set TMP outline/underlay from code: it edits the shared font material asset.

## Adding content
| Add | Code | Data / Editor |
|---|---|---|
| NPC | `NpcIds` const | GameObject + `NpcActor` in the scene, listed in `NpcMoverHost` |
| Day-only NPC | list it in `NPC/DayRoster` (visible at the day start, or event-only) | GameObject + `NpcActor`, **also in `NpcMoverHost._npcs`** (presence goes through the mover). Real day change = `Story.TransitionToDay(n)` (black screen, scene reload, flags + Merit carried by `Core/DayCarryOver`); `SetDay` / `BeginNewDay` = in place (tests). Day order / secret day 4: `Systems/DayRules`. Flows gate on the day with `StartAllowed` (DL-510, DL-517) |
| Click dialogue | – | JSON in `Data/Dialogue`, add to host `_dialogueFiles` and `_npcDialogues` (Editor) |
| Investigate spots | – | JSON in `Data/Investigate`, add to host `_spotFiles` (Editor) |
| Flag / Merit / command / event | `StoryFlags`, `MeritAwards` (+ `MeritConfig.asset`), `CommandIds`, `EventIds` | update `StoryStateTests` / `MeritConfigTests` counts |

## Tests
- EditMode: `Tests/EditMode/`. `JourneySliceTests` = the integrated Day 1 chain with fakes (`FakeThought`, `_view.Lines`, helpers
  `Tick()`, `Walk()`, `Advance()`, `Choose(text)`, `StartGirlDialogue()`, `WarnTheGirl()`). Data tests per NPC (`KhanhStoryTests`, `BaoDataTests`).
- PlayMode: `Tests/PlayMode/BaoEventScenePlayTests.cs` + `StorySceneFixture.cs` (loads `BaoEvent_Test`, real input events).
- Run: see [Tooling](#tooling).

## Tooling
- Day 2 seat requests (DL-517): one `Day2SeatRequestFlow` per `SeatRequestSpec.Day2()` entry (chained by the previous event). Day 3 (DL-528): `SeatRequestSpec.Day3()` (Gia Huy, then Chị Xuân with companion Bé Bi, who walks in / out with her and stays beside the seat); host list `Day3Requests`. Day 2 and Day 3: the host's `NpcDialogueHandler.Intercept` swallows clicks on a requester / companion while `Day2SeatRequestFlow.BlocksClickOn` (approach, after a choice, transfer, leaving), so an ending branch (Day 2 refusals; Huy "Hình xăm..." / "Từ chối", Xuân "Không để tâm") never reopens a click dialogue or the request choices (user 2026-12-05). After Investigate on a running requester only the flow re-opens the request (`NpcDialogueHandler.SkipReopenAfterInvestigate` ← `ReopensAfterInvestigate`); a queued re-open is dropped once the step left Intro / Request. Before this, Day 3 opened the request twice and it came back after the seat was given. A request dialogue that continues into topics must not offer Investigate after the give choice (the deferred transfer would clash). Chú Chương's arrest: `Day3ThiefFlow` (command `D3_THIEF_CAUGHT` after Bảo's "..." → Bảo runs toward the connector nearest him while the greybox `NPC_D3_CHUONG` comes from beyond it and blocks him (Cutscene; both walk to a computed meeting point, the mover has one speed) → `D3_CHUONG_CATCH` (his two lines + the protagonist's answer) → he leads Bảo out through that connector; `NPC_D3_TAN` (sits beside Bảo on day 3; separate from day 1's `NPC_TAN`) stays; Huy is removed if `D3_HUY_EXPOSED`, freeing his seat; the host ticks it). New day-only NPCs must also be added to `NpcMoverHost._npcs` in the scene. "Chúc may mắn" at Thiên Ân sets `D3_AN_LUCK_WISHED`, which hides both of Bảo's wallet options ("Hỏi về cái ví...", "Cái ví đó !?"). Day 3 EditMode rig: `Tests/EditMode/Day3TestRig`. Play Mode driven from the CLI freezes when the Editor is unfocused: `unity command editor.playmode set_run_in_background --enabled true` (then `false`).
- Khang's scene (DL-518): `KhangScamFlow.Tick` starts `D2_KHANG` (its `firstNode` = the argument) when the player is within `EventConfig.KhangSceneRangeX` of Khang or Hoa Mai; the host keeps both non-interactive until `IntroDone`. Day-only NPCs are hidden at `Start`, so read `NpcActor.InteractableSetting`, not `IsInteractable`, when you store their default.
- Clickable props (DL-518): `Interaction/DialogueProp` (kind Prop, collider on the "Interactable" layer, optional `HoverHighlight`) opens its `_dialogueId` via `Dialogue/PropDialogueHandler`; list the JSON in the story host's `_dialogueFiles`. Range is x-only, so wall props work. Example: `RulesSign` in every carriage.
- Clock repair (DL-520 – DL-522): `ClockMinigameFlow` runs a `ClockRepairSession` (`GearPuzzle.LevelCount` = 2 levels → `OilPuzzle` → `ClockPuzzle`, all plain C#; level 3 data kept unused, DL-524). `GearPuzzle` is geometric and live: gears mesh when radii add up to the shaft distance (±`MeshTolerance`), overlap = jam; `Report` (incl. per-output state) is re-evaluated on every Place / Remove / Clear. Level coordinates in `CreateLevel` came from a solver; if you move a shaft, `ClockRepairTests.Gears_EveryLevel_HasExactlyOneWorkingSetOfGears` re-checks uniqueness. `OilPuzzle.Tick(dt, pouring, spout)` drives the oiling. Tunables: `ClockRepairSettings` (`Oil`, stage 3 countdown, hand ratios + hour tolerance). Hands (DL-525): `ClockPuzzle` keeps the hour hand in `Minutes` plus a private minute-hand offset; the default ratios are a real clock (offset stays 0, old behaviour), ratios whose product is 1 throw; tests solve the 2 × 2 linkage in `ClockRepairTests.SolveHands`. View: `ClockMinigameView` + `ClockGearStage` / `ClockOilStage` (code-built, sprites and the round case `AddClockCase` in `ClockRepairUi`, sounds synthesised in `ClockRepairSounds`). DL-523: the view's phases are Opening (screws) → Intro → Playing → Cleared → Flipping (oil → hands) → Closing; feedback goes through `Stamp(text, color)`; oil jolts / sneeze / cuckoo live in `ClockOilStage` (view-only, not in `OilPuzzle`); if you move an oil wheel, `Oil_DefaultWheels_MeshLikeAGearTrain_AndStayOnThePlate` checks the meshing. Dev Panel "Chơi đồng hồ" starts at gear level 1; `StartForDebug(stage)` starts at any stage.
- In-game dev panel (DL-509): `DevTools/DevPanel` in `BaoEvent_Test`, F1 or the DEV button. Builds its own canvas in code; Editor and
  development builds only. Add a tool = one `Row(("label", Action))` call in `Build()`; use public system APIs only.
- Unity control = the `unity` CLI (`unity status` from `Game/`), not the `unity-mcp` MCP server (that one finds no Editor).
- Python is `py` (no `python` on this machine); Node is available. Set `PYTHONIOENCODING=utf-8` before printing Vietnamese
  (the console default is cp1252 and crashes on Vietnamese text). Read and write files with `encoding="utf-8"`, `newline=""`.
- Unity CLI from `Game/`: `unity status` (connection check), **`unity recompile` before running tests** (otherwise tests run old code),
  `unity command "test run" --filter <Fixture>` (EditMode), `--mode playmode --async-tests true` then `unity command "test status"`.
- After a recompile the Editor reloads for a few seconds: a test call may fail with "closed the connection" / "isn't reachable";
  wait and retry, don't treat it as a test failure.
- Test output is a table: redirect to a file in `$TEMP` and count the `Passed` / `Failed` column; print only failure lines.
- **Before running EditMode tests, make sure the Editor is not in Play Mode** (`script eval "return EditorApplication.isPlaying;"`):
  in Play Mode the run fails inside Unity and the CLI waits for its full timeout (10 min).
- `--filter` takes one full name (e.g. `CongQuaExpress.Tests.EditMode.StoryStateTests`); `A|B` lists do not match.
- **Dev Panel:** see the DL-509 line above (F1; replaces the old F5/F9 keys). PlayMode tests call `StationArrivalStub.Fire()` / `Story.BeginNewDay()` directly.
- PlayMode tests in `BaoEventScenePlayTests` are flaky on this machine (one random test fails with "unexpected choices", also before the Dev Panel); re-run before suspecting code.
- Unity rewrites `TextMesh Pro/.../LiberationSans SDF.asset` during runs: not our change, discard it before committing.
