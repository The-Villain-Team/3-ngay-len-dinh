using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 3, Ánh Dương's sketchbook (DL-620): she gets off at the second-to-last station and drops it; picking it up sets the day 4
    /// condition; the next station takes it away; the protagonist recognises the name after Chú Trần's talk. Day 4 stays closed
    /// (option A).
    /// </summary>
    public sealed class Day3NotebookTests
    {
        private StoryState _story;
        private EventDirector _director;
        private TrainJourney _journey;
        private NpcMover _mover;
        private FakeProp _prop;
        private Day3NotebookFlow _flow;
        private DialogueRunner _runner;
        private View _view;
        private bool _active = true;

        [SetUp]
        public void SetUp()
        {
            _story = new StoryState();
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _mover = new NpcMover(() => 2f);
            _mover.Register(Day3NotebookFlow.AnhDuong, new Vector2(88.65f, 0f), true);
            _prop = new FakeProp();
            _flow = new Day3NotebookFlow(_director, _journey, _mover, _story, () => _active, x => 92f, _prop);

            TuningConfig tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            TextAsset file = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D3_ANH_DUONG_NOTEBOOK.json");
            Assert.That(file, Is.Not.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), new[] { file },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            _view = new View();
            _runner = new DialogueRunner(library, new GameState(new InputLock()), _view, _story, new ConditionEvaluator(_story),
                new MeritLedger(tuning.Merit), _director.Commands);
            _director.BindDialogueRunner(_runner);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        [Test]
        public void SheGetsOff_AtTheSecondToLastStation_AndHerSketchbookStaysOnTheFloor()
        {
            Assert.That(_flow.DropStation, Is.EqualTo(_journey.FinalStationIndex - 1));
            _journey.AdvanceTo(_flow.DropStation - 1, "test");
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.Waiting), "not before Đại học Quốc gia");

            _journey.AdvanceTo(_flow.DropStation, "test");
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.Leaving));
            Assert.That(_journey.CurrentStationName, Is.EqualTo("Đại học Quốc gia"));
            Walk();
            Assert.That(_mover.IsPresent(Day3NotebookFlow.AnhDuong), Is.False, "she got off");
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.NotebookDown));
            Assert.That(_prop.Shown, Is.True);
            Assert.That(_prop.At.x, Is.EqualTo(88.65f).Within(0.01f), "where she stood");
        }

        [Test]
        public void PickingItUp_SetsTheDayFourCondition_AndHidesIt()
        {
            DropTheNotebook();
            Start();
            Assert.That(_view.Lines.Last().Text, Does.Contain("Ánh Dương"));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Nhặt giữ lại", "Để đó..." }));
            _view.Choose(0);
            _view.Advance();
            Assert.That(_runner.IsRunning, Is.False);
            _director.Tick(); // NOTEBOOK_PICKED runs after the dialogue
            Assert.That(_story.Get(StoryFlags.AnhDuongNotebookPicked), Is.True);
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.Picked));
            Assert.That(_prop.Shown, Is.False);

            _story.Set(StoryFlags.ChuTranTalked, true);
            Assert.That(DayRules.SecretDayUnlocked(_story), Is.True);
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(3), "option A: day 4 only hinted at, not played");
        }

        [Test]
        public void LeavingIt_ThenTheNextStation_TakesItAway()
        {
            DropTheNotebook();
            Start();
            _view.Choose(1);
            _view.Advance();
            _director.Tick();
            Assert.That(_prop.Shown, Is.True, "still there: a later click can pick it up");

            _journey.AdvanceTo(_flow.DropStation + 1, "test");
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.Gone));
            Assert.That(_prop.Shown, Is.False);
            Assert.That(_story.Get(StoryFlags.AnhDuongNotebookPicked), Is.False);
        }

        [Test]
        public void AfterChuTransTalk_TheProtagonistRecognisesTheName()
        {
            _story.Set(StoryFlags.ChuTranTalked, true);
            DropTheNotebook();
            Start();
            Assert.That(_view.Lines.Last().Text, Does.Contain("con gái chú Trần"));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Nhặt giữ lại", "Để đó..." }));
        }

        [Test]
        public void NothingHappens_OnOtherDays()
        {
            _active = false;
            _journey.AdvanceTo(_flow.DropStation, "test");
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.Waiting));
            Assert.That(_mover.IsPresent(Day3NotebookFlow.AnhDuong), Is.True);
        }

        [Test]
        public void WithTheTanCangStart_SheStillGetsOffAtDaiHocQuocGia()
        {
            _flow.Dispose();
            _journey = new TrainJourney(TrainJourney.StationsFor(true));
            _flow = new Day3NotebookFlow(_director, _journey, _mover, _story, () => true, x => 92f, _prop);
            Assert.That(_journey.GetStationName(_flow.DropStation), Is.EqualTo("Đại học Quốc gia"));
        }

        private void DropTheNotebook()
        {
            _journey.AdvanceTo(_flow.DropStation, "test");
            Walk();
            Assert.That(_flow.Step, Is.EqualTo(Day3NotebookStep.NotebookDown));
        }

        private void Start()
        {
            Assert.That(_runner.StartDialogue(Day3NotebookFlow.Dialogue, new DialogueContext(PropDialogueHandler.PropSpeaker, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            for (int i = 0; i < 10 && _runner.IsRunning && _runner.VisibleChoices.Count == 0; i++)
            {
                _view.Advance();
            }
        }

        private void Walk()
        {
            for (int i = 0; i < 200 && _mover.IsMoving(Day3NotebookFlow.AnhDuong); i++)
            {
                _mover.Tick(0.1f);
            }
        }

        private sealed class FakeProp : INotebookProp
        {
            public bool Shown { get; private set; }
            public Vector2 At { get; private set; }

            public void Show(Vector2 position)
            {
                Shown = true;
                At = position;
            }

            public void Hide() => Shown = false;
        }

        private sealed class View : IDialogueView
        {
            public event Action AdvanceRequested;
            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();
            public List<string[]> Choices { get; } = new List<string[]>();

            public void ShowLine(string speaker, string text) => Lines.Add((speaker, text));

            public void ShowChoices(IReadOnlyList<string> choiceTexts) => Choices.Add(choiceTexts.ToArray());

            public void Hide()
            {
            }

            public void Advance() => AdvanceRequested?.Invoke();

            public void Choose(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
