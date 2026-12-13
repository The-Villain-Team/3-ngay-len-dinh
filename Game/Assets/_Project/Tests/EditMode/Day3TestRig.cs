using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 3 test set-up (DL-528): the real Day 3 dialogue data, director, runner, seats, mover, the two Day 3 seat requests and
    /// Chú Chương's arrest, with a recording dialogue view. Player on T1-03 in a full car.
    /// </summary>
    internal sealed class Day3TestRig : IDisposable
    {
        public static readonly SeatId PlayerSeat = new SeatId("T1-03");
        public static readonly SeatId NeighbourSeat = new SeatId("T1-05");
        public static readonly SeatId GuestSeat = new SeatId("T2-02");
        public static readonly SeatOccupant Guest = SeatOccupant.ForNpc(new NpcId(NpcIds.D3HuyGuest));

        public static readonly string[] Dialogues =
        {
            "D3_GIA_HUY", "D3_GIA_HUY_WALKING", "D3_HUY_WALLET", "D3_THIEN_BAO", "D3_THIEN_AN", "D3_CHI_XUAN", "D3_BE_BI", "D3_BE_BI_INTRO", "D3_ANH_DUNG", "D3_CHUONG_CATCH", "D3_CHUONG_REPORT",
        };

        public static readonly NpcId Huy = new NpcId(NpcIds.GiaHuy);
        public static readonly NpcId Bao = new NpcId(NpcIds.ThienBao);
        public static readonly NpcId Xuan = new NpcId(NpcIds.ChiXuan);
        public static readonly NpcId Bi = new NpcId(NpcIds.BeBi);
        public static readonly NpcId Tan = new NpcId(NpcIds.D3Tan);
        public static readonly NpcId Chuong = new NpcId(NpcIds.Chuong);

        /// <summary>Thiên Bảo stands here, Tân beside him; the car connector nearest to them is at <see cref="ConnectorX"/>.</summary>
        public const float BaoX = 20f;
        public const float ConnectorX = 32f;

        private readonly List<Object> _created = new List<Object>();

        public Day3TestRig()
        {
            DayCarryOver.Clear();
            Tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            var events = ScriptableObject.CreateInstance<EventConfig>();
            _created.Add(events);
            var serialized = new SerializedObject(events);
            serialized.FindProperty("_baoStopOffsetX._value").floatValue = 2.85f;
            serialized.FindProperty("_standUpTimeoutSeconds._value").floatValue = 5f;
            serialized.FindProperty("_arrivalTimeoutSeconds._value").floatValue = 10f;
            serialized.FindProperty("_baoRefuseStationCost._value").floatValue = 0f; // DL-581: no jump at once
            serialized.ApplyModifiedPropertiesWithoutUndo();

            GameState = new GameState(new InputLock());
            Story = new StoryState();
            Rules = new Day3StoryRules(Story);
            Merit = new MeritLedger(Tuning.Merit);
            Director = new EventDirector(new ConditionEvaluator(Story));
            Journey = new TrainJourney();
            Journey.StationArrived += Director.NotifyStationArrived;
            Journey.RegisterSpendCommand(Director.Commands);

            TextAsset[] assets = Dialogues.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(Tuning.Merit), assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            View = new RecordingDialogueView();
            Runner = new DialogueRunner(library, GameState, View, Story, new ConditionEvaluator(Story), Merit, Director.Commands);
            Director.BindDialogueRunner(Runner);

            Seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(PlayerSeat, new Vector2(10.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(NeighbourSeat, new Vector2(11.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(GuestSeat, new Vector2(14f, 0f)),
            });
            Seats.PlaceInitial(GuestSeat, Guest, false);
            Seats.PlaceInitial(NeighbourSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_05")), false);
            Seats.PlaceInitial(PlayerSeat, SeatOccupant.Player, false);
            Player = new FakePlayer(Seats) { CurrentSeat = PlayerSeat };

            Mover = new NpcMover(() => 2f);
            foreach (string npc in DayRoster.Day3Requesters)
            {
                Mover.Register(new NpcId(npc), Vector2.zero, false);
            }

            Mover.Register(Bao, new Vector2(BaoX, 0f), true);
            Mover.Register(Tan, new Vector2(BaoX - 0.9f, 0f), true); // on the side away from the connector, as in the scene
            Mover.Register(Chuong, new Vector2(ConnectorX + 2f, 0f), true);
            Mover.Register(Guest.Npc, new Vector2(14f, 0f), true);
            TextAsset[] spots = new[] { "GIA_HUY", "CHI_XUAN", "BE_BI", "THIEN_BAO" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(spots, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(spots, out IReadOnlyList<DialogueIssue> spotIssues);
            Assert.That(spotIssues, Is.Empty, string.Join("\n", spotIssues));
            Investigate = new InvestigateSession(sets, GameState, Story, new CameraOverrideStack(), Mover, Tuning.Investigate);
            Director.RegisterDeferredCommand(new CommandId(CommandIds.OpenInvestigate), argument => Investigate.Start(new NpcId(argument)), false);
            Flows = SeatRequestSpec.Day3().Select(spec => new Day2SeatRequestFlow(spec, Director, Runner, Story, Merit, Seats, Player, Mover,
                Investigate, GameState, events, Journey, _ => 6.5f, _ => 32f, 0f) { StartAllowed = () => Day == 3 }).ToList();

            // The NPC click handler as the scene maps it, wired like the host.
            Router = new InteractionRouter(GameState.InputLock, Player, _ => 100f);
            Clicks = new NpcDialogueHandler(Router, Runner, new Dictionary<NpcId, DialogueId>
            {
                { Huy, new DialogueId("D3_GIA_HUY") }, { Xuan, XuanFlow.Spec.AfterSeatDialogue.Value }, { Bi, new DialogueId("D3_BE_BI") },
            }, Investigate)
            {
                Intercept = npc => Flows.Any(f => f.BlocksClickOn(npc)),
                SkipReopenAfterInvestigate = npc => Flows.Any(f => f.ReopensAfterInvestigate(npc)),
            };
            Thief = new Day3ThiefFlow(Director, Runner, Story, Mover, Seats, GameState, _ => ConnectorX, Merit, HuyFlow.EndRequestForArrest);
        }

        public TuningConfig Tuning { get; }
        public GameState GameState { get; }
        public StoryState Story { get; }
        public Day3StoryRules Rules { get; }
        public MeritLedger Merit { get; }
        public EventDirector Director { get; }
        public TrainJourney Journey { get; }
        public RecordingDialogueView View { get; }
        public DialogueRunner Runner { get; }
        public SeatRegistry Seats { get; }
        public FakePlayer Player { get; }
        public NpcMover Mover { get; }
        public InvestigateSession Investigate { get; }
        public InteractionRouter Router { get; }
        public NpcDialogueHandler Clicks { get; }
        public List<Day2SeatRequestFlow> Flows { get; }
        public Day3ThiefFlow Thief { get; }
        public int Day { get; set; } = 3;

        // DL-623: Chị Xuân with Bé Bi opens day 3, Gia Huy comes second.
        public Day2SeatRequestFlow XuanFlow => Flows[0];
        public Day2SeatRequestFlow HuyFlow => Flows[1];

        /// <summary>Today's Merit when Gia Huy walks in (after Chị Xuân was ignored, −1), so Huy tests can check his own change.</summary>
        public int MeritBeforeHuy { get; private set; }

        /// <summary>Merit changed since Gia Huy walked in.</summary>
        public int HuyMerit => Merit.DailyMerit - MeritBeforeHuy;

        public void Dispose()
        {
            foreach (Day2SeatRequestFlow flow in Flows)
            {
                flow.Dispose();
            }

            Thief.Dispose();
            Clicks.Dispose();
            Runner.Dispose();
            Director.Dispose();
            Rules.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            DayCarryOver.Clear();
        }

        // ---------- Driving ----------

        public void Tick(float deltaTime = 0.016f)
        {
            Director.Tick();
            foreach (Day2SeatRequestFlow flow in Flows)
            {
                flow.Tick(deltaTime);
            }

            Thief.Tick(deltaTime);
        }

        /// <summary>Finish the approach and play the wallet recovery, with or without Chương.</summary>
        public void ResolveConfrontation()
        {
            Tick();
            Walk();
            AdvanceToChoices();
        }

        public void Walk()
        {
            for (int i = 0; i < 600 && Mover.Npcs.Any(npc => Mover.IsMoving(npc)); i++)
            {
                Mover.Tick(0.1f);
                Thief.Tick(0.1f);
            }

            Mover.Tick(0.1f);
            Thief.Tick(0.1f);
        }

        public void ArriveAtFirstStation()
        {
            Journey.AdvanceTo(1, "test: departure");
            Tick();
            Tick();
        }

        public void NextStation()
        {
            Tick(); // DL-581: a station reached from here on counts for the next requester
            Journey.AdvanceTo(Journey.CurrentStationIndex + 1, "test: next station");
            Tick();
            Tick();
        }

        /// <summary>The requester walks in; its request dialogue starts and runs to its first choices.</summary>
        public void ReachRequest()
        {
            Walk();
            Tick();
            AdvanceToChoices();
        }

        public void FinishLeaving()
        {
            Tick();
            Walk();
            Tick();
        }

        /// <summary>Player stands up, the requester walks to the seat and sits.</summary>
        public void FinishTransfer()
        {
            Tick();
            Player.FinishStandUp();
            Tick();
            Walk();
            Tick();
        }

        public void Start(string dialogue, NpcId? npc = null)
        {
            Assert.That(Runner.StartDialogue(new DialogueId(dialogue), new DialogueContext(npc ?? new NpcId("NPC_TEST"), DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            AdvanceToChoices();
        }

        /// <summary>Advances lines until choices are shown or the dialogue ends.</summary>
        public void AdvanceToChoices()
        {
            for (int i = 0; i < 100 && Runner.IsRunning && Runner.VisibleChoices.Count == 0; i++)
            {
                View.RaiseAdvance();
            }
        }

        public void AdvanceToEnd()
        {
            AdvanceToChoices();
            Assert.That(Runner.IsRunning, Is.False, $"the dialogue ends without another menu; choices [{string.Join(" | ", Choices)}]");
        }

        public string[] Choices => Runner.IsRunning ? Runner.VisibleChoices.Select(c => c.Text).ToArray() : new string[0];

        public void Choose(string text)
        {
            string[] choices = Choices;
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            View.RaiseChoice(index);
            AdvanceToChoices();
        }

        public int Value(MeritAwardId award) => Tuning.Merit.Awards.First(a => a.Award == award).Value;

        // ---------- Common paths ----------

        /// <summary>Station 1: Chị Xuân walks in with Bé Bi; their request runs to its menu (DL-623: they open day 3).</summary>
        public void XuanArrives()
        {
            ArriveAtFirstStation();
            ReachRequest();
            ReachRequest();
        }

        /// <summary>Chị Xuân is ignored and leaves (−1); then the next station is reached, which brings Gia Huy (not yet walked in).</summary>
        public void IgnoreXuanThenNextStation()
        {
            XuanArrives();
            Choose("Không để tâm");
            AdvanceToEnd();
            FinishLeaving();
            Assert.That(XuanFlow.Outcome, Is.EqualTo("refused"));
            MeritBeforeHuy = Merit.DailyMerit;
            NextStation();
        }

        /// <summary>Gia Huy (the second requester) asks; "Hỏi thăm" runs to the menu with "Nhường ghế" / "Từ chối".</summary>
        public void HuyAsksAndExplains()
        {
            IgnoreXuanThenNextStation();
            ReachRequest();
            Choose("Hỏi thăm");
        }

        internal sealed class FakePlayer : IPlayer
        {
            private readonly SeatRegistry _seats;

            public FakePlayer(SeatRegistry seats)
            {
                _seats = seats;
            }

            public SeatId? CurrentSeat { get; set; }

            public Vector2 InteractionOrigin => Vector2.zero;

            public void RequestStandUp()
            {
            }

            public void FinishStandUp()
            {
                _seats.Release(CurrentSeat.Value, SeatOccupant.Player);
                CurrentSeat = null;
            }
        }

        internal sealed class RecordingDialogueView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public void ShowLine(string speaker, string text) => Lines.Add((speaker, text));

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
