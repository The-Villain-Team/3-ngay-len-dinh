# Dev Notes: how to change the systems (cheat sheet)

> Working notes for whoever edits code (people and Claude). Goal: change a system without re-reading its source.
> **Rule:** when you change a system's public API, hooks or gotchas, update its block here in the same task. Wrong notes are
> worse than none. Keep each block short; the "why" lives in DECISION_LOG, contracts in SHARED_INTERFACES, the system map in
> ARCHITECTURE §1. Last checked: 2026-11-22 (DL-503).

Paths are relative to `Game/Assets/_Project/`. Namespace root: `CongQuaExpress.*`, one assembly (`Scripts/CongQuaExpress.Game.asmdef`;
it references `Unity.RenderPipelines.Universal.2D.Runtime` for `Light2D`, DL-549). Lighting (visual only): `LightingRig` prefab per scene,
`Carriage/TrainArt/Lighting`, `Train/SunlightFlicker.cs` (reads `OutsideViewScroller.SpeedFactor`); station stop (2026-12-12, PROPOSED):
`OutsideView/StationPlatform` (scale 1.2, pieces `Left`/`Middle`/`Right` = `BG_Station_Left/Mid/Right.png`, drawn once, laid edge to edge;
art pipeline `fe-experiment/work/station_bg/SESSION_NOTE.md`) + `Train/StationPlatformView.cs` slides them in/out with the scroller's `CurrentPhase` /
`PhaseProgress`, writes `StationName` on every child TMP sign, exposes `Shade` → `SunlightFlicker` (sun 30 %) and `StationShadeLights`
on `LightingRig` (inside lights 90 %, cooler); dwell 12 s on the scroller; new characters: menu
**Tools > Áp ánh sáng cho nhân vật** (`Editor/ApplyCharacterLighting.cs`). How-to and traps: skill `fe-lighting-fx`.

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
Quân / Nhi (DL-582): if the seat beside Nhi is free at Quân's check, `QuanEventFlow` seats him there (`QuanEventStep.TakingSeat`, flag `D1_QUAN_SAT_BESIDE_GIRL`, `IsSeatedBesideGirl`; the host maps his click to `D1_QUAN_SEATED` in code and makes him clickable only then). `GirlSeatChangeFlow` with a seated Quân plays `D1_GIRL_CALL_QUAN` first (step `CallingQuan`); the confrontation is two dialogues with the station charge + carriage fill between them. Talk spot (DL-617, replaces the door ranking of DL-596/597): `GirlSeatChangeFlow.TalkSpotX` (host `NhiTalkSpotX` = her car's left end + `TalkSpotLocalX` 20); Quân already waits there after a refusal / as a cameo (`QuanEventFlow.TalkStandX` = `GirlSeatChangeFlow.QuanXAtTalkSpot`), so normally only Nhi walks; the flow waits for both arrivals; while `IsPairTalking` the host sets `NpcWalkAnimator.FaceTowardX` so they face each other.

Pattern used by `BaoEventFlow`, `QuanEventFlow`, `GirlSeatChangeFlow`, `WorkerEventFlow`:
1. `public static readonly NpcId X`, `DialogueId`s; a `XxxStep` enum (append new values at the end).
2. Constructor: `director.Register(new EventDefinition(EventIds.Xxx, Begin, canStart: CanStart))`; optionally
   `director.RegisterDeferredCommand(new CommandId(CommandIds.Yyy), handler, oncePerRun)` (a dialogue `Command` effect triggers it
   after the dialogue ends); subscribe `runner.DialogueEnded`, `mover.Arrived`.
3. Door entries (DL-597): flows that `Place` the NPC at a door have `DoorsReady` (host `DoorsReadyForBoarding`: false while braking / stopped with the doors under 0.6 open) in `CanStart`; `OutsideViewScroller.HoldAtStation` (host: opening scene playing) keeps the train at the stop, doors open, then `SecondsAfterHold` more, so Báo boards after the opening.
   `CanStart()` usually = `GameMode.Gameplay && !InputLock.IsLocked && !runner.IsRunning && !investigate.IsActive` (+ other events Done).
4. `Begin()`: validate everything **before** changing state; on a problem call `Fail(reason)` (logs a warning, charges no time).
5. Walks: `mover.MoveTo(npc, x)` + timeout in `Tick` (`EventConfig.ArrivalTimeoutSeconds`), on timeout `mover.Place`.
6. Cutscenes: `_gameState.EnterMode(GameMode.Cutscene, this)` → handle; camera `ICameraOverride.Push(view, this)` → handle.
7. `Finish(outcome)`: release handles (`ExitAllOwnedBy(this)`, `InputLock.ReleaseAllOwnedBy(this)`), `director.Complete(id, outcome)`,
   then `journey.Spend(EventConfig.Stations(...), reason, EventIds.Xxx)`.
8. Wire it in `StorySystemsHost.Build()` + `Update()` + `OnDestroy()`; add a test in `Tests/EditMode/JourneySliceTests.cs`.

