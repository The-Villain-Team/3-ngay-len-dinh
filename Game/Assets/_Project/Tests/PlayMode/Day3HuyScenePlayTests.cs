using System.Collections;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.PlayMode
{
    public sealed class Day3HuyScenePlayTests : StorySceneFixture
    {
        private static readonly SeatId GuestSeat = new SeatId("T2-04");
        private static readonly NpcId Guest = new NpcId(NpcIds.D3HuyGuest);

        [UnityTest]
        public IEnumerator WalkingIntoCarTwo_InvestigatesThenGivesHuyTheGuestsSeat()
        {
            yield return StartDayThree();
            float start = Time.time;
            SeatSystemHost seats = Object.FindAnyObjectByType<SeatSystemHost>();
            Assert.That(seats.Registry.GetOccupant(GuestSeat), Is.EqualTo(SeatOccupant.ForNpc(Guest)));
            Assert.That(seats.Registry.GetOccupant(new SeatId("T2-12")),
                Is.EqualTo(SeatOccupant.ForNpc(new NpcId(NpcIds.D3Tan))));
            Assert.That(seats.Registry.TryGetAnchorPosition(GuestSeat, out Vector2 guestPosition), Is.True);

            yield return FinishFamilyRequest(); // user 2026-12-18: no standing up before the day's first seat request is over
            yield return Tap(Keyboard.wKey);
            yield return WaitUntil(() => Player.Pose == PlayerPose.Standing, "standing up after the family's request");
            yield return WalkTo(guestPosition.x - 5.5f);
            yield return new WaitForSeconds(Mathf.Max(0f, StorySystemsHost.HuyAisleOpeningSeconds + 1f - (Time.time - start)));
            Press(Keyboard.dKey, queueEventOnly: true);
            yield return WaitUntil(() => Dialogue.IsShowing, "Gia Huy to ask the passenger", 10f);
            Release(Keyboard.dKey, queueEventOnly: true);
            Assert.That(Story.Runner.CurrentDialogueId.ToString(), Is.EqualTo("D3_GIA_HUY_WALKING"));
            yield return AdvanceUntilChoice("Investigate");
            CollectionAssert.AreEqual(new[] { "Đồng ý", "Từ chối", "Hỏi thăm", "Investigate" }, Choices);

            yield return ChooseWhenLaidOut("Investigate");
            yield return WaitUntil(() => Focus.IsShowing, "Gia Huy's Focus View");
            yield return HoldSpot("HUY_BANDAGE", () => Story.StoryState.Get(StoryFlags.HuyBandageMismatch));
            if (Thought.IsShowing) yield return Tap(Keyboard.escapeKey);
            if (Focus.IsShowing) yield return Tap(Keyboard.escapeKey); // the short thought may already be gone
            yield return WaitUntil(() => !Focus.IsShowing, "leaving Gia Huy's Focus View");
            yield return AdvanceUntilChoice("Băng gạc...");
            yield return ChooseWhenLaidOut("Băng gạc...");
            yield return AdvanceUntilChoice("Đồng ý");
            yield return ChooseWhenLaidOut("Đồng ý");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => seats.Registry.GetOccupant(GuestSeat) == SeatOccupant.ForNpc(Day3ThiefFlow.Huy),
                "Gia Huy to take the guest's exact seat");
            Assert.That(Story.DayMerit, Is.Zero);
            Assert.That(Player.CurrentSeat.HasValue, Is.False);
            Assert.That(GameState.GameState.InputLock.IsLocked, Is.False);
            Assert.That(TryGetNpcPosition(Guest, out Vector2 standingGuest), Is.True);
            Assert.That(standingGuest.x, Is.Not.EqualTo(guestPosition.x));
            NpcSeatPose huy = System.Array.Find(Object.FindObjectsByType<NpcSeatPose>(),
                pose => pose.GetComponent<NpcActor>().Npc == Day3ThiefFlow.Huy);
            Assert.That(huy, Is.Not.Null);
            yield return WaitUntil(() => huy.IsSitting, "Gia Huy's seated sprite");
        }

        [UnityTest]
        public IEnumerator LeavingTheSeatEarly_CanRecoverTheWalletWithoutReporting()
        {
            yield return WalletRoute(false);
        }

        [UnityTest]
        public IEnumerator ReportingFirst_ChuongEscortsBothSuspectsToCarOne()
        {
            yield return WalletRoute(true);
        }

        private static SpriteRenderer Body(NpcId npc)
        {
            NpcActor actor = System.Array.Find(Object.FindObjectsByType<NpcActor>(), a => a.Npc == npc);
            Assert.That(actor, Is.Not.Null, npc.ToString());
            Assert.That(actor.GetComponent<NpcWalkAnimator>(), Is.Not.Null, npc.ToString());
            return actor.transform.Find("Body").GetComponent<SpriteRenderer>();
        }

        [UnityTest]
        public IEnumerator Family_WalksInAndChangesToSeatedPoses()
        {
            yield return StartDayThree();
            var bi = new NpcId(NpcIds.BeBi);
            var xuan = new NpcId(NpcIds.ChiXuan);
            Assert.That(Body(new NpcId(NpcIds.AnhDung)).sprite.name, Is.EqualTo("NPC_ANH_DUNG_Sit"));
            Story.Journey.AdvanceTo(1, "test departure");
            yield return WaitUntil(() => Npcs.Mover.IsMoving(bi), "Bi walking in");
            SpriteRenderer child = Body(bi);
            yield return WaitUntil(() => child.sprite.name.StartsWith("NPC_BE_BI_Walk_"), "Bi's walk cycle");
            yield return WaitUntil(() => child.sprite.name == "NPC_BE_BI_Stand_Worried", "Bi asking for a seat");
            yield return AdvanceUntilChoice("Nhường ghế");
            yield return Frames(2);
            Assert.That(Body(xuan).sprite.name, Is.EqualTo("NPC_CHI_XUAN_Stand_Worried"));
            yield return ChooseWhenLaidOut("Nhường ghế");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => child.sprite.name == "NPC_BE_BI_Sit", "Bi sitting on her mother's lap");
            Assert.That(Body(xuan).sprite.name, Is.EqualTo("NPC_CHI_XUAN_Sit"));
        }

        private IEnumerator WalletRoute(bool report)
        {
            yield return StartDayThree();
            yield return FinishFamilyRequest();
            yield return Tap(Keyboard.wKey);
            yield return WaitUntil(() => Player.Pose == PlayerPose.Standing, "standing up after the family's request");
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Bao, out Vector2 bao), Is.True);
            Press(Keyboard.dKey, queueEventOnly: true);
            yield return WaitUntil(() => Player.transform.position.x >= bao.x - 1.3f || Story.Runner.CurrentDialogueId == HuyWalking
                || Story.Runner.CurrentDialogueId == GamerKidFlow.Dialogue, "walking past the guest to Thiên Bảo", 45f);
            Release(Keyboard.dKey, queueEventOnly: true);
            if (Story.Runner.CurrentDialogueId == HuyWalking)
            {
                // User 2026-12-18: the player stands only after the family's request, so Gia Huy already has his turn in car 2.
                yield return AdvanceUntilChoice("Từ chối");
                yield return ChooseWhenLaidOut("Từ chối");
                yield return AdvanceUntilClosed();
                Press(Keyboard.dKey, queueEventOnly: true);
                yield return WaitUntil(() => Player.transform.position.x >= bao.x - 1.3f
                    || Story.Runner.CurrentDialogueId == GamerKidFlow.Dialogue, "walking on to Thiên Bảo after Gia Huy", 45f);
                Release(Keyboard.dKey, queueEventOnly: true);
            }

            if (Story.Runner.CurrentDialogueId == GamerKidFlow.Dialogue)
            {
                yield return AdvanceUntilChoice("Xin lỗi em nha.");
                yield return ChooseWhenLaidOut("Xin lỗi em nha.");
                yield return AdvanceUntilChoice("Thôi, không phiền em nữa.");
                yield return ChooseWhenLaidOut("Thôi, không phiền em nữa.");
                yield return AdvanceUntilClosed();
                Press(Keyboard.dKey, queueEventOnly: true);
                yield return WaitUntil(() => Player.transform.position.x >= bao.x - 1.3f, "approaching Thiên Bảo after apologizing");
            }

            Release(Keyboard.dKey, queueEventOnly: true);
            yield return null;
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Huy, out _), Is.True);
            yield return ClickNpc(Day3ThiefFlow.Bao);
            yield return AdvanceUntilChoice("Investigate");
            CollectionAssert.AreEqual(new[] { "Investigate" }, Choices);
            yield return ChooseWhenLaidOut("Investigate");
            yield return WaitUntil(() => Focus.IsShowing, "Thiên Bảo's Focus View");
            yield return HoldSpot("BAO_WALLET", () => Story.StoryState.Get(StoryFlags.BaoWallet));
            Assert.That(Story.StoryState.Get(StoryFlags.WalletIsAn), Is.False);
            if (Thought.IsShowing) yield return Tap(Keyboard.escapeKey);
            yield return Tap(Keyboard.escapeKey);
            yield return WaitUntil(() => !Focus.IsShowing, "leaving Focus View");
            if (Dialogue.IsShowing)
            {
                yield return ClickScreen(new Vector2(Screen.width * 0.5f, Screen.height * 0.85f));
                yield return WaitUntil(() => !Dialogue.IsShowing, "leaving Bảo's menu");
            }

            yield return WalkRightToAn();
            yield return ClickNpc(Day3AnWander.An);
            yield return WaitUntil(() => Dialogue.IsShowing, "clicking Thiên Ân within standing interaction range");
            yield return AdvanceUntilChoice("Hỏi chuyện");
            yield return ChooseWhenLaidOut("Hỏi chuyện");
            yield return AdvanceUntilChoice("Khi nào");
            SpriteRenderer anBody = Body(Day3AnWander.An);
            yield return Frames(2);
            Assert.That(anBody.sprite.name, Is.EqualTo("NPC_THIEN_AN_Stand_Worried"));
            yield return ChooseWhenLaidOut("Khi nào");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => anBody.sprite.name.StartsWith("NPC_THIEN_AN_Walk_"), "Ân resuming his search");

            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Chuong, out Vector2 post), Is.True);
            Assert.That(post.x, Is.GreaterThan(Day3AnWander.DefaultMaxX), "Chương is in the next car behind Ân");
            if (report)
            {
                yield return WalkTo(post.x - 1.2f);
                yield return Frames(2);
                yield return ClickNpc(Day3ThiefFlow.Chuong);
                yield return AdvanceUntilChoice("Báo chú Chương về cái ví");
                yield return Frames(2);
                Assert.That(Body(Day3ThiefFlow.Chuong).sprite.name, Is.EqualTo("NPC_CHUONG_Stand_Listening"));
                yield return ChooseWhenLaidOut("Báo chú Chương về cái ví");
                yield return AdvanceUntilClosed();
                yield return WaitUntil(() => Story.StoryState.Get(StoryFlags.WalletTheftReported), "Chương receiving the report");
            }

            int meritBefore = Story.DayMerit;
            Press(Keyboard.aKey, queueEventOnly: true);
            yield return WaitUntil(() => Player.transform.position.x <= bao.x + 1.3f, "returning to Thiên Bảo");
            Release(Keyboard.aKey, queueEventOnly: true);
            yield return Frames(2);
            yield return ClickNpc(Day3ThiefFlow.Bao);
            yield return AdvanceUntilChoice("Cái ví đó !?");
            yield return ChooseWhenLaidOut("Cái ví đó !?");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.Runner.CurrentDialogueId == Day3ThiefFlow.CatchDialogue, "the wallet resolution", 35f);
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => !Story.Day3Thief.IsRunning, "the suspects reaching the next car", 25f);
            Assert.That(Story.StoryState.Get(StoryFlags.WalletRecovered), Is.True);
            Assert.That(Story.StoryState.Get(StoryFlags.HuyAtCatch), Is.EqualTo(report));
            Assert.That(Story.DayMerit - meritBefore, Is.EqualTo(report ? 3 : 2));
            Assert.That(Story.Director.GetState(EventIds.GiaHuySeatRequest), Is.EqualTo(EventRunState.Done));
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Huy, out _), Is.True);
            Assert.That(TryGetNpcPosition(new NpcId(NpcIds.D3Tan), out Vector2 tan), Is.True);
            Assert.That(tan.x, Is.EqualTo(75.9f).Within(0.1f));
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Bao, out Vector2 baoAfter), Is.True);
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Huy, out Vector2 huyAfter), Is.True);
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Chuong, out Vector2 chuongAfter), Is.True);
            Assert.That(baoAfter.x, Is.InRange(0f, 40f));
            Assert.That(huyAfter.x, Is.LessThan(40f));
            Assert.That(huyAfter.x, Is.GreaterThan(baoAfter.x));
            if (report)
            {
                Assert.That(chuongAfter.x, Is.InRange(baoAfter.x, huyAfter.x));
                Press(Keyboard.aKey, queueEventOnly: true);
                yield return WaitUntil(() => Player.transform.position.x <= chuongAfter.x + 0.5f, "meeting the three NPCs in car 1", 40f);
                Release(Keyboard.aKey, queueEventOnly: true);
                yield return Frames(2);
                yield return ClickNpc(Day3ThiefFlow.Chuong);
                yield return WaitUntil(() => Story.Runner.CurrentDialogueId == Day3ThiefFlow.ReportDialogue, "Chương talking after the arrest");
                yield return AdvanceUntilClosed();
            }
            else
            {
                Assert.That(chuongAfter, Is.EqualTo(post));
            }

            yield return WalkRightToAn();
            yield return ClickNpc(Day3AnWander.An);
            yield return WaitUntil(() => Dialogue.IsShowing, "talking to Thiên Ân with the recovered wallet");
            yield return AdvanceUntilChoice("Trả ví");
            yield return ChooseWhenLaidOut("Trả ví");
            yield return AdvanceUntilClosed();
            Assert.That(Story.StoryState.Get(StoryFlags.AnHelped), Is.True);
            int merit = Story.DayMerit;
            yield return ClickNpc(Day3AnWander.An);
            yield return WaitUntil(() => Dialogue.IsShowing, "Ân's thanks after getting the wallet back");
            Assert.That(Choices, Does.Not.Contain("Trả ví"));
            yield return AdvanceUntilClosed();
            Assert.That(Story.DayMerit, Is.EqualTo(merit));
        }

        private IEnumerator WalkRightToAn()
        {
            Press(Keyboard.dKey, queueEventOnly: true);
            yield return WaitUntil(() => TryGetNpcPosition(Day3AnWander.An, out Vector2 an)
                && Player.transform.position.x >= an.x - 0.85f, "catching up to Thiên Ân", 45f);
            Release(Keyboard.dKey, queueEventOnly: true);
            yield return Frames(2);
        }

        [UnityTest]
        public IEnumerator FullCar_SeatedPlayerGetsOneRequestAfterXuan()
        {
            yield return StartDayThree();
            Story.Journey.AdvanceTo(1, "test departure");
            yield return AdvanceUntilChoice("Không để tâm");
            yield return ChooseWhenLaidOut("Không để tâm");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.Director.GetState(EventIds.XuanSeatRequest) == EventRunState.Done, "Xuân and Bi to leave");
            Story.Journey.AdvanceTo(Story.Journey.CurrentStationIndex + 1, "test next station");
            yield return WaitUntil(() => GameState.GameState.CurrentMode == GameMode.Cutscene, "Gia Huy's approach cutscene");
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Huy, out Vector2 before), Is.True);
            yield return WaitUntil(() => TryGetNpcPosition(Day3ThiefFlow.Huy, out Vector2 here) && here.x < before.x - 0.6f,
                "Gia Huy walking toward the player");
            SpriteRenderer huyBody = Body(Day3ThiefFlow.Huy);
            yield return WaitUntil(() => huyBody.sprite.name.StartsWith("NPC_GIA_HUY_Walk"), "Huy's walk cycle");
            yield return AdvanceUntilChoice("Hỏi thăm", 25f);
            yield return WaitUntil(() => huyBody.sprite.name.EndsWith("_Nervous"), "Huy holding his arm");
            Assert.That(Player.CurrentSeat.HasValue, Is.True);
            Assert.That(Story.Runner.CurrentDialogueId.ToString(), Is.EqualTo("D3_GIA_HUY"));
            yield return ChooseWhenLaidOut("Hỏi thăm");
            yield return AdvanceUntilChoice("Từ chối");
            yield return ChooseWhenLaidOut("Từ chối");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.Director.GetState(EventIds.GiaHuySeatRequest) == EventRunState.Done, "Gia Huy to reach his waiting spot", 25f);
            yield return Tap(Keyboard.wKey);
            yield return WaitUntil(() => Player.Pose == PlayerPose.Standing, "standing up after the request");
            Assert.That(Object.FindAnyObjectByType<SeatSystemHost>().Registry.TryGetAnchorPosition(GuestSeat, out Vector2 guestAt), Is.True);
            yield return WalkTo(guestAt.x);
            Assert.That(Dialogue.IsShowing, Is.False);
            Assert.That(TryGetNpcPosition(Day3ThiefFlow.Huy, out _), Is.True);
        }

        private IEnumerator ChooseWhenLaidOut(string text)
        {
            yield return Frames(3);
            Canvas.ForceUpdateCanvases();
            yield return Choose(text);
        }

        /// <summary>Chị Xuân and Bé Bi open day 3; the player stays seated until their request is over (ignored here).</summary>
        private static readonly DialogueId HuyWalking = new DialogueId("D3_GIA_HUY_WALKING");

        private IEnumerator FinishFamilyRequest()
        {
            Assert.That(Player.TryStandFromInput(), Is.False, "the player cannot stand up before the first seat request");
            Story.Journey.AdvanceTo(1, "test departure");
            yield return AdvanceUntilChoice("Không để tâm");
            yield return ChooseWhenLaidOut("Không để tâm");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.Director.GetState(EventIds.XuanSeatRequest) == EventRunState.Done, "Xuân and Bi to leave");
        }

        private IEnumerator StartDayThree()
        {
            DayCarryOver.Store(3, null, 0, 0);
            yield return StartScene();
            yield return WaitUntil(() => Story.Greeting.IsPlaying, "Day 3 greeting");
            Story.Greeting.Skip();
            Assert.That(Story.CurrentDay, Is.EqualTo(3));
        }
    }
}
