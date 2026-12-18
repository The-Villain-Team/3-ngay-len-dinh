using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// The Day 3 seat request, shared conversation with Chị Xuân and Bé Bi, and the two clues that unlock Anh Dũng's family dialogue.
    /// </summary>
    public sealed class Day3XuanBiDungTests
    {
        private Day3TestRig _rig;

        [SetUp]
        public void SetUp() => _rig = new Day3TestRig();

        [TearDown]
        public void TearDown() => _rig.Dispose();

        [Test]
        public void Xuan_OpensDayThree_WithBi()
        {
            _rig.ArriveAtFirstStation();
            Assert.That(_rig.XuanFlow.Step, Is.EqualTo(WorkerEventStep.Approaching), "DL-623: the family comes first");
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Bi), Is.True);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Xuan), Is.True, "user 2026-12-18: Chị Xuân walks in behind Bé Bi");
            _rig.Walk();
            _rig.Tick();
            Assert.That(_rig.Runner.CurrentDialogueId, Is.EqualTo(new DialogueId("D3_BE_BI_INTRO")));
            Assert.That(_rig.XuanFlow.Step, Is.EqualTo(WorkerEventStep.Intro), "her reaching the waiting spot does not skip Bé Bi's introduction");
            _rig.AdvanceToEnd();
            Assert.That(_rig.Mover.IsMoving(Day3TestRig.Xuan), Is.True, "Chị Xuân runs up once the introduction ends");
            _rig.ReachRequest();
            Assert.That(_rig.XuanFlow.State, Is.EqualTo(EventRunState.Running));
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.NotRun));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Bi), Is.True, "Bé Bi came along");
            Assert.That(_rig.View.Lines.Skip(_rig.View.Lines.Count - 3).Select(l => l.Speaker), Is.EqualTo(new[] { "Bé Bi", "Chị Xuân", "Chị Xuân" }));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Không để tâm", "Nhường ghế" }));
        }

        [Test]
        public void Xuan_TakesThePlayerSeat_EvenWithAFreeSeatNearby()
        {
            SeatId neighbour = Day3TestRig.NeighbourSeat;
            _rig.Seats.Release(neighbour, _rig.Seats.GetOccupant(neighbour));
            _rig.XuanArrives();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Không để tâm", "Nhường ghế" }));

            _rig.Choose("Nhường ghế");
            _rig.FinishTransfer();

            Assert.That(_rig.Seats.GetState(neighbour), Is.EqualTo(SeatState.Free));
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Xuan)));
            Assert.That(_rig.Player.CurrentSeat, Is.Null);
        }

        [Test]
        public void Huy_ComesWithTheNextStation_NotByWaitingSeatedAlone()
        {
            _rig.XuanArrives();
            _rig.Choose("Không để tâm");
            _rig.AdvanceToEnd();
            _rig.FinishLeaving();
            int station = _rig.Journey.CurrentStationIndex;

            WaitSeated(SeatRequestSpec.Day3XuanSeatedFallbackSeconds + 5f);
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.NotRun), "DL-581: he comes with a new station, not after a seated wait alone");
            Assert.That(_rig.Journey.CurrentStationIndex, Is.EqualTo(station), "no station passed");

            _rig.NextStation(); // the station clock (time on the train)
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.Running), "the next station brings him");
            _rig.ReachRequest();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));
        }

        [Test]
        public void Huy_FallbackTime_DoesNotCount_WhileThePlayerStands()
        {
            _rig.XuanArrives();
            _rig.Choose("Không để tâm");
            _rig.AdvanceToEnd();
            _rig.FinishLeaving();
            _rig.Seats.Release(Day3TestRig.PlayerSeat, SeatOccupant.Player);
            _rig.Player.CurrentSeat = null;

            WaitSeated(SeatRequestSpec.Day3XuanSeatedFallbackSeconds + 5f);
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.NotRun), "standing: he does not come");
        }

        private void WaitSeated(float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.5f)
            {
                foreach (Day2SeatRequestFlow flow in _rig.Flows)
                {
                    flow.Tick(0.5f);
                }

                _rig.Director.Tick();
            }

            _rig.Tick();
        }

        [Test]
        public void Xuan_Ignored_MinusOne_BothLeave()
        {
            _rig.XuanArrives();
            int before = _rig.Merit.DailyMerit;
            _rig.Choose("Không để tâm");
            _rig.AdvanceToEnd();
            _rig.Tick(); // XUAN_LEAVE runs: both walk away
            Assert.That(_rig.XuanFlow.BlocksClickOn(Day3TestRig.Xuan), Is.True, "her click does not reopen the request while she leaves");
            Assert.That(_rig.XuanFlow.BlocksClickOn(Day3TestRig.Bi), Is.True, "Bé Bi is leaving too");
            Assert.That(_rig.Runner.IsRunning, Is.False);
            _rig.FinishLeaving();
            Assert.That(_rig.Story.Get(StoryFlags.XuanIgnored), Is.True);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(before - 1));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Xuan), Is.False);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Bi), Is.False);
        }

        [Test]
        public void FamilyInvestigate_UsesTheSelectedCharacter_AndUnlocksBisDrawing()
        {
            _rig.XuanArrives();
            _rig.Choose("Nhường ghế");
            _rig.FinishTransfer();

            _rig.Choose("Investigate");
            _rig.Tick();
            Assert.That(_rig.Investigate.Npc, Is.EqualTo(Day3TestRig.Xuan));
            Assert.That(_rig.Investigate.SpotIds, Is.EqualTo(new[] { "XUAN_RING", "XUAN_BAG" }));
            _rig.Investigate.Exit();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));
            Assert.That(_rig.Runner.RequestLeave(), Is.True);

            _rig.Start("D3_BE_BI", Day3TestRig.Bi);
            _rig.Choose("Investigate");
            _rig.Tick();
            Assert.That(_rig.Investigate.Npc, Is.EqualTo(Day3TestRig.Bi));
            Assert.That(_rig.Investigate.SpotIds, Is.EqualTo(new[] { "BI_DRAWING" }));
            Assert.That(_rig.Investigate.BeginHold("BI_DRAWING"), Is.True);
            _rig.Investigate.Tick(10f);
            _rig.Investigate.Exit();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Bức tranh", "Chào hỏi", "Investigate" }));
            Assert.That(_rig.Runner.RequestLeave(), Is.True);

            _rig.Start("D3_CHI_XUAN", Day3TestRig.Xuan);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));
        }

        [Test]
        public void Xuan_GiveSeat_ThanksThenSheSits_BiOnHerLap_ThenTheTalkContinues()
        {
            _rig.XuanArrives();
            int before = _rig.Merit.DailyMerit;
            float? steppedTo = null;
            _rig.XuanFlow.StepPlayerAside = x => steppedTo = x;
            _rig.Choose("Nhường ghế");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Bé Bi", "Em cảm ơn anh")), "the thanks come before the seat change");
            Assert.That(steppedTo, Is.Null);
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.Player), "still seated during the thanks");

            _rig.FinishTransfer();
            Assert.That(steppedTo, Is.EqualTo(10.75f + SeatRequestSpec.Day3XuanStepAsideOffsetX), "the player steps aside once standing");
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Xuan)));
            Assert.That(_rig.Story.Get(StoryFlags.XuanSeatGiven), Is.True);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(before + _rig.Value(MeritAwards.XuanSeatGiven)));
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Bi, out Vector2 bi), Is.True);
            Assert.That(bi, Is.EqualTo(new Vector2(10.75f, 0f) + SeatRequestSpec.Day3BiLapOffset), "Bé Bi sits on her mother's lap");
            Assert.That(_rig.Runner.IsRunning, Is.True, "the talk continues by itself");
            _rig.AdvanceToChoices();
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Hai mẹ con trông thật hạnh phúc"));

            Assert.That(_rig.Runner.RequestLeave(), Is.True, "a click outside the box ends the talk");
            Assert.That(_rig.Runner.IsRunning, Is.False);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Bi_DadAndSunRemainReachableInEitherOrder(bool askDadFirst)
        {
            _rig.Story.Set(StoryFlags.SunOnDrawing, true);
            _rig.Start("D3_BE_BI", Day3TestRig.Bi);
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Bé Bi cứ ôm khư khư bức tranh trong tay."));
            _rig.Choose("Bức tranh");
            Assert.That(_rig.Story.Get(StoryFlags.BiBadgeGift), Is.False);

            string first = askDadFirst ? "Nay ba có đi không?" : "Mặt trời?";
            string second = askDadFirst ? "Mặt trời?" : "Nay ba có đi không?";
            _rig.Choose(first);
            Assert.That(_rig.Choices, Does.Contain(second));
            Assert.That(_rig.Runner.RequestLeave(), Is.True);

            _rig.Start("D3_BE_BI", Day3TestRig.Bi);
            _rig.Choose(second);
            Assert.That(_rig.Story.Get(StoryFlags.BiBadgeGift), Is.True);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Chào hỏi", "Investigate" }));
            _rig.Choose("Chào hỏi");
            Assert.That(_rig.View.Lines.Last().Speaker, Is.EqualTo("Bé Bi"));
            _rig.Start("D3_BE_BI", Day3TestRig.Bi);
            Assert.That(_rig.Choices, Does.Contain("Chào hỏi"));
        }

        [Test]
        public void Xuan_CanBeGreetedAgainAfterAskingAboutTheTrip()
        {
            _rig.XuanArrives();
            _rig.Choose("Nhường ghế");
            _rig.FinishTransfer();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));
            _rig.Choose("Hỏi thăm");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Dạ, con nít hay thích đi chơi mấy này."));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Chào hỏi", "Investigate" }));
            _rig.Choose("Chào hỏi");
            Assert.That(_rig.View.Lines.Last().Speaker, Is.EqualTo("Chị Xuân"));
            _rig.Start("D3_CHI_XUAN", Day3TestRig.Xuan);
            Assert.That(_rig.Choices, Does.Contain("Chào hỏi"));
        }

        [Test]
        public void Dung_ChiXuanBeBi_NeedsTheBadgeMeaning_AndHisBadge_InAnyOrder()
        {
            var cases = new[] { (false, false), (true, false), (false, true) };
            foreach ((bool meaning, bool badge) in cases)
            {
                using (var rig = new Day3TestRig())
                {
                    rig.Story.Set(StoryFlags.BiBadgeGift, meaning);
                    rig.Story.Set(StoryFlags.DungBadgeSeen, badge);
                    rig.Start("D3_ANH_DUNG");
                    Assert.That(rig.Choices, Is.EqualTo(new[] { "Chào hỏi...", "Investigate" }), $"meaning {meaning}, badge {badge}");
                    rig.Choose("Chào hỏi...");
                    Assert.That(rig.Runner.IsRunning, Is.False, "he does not want to talk; nothing else to say");
                    Assert.That(rig.View.Lines.Last(), Is.EqualTo(("Anh Dũng", "Anh đang không muốn nói chuyện em ơi")));
                }
            }

            _rig.Story.Set(StoryFlags.DungBadgeSeen, true); // badge first, the meaning later
            _rig.Story.Set(StoryFlags.BiBadgeGift, true);
            _rig.Start("D3_ANH_DUNG");
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Chào hỏi...", "Chị Xuân và bé Bi...", "Investigate" }));
            _rig.Choose("Chào hỏi...");
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Anh Dũng", "Anh đang không muốn nói chuyện em ơi")));
            Assert.That(_rig.Runner.IsRunning, Is.False);
        }

        private void DungTalkTo(params string[] choices)
        {
            _rig.Story.Set(StoryFlags.BiBadgeGift, true);
            _rig.Story.Set(StoryFlags.DungBadgeSeen, true);
            _rig.Start("D3_ANH_DUNG");
            _rig.Choose("Chị Xuân và bé Bi...");
            foreach (string choice in choices)
            {
                _rig.Choose(choice);
            }

            Assert.That(_rig.Runner.IsRunning, Is.False, "an ending was reached");
        }

        [Test]
        public void Dung_Reconcile_MeritOnce_MoodOnlyAfterArrival()
        {
            DungTalkTo("Họ có vẻ buồn...", "Cũng vất vả cho anh...", "Họ cũng nhớ anh lắm...", "Anh cứ đi đi...");
            Assert.That(_rig.View.Lines.Any(l => l.Text == "Giờ con bé cũng ít hỏi khi nào anh về nữa..."), Is.True);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Anh Dũng", "Lần này anh nên nghe con bé muốn gì")));
            Assert.That(_rig.Story.Get(StoryFlags.DungConvinced), Is.True);
            Assert.That(_rig.Story.Get(StoryFlags.DungTalkEnded), Is.True);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(_rig.Value(MeritAwards.DungConvinced)));

            _rig.Start("D3_ANH_DUNG");
            Assert.That(_rig.Runner.IsRunning, Is.False);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Anh Dũng đi tìm hai mẹ con rồi.")));
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(_rig.Value(MeritAwards.DungConvinced)), "once");
        }

        [Test]
        public void Dung_BadEnd_GoesWithoutAdvice_NoMerit()
        {
            DungTalkTo("Họ đang trên tàu...", "Anh đi đi...");
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC", "Thì anh cứ đi đi, hãy cứ xa em và đừng ngẫm nghĩ")));
            Assert.That(_rig.Story.Get(StoryFlags.DungGoesUnadvised), Is.True);
            Assert.That(_rig.Story.Get(StoryFlags.DungConvinced), Is.False);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(0));

            _rig.Start("D3_ANH_DUNG");
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Anh Dũng đi tìm hai mẹ con rồi.")));
        }

        [TestCase(new[] { "Họ có vẻ buồn...", "Gia đình quan trọng hơn..." }, "Em nói thì dễ lắm. Cuộc đời chứ có phải phim đâu mà chỉ cần có nhau là đủ")]
        [TestCase(new[] { "Họ đang trên tàu...", "Họ có vẻ buồn...", "Cũng vất vả cho anh...", "Đến lúc anh quyết định rồi..." }, "Anh cảm ơn em đã nói, nhưng chuyện này để anh tự giải quyết")]
        [TestCase(new[] { "Họ có vẻ buồn...", "Cũng vất vả cho anh...", "Họ cũng nhớ anh lắm...", "Anh nên xin lỗi..." }, "Anh cần nghĩ xem mình thực sự thay đổi được điều gì")]
        [TestCase(new[] { "Họ có vẻ buồn...", "Cũng vất vả cho anh...", "Họ cũng nhớ anh lắm...", "Anh cứ suy nghĩ..." }, "Cảm ơn em. Có lẽ anh cần bình tĩnh một chút trước khi gặp hai mẹ con")]
        public void Dung_OtherEndings_NoMerit_ThenOnlySilence(string[] choices, string lastLine)
        {
            DungTalkTo(choices);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Anh Dũng", lastLine)));
            Assert.That(_rig.Story.Get(StoryFlags.DungTalkEnded), Is.True);
            Assert.That(_rig.Story.Get(StoryFlags.DungConvinced) || _rig.Story.Get(StoryFlags.DungGoesUnadvised), Is.False);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(0));

            _rig.Start("D3_ANH_DUNG");
            Assert.That(_rig.Runner.IsRunning, Is.False);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Anh Dũng", "...")));
        }

        [Test]
        public void Dung_Reconcile_WalksToChiXuan_Once_AndHerTalkShowsTheMood()
        {
            var dung = new NpcId(NpcIds.AnhDung);
            _rig.Mover.Register(dung, new Vector2(40f, 0f), true);
            _rig.Mover.Place(Day3TestRig.Xuan, new Vector2(10.75f, 0f));
            using (var finds = new Day3DungFindsFamily(_rig.Runner, _rig.Story, _rig.Mover, _ => Day3TestRig.ConnectorX))
            {
                bool badEndingReached = false;
                finds.BadEndingReached += () => badEndingReached = true;
                _rig.Start("D3_ANH_DUNG");
                _rig.Runner.RequestLeave();
                Assert.That(finds.Started, Is.False, "talking without an ending does not send him");

                _rig.Story.Set(StoryFlags.BiBadgeGift, true);
                _rig.Story.Set(StoryFlags.DungBadgeSeen, true);
                _rig.Start("D3_ANH_DUNG");
                _rig.Choose("Chị Xuân và bé Bi...");
                _rig.Choose("Họ có vẻ buồn...");
                _rig.Choose("Cũng vất vả cho anh...");
                _rig.Choose("Họ cũng nhớ anh lắm...");
                _rig.View.RaiseChoice(Array.IndexOf(_rig.Choices, "Anh cứ đi đi..."));
                Assert.That(_rig.Runner.IsRunning, Is.True);
                Assert.That(finds.Started, Is.False, "he listens until the talk ends");
                _rig.AdvanceToEnd();
                Assert.That(finds.IsTravelling, Is.True);
                Assert.That(_rig.Story.Get(StoryFlags.DungWithFamily), Is.False, "the family talks are still hidden during his walk");
                _rig.Walk();
                Assert.That(finds.Outcome, Is.EqualTo("family"));
                Assert.That(badEndingReached, Is.False, "the happy reunion stays interactive");
                Assert.That(_rig.Story.Get(StoryFlags.DungWithFamily), Is.True);
                Assert.That(_rig.Mover.TryGetPosition(dung, out Vector2 at), Is.True);
                Assert.That(at.x, Is.EqualTo(10.75f + Day3DungFindsFamily.StandBesideOffsetX).Within(0.01f), "beside Chị Xuân");

                _rig.Start("D3_ANH_DUNG");
                Assert.That(_rig.Mover.IsMoving(dung), Is.False, "once");
                _rig.Choose("Hỏi thăm");

                _rig.Start("D3_CHI_XUAN", Day3TestRig.Xuan);
                Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Cả nhà trông thật hạnh phúc")));
                Assert.That(_rig.Choices, Does.Contain("Investigate"), "her topics stay");
                _rig.Choose("Hỏi thăm cả nhà");
                _rig.Start("D3_BE_BI", Day3TestRig.Bi);
                Assert.That(_rig.Choices, Does.Contain("Hỏi Bi về bức tranh"));
            }
        }

        [Test]
        public void Dung_BadEnd_StandsApartAndSignalsToDisableInteractionOnArrival()
        {
            var dung = new NpcId(NpcIds.AnhDung);
            _rig.Mover.Register(dung, new Vector2(40f, 0f), true);
            _rig.Mover.Place(Day3TestRig.Xuan, new Vector2(10.75f, 0f));
            using (var finds = new Day3DungFindsFamily(_rig.Runner, _rig.Story, _rig.Mover, _ => Day3TestRig.ConnectorX))
            {
                int arrivals = 0;
                finds.BadEndingReached += () => arrivals++;
                DungTalkTo("Họ đang trên tàu...", "Anh đi đi...");
                Assert.That(arrivals, Is.Zero);
                _rig.Walk();
                Assert.That(finds.Outcome, Is.EqualTo("family"));
                Assert.That(arrivals, Is.EqualTo(1));
                Assert.That(_rig.Mover.TryGetPosition(dung, out Vector2 at), Is.True);
                Assert.That(at.x, Is.EqualTo(10.75f + Day3DungFindsFamily.StandApartOffsetX).Within(0.01f));
            }
        }

        [Test]
        public void Dung_OtherEnding_DoesNotWalk()
        {
            var dung = new NpcId(NpcIds.AnhDung);
            _rig.Mover.Register(dung, new Vector2(40f, 0f), true);
            _rig.Mover.Place(Day3TestRig.Xuan, new Vector2(10.75f, 0f));
            using (var finds = new Day3DungFindsFamily(_rig.Runner, _rig.Story, _rig.Mover, _ => Day3TestRig.ConnectorX))
            {
                DungTalkTo("Họ có vẻ buồn...", "Gia đình quan trọng hơn...");
                Assert.That(finds.Started, Is.False);
            }
        }

        [Test]
        public void Dung_WithoutChiXuanOnTheTrain_LeavesToLookInAnotherCar()
        {
            var dung = new NpcId(NpcIds.AnhDung);
            _rig.Mover.Register(dung, new Vector2(40f, 0f), true);
            using (var finds = new Day3DungFindsFamily(_rig.Runner, _rig.Story, _rig.Mover, _ => Day3TestRig.ConnectorX))
            {
                DungTalkTo("Họ có vẻ buồn...", "Cũng vất vả cho anh...", "Họ cũng nhớ anh lắm...", "Anh cứ đi đi...");
                Assert.That(finds.Outcome, Is.EqualTo("left"));
                Assert.That(_rig.Story.Get(StoryFlags.DungWithFamily), Is.False);
                _rig.Walk();
                Assert.That(_rig.Mover.IsPresent(dung), Is.False);
            }
        }

        [Test]
        public void SpotData_XuanAndDung_LoadWithTheirClueFlagsAndPictures()
        {
            TextAsset[] assets = new[] { "CHI_XUAN", "BE_BI", "ANH_DUNG" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(sets.Select(s => s.Spots.Count), Is.EqualTo(new[] { 2, 1, 3 }), "ring and bag / drawing / ring, badge and watch");
            Assert.That(assets[1].text, Does.Contain("D3_SUN_ON_DRAWING").And.Contain("BI_DRAWING"));
            Assert.That(sets[1].Spots.Single().Image, Is.Null.Or.Empty, "The detail video replaces the placeholder picture.");
            Assert.That(assets[2].text, Does.Contain("D3_DUNG_BADGE_SEEN"));
            Assert.That(assets[2].text, Does.Not.Contain("DUNG_SUN_BADGE"), "user 2026-12-14: no placeholder picture; the Focus View close-up shows the badge");
        }
    }
}