Khánh's proposal (DL-592): `KhanhProposalFlow` (deferred command `KHANH_PROPOSE` on "Hãy cầu hôn cô ấy đi") → black screen → Khánh + player placed near the girlfriend (`IKhanhProposalStage`, host class `ProposalStage`: `DayTransitionView` fades, `PlayerController.PlaceStandingAt` / `WalkToX`, greybox kneel = Body y-scale) → camera override → Khánh walks to her → `D1_KHANH_PROPOSAL`; nodes whose id starts with `kneel_` show him kneeling. Photo Merit: `PhotoMinigameFlow` awards `D1_MERIT_PHOTO_SHARP` at ≥ 1 sharp shot (ledger = once per run); a new award also needs a `MeritLabels` entry in `DaySummary`.

Mini games (`ClockMinigameFlow`, `GamerKidFlow`): a plain-C# model + an `IXxxView` built in code on the UI canvas; a dialogue
`Command` effect starts it after the dialogue (mode Cutscene), the view calls back once, the flow sets a flag and starts the result
dialogue. Walk-in scenes (`KhangScamFlow`, `GamerKidFlow`): `Tick()` starts the dialogue whose `firstNode` is the scene when the
player is within an `EventConfig` x range; the host keeps the NPC non-interactive until `IntroDone`. Phone game numbers:
`PhoneSwordGame` constants; dev panel (F1) "Game điện thoại (nhóc)". Cô Hạnh (DL-610): `HanhSpillFlow` (after a refusal `Day2SeatRequestFlow.RefusalStandX` ← host `HanhStandX` puts her out of view; `SpillDelaySeconds` of free play while `StandsAfterRefusal` → spill; `IHanhSpillStage.Notice()` (host `HanhSpillStage`: camera view = Seen → `D2_HANH_SPILL_SEEN`, within `HearRange` = Heard → panned synthesised clatter + `D2_HANH_SPILL_HEARD`, else None) and the greybox mess; clicks on her go through `NpcDialogueHandler.Intercept` → `D2_HANH_SPILL`, openings by flag) + `HanhCatchGame` (constants) + `UI/HanhCatchView`; dev panel "Game hứng đồ (cô Hạnh)", "Cô Hạnh đổ đồ" (the thoughts wait for day 2 free play). Mướp the cat (DL-625, day 3): an **in-world** mini game: `CatChaseFlow` (armed by `START_CAT_CHASE` from `D3_CAT_GRANNY`; starts with `D3_CAT_RULES` once the player is in car 4; ticks `CatRedLightGame` with the player x while in free play, pauses otherwise; stays in Gameplay mode) + `UI/CatChaseHudView` (no raycasts) + host `CatChaseStage` (moves the greybox cat through the mover, its `Head` child shows where it looks, pushes a camera override every frame to frame player + cat). Numbers = `CatRedLightGame` constants; dev panel "Bắt mèo (đèn xanh đèn đỏ)".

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
- Talk expressions (DL-598): a node may have `"expression": "<Key>"`; `Systems/DialogueActing` (created by the story host, reads
  `Runner.CurrentNode`, order 200 = after the pose systems) shows `<current Body sprite>_<Key>` from `Data/TalkExpressions.asset`
  (assigned on `StorySystemsHost._talkExpressions`) on the speaker, then restores. New expression = PNG named `<Base>_<Key>` in
  `WorldArt/Characters` (made with `fe-experiment/tools/pack_expr.py`: PPU from a head match + pivot at the feet) + add it to the asset's
  list + tag the node. New speaker name = add it to `DialogueActing.SpeakerNpcs`. `DialogueActingTests` checks every tagged key has a sprite
  (counts per day: Day 1 = 76, Day 2 = 74; update them when tagging more lines). Day-2 sprites: `fe-experiment/tools/pack_expr.py` with `SET=day2`. Same component turns talkers to face each other (`NpcWalkAnimator.Face` /
  `PlayerWalkAnimator.Face`; standing only). Strap pose (`NpcStrapPose`, Báo / worker always stop under a strap): with no
  `<StandStrap>_<Key>` sprite the Stand variant is used (`DialogueActing.FindVariant`; he lets go for that line). `DialogueActing.Reactions` (`"<dialogue>/<node>"` → character, key): a non-speaker reacts while that
  node shows (Báo `Arrogant` already on `D1_BAO_REQUEST/praise_1`, right after "Ngầu..."). During the opening the protagonist shows `PLAYER_Sit_Look*`, which has no expression variants.
- Idle gestures (DL-615): `Systems/IdleGestures` (host-built, order 190) plays `TalkExpressions.asset` → `_idleGestures` (base sprite +
  frames `<Base>_Idle_NN` with seconds) on any NPC whose Body shows the base, every `_idleMinPause`–`_idleMaxPause` s; stops when a
  dialogue runs or another system changes the sprite. Idle frames are sized by a LEG match (`fe-experiment/tools/idle_leg_check.py`), not
  the head, so they never jump. Proposal kneel / moved = `<Stand>_Kneel` / `_Moved` in the same set, swapped by the host's `ProposalStage`.
- Staged scenes (`DialogueActing.HeldScenes`, by dialogue id): listed characters keep their last expression while listening (start
  expressions + node switches, e.g. Khánh `Listen` from `p3_gf`, Minh Anh `Listen` from `p5_khanh`, applied only if the sprite exists). Pure rule `AdvanceHeld` is tested.
