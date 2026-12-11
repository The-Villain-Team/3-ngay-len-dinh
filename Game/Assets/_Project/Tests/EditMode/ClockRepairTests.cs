using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Anh Hưng's three-stage clock repair (user 2026-11-29, DL-520 – DL-522): the geometric gear train and its three levels (each with
    /// exactly one working set of gears) (<see cref="GearPuzzle"/>), the oiling (<see cref="OilPuzzle"/>), the stage 3 countdown
    /// and the skewed hand linkage (DL-525) (<see cref="ClockPuzzle"/>), the stage order (<see cref="ClockRepairSession"/>), the flow through the real dialogue data, runner
    /// and EventDirector, and the synthesised sounds. The DL-517 hand linkage tests stay in <see cref="Day2StoryTests"/>.
    /// </summary>
    public sealed class ClockRepairTests
    {
        private StoryState _story;
        private GameState _gameState;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;
        private FakeClockView _clockView;
        private ClockMinigameFlow _flow;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _director = new EventDirector(new ConditionEvaluator(_story));
            TextAsset[] files = new[] { "D2_ANH_HUNG", "D2_ANH_HUNG_WIN", "D2_ANH_HUNG_GIVEUP" }
                .Select(name => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{name}.json")).ToArray();
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), files, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), new MeritLedger(tuning.Merit),
                _director.Commands);
            _director.BindDialogueRunner(_runner);
            _clockView = new FakeClockView();
            _flow = new ClockMinigameFlow(_director, _runner, _story, _gameState, _clockView, () => 3);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        // ---------- Stage 1: gears ----------

        [Test]
        public void Gears_MeshOnlyWhenRadiiAddUpToTheShaftDistance()
        {
            // Crank — empty shaft — output on a line, 150 apart: only a medium gear (75 + 75 = 150) reaches both.
            GearPuzzle puzzle = Line();
            puzzle.Place(1, 1); // small
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.NotConnected), "too small: no contact");
            puzzle.Place(3, 1);
            Assert.That(puzzle.ShaftOfPiece(3), Is.EqualTo(-1), "the shaft is taken");
            puzzle.Remove(1);
            puzzle.Place(3, 1); // large
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Jammed), "too big: overlaps and jams");
            puzzle.Remove(3);
            puzzle.Place(2, 1); // medium
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Engaged));
            Assert.That(puzzle.Report.Spin[1], Is.EqualTo(-1), "meshed gears turn opposite ways");
            Assert.That(puzzle.Report.Spin[2], Is.EqualTo(1));
        }

        [Test]
        public void Gears_ThreeGearsInATriangle_Jam()
        {
            // Crank, A and B all 150 apart: three medium gears in a loop must each turn both ways.
            var puzzle = new GearPuzzle(
                new[]
                {
                    new GearShaft(Vector2.zero, true), new GearShaft(new Vector2(150f, 0f), false),
                    new GearShaft(new Vector2(75f, 129.904f), false), new GearShaft(new Vector2(300f, 0f), true),
                },
                new[] { 3 }, new[] { 1 }, new[] { GearSize.Medium, GearSize.Medium });
            puzzle.Place(0, 1);
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Engaged));
            puzzle.Place(1, 2);
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Jammed));
        }

        [Test]
        public void Gears_TwoOutputs_EachHasItsOwnState_AndBothMustEngage()
        {
            var puzzle = new GearPuzzle(
                new[] { new GearShaft(Vector2.zero, true), new GearShaft(new Vector2(150f, 0f), true), new GearShaft(new Vector2(-150f, 0f), true) },
                new[] { 1, 2 }, new[] { -1, 1 }, Array.Empty<GearSize>());
            Assert.That(puzzle.Report.Outputs, Is.EqualTo(new[] { GearTestResult.Engaged, GearTestResult.WrongDirection }));
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.WrongDirection), "one output wrong: not solved");
            Assert.That(puzzle.Tick(5f), Is.False);
        }

        [Test]
        public void Gears_EveryLevel_HasExactlyOneWorkingSetOfGears()
        {
            for (int level = 0; level < GearPuzzle.LevelCount; level++)
            {
                GearPuzzle puzzle = GearPuzzle.CreateLevel(level);
                var empties = Enumerable.Range(0, puzzle.ShaftCount).Where(s => !puzzle.Shaft(s).IsFixed).ToArray();
                var solutions = new HashSet<string>();
                int nearMisses = 0;
                Search(puzzle, empties, 0, new bool[puzzle.PieceCount], solutions, ref nearMisses);
                Assert.That(solutions.Count, Is.EqualTo(1), $"level {level + 1}: {string.Join(" / ", solutions)}");
                Assert.That(nearMisses, Is.GreaterThan(10), $"level {level + 1} has many ways to get it almost right");
                puzzle.Clear();
                SolveGearLevel(puzzle, level, false);
                Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Engaged), $"documented solution of level {level + 1}");
            }
        }

        [Test]
        public void Gears_LevelsGetHarder()
        {
            int previousShafts = 0, previousPieces = 0;
            for (int level = 0; level < GearPuzzle.LevelCount; level++)
            {
                GearPuzzle puzzle = GearPuzzle.CreateLevel(level);
                Assert.That(puzzle.ShaftCount, Is.GreaterThan(previousShafts), $"level {level + 1} has more shafts");
                Assert.That(puzzle.PieceCount, Is.GreaterThan(previousPieces), $"level {level + 1} has more loose gears");
                Assert.That(puzzle.OutputCount, Is.EqualTo(level == 0 ? 1 : 2));
                if (puzzle.OutputCount == 2)
                {
                    Assert.That(puzzle.RequiredSpin(0), Is.EqualTo(-puzzle.RequiredSpin(1)), "the two hands need opposite directions");
                }

                Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.NotConnected), "a level starts empty");
                previousShafts = puzzle.ShaftCount;
                previousPieces = puzzle.PieceCount;
            }
        }

        [Test]
        public void Gears_SolvedOnlyAfterRunningEngaged_ChangesResetTheWait()
        {
            GearPuzzle puzzle = Line();
            puzzle.Place(2, 1);
            Assert.That(puzzle.Tick(GearPuzzle.EngageSeconds - 0.2f), Is.False);
            puzzle.Remove(2);
            puzzle.Place(2, 1);
            Assert.That(puzzle.Tick(GearPuzzle.EngageSeconds - 0.2f), Is.False, "taking the gear off restarts the wait");
            Assert.That(puzzle.Tick(0.3f), Is.True);
            Assert.That(puzzle.IsSolved, Is.True);
            Assert.That(puzzle.Place(0, 1), Is.False, "a solved level no longer changes");
            puzzle.Clear();
            Assert.That(puzzle.ShaftOfPiece(2), Is.EqualTo(1));
        }

        [Test]
        public void Gears_PlacementRules_AndClear()
        {
            GearPuzzle puzzle = GearPuzzle.CreateLevel(1);
            Assert.That(puzzle.Place(0, puzzle.DriverIndex), Is.False, "fixed shafts take no gear");
            Assert.That(puzzle.Place(0, 1), Is.True);
            Assert.That(puzzle.Place(1, 1), Is.False, "one gear per shaft");
            Assert.That(puzzle.Place(0, 2), Is.True, "a placed gear can move");
            Assert.That(puzzle.PieceOnShaft(1), Is.EqualTo(-1));
            puzzle.Place(1, 4);
            puzzle.Clear();
            Assert.That(Enumerable.Range(0, puzzle.PieceCount).All(p => puzzle.ShaftOfPiece(p) == -1), Is.True);
            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.NotConnected));
        }

        // ---------- Stage 2: oiling ----------

        [Test]
        public void Oil_DefaultMovement_HasFiveHoles_ThreeOnTurningWheels()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            Assert.That(puzzle.PointCount, Is.EqualTo(5));
            Assert.That(Enumerable.Range(0, 5).Count(i => puzzle.Point(i).Moves), Is.EqualTo(3));
            Assert.That(puzzle.IsSolved, Is.False);
        }

        [Test]
        public void Oil_DefaultWheels_MeshLikeAGearTrain_AndStayOnThePlate()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            int[] wheels = Enumerable.Range(0, puzzle.PointCount).Where(i => puzzle.Point(i).Moves).ToArray();
            float Radius(int i) => puzzle.Point(i).OrbitRadius + OilPuzzle.WheelRim;
            int meshes = 0;
            foreach (int a in wheels)
            {
                foreach (int b in wheels.Where(b => b > a))
                {
                    OilPoint pa = puzzle.Point(a), pb = puzzle.Point(b);
                    float distance = Vector2.Distance(pa.Centre, pb.Centre);
                    Assert.That(distance, Is.GreaterThanOrEqualTo(Radius(a) + Radius(b) - 0.5f), $"wheels {a} and {b} overlap");
                    if (distance <= Radius(a) + Radius(b) + 0.5f)
                    {
                        meshes++;
                        Assert.That(Mathf.Sign(pa.OrbitDegreesPerSecond), Is.Not.EqualTo(Mathf.Sign(pb.OrbitDegreesPerSecond)), "meshed wheels turn opposite ways");
                        Assert.That(Mathf.Abs(pa.OrbitDegreesPerSecond) * Radius(a), Is.EqualTo(Mathf.Abs(pb.OrbitDegreesPerSecond) * Radius(b)).Within(0.5f),
                            "same rim speed");
                    }
                }
            }

            Assert.That(meshes, Is.EqualTo(wheels.Length - 1), "one connected train");
            for (int i = 0; i < puzzle.PointCount; i++)
            {
                OilPoint point = puzzle.Point(i);
                float reach = point.Centre.magnitude + (point.Moves ? Radius(i) / 0.92f : 0f);
                Assert.That(reach, Is.LessThanOrEqualTo(OilPuzzle.PlateRadius), $"hole {i} fits on the plate");
            }
        }

        [Test]
        public void Oil_HoldingPours_FirstDropAfterADelay_ThenFasterAndFaster()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            Vector2 hole = puzzle.PositionOf(1);
            var dropTimes = new List<float>();
            for (int i = 0; i < 1000 && dropTimes.Count < 6; i++)
            {
                if (puzzle.Tick(0.005f, true, hole).DropFell)
                {
                    dropTimes.Add(puzzle.Time);
                }
            }

            Assert.That(dropTimes[0], Is.EqualTo(puzzle.Settings.FirstDropDelay).Within(0.01f));
            for (int i = 2; i < dropTimes.Count; i++)
            {
                Assert.That(dropTimes[i] - dropTimes[i - 1], Is.LessThan(dropTimes[i - 1] - dropTimes[i - 2] + 0.006f), "the gaps shrink");
            }

            Assert.That(puzzle.Level(1), Is.EqualTo(6));
        }

        [Test]
        public void Oil_StoppingInTheBand_FinishesTheHole_TooFewDoesNot()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            PourInto(puzzle, 0, puzzle.Point(0).BandMin - 1);
            Idle(puzzle, 1f);
            Assert.That(puzzle.IsDone(0), Is.False, "too little oil");
            PourInto(puzzle, 0, 1);
            Assert.That(puzzle.IsDone(0), Is.False, "not while still pouring");
            Idle(puzzle, puzzle.Settings.SettleSeconds + 0.05f);
            Assert.That(puzzle.IsDone(0), Is.True);
            PourInto(puzzle, 0, 3, 2f);
            Assert.That(puzzle.Level(0), Is.EqualTo(puzzle.Point(0).BandMin), "a done hole takes no more oil");
        }

        [Test]
        public void Oil_OneDropTooMany_Spills_ThenTheHoleIsWipedAndMustBeRefilled()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            const int hole = 0; // a fixed hole
            OilPoint point = puzzle.Point(hole);
            Assert.That(point.Moves, Is.False);
            bool spilled = false;
            Vector2 at = puzzle.PositionOf(hole);
            int landed = 0;
            for (int i = 0; i < 2000 && landed < point.BandMax + 1; i++)
            {
                OilTickEvents events = puzzle.Tick(0.005f, true, at);
                landed += events.DropLandedOn == hole ? 1 : 0;
                spilled |= events.Spilled == hole;
            }

            Assert.That(spilled, Is.True);
            Assert.That(puzzle.IsWiping(hole), Is.True);
            Idle(puzzle, puzzle.Settings.WipeSeconds + 0.05f);
            Assert.That(puzzle.IsWiping(hole), Is.False);
            Assert.That(puzzle.Level(hole), Is.EqualTo(0), "wiped clean");
            Assert.That(puzzle.IsDone(hole), Is.False);
            PourInto(puzzle, hole, point.BandMin);
            Idle(puzzle, 1f);
            Assert.That(puzzle.IsDone(hole), Is.True, "it can be refilled");
        }

        [Test]
        public void Oil_DropsAwayFromAHole_AreWasted()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            int fell = 0;
            for (int i = 0; i < 400; i++)
            {
                OilTickEvents events = puzzle.Tick(0.005f, true, new Vector2(-450f, -250f));
                fell += events.DropFell ? 1 : 0;
                Assert.That(events.DropLandedOn, Is.EqualTo(-1));
            }

            Assert.That(fell, Is.GreaterThan(3));
            Assert.That(Enumerable.Range(0, puzzle.PointCount).Sum(puzzle.Level), Is.EqualTo(0));
        }

        [Test]
        public void Oil_MovingHole_CatchesOnlyWhilePassingUnderTheSpout()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            OilPoint wheel = puzzle.Point(2);
            Assert.That(wheel.Moves, Is.True);
            Vector2 spout = wheel.PositionAt(0f); // where the hole starts; it moves away at once
            int landed = 0, missed = 0;
            for (int i = 0; i < 1600; i++) // 8 s
            {
                OilTickEvents events = puzzle.Tick(0.005f, true, spout);
                if (!events.DropFell)
                {
                    continue;
                }

                if (events.DropLandedOn == 2)
                {
                    landed++;
                }
                else
                {
                    missed++;
                }
            }

            Assert.That(missed, Is.GreaterThan(landed), "most drops miss a moving hole");
            Assert.That(landed + puzzle.Level(2), Is.GreaterThan(0), "but it does catch some while passing");
        }

        [Test]
        public void Oil_AllHolesDone_Solves()
        {
            OilPuzzle puzzle = OilPuzzle.CreateDefault();
            SolveOil(puzzle);
            Assert.That(puzzle.IsSolved, Is.True);
            Assert.That(puzzle.Tick(1f, true, Vector2.zero).DropFell, Is.False, "nothing happens after the end");
        }

        // ---------- Stage 3: countdown ----------

        [Test]
        public void Countdown_StartsOnlyWhenStarted_AndLosesAtZero()
        {
            var puzzle = new ClockPuzzle(3 * 60, 6 * 60, 2f, 60f);
            Assert.That(puzzle.Tick(30f), Is.False);
            Assert.That(puzzle.RemainingSeconds, Is.EqualTo(60f), "nothing counts before the instructions end");

            puzzle.StartTimer();
            Assert.That(puzzle.Tick(59.9f), Is.False);
            Assert.That(puzzle.Tick(0.2f), Is.True, "reaching zero loses once");
            Assert.That(puzzle.IsTimedOut && puzzle.IsOver, Is.True);
            Assert.That(puzzle.IsTimerRunning, Is.False);
            Assert.That(puzzle.Tick(1f), Is.False);

            puzzle.TurnMinuteHand(-180f);
            Assert.That(puzzle.Minutes, Is.EqualTo(6 * 60f), "the hands freeze when time is up");
            puzzle.TurnHourHand(-90f);
            Assert.That(puzzle.Release(), Is.False);
        }

        [Test]
        public void Countdown_StopsOnSuccess_AndOnStopTimer()
        {
            var puzzle = new ClockPuzzle(3 * 60, 3 * 60 + 30, 2f, 60f);
            puzzle.StartTimer();
            puzzle.Tick(10f);
            puzzle.TurnMinuteHand(-180f);
            Assert.That(puzzle.Release(), Is.True);
            Assert.That(puzzle.IsTimerRunning, Is.False);
            puzzle.Tick(100f);
            Assert.That(puzzle.RemainingSeconds, Is.EqualTo(50f), "a win stops the clock at once");
            Assert.That(puzzle.IsTimedOut, Is.False);

            var other = new ClockPuzzle(3 * 60, 6 * 60, 2f, 60f);
            other.StartTimer();
            other.StopTimer();
            other.Tick(100f);
            Assert.That(other.IsTimedOut, Is.False);
        }

        [Test]
        public void Hands_InTheRepair_NeedTheExactMinute()
        {
            Assert.That(new ClockRepairSettings().HandsToleranceMinutes, Is.EqualTo(1f), "DL-574: ±1 minute");
            ClockPuzzle hands = ClockRepairSession.Create(3).Hands;
            SolveHands(hands, minuteError: 12f);
            Assert.That(hands.MinuteHandErrorMinutes(), Is.EqualTo(2f).Within(0.01f));
            Assert.That(hands.IsSolved, Is.False, "two minutes off is not enough");
            SolveHands(hands);
        }

        [Test]
        public void Hands_InTheRepair_AreLinkedOffTrue_BothHandsMustBeSet()
        {
            var settings = new ClockRepairSettings();
            Assert.That(settings.HandsMinuteDragMovesHour, Is.EqualTo(0.45f), "DL-574");
            Assert.That(settings.HandsHourDragMovesMinute, Is.EqualTo(1.6f), "DL-574");
            Assert.That(settings.HandsHourToleranceDegrees, Is.EqualTo(8f), "DL-574");

            var puzzle = new ClockPuzzle(3 * 60, 0f, 0f, 0f, 1f / 3f, -2f);
            Assert.That(puzzle.IsRealLinkage, Is.False);
            puzzle.TurnMinuteHand(30f);
            Assert.That(puzzle.MinuteHandAngle, Is.EqualTo(30f).Within(0.01f));
            Assert.That(puzzle.HourHandAngle, Is.EqualTo(10f).Within(0.01f), "the minute hand drags the hour hand 1/3 as far");
            puzzle.TurnHourHand(10f);
            Assert.That(puzzle.HourHandAngle, Is.EqualTo(20f).Within(0.01f));
            Assert.That(puzzle.MinuteHandAngle, Is.EqualTo(10f).Within(0.01f), "the hour hand drags the minute hand back 2× as far");

            // Setting the hour hand like on a real clock leaves the minute hand off, and fixing the minute hand pulls the hour hand away.
            ClockPuzzle hands = ClockRepairSession.Create(5).Hands;
            hands.TurnHourHand(ClockPuzzle.DeltaAngle(hands.HourHandAngle, hands.TargetHourHandAngle));
            Assert.That(hands.Release(), Is.False);
            hands.TurnMinuteHand(ClockPuzzle.DeltaAngle(hands.MinuteHandAngle, hands.TargetMinuteHandAngle));
            Assert.That(hands.Release(), Is.False);

            Assert.Throws<ArgumentException>(() => new ClockPuzzle(0, 0f, 0f, 0f, 0.5f, 2f), "ratios multiplying to 1 lock the hands");
        }

        [Test]
        public void Hands_InTheRepair_AlwaysWinnable_EvenByJustAlternatingTheHands()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                SolveHands(ClockRepairSession.Create(seed).Hands);

                // A player who never plans ahead: put one hand right, then the other, and repeat (both starting orders).
                for (int order = 0; order < 2; order++)
                {
                    ClockPuzzle hands = ClockRepairSession.Create(seed).Hands;
                    int drags = 0;
                    while (!hands.IsSolved && drags < 40)
                    {
                        bool hour = drags % 2 == order;
                        if (hour)
                        {
                            hands.TurnHourHand(ClockPuzzle.DeltaAngle(hands.HourHandAngle, hands.TargetHourHandAngle));
                        }
                        else
                        {
                            hands.TurnMinuteHand(ClockPuzzle.DeltaAngle(hands.MinuteHandAngle, hands.TargetMinuteHandAngle));
                        }
    
                        hands.Release();
                        drags++;
                    }
    
                    Assert.That(hands.IsSolved, Is.True, $"seed {seed}: won after {drags} drags");
                    Assert.That(drags, Is.GreaterThan(2), $"seed {seed}: not a two-drag win");
                }
            }
        }

        [Test]
        public void Countdown_DefaultIsFortySeconds_ZeroMeansNoLimit()
        {
            Assert.That(new ClockRepairSettings().HandsTimeLimitSeconds, Is.EqualTo(40f), "DL-574 (was 60 s)");
            Assert.That(ClockRepairSession.Create(1).Hands.TimeLimitSeconds, Is.EqualTo(40f));
            var unlimited = new ClockPuzzle(3 * 60, 6 * 60);
            unlimited.StartTimer();
            Assert.That(unlimited.IsTimerRunning, Is.False);
            Assert.That(unlimited.Tick(1000f), Is.False);
        }

        // ---------- Session and flow ----------

        [Test]
        public void Session_RunsTheStagesInOrder()
        {
            ClockRepairSession session = ClockRepairSession.Create(5);
            Assert.That(session.Stage, Is.EqualTo(ClockRepairStage.Gears));
            Assert.That(session.CompleteStage(), Is.False, "an unsolved stage does not advance");
            for (int level = 0; level < GearPuzzle.LevelCount; level++)
            {
                Assert.That(session.Stage, Is.EqualTo(ClockRepairStage.Gears));
                Assert.That(session.GearLevel, Is.EqualTo(level));
                SolveGearLevel(session.Gears, level);
                Assert.That(session.CompleteStage(), Is.True);
            }

            Assert.That(session.Stage, Is.EqualTo(ClockRepairStage.Oil));
            Assert.That(session.StageNumber, Is.EqualTo(2));
            Assert.That(session.CompleteStage(), Is.False);
            SolveOil(session.Oil);
            Assert.That(session.CompleteStage(), Is.True);
            Assert.That(session.Stage, Is.EqualTo(ClockRepairStage.Hands));
            SolveHands(session.Hands);
            Assert.That(session.CompleteStage(), Is.True);
            Assert.That(session.IsComplete, Is.True);
            Assert.That(session.CompleteStage(), Is.False);
        }

        [Test]
        public void Flow_DialogueStartsTheHandsStage_AndAWinSetsTheFlag()
        {
            Assert.That(_runner.StartDialogue(new DialogueId("D2_ANH_HUNG"), new DialogueContext(ClockMinigameFlow.Hung, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            AdvanceToChoices();
            Choose("Anh đang làm gì vậy");
            AdvanceToChoices();
            Choose("Đồng ý");
            AdvanceToEnd();
            _director.Tick();
            Assert.That(_clockView.Session, Is.Not.Null, "the repair started after the dialogue");
            Assert.That(_clockView.Session.Stage, Is.EqualTo(ClockRepairStage.Hands), "DL-574: the story plays the hands only");
            Assert.That(_clockView.Session.FirstStage, Is.EqualTo(ClockRepairStage.Hands));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));

            _clockView.Finish(true);
            Assert.That(_story.Get(StoryFlags.HungClockFixed), Is.True);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Trời, chuẩn từng phút luôn! Em khéo tay ghê."), "the win dialogue follows");
            Assert.That(_flow.IsPlaying, Is.False);
        }

        [Test]
        public void Flow_LosingAtStageThree_GivesUpDialogue_AndTheRetryStartsAtStageThree()
        {
            Assert.That(_flow.StartForDebug(ClockRepairStage.Gears), Is.True);
            ClockRepairSession session = _clockView.Session;
            for (int level = 0; level < GearPuzzle.LevelCount; level++)
            {
                SolveGearLevel(session.Gears, level);
                session.CompleteStage();
            }

            SolveOil(session.Oil);
            session.CompleteStage();
            session.Hands.StartTimer();
            session.Hands.Tick(61f);
            Assert.That(session.Hands.IsTimedOut, Is.True);

            _clockView.Finish(false);
            Assert.That(_story.Get(StoryFlags.HungClockFixed), Is.False);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Khó quá hả? Không sao, lúc nào rảnh em thử lại nha."));
            Assert.That(_flow.ResumeStage, Is.EqualTo(ClockRepairStage.Hands), "solved stages are kept for the retry (PROPOSED)");
            AdvanceToEnd();

            _director.Commands.Execute(new CommandId(CommandIds.StartClockMinigame), null);
            _director.Tick();
            Assert.That(_clockView.Session, Is.Not.Null.And.Not.SameAs(session));
            Assert.That(_clockView.Session.Stage, Is.EqualTo(ClockRepairStage.Hands));
            Assert.That(_clockView.Session.Hands.RemainingSeconds, Is.EqualTo(40f), "a fresh countdown");
        }

        [Test]
        public void Flow_GivingUpAtGearLevelTwo_ResumesAtLevelTwo_AWinReturnsToTheHands()
        {
            _flow.StartForDebug(ClockRepairStage.Gears);
            ClockRepairSession session = _clockView.Session;
            SolveGearLevel(session.Gears, 0);
            session.CompleteStage();
            _clockView.Finish(false);
            Assert.That(_flow.ResumeStage, Is.EqualTo(ClockRepairStage.Gears));
            Assert.That(_flow.ResumeGearLevel, Is.EqualTo(1));
            AdvanceToEnd();

            _director.Commands.Execute(new CommandId(CommandIds.StartClockMinigame), null);
            _director.Tick();
            Assert.That(_clockView.Session.GearLevel, Is.EqualTo(1));
            Assert.That(_clockView.Session.Gears.Report.Result, Is.EqualTo(GearTestResult.NotConnected), "a fresh, empty level 2");
            _clockView.Finish(true);
            Assert.That(_flow.ResumeStage, Is.EqualTo(ClockMinigameFlow.StoryStartStage), "DL-574: the story start (hands)");
            Assert.That(_flow.ResumeGearLevel, Is.EqualTo(0));
        }

        [Test]
        public void Sounds_AreShortFiniteAndInRange()
        {
            foreach (ClockSound sound in Enum.GetValues(typeof(ClockSound)))
            {
                float[] samples = ClockRepairSounds.Samples(sound);
                Assert.That(samples.Length, Is.InRange(100, ClockRepairSounds.SampleRate * 2), sound.ToString());
                Assert.That(samples.All(s => !float.IsNaN(s) && s >= -1f && s <= 1f), Is.True, sound.ToString());
                Assert.That(samples.Any(s => Mathf.Abs(s) > 0.05f), Is.True, $"{sound} is audible");
            }
        }

        // ---------- Helpers ----------

        /// <summary>Crank (0, 0) — empty shaft (150, 0) — output (300, 0) needing clockwise; loose: tiny, small, medium, large.</summary>
        private static GearPuzzle Line()
        {
            return new GearPuzzle(
                new[] { new GearShaft(Vector2.zero, true), new GearShaft(new Vector2(150f, 0f), false), new GearShaft(new Vector2(300f, 0f), true) },
                new[] { 2 }, new[] { 1 }, new[] { GearSize.Tiny, GearSize.Small, GearSize.Medium, GearSize.Large });
        }

        /// <summary>Tries every way to put the loose gears (or nothing) on the empty shafts; working sets are keyed by the gears that
        /// actually turn (a spare gear lying on an unconnected shaft is not a different solution).</summary>
        private static void Search(GearPuzzle puzzle, int[] empties, int index, bool[] used, HashSet<string> solutions, ref int nearMisses)
        {
            if (index == empties.Length)
            {
                GearTestReport report = puzzle.Report;
                if (report.Result == GearTestResult.Engaged)
                {
                    solutions.Add(string.Join(",", Enumerable.Range(0, puzzle.ShaftCount)
                        .Where(s => report.Spin[s] != 0 && !puzzle.Shaft(s).IsFixed).Select(s => $"{s}:{puzzle.GearOn(s)}")));
                }
                else if (report.Result != GearTestResult.Jammed && report.Outputs.Any(o => o != GearTestResult.NotConnected))
                {
                    nearMisses++;
                }

                return;
            }

            int shaft = empties[index];
            Search(puzzle, empties, index + 1, used, solutions, ref nearMisses);
            var tried = new HashSet<GearSize>();
            for (int piece = 0; piece < puzzle.PieceCount; piece++)
            {
                if (used[piece] || !tried.Add(puzzle.Piece(piece)))
                {
                    continue; // pieces of one size are interchangeable
                }

                used[piece] = true;
                puzzle.Place(piece, shaft);
                Search(puzzle, empties, index + 1, used, solutions, ref nearMisses);
                puzzle.Remove(piece);
                used[piece] = false;
            }
        }

        /// <summary>Places the documented solution of a level; with <paramref name="run"/> also runs it until solved.</summary>
        private static void SolveGearLevel(GearPuzzle puzzle, int level, bool run = true)
        {
            switch (level)
            {
                case 0:
                    puzzle.Place(4, 1); // small
                    puzzle.Place(0, 2); // large
                    puzzle.Place(1, 3); // tiny
                    break;
                case 1:
                    puzzle.Place(0, 1); // medium
                    puzzle.Place(3, 2); // small
                    puzzle.Place(1, 4); // large
                    puzzle.Place(2, 5); // tiny
                    break;
                default:
                    puzzle.Place(0, 1); // medium
                    puzzle.Place(1, 2); // small
                    puzzle.Place(4, 3); // tiny
                    puzzle.Place(2, 5); // medium
                    puzzle.Place(3, 6); // large
                    break;
            }

            if (!run)
            {
                return;
            }

            Assert.That(puzzle.Report.Result, Is.EqualTo(GearTestResult.Engaged), $"level {level + 1}");
            Assert.That(puzzle.Tick(GearPuzzle.EngageSeconds + 0.1f), Is.True);
        }

        /// <summary>Pours until <paramref name="drops"/> drops landed in hole <paramref name="hole"/>, following it with the spout.</summary>
        private static void PourInto(OilPuzzle puzzle, int hole, int drops, float maxSeconds = 10f)
        {
            int landed = 0;
            for (float t = 0f; t < maxSeconds && landed < drops; t += 0.005f)
            {
                landed += puzzle.Tick(0.005f, true, puzzle.PositionOf(hole)).DropLandedOn == hole ? 1 : 0;
            }

            puzzle.Tick(0.005f, false, Vector2.zero);
        }

        private static void Idle(OilPuzzle puzzle, float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.01f)
            {
                puzzle.Tick(0.01f, false, Vector2.zero);
            }
        }

        private static void SolveOil(OilPuzzle puzzle)
        {
            for (int i = 0; i < puzzle.PointCount; i++)
            {
                PourInto(puzzle, i, puzzle.Point(i).BandMin);
                Idle(puzzle, puzzle.Settings.SettleSeconds + 0.1f);
                Assert.That(puzzle.IsDone(i), Is.True, $"hole {i}");
            }

            Assert.That(puzzle.IsSolved, Is.True);
        }

        /// <summary>Sets both hands in one drag each (solves the 2 × 2 linkage), leaving the minute hand
        /// <paramref name="minuteError"/> degrees past the target.</summary>
        private static void SolveHands(ClockPuzzle hands, float minuteError = 0f)
        {
            float minute = ClockPuzzle.DeltaAngle(hands.MinuteHandAngle, hands.TargetMinuteHandAngle) + minuteError;
            float hour = ClockPuzzle.DeltaAngle(hands.HourHandAngle, hands.TargetHourHandAngle);
            float a = hands.MinuteDragMovesHour, b = hands.HourDragMovesMinute;
            float determinant = 1f - a * b;
            hands.TurnMinuteHand((minute - b * hour) / determinant);
            hands.TurnHourHand((hour - a * minute) / determinant);
            Assert.That(hands.Release(), Is.EqualTo(minuteError == 0f));
        }

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private void AdvanceToChoices()
        {
            for (int i = 0; i < 100 && _runner.IsRunning && !_view.AwaitingChoice; i++)
            {
                _view.RaiseAdvance();
            }
        }

        private void AdvanceToEnd()
        {
            AdvanceToChoices();
            Assert.That(_runner.IsRunning, Is.False, "the dialogue ends without another menu");
        }

        private sealed class FakeClockView : IClockMinigameView
        {
            private Action<bool> _finished;

            public ClockRepairSession Session { get; private set; }

            public void Play(ClockRepairSession session, Action<bool> finished)
            {
                Session = session;
                _finished = finished;
            }

            public void Stop() => Session = null;

            public void Finish(bool solved)
            {
                Action<bool> finished = _finished;
                _finished = null;
                Session = null;
                finished?.Invoke(solved);
            }
        }

        private sealed class RecordingView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> Choices { get; } = new List<string[]>();

            public bool AwaitingChoice { get; private set; }

            public void ShowLine(string speaker, string text)
            {
                Lines.Add((speaker, text));
                AwaitingChoice = false;
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
                Choices.Add(choiceTexts.ToArray());
                AwaitingChoice = true;
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