- Seated couple (`Systems/CoupleSeatPose`, order 180: after `NpcSeatPose`, before idle gestures / acting): after the proposal reseat
  (`IKhanhProposalStage.SeatCouple`) Khánh's body shows `NPC_KHANH_Sit_Couple` (both in one picture, pivot = his feet) while he and Minh Anh
  both sit, and her `Body` GameObject is inactive; either standing up restores both. A talk finds no expression for the couple sprite, so it stays.
- Rules (DL-501): every interactive NPC menu offers "Investigate"; topics return to the menu. Leaving (DL-506): no "Mà thôi."
  choice; a node with `"clickOutsideToLeave": true` ends the dialogue (Completed) on a click on the overlay outside the choices
  (`DialogueBoxView.ClickOverlay` → `IDialogueLeaveSource.LeaveRequested` → `DialogueRunner.RequestLeave()`; tests call `RequestLeave()`).
  `DialogueBoxView` draws the choice text `Investigate` as a magnifier icon above the box's right edge (DL-505); the data is unchanged.
- Talk time (DL-505): `Systems/TalkTimeRule` (built by the host) listens to `DialogueRunner.ChoicePicked` and charges 1 station when a
  clicked conversation reaches its 2nd topic, at that choice (DL-580; topic = choice whose path reaches another choice list). Excluded: seat-request dialogues.
  `SPEND_STATIONS` is an immediate command (`TrainJourney.RegisterSpendCommand(director.Commands)`, DL-580): the train moves inside the choice.
  A choice that charges time itself (`ChoiceTimeCost.IsTimeCommand`: `SPEND_STATIONS`, `GIRL_CONFRONT_QUAN`) stops this rule for that talk.
- Talk-time mark (DL-596): the host adds `TalkTimeRule.CostOf(choice)` (the topic that would trigger the rule) to `ChoiceStationCost`.
- "-1 ga" mark (DL-567): host sets `DialogueRunner.ChoiceStationCost` = `Systems/ChoiceTimeCost.Of` (0 once a once key is charged);
  the runner passes the costs to a view implementing `IDialogueChoiceCostView`; `DialogueBoxView` draws icon (`_stationCostIcon` =
  HUD station icon) + "-N ga" left of the choice. New cost in data = add `SPEND_STATIONS` to the choice, the mark follows.

## NPC clicks
`InteractionRouter.TryInteract` (range + input lock checks; only `NpcActor.IsInteractable`) → `InteractionRequested` →
`Dialogue/NpcDialogueHandler`: first `Intercept(npc)` (an event may consume the click, e.g. `GirlSeatChangeFlow.TryListen`),
else the `_npcDialogues` map. Leaving Investigate reopens the NPC's click dialogue. `NpcActor.SetInteractable(bool)` switches
clickability at runtime (Quân during the girl's listen step).

## Investigate
`Interaction/InvestigateSession`: `Start(npc)`, `BeginHold(spotId)`, `CancelHold()`, `Exit()`, `Tick(dt)`, `IsActive`;
events `Started`, `SpotCompleted`, `Exited(npc)`. Spots: `Data/Investigate/<NPC>.json` (`npcId`, `spots[]`: `id`, `region`,
`clue`, `info`, `thought`, `effects`, optional `variants[]`: `condition`, `info`, `thought` — the first variant whose Story Flag condition holds at completion, checked before the spot's own effects, replaces the texts; user 2026-12-12, PROPOSED; used by Nhi's hair clip / Quân's photos so the order of investigation changes the thought). Daily budget shared by all NPCs: `InvestigateBudget` (5/day, DL-503; value in `InvestigateConfig.asset`). UI: `UI/FocusView`, `UI/InvestigateStage`.
Leaving: ESC, or a left click outside (user 2026-12-11; `FocusView.HandlePointer`: press + release outside the window, video = off every spot; exits on the release so the click never reaches the world).
Unlock (DL-557): `Systems/InvestigateUnlock` (host `InvestigateUnlock`) hides every `OPEN_INVESTIGATE` choice through `DialogueRunner.ChoiceFilter` until the
system window after `D1_BAO_INTRO` has played (`BaoEventFlow.AfterIntro`, step `SkillUnlock`); day 2+, no Báo, or Báo Done = unlocked. Text: `InvestigateUnlock.Script` (first step `QuickChime` = no start delay).
Hint (DL-558): `DialogueBoxView.InvestigateHintWanted` (host: `InvestigateUnlock.HintWanted`, true after the window until the first `Investigate.Started`) adds a ring + label to the icon; `IsInvestigateHintShowing` for tests.
Guide (DL-559): `Systems/InvestigateGuide` (host `InvestigateGuide`, ticked in `Update`) opens the system window 0.35 s after the first `Investigate.Started` on day 1; the host sets `FocusView.ShowTutorialBanner = false` and `FocusView.InputBlocked`. PlayMode fixture sets `InvestigateGuide.Enabled = false` (the Báo unlock test turns it on).
PlayMode: `AdvanceUntilChoice` skips the window; tests without Báo unlock with `TryPlay(null)` + `Skip()`.

## Seats
`Train/SeatRegistry` (via `_seatSystem.Registry`). Seat IDs `T<car>-<nn>` (e.g. `T1-03`); `Seats` (ordered), `GetState`
(Free / Reserved / OccupiedByNpc / player), `GetOccupant`, `TryGetSeatOf(occupant)`, `TryGetPlayerSeat`, `TryGetAnchorPosition`.
Changes: `TryOccupy`, `PlaceInitial(seat, who, false)` (no first-sit event), `Reserve`, `Release`, `BeginTransfer`/`CompleteTransfer`/`CancelTransfer`
(NPC takes the player's seat). Occupants: `SeatOccupant.ForNpc(npcId)`. An NPC holds one seat at most; never leave a seat Reserved.
Initial seating: `Data/SeatSetup_Day1.asset` (car 1 full, cars 2–4 one free seat, DL-505); per day via `SeatSystemHost._setupsByDay` (day 2 = `SeatSetup_Day2`, DL-517; day 3 reuses it, DL-532), chosen by `DayCarryOver.PendingDay` in `Awake`.
Layout (DL-553): carriage inner 37.4 u, pitch 40.0 (train 0 – 157.4); door-side wall panels 1.5 u; seat anchors per car 1.5, 2.5,
11.55 – 14.55, 22.85 – 25.85, 34.9, 35.9; doors at 7.4 / 18.7 / 30.0. All in `Carriage.prefab` (no length in code). Moving a seat/door
means moving scene NPCs, markers and the scene-added `RulesSign` too (remap script pattern: `fe-experiment/work/train_v2/SESSION_NOTE.md`).
Chained seat requests may set `SeatRequestSpec.SeatedFallbackSeconds` (Day 3 Chị Xuân 10 s, DL-532): seated waiting in a full car also brings them.
`ContinueTalkAfterSeat` restarts the request dialogue (its after-seat opening) once the NPC sits; `CompanionLapOffset` puts the companion
on the lap and raises `CompanionSeated` (the host draws it in front); `PlayerStepAsideOffsetX` + `StepPlayerAside` (host →
`PlayerController.WalkToX`, a scripted walk that ignores locks, cancelled by pointer walking / sitting). Chị Xuân + Bé Bi use all three.
Day 3 `Day3DungFindsFamily`: after `D3_ANH_DUNG` ends with `D3_DUNG_CONVINCED` (hòa giải) or `D3_DUNG_GOES_UNADVISED` (BAD END), Anh Dũng walks beside Chị Xuân and sets `D3_DUNG_WITH_FAMILY` (else leaves) (DL-532, DL-533). `D3_ANH_DUNG` / `D3_CHI_XUAN` pick the after-talk line by `openings` on those flags.
Seat requests (Báo, Quân, worker) require `SeatRequestRule.PlayerCarIsFull(seats)` (DL-505). Nhi stands beside Quân (no seat).

## Player
`Player/PlayerController`: `Pose` (Standing/Sitting/StandingUp), `CurrentSeat`, `RequestStandUp()`, `TrySit(seat)`, `RequestSit(seat)`;
`SitConfirmation` hook (used by `SeatChangeConfirmation`). Input = New Input System only.
Visual (presentation only): `_standingSprite` / `_sittingSprite` on the `Body` child (pivot at the soles, scale 1, white; StandingUp tints
light orange). An empty sprite slot falls back to the greybox block (`_standingHeight` / `_seatedHeight`, sprite and width read from the
scene once). Set in `TrainSlice_Test` and `BaoEvent_Test` (`PLAYER_Stand`, 2.96 u, DL-548); no sit art yet → seated = greybox.
Walk (DL-550): `Player/PlayerWalkAnimator` on the Player swaps `_walkFrames` on `Body` at `_framesPerSecond` while walking and mirrors `Body`
with a negative X scale (not `flipX`: ShadowCaster2D ignores it). With `_frameAdvance` (u per frame, one per frame) filled it is root motion:
`PlayerController` moves by `Advance(dt)` instead of `PlayerConfig.MoveSpeed`; `_moveOnFrameChange` false = constant glide at `AverageSpeed`.
Pure helpers `FrameAt`, `Step` are tested in `PlayerWalkAnimatorTests`. Frames/settings are written by an Editor `script eval` (see skill `fe-animation/WALK_CYCLE.md` §6).
NPC art: `Body` = `<ID>_Stand` sprite at scale 1; collider (0.8 × h, offset h/2), `HoverOutline` (0.98 × h+0.18), `Label` at h+0.25,
`AmbientChatter._offset.y` = h+0.95 (DL-548 heights).
Keyboard + mouse (DL-566): `PlayerController` reads Input Actions `_move` / `_stand` / `_sit` (`InputSystem_Actions`, wired in
`BaoEvent_Test`, `TrainSlice_Test`, `BaoInvestigate_Test`; empty = A/D/arrows, W/Up, S/Down read from `Keyboard.current`): A/D walk, W press =
`RequestStandUp()`, S press = `RequestSit(TryFindFreeSeatNear(x, SitReach))` (`SitConfirmation` = cost prompt only). Mouse (`PointerPicker.Press`
→ `PointerGesture.Classify`): NPC / prop = interact; seated player clicked = stand up; seat clicked while standing = `RequestSitFromPointer`
→ `PointerSitConfirmation` (story host: `SeatChange.Intercept(seat, true)`, plain or cost prompt) → confirm → `ApproachAndSit` (walk, then
`TrySit`; cost charged after). Empty floor does nothing. A/D, an input lock or a wall cancels the walk to a seat.
Controls line: `UI/MovementHintView` (code-built overlay: keycaps + labels + mouse icon in a HorizontalLayoutGroup, faint white, fades out while input is locked), `StorySystemsHost.ControlsHint`; font = host field `_controlsHintFont` (`FNT_QuicksandBold_SDF`).
PlayMode helpers: `WalkTo` (holds A/D), `ClickOnPlayer`, `ClickSeat` in `StorySceneFixture`.

## NPCs
`NPC/NpcActor` = scene GameObject (`_npcId`, `_interactable`). **All NPCs are placed in the scene**; `NpcMoverHost` registers them at start;
there is no runtime spawning of real NPCs (DL-502 background passengers are plain sprites made by the host, `SpawnCrowd`).
`INpcMover`: `MoveTo(npc, x)`, `Place(npc, pos)`, `TryGetPosition`, `Arrived` event. IDs: `NPC/NpcIds.cs`. Ambient lines: `NPC/AmbientChatter`.
Seated pose (DL-551): `NPC/NpcSeatPose` (`_body`, `_sitSprite` = `<ID>_Sit`) swaps the Body sprite while the registry has the NPC
`OccupiedByNpc` and it stands on that seat's anchor x (±0.1); it also scales the click box / HoverOutline and lowers `Label` /
`AmbientLine`. Flows only need to `Place` the NPC at `(anchor.x, floor)`. Attached in `BaoEvent_Test` only. Sit sprites: pivot = sole
on the floor (`fe-experiment/tools/pack_sit.py`); dangling-feet children (Bé Bi, CROWD03/09) get a negative pivot y (lift baked in).
Seat cushion top in `SEAT_Bench_*` ≈ 0.68 u.
NPC walk (2026-12-10, user-approved code): `NPC/NpcWalkAnimator` (`_body`, `_walkFrames`, `_framesPerSecond`) cycles frames on `Body`
while the NPC's transform moves sideways (jumps > `_teleportDistance` = Place, ignored), mirrors `Body` by negative X scale (art faces
left), restores the Awake (Stand) sprite on stop, never walks while `NpcSeatPose.IsSitting` (runs at order −10, before it). Báo only
(`BaoEvent_Test`): temporary 4 key poses `NPC_BAO_Walk_01..04` at 5 fps (PPU 313.52, pivot y 7/962), 12-frame set PROPOSED later.
Strap pose (2026-12-11, user request): `NPC/NpcStrapPose` (order +10, after walk and seat) shows `_holdSprite` while the NPC stands
still and an active `_strapSprite` strap (the grab-rail `TRN_HandStrap_Short`; the ceiling `Straps_Near` are inactive in carriage v2)
hangs within `_reach` (0.08) of its fist (`_gripPoint`, Body-local, mirrors with Body). Straps never move or stretch (user): the
fist height 2.932 ≈ the short strap's handle bar (~2.95), and the host snaps Báo's stop so the FIST is under the nearest strap
(`SnapStopX = NearestHandStrapX(x + GripOffsetX) − GripOffsetX`, near row only; he stands ~0.44 u right of the strap). Báo only:
`NPC_BAO_StandStrap` (PPU 377.59). Source + prompt: `fe-experiment/work/bao_strap/`.
Depth lane (DL-554, DL-578): `NPC/CharacterDepthLane` on the Player and every `NpcActor` sets all child renderers' sorting order by
state (seated 20 / standing 40 / front 60, +5 Player; passengers keep 0); a character that walks into a standing one goes to "front"
(drawn over it) until they no longer overlap. Since DL-578 it moves nothing (no step-down / side-step); scenes may still hold the old
`_laneDepth` / `_stepSeconds` keys until resaved (ignored). Runs last (`DefaultExecutionOrder(10000)`). Add it to new characters. Pure
rules `OrderFor` / `WantsFront` in `CharacterDepthLaneTests`.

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
  Pause between seat requests (DL-580): `Systems/SeatRequestGap` (owned by Quân / worker / each `Day2SeatRequestFlow`, ticked in their `Tick`,
  checked in `CanStart`) = `EventConfig.SeatRequestGapSeconds` (20 s PROPOSED) of free play, seated or standing, after the previous seat event
  ends (worker: also after the girl's event). Debug: `QuanEventFlow.SecondsSinceBao`, `WorkerEventFlow.SecondsSinceExpose`, `Day2SeatRequestFlow.SecondsSincePrevious` / `PauseOver`.

## Camera, thought, modes
`CameraRig.Overrides` (`ICameraOverride.Push`, dispose to pop); `ThoughtView.ShowThought(text)` (`IThoughtView`, `Closed`);
follow clamp = `TrainLayout.MinX/MaxX` widened by `CameraConfig.EndMargin` (2.6 u = end-wall art width, DL-546); adding a tuned value
means updating the count in `TrainSliceAssetTests.EveryTunedValue_HasASource_AndPositiveTimesAndRates`.
`IGameState.EnterMode(GameMode, owner)` / `CurrentMode` / `InputLock`. Always release by owner when finishing.
"No more seat requests" notice (DL-596): `Systems/NoMoreSeatRequestsNotice` (host `NoMoreSeatRequests`, ticked in `Update`): after `LateBoardingFlow.LastSeatRequestEvent(day)` is Done and the player sits 1 s in free play, plays once with the shared `SystemWindowView`; first step `FastChime` = fast mode (mascot lead / typing / pop constants `Fast*` in the view). Opening system scene (DL-530): `Systems/OpeningSystemFlow` (text = `DefaultScript()`, step kinds Chime / Thought / Window / Activation / CloseWindow) + `UI/SystemWindowView` (built in code, overlay canvas order 940, click = finish typing / next) + `UI/SystemSounds` (synthesised). The host starts it in `Start` only on a fresh day 1 (`_playOpeningSystem`, no `DayCarryOver`); it holds Cutscene, so station events wait. `StartOpeningSystem()` (dev panel "Mở đầu Hệ thống"), `OpeningSystem.Skip()` (the PlayMode fixture skips it after loading).
Intro acting (DL-562): `SystemWindowView.StepStarted` → `StorySystemsHost.OpeningStepStarted` (only while `OpeningSystem.IsPlaying`; the Investigate windows share the view) / `OpeningEnded`. `Player/PlayerOpeningActing` (DefaultExecutionOrder 100, after `PlayerController` rewrites the seated sprite every Update) shows the pose from the plain-C# `OpeningActing` (tested in `OpeningActingTests`). Idle loops: `NPC/SpriteFrameLoop` (frames + random hold, optional `NpcSeatPose` gate; frame 0 = the sit sprite) and `NPC/ScreenGlow` (child Light2D point, Characters layer, eases on `FrameChanged`). Used on Nhi, car-1 `Seat_05/06/Passenger` (Chị Thư, Ông Tư). New sit frames: packed like `pack_sit.py` (crop + 6 px, pivot = feet centre / sole), same PPU as the base sprite (Player 361.6, Nhi 462.2; Thư / Tư drawn at the Player's scale = 361.6).

## HUD (temporary, DL-504)
`UI/HudView` on `Prefabs/UI/UiRoot.prefab` (child `Hud`) builds its own children at `Awake` (no scene set-up); finds
`StorySystemsHost`, `GameStateHost` if not assigned. Stamina was removed (DL-505). Merit = `IMeritLedger.DailyMeritChanged` → `UI/MeritPopupQueue` (plain C#, tested). Layout fields are on the component.
Merit feedback (user 2026-12-13, PROPOSED): the corner Merit chip is hidden (`_showMeritChip` off); changes play `UI/MeritHeadPopupView`
above the protagonist's head ("+N [icon]", no frame; glow, ring, sparkles / shake + drops; synthesised `SystemSound.MeritGain/Loss`),
built by `HudView` as child `MeritHeadPopups`, paused while the HUD is hidden. Curves = `UI/MeritBurstMotion` (tested); same-sign
changes within 0.4 s merge. Dev panel: "Popup Công đức +3 / -2 / Spam" (`PlayPreview`, ledger untouched).
Don't set TMP outline/underlay from code: it edits the shared font material asset.

## Adding content
| Add | Code | Data / Editor |
|---|---|---|
| NPC | `NpcIds` const | GameObject + `NpcActor` in the scene, listed in `NpcMoverHost` |
| Day-only NPC | list it in `NPC/DayRoster` (visible at the day start, or event-only) | GameObject + `NpcActor`, **also in `NpcMoverHost._npcs`** (presence goes through the mover). Real day change = `Story.TransitionToDay(n)` (black screen, scene reload, flags + Merit carried by `Core/DayCarryOver`); `SetDay` / `BeginNewDay` = in place (tests). Day order / secret day 4: `Systems/DayRules`. Flows gate on the day with `StartAllowed` (DL-510, DL-517) |
| Day-only scene passenger (`DialogueProp`, not an NPC) | – | `NPC/DayProp` on its root: `_days` + `_seatPassengers` (the `Seat_XX/Passenger` renderers it covers; shown again on other days). Applied in `StorySystemsHost.ApplyDayRoster` (DL-585) |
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
- Clickable props (DL-518): `Interaction/DialogueProp` (kind Prop, collider on the "Interactable" layer, optional `HoverHighlight`) opens its `_dialogueId` via `Dialogue/PropDialogueHandler`; list the JSON in the story host's `_dialogueFiles`. Range is x-only, so wall props work. Example: `RulesSign` in every carriage. Its hover `Outline` is NOT a `SpriteOutline` (its `Board` is a hidden greybox square, so the copies showed a filled rectangle): it is the seat frame `FX_SeatHoverOutline` (Sliced 0.962 × 1.162, scale 1, colour (1, 0.88, 0.45), Sprite-Unlit, Environment order −10) around the carriage's `RulesBoard_n` art (0.78 × 0.98) (user 2026-12-12, PROPOSED).
- Clock repair (DL-520 – DL-522): `ClockMinigameFlow` runs a `ClockRepairSession` (`GearPuzzle.LevelCount` = 2 levels → `OilPuzzle` → `ClockPuzzle`, all plain C#; level 3 data kept unused, DL-524). `GearPuzzle` is geometric and live: gears mesh when radii add up to the shaft distance (±`MeshTolerance`), overlap = jam; `Report` (incl. per-output state) is re-evaluated on every Place / Remove / Clear. Level coordinates in `CreateLevel` came from a solver; if you move a shaft, `ClockRepairTests.Gears_EveryLevel_HasExactlyOneWorkingSetOfGears` re-checks uniqueness. `OilPuzzle.Tick(dt, pouring, spout)` drives the oiling. Tunables: `ClockRepairSettings` (`Oil`, stage 3 countdown, hand ratios + hour tolerance). Hands (DL-525): `ClockPuzzle` keeps the hour hand in `Minutes` plus a private minute-hand offset; the default ratios are a real clock (offset stays 0, old behaviour), ratios whose product is 1 throw; tests solve the 2 × 2 linkage in `ClockRepairTests.SolveHands`. View: `ClockMinigameView` + `ClockGearStage` / `ClockOilStage` (code-built, sprites and the round case `AddClockCase` in `ClockRepairUi`, sounds synthesised in `ClockRepairSounds`). DL-523: the view's phases are Opening (screws) → Intro → Playing → Cleared → Flipping (oil → hands) → Closing; feedback goes through `Stamp(text, color)`; oil jolts / sneeze / cuckoo live in `ClockOilStage` (view-only, not in `OilPuzzle`); if you move an oil wheel, `Oil_DefaultWheels_MeshLikeAGearTrain_AndStayOnThePlate` checks the meshing. DL-574: the story starts at `ClockMinigameFlow.StoryStartStage` (Hands; ratios 0.45 · 1.6×, same direction, 40 s); Dev Panel "Chơi đồng hồ" starts there too; `StartForDebug(stage)` starts at any stage (gears / oil only reachable this way).
- UI skin (DL-555): kit sprites in `Frontend/UI/*` (PPU 200, shadow margin inside the sprite, so rects = visible box + 2 × 18 and `raycastPadding` 18). Choice hover look = `UI/ChoiceButtonSkin` on `ChoiceTemplate` (cloned per choice; the Investigate icon uses `UseScaleOnly`). `HudView` builds the station + Merit chips in code from sprite fields set in `UiRoot.prefab`. `UI/InteractPromptView` (in `UiRoot`) shows "Nói chuyện / Xem / Ngồi xuống" above `PointerPicker.HoveredTarget` (top of its sprites); it has no raycast targets. UI prefab text uses `FNT_NunitoSemiBold_SDF`; one-line TMP boxes need height ≥ 1.35 × font size (Nunito) or Ellipsis hides the text. DL-556: hover outline = `Interaction/SpriteOutline` on the `HoverOutline` child that `HoverHighlight` toggles (copies `Body`/`Board` sprite into 8 flat copies at sortingOrder − 1; it disables the greybox renderer; `OnEnable` does not run in EditMode tests). `UI/UiFadeIn` (CanvasGroup alpha only) and `UI/UiBob` are pure presentation. Focus View clue chip sits 312 px above the bottom so it never meets the thought panel.
- Investigate portrait panel (user 2026-12-11, PROPOSED):
  - Trigger: an `InvestigateVisual` with `_background` set (`IsPanel`). `InvestigateVideoView` then builds a `Panel` (RectMask2D) under `VideoLayer` in code and moves `Content` into it.
  - Layers, back to front: outside tiles → `Background` (window glass transparent) → `Front` (rail, `Handle` copies, the overview `Video`) → `LightPatch` ×2 (off while `_lightColor` alpha = 0, the current setting) → `PoleShadow`. The `ComicFrame` RawImage sits on top of the panel.
  - Every rect in the asset is normalised in the background picture. Spot rects are normalised in the character video, because `PictureScreenRect` is the video's rect.
  - The sides (user 2026-12-11, Instagram-story style):
    - `BuildStoryCopy` clones `Content` into `StoryBackdrop` (before `Panel`), scaled to cover the screen. It is the WHOLE 16:9 picture, so it looks farther away than the panel.
    - The clone uses `MAT_BlurUI` (`SH_BlurUI`: radius in screen pixels, `_Key` = 1 on the video copy).
    - `SyncStoryCopy` copies every transform, texture and colour from the panel each frame, so the backdrop animates in sync.
    - Tunables on the view: `_blurMaterial`, `_backdropBlur`, `_blurBackdropTint`. Without the material, Focus View's blurred game snapshot shows instead.
  - The picture is the whole 16:9 carriage; the panel shows only `ViewRect` of it.
  - Art is exported by `fe-experiment/work/investigate_video/tools/export_unity_panel.py` (also writes `PANEL_DATA.json` with the rect values). The overview video is post-processed by `erase_held_handle.py`.
  - Tunables (sway, depth, handle swing, light, pole shadow) are on the `InvestigateVideoView` in `FocusView.prefab`.
  - Spot glow (DL-576): the overview video can carry a grey glow atlas BELOW the picture (Báo: 1024 x 2304, picture = top 1536 rows).
    `InvestigateVisual._overviewUv` = the picture's UV (the video RawImage's `uvRect`); per spot `_glowRect` (picture-normalised, like
    `_rect`) + `_glowUv` (cell in the texture), `_glowCellMargin` (texels the cells extend beyond the item left/right).
    Atlas value: outside the item v = 0.5 × glow, inside v = 0.5 + 0.5 × item mask (one grey channel survives 4:2:0 video).
    `InvestigateVideoView.BuildGlows` adds two RawImages per cell under the video: `SpotGlow <id> Fill` (own material instance, `_Mode` 1,
    alpha blend: the hold progress fills the item's inside left → right) and `SpotGlow <id>` (shared `MAT_SpotGlowUI`, `_Mode` 0, screen
    blend, image alpha = strength). `FocusView.RefreshAll` calls `SetSpotGlow` (hover 0.75, held 1, dim 0.35, else 0) and `SetSpotFill`
    (progress + the template Fill colour) and disables the rectangle `Fill`. Both images are stripped from the blurred story copy.
    Spots without a glow cell keep the rectangle outline (hover only) and the rectangle fill.
    Re-baking (new video or new NPC): `fe-experiment/work/investigate_video/spot_highlight/tools/` (bake_masks → stable_glow track / build2 →
    build_video → ffmpeg → gen_apply via `unity command script eval`); scripts hold Báo's constants and scratch paths.
  - Detail card (DL-583, panel mode only):
    - `InvestigateVideoView.ShowDetail` builds `DetailCard` once under the `Detail` group, so the group's fade and `StopDetail` still
      drive it. The detail video renders into the card's `Picture` (middle square of the clip); the full-screen `_detail` image and
      the group's `Dim` child are turned off. Without `_frame`, or outside panel mode, the old full-screen detail is used.
    - The frame = `_frame` (`UI_FocusView_ComicFrame.png`, 992 x 1088, nPOT None) cut into 8 RawImages by `uvRect`, never stretched.
      The pixel constants `FrameInset` 58 / `FrameBorderOut` 40 / `FrameCorner` 120 / band rows 38–61 belong to THAT texture:
      redraw the frame and you must re-measure them.
    - The texture has a stray cream pixel on its top-left vertex. `FrameCornerFix` inks it, because the upper cone line ends right
      there.
    - Cone lines = RawImages of the frame's top border band (`uvRect`), rotated. Each is shifted into the cone by half its width, so
      its outer edge meets the frame vertex. Never extend a line past the vertex: it pokes out above or below the frame (the user
      spotted it). `ConeFill` is a 3-vertex `MaskableGraphic`.
    - The spot point = the centre of the spot's hover rect (`TryGetSpotRect`, normalised in the video), converted each frame (it
      sways). The card position is fixed on the first update after `ShowDetail`.
    - Video RenderTextures (`Play`) are mipmapped + trilinear. Without mips the ~1254 px clip shrunk to the ~396 px card aliases its
      fine hatching, and colours "bleed" while the picture moves (user 2026-12-12; Báo's low-bitrate clips hid it). Keep the mips.
  - Clue list (DL-583, `FocusView` side layout only):
    - Lines are runtime copies of `InfoPanel` (first = the original). `ContentSizeFitter` width = preferred, switched to a fixed
      column width when longer, so the text wraps.
    - Order per NPC lives in `_clueOrder` (memory only). Spots investigated without a known order are added in data order.
    - Lines are hidden with `SetActive`, NOT with alpha: `UiFadeIn.Update` pushes the CanvasGroup alpha back to 1 every frame. A
      re-enable also gives the fade-in.
    - `ClearClues` (back to the greybox window) destroys the copies and restores the fitter, the pill alpha and the wrap mode.
  - Opacity: `FocusView._sideBackgroundAlpha` (cards) must equal `MascotGuideView.BackgroundAlpha` (the guide bubble). The bubble has
    one background layer, and its tail is clipped to the half under the panel: overlapping translucent layers show as darker patches.
  - Merged from `main` (DL-567): on the video screen a left click anywhere off a spot leaves Investigate. That includes clicks on the
    clue lines and the detail card.
- In-game dev panel (DL-509): `DevTools/DevPanel` in `BaoEvent_Test`, F1 / F4 (F4 added 2026-12-11, user request) or the DEV button. Builds its own canvas in code; Editor and
  development builds only. Add a tool = one `Row(("label", Action))` call in `Build()`; use public system APIs only.
  Section "Mở thẳng màn Investigate": one button per NPC in `InvestigateSession.NpcsWithSets` calls `Investigate.Start` (no dialogue,
  no unlock check, any day; spots still use the daily budget).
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
- **Before running tests, make sure the open scene has no unsaved changes** (`EditorSceneManager.GetActiveScene().isDirty`; title bar `*`):
  otherwise Unity shows a modal "Scene(s) Have Been Modified" dialog, the CLI times out and the Editor stays unreachable until someone answers it
  (choose Cancel to keep the user's unsaved work). Ask the user to save or discard first.
- `--filter` takes one full name (e.g. `CongQuaExpress.Tests.EditMode.StoryStateTests`); `A|B` lists do not match.
- **Dev Panel:** see the DL-509 line above (F1; replaces the old F5/F9 keys). PlayMode tests call `StationArrivalStub.Fire()` / `Story.BeginNewDay()` directly.
- PlayMode tests in `BaoEventScenePlayTests` are flaky on this machine (one random test fails with "unexpected choices", also before the Dev Panel); re-run before suspecting code.
- Unity rewrites `TextMesh Pro/.../LiberationSans SDF.asset` during runs: not our change, discard it before committing.
