using System.Collections;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.DevTools;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CongQuaExpress.Tests.PlayMode
{
    /// <summary>
    /// Play Mode scenarios in <c>BaoEvent_Test.unity</c>, driven by real keyboard and mouse input. They replace the earlier hand-scripted
    /// Unity MCP runs; story logic details stay in the EditMode <c>JourneySliceTests</c>. Visual checks remain the user's playthrough.
    /// </summary>
    public sealed class BaoEventScenePlayTests : StorySceneFixture
    {
        private const string RefuseBao = "Không, tôi cũng mệt mà.";
        private const string GiveBaoSeat = "Được thôi...";
        private static readonly NpcId Quan = new NpcId(NpcIds.Quan);
        private static readonly NpcId Girl = new NpcId(NpcIds.PinkHairGirl);

        [UnityTest]
        public IEnumerator Thu_AppearsOnDayTwo_AndTheShipperMapCanBePlayed()
        {
            yield return StartScene();
            NpcId thu = ThuShipperFlow.Thu;
            Assert.That(TryGetNpcPosition(thu, out _), Is.False);

            Story.SetDay(2);
            Assert.That(TryGetNpcPosition(thu, out Vector2 position), Is.True);
            NpcActor actor = Object.FindObjectsByType<NpcActor>(FindObjectsInactive.Exclude).Single(n => n.Npc == thu);
            Assert.That(actor.IsInteractable, Is.True);
            Assert.That(actor.transform.Find("Body").GetComponent<SpriteRenderer>().sprite, Is.Not.Null);

            Player.PlaceStandingAt(position.x - 0.7f);
            Object.FindAnyObjectByType<CameraRig>().SnapToDesired();
            yield return Frames(3);
            yield return ClickNpc(thu);
            yield return WaitUntil(() => Dialogue.IsShowing, "Thư's first line", 4f);
            yield return AdvanceUntilChoice("Có chuyện gì vậy bạn?");
            yield return Choose("Có chuyện gì vậy bạn?");
            yield return AdvanceUntilChoice("Được");
            yield return Choose("Được");
            yield return WaitUntil(() => Object.FindAnyObjectByType<ShipperMapView>() != null, "Shipper map");

            ShipperMapView map = Object.FindAnyObjectByType<ShipperMapView>();
            Button confirm = map.GetComponentsInChildren<Button>().Single(button => button.name == "Xác nhận vị trí");
            Assert.That(confirm.interactable, Is.False);
            yield return ClickShipperButton(map, "A1");
            Assert.That(confirm.interactable, Is.True);
            yield return ClickShipperButton(map, "Xác nhận vị trí");
            Assert.That(confirm.interactable, Is.False);
            TMPro.TMP_Text feedback = map.GetComponentsInChildren<TMPro.TMP_Text>().Single(text => text.name == "Feedback");
            Assert.That(feedback.text, Is.EqualTo("Ảnh vừa qua chợ thì mới thấy rào."));

            yield return ClickShipperButton(map, "A2");
            yield return ClickShipperButton(map, "Xác nhận vị trí");
            yield return ClickShipperButton(map, "Xin gợi ý");
            Assert.That(feedback.text, Does.Contain(ShipperMapSession.Hint));
            yield return ClickShipperButton(map, "Xin gợi ý"); // the same button closes the hint

            yield return ClickShipperButton(map, "C4");
            yield return ClickShipperButton(map, "Xác nhận vị trí");
            Assert.That(map.gameObject.activeSelf, Is.False);
            Assert.That(Story.Runner.CurrentDialogueId, Is.EqualTo(ThuShipperFlow.Win));
            yield return AdvanceUntilClosed();
            Assert.That(Story.StoryState.Get(StoryFlags.ThuShipperCompleted), Is.True);
            Assert.That(Story.DayMerit, Is.EqualTo(1));
        }

        private IEnumerator ClickShipperButton(ShipperMapView map, string name)
        {
            Button button = map.GetComponentsInChildren<Button>().Single(item => item.name == name);
            Vector2 point = ScreenCenter(button);
            Assert.That(new Rect(0, 0, Screen.width, Screen.height).Contains(point), Is.True,
                $"Shipper button '{name}' should be on screen (center {point}).");
            yield return ClickScreen(point);
        }

        [UnityTest]
        public IEnumerator Nguyen_OneSpotOpensBothPapers_CirclesMoveAndComparisonWorksAtZeroAttempts()
        {
            yield return StartScene();
            Story.SetDay(2);
            var nguyen = new NpcId(NpcIds.Nguyen);
            Assert.That(Npcs.Mover.Place(nguyen, new Vector2(13.6f, 0f)), Is.True);
            while (Story.Investigate.RemainingAttempts > 1)
            {
                Assert.That(Story.InvestigateBudget.TryConsume(), Is.True);
            }

            Assert.That(Story.Investigate.Start(nguyen), Is.True);
            yield return HoldSpot("NGUYEN_PAPERS", () => Story.StoryState.Get(StoryFlags.NguyenPapersFound));
            Assert.That(Story.Investigate.RemainingAttempts, Is.Zero);
            yield return WaitUntil(() => Focus.GetComponentsInChildren<Button>().Any(b => b.name == "Xác nhận"), "both papers to open");
            int station = Station;
            var blank = new Vector2(0.17f, 0.35f);
            yield return ClickNguyenArea("Bảng tổng kết", blank);
            var paper = (RectTransform)Focus.GetComponentsInChildren<Image>().Single(image => image.name == "Bảng tổng kết").transform;
            var mark = (RectTransform)paper.Find("Vòng tròn");
            Assert.That(mark.gameObject.activeSelf, Is.True);
            Assert.That(Vector2.Distance(mark.anchorMin, blank), Is.LessThan(0.01f));
            var ring = mark.GetComponent<RawImage>();
            Assert.That(ring.texture, Is.Not.Null, "the red pen loop art (user 2026-12-13) or the code-drawn red ring");
            yield return ClickNguyenArea("Xác nhận", Vector2.one * 0.5f);
            Assert.That(Focus.GetComponentsInChildren<TMPro.TMP_Text>().Any(text => text.text == "Hmmm, hình như không có gì bất thường"), Is.True);
            Assert.That(Story.StoryState.Get(StoryFlags.NguyenPapersCompared), Is.False);
            Assert.That(Story.Investigate.IsActive, Is.True);

            yield return ClickNguyenArea("Quay lại", Vector2.one * 0.5f);
            yield return ClickNguyenArea("Đối chiếu", Vector2.one * 0.5f);
            Assert.That(mark.gameObject.activeSelf, Is.False);
            // The units "tr" / "k" of the total rows on the 1024 x 1536 sheet grid (NguyenComparisonView, user 2026-12-13).
            var summaryUnit = new Vector2(0.847f, 0.234f);
            var handoverUnit = new Vector2(0.853f, 0.336f);
            yield return ClickNguyenArea("Phiếu bàn giao", handoverUnit);
            yield return ClickNguyenArea("Bảng tổng kết", summaryUnit);
            Assert.That(Vector2.Distance(mark.anchorMin, summaryUnit), Is.LessThan(0.01f));
            yield return ClickNguyenArea("Xác nhận", Vector2.one * 0.5f);
            Assert.That(Story.StoryState.Get(StoryFlags.NguyenPapersCompared), Is.True);
            Assert.That(Story.StoryState.Get(StoryFlags.NguyenExposed), Is.False);
            Assert.That(Story.Investigate.IsActive, Is.False);
            Assert.That(Story.Investigate.RemainingAttempts, Is.Zero);
            Assert.That(Station, Is.EqualTo(station));
        }

        private IEnumerator ClickNguyenArea(string label, Vector2 position)
        {
            Image area = Focus.GetComponentsInChildren<Image>().Single(image => image.name == label);
            var rect = (RectTransform)area.transform;
            Canvas canvas = area.GetComponentInParent<Canvas>();
            Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector2 localPoint = Rect.NormalizedToPoint(rect.rect, position);
            yield return ClickScreen(RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(localPoint)));
        }

        [UnityTest]
        public IEnumerator Smoke_SceneBuildsEverySystem_AndDeparts()
        {
            yield return StartScene();

            Assert.That(Story.BaoEvent, Is.Not.Null, "Báo event");
            Assert.That(Story.QuanEvent, Is.Not.Null, "Quân event");
            Assert.That(Story.GirlSeatChange, Is.Not.Null, "the girl's seat change");
            Assert.That(Story.SeatChange, Is.Not.Null, "seat-change confirmation");
            Assert.That(Player.CurrentSeat.HasValue, Is.True, "the player starts seated");
            Assert.That(Station, Is.Zero, "Thảo Điền");
            Assert.That(GameState.GameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));

            Object.FindAnyObjectByType<StationArrivalStub>().Fire();
            yield return Frames(4);
            yield return WaitUntil(() => Station == 1, "departure to station 1", 5f);
            yield return WaitUntil(() => Story.BaoEvent.Step != BaoEventStep.Waiting, "Báo's event to start");
        }

        [UnityTest]
        public IEnumerator BaoFirstLine_ThenTheSystemWindowUnlocksInvestigate_ThenHisChoicesOfferIt()
        {
            yield return StartScene();
            Assert.That(Story.InvestigateUnlock.IsUnlocked, Is.False, "Investigate is locked at the start of day 1");

            Object.FindAnyObjectByType<StationArrivalStub>().Fire();
            yield return Frames(4);
            yield return WaitUntil(() => Story.Runner.CurrentDialogueId == BaoEventFlow.IntroDialogue, "Báo's first line");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.InvestigateUnlock.IsPlaying, "the system window after Báo's first line", 5f);
            Assert.That(Story.BaoEvent.Step, Is.EqualTo(BaoEventStep.SkillUnlock));
            yield return Frames(10);
            Assert.That(Dialogue.IsShowing, Is.False, "Báo's choices wait for the window");

            Story.InvestigateUnlock.Skip();
            Assert.That(Story.InvestigateUnlock.IsUnlocked, Is.True);
            yield return AdvanceUntilChoice(RefuseBao);
            Assert.That(Choices, Does.Contain("Investigate"), "the unlocked skill is offered in Báo's choices");
            Assert.That(Dialogue.IsInvestigateHintShowing, Is.True, "DL-558: the magnifier carries the 'click here' hint");

            // DL-559: the first Investigate opens the system guide window instead of the Focus View banner.
            Story.InvestigateGuide.Enabled = true;
            yield return Choose("Investigate");
            yield return WaitUntil(() => Story.InvestigateGuide.IsPlaying, "the Investigate guide window", 5f);
            Assert.That(Focus.IsShowing, Is.True);
            Assert.That(Focus.IsTutorialShowing, Is.False, "no banner over the character");
            Story.InvestigateGuide.Skip();
            Assert.That(GameState.GameState.CurrentMode, Is.EqualTo(GameMode.FocusView));
        }

        [UnityTest]
        public IEnumerator RefuseBao_QuanStopsRightOfThePlayer_ThenTheGirlOffersInvestigate_AndNeverMindEndsIt()
        {
            yield return StartScene();
            yield return ReachQuanChoices();

            // DL-498: the girl sits on the player's left, so Quân stops on the right.
            Assert.That(TryGetNpcPosition(Quan, out Vector2 quan), Is.True);
            Assert.That(quan.x, Is.EqualTo(14.4f).Within(0.05f), "Quân's stop point (T1-04 12.55 + 1.85, train_v2 layout)");
            Assert.That(quan.x, Is.GreaterThan(Player.transform.position.x), "right of the player");

            yield return Choose("Không");
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.QuanEvent.Outcome == "refused", "Quân's refusal outcome");
            int station = Station;

            yield return ClickNpc(Girl);
            yield return WaitUntil(() => Dialogue.IsShowing && Dialogue.ChoiceCount > 0, "the girl's choices");
            Assert.That(Choices, Is.EqualTo(new[] { "Chào bạn...", "Investigate" }),
                "Investigate is always offered; no warning before the photos (DL-498); the icon is listed last (DL-505)");

            yield return ClickScreen(new Vector2(Screen.width * 0.5f, Screen.height * 0.75f)); // outside the box and the choices
            yield return WaitUntil(() => !Dialogue.IsShowing, "the dialogue to close after a click outside the choices (DL-506)", 5f);
            Assert.That(GameState.GameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(Station, Is.EqualTo(station), "no time");
            Assert.That(Story.StoryState.Get(StoryFlags.GirlWarned), Is.False);
        }

        [UnityTest]
        public IEnumerator GiveBaoTheSeat_SittingElsewhereAsksFirst_CancelThenConfirm()
        {
            yield return StartScene();
            SeatId original = Player.CurrentSeat.Value;
            Object.FindAnyObjectByType<StationArrivalStub>().Fire();
            yield return Frames(4);
            yield return AdvanceUntilChoice(GiveBaoSeat);
            yield return Choose(GiveBaoSeat);
            yield return AdvanceUntilClosed();

            // Giving the seat stands the player up; Báo then walks to the freed seat.
            yield return WaitUntil(() => !Player.CurrentSeat.HasValue, "the player to stand up");
            yield return WaitUntil(() => Story.BaoEvent.Outcome == "seat given", "Báo to take the seat");
            Assert.That(Story.StoryState.Get(StoryFlags.BaoSeatGiven), Is.True);
            Assert.That(Station, Is.EqualTo(1), "giving the seat costs no time");

            // The request dialogue's SHOW_THOUGHT: the player closes it (Space) before doing anything else.
            yield return WaitUntil(() => Thought.IsShowing, "the thought after giving the seat", 5f);
            Assert.That(Thought.CurrentText, Is.EqualTo("Chắc mình nên đi coi mấy toa khác còn ghế không."));
            yield return Tap(Keyboard.spaceKey);
            yield return WaitUntil(() => !Thought.IsShowing, "the thought to close", 5f);

            // DL-505: car 1 is full, so walk to the free seat T2-04 in car 2 and click it.
            Seat target = FindSeat("T2-04");
            yield return WalkTo(target.AnchorPosition.x);
            yield return ClickSeat("T2-04");
            yield return WaitUntil(() => Prompt.IsShowing, "the seat-change prompt", 5f);
            Assert.That(Prompt.Title, Is.EqualTo("Bạn có muốn ngồi ghế này không?"));
            Assert.That(Prompt.ConfirmLabel, Is.EqualTo("Ngồi xuống (-1 ga)"));

            yield return ClickPromptButton("Không");
            yield return WaitUntil(() => !Prompt.IsShowing, "the prompt to close after 'Không'", 5f);
            Assert.That(Player.CurrentSeat.HasValue, Is.False, "cancel: still standing");
            Assert.That(Station, Is.EqualTo(1), "cancel: no time");

            yield return ClickSeat("T2-04");
            yield return WaitUntil(() => Prompt.IsShowing, "the prompt again", 5f);
            yield return ClickPromptButton("Ngồi xuống (-1 ga)");
            yield return WaitUntil(() => Player.CurrentSeat.HasValue && Player.CurrentSeat.Value.ToString() == "T2-04", "the player to walk to T2-04 and sit");
            Assert.That(Player.CurrentSeat.Value, Is.Not.EqualTo(original));
            Assert.That(Station, Is.EqualTo(2), "confirm: exactly one station");
            yield return WaitUntil(() => Story.QuanEvent.IsCameo, "Quân to become a cameo (Báo got the seat)");
        }

        [UnityTest]
        public IEnumerator QuanWhy_KeepsInvestigate_EscReturnsToHisRequest()
        {
            yield return StartScene();
            yield return ReachQuanChoices();
            Assert.That(Choices, Is.EqualTo(new[] { "Được, nhường bạn.", "Không", "Tại sao?", "Investigate" }));

            yield return Choose("Tại sao?");
            yield return AdvanceUntilChoice("Không");
            Assert.That(Choices, Is.EqualTo(new[] { "Được, nhường bạn.", "Không", "Investigate" }), "Investigate stays after the reason (DL-499)");

            yield return Choose("Investigate");
            yield return WaitUntil(() => Focus.IsShowing, "the Focus View on Quân", 5f);
            Assert.That(Story.QuanEvent.Step, Is.EqualTo(QuanEventStep.Investigating));

            yield return Tap(Keyboard.escapeKey);
            yield return WaitUntil(() => !Focus.IsShowing && Dialogue.IsShowing && Dialogue.ChoiceCount > 0, "Quân's request again after Esc", 5f);
            Assert.That(Story.Runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.RequestDialogue));
            Assert.That(Station, Is.EqualTo(2), "Investigate costs no time");
        }

        [UnityTest]
        public IEnumerator Day2Npcs_AreHiddenOnDay1_AndShownOnDay2()
        {
            // DL-517: the seat requesters are placed by their events, so only the NPCs on the day 2 roster are shown at once.
            yield return StartScene();
            NpcActor[] day2 = DayRoster.VisibleAtStart(2).Where(id => id != NpcIds.AnhDuong).Select(id => Object.FindObjectsByType<NpcActor>(FindObjectsInactive.Include)
                .SingleOrDefault(a => a.Npc == new NpcId(id))).ToArray();
            Assert.That(day2, Has.None.Null, "every Day 2 roster NPC is in the scene");

            yield return Frames(2);
            Assert.That(day2.Select(a => a.gameObject.activeInHierarchy), Has.All.False, "hidden on day 1");

            Story.SetDay(2);
            yield return Frames(2);
            Assert.That(day2.Select(a => a.gameObject.activeInHierarchy), Has.All.True, "shown on day 2");

            Story.SetDay(1);
            yield return Frames(2);
            Assert.That(day2.Select(a => a.gameObject.activeInHierarchy), Has.All.False, "hidden again on day 1");
        }

        [UnityTest]
        public IEnumerator DailyBudget_ThreeSpotsUseItUp_NewDayRestoresIt()
        {
            yield return StartScene();
            // Keep Báo away: this test is about the girl's Investigate only.
            Object.FindAnyObjectByType<StationArrivalStub>().enabled = false;
            Assert.That(Story.InvestigateUnlock.TryPlay(null), Is.True, "Investigate is locked before Báo");
            Story.InvestigateUnlock.Skip(); // without Báo, unlock it the way his scene does
            int limit = Story.InvestigateBudget.Limit;
            Assert.That(limit, Is.GreaterThan(0), "a limited daily budget (DL-495)");

            yield return ClickNpc(Girl);
            yield return WaitUntil(() => Dialogue.IsShowing && Dialogue.ChoiceCount > 0, "the girl's choices");
            yield return Choose("Investigate");
            yield return WaitUntil(() => Focus.IsShowing, "the Focus View on the girl", 5f);

            // DL-503: the day has more investigations (5) than the girl has spots (3); use the rest as if spent on other NPCs.
            int spots = Story.Investigate.SpotIds.Count();
            for (int i = spots; i < limit; i++)
            {
                Assert.That(Story.InvestigateBudget.TryConsume(), Is.True, "test: an investigation spent elsewhere");
            }

            foreach (string spot in Story.Investigate.SpotIds)
            {
                if (Story.InvestigateBudget.IsExhausted)
                {
                    break;
                }

                yield return HoldSpot(spot);
                yield return Tap(Keyboard.escapeKey); // closes the thought, stays in Investigate
                yield return WaitUntil(() => !Thought.IsShowing, "the thought to close", 5f);
                Assert.That(Focus.IsShowing, Is.True, "Esc on a thought keeps Investigate open");
            }

            Assert.That(Story.InvestigateBudget.Remaining, Is.Zero, $"{limit} investigations use up the day's budget");
            foreach (string spot in Story.Investigate.SpotIds)
            {
                Assert.That(Story.Investigate.CanInvestigate(spot), Is.False, $"{spot} blocked once the budget is used up");
            }

            yield return Tap(Keyboard.escapeKey);
            yield return WaitUntil(() => !Focus.IsShowing, "Investigate to close", 5f);

            Story.BeginNewDay();
            yield return WaitUntil(() => Story.InvestigateBudget.Remaining == limit, "a new day restores the budget", 5f);
        }

        /// <summary>Departure → refuse Báo → he leaves (DL-581: no station jump) → the next station (the clock is off here, so the test
        /// moves the train) → Quân arrives and asks: his choice list is shown.</summary>
        private IEnumerator ReachQuanChoices()
        {
            Object.FindAnyObjectByType<StationArrivalStub>().Fire();
            yield return Frames(4);
            yield return AdvanceUntilChoice(RefuseBao);
            yield return Choose(RefuseBao);
            yield return AdvanceUntilClosed();
            yield return WaitUntil(() => Story.BaoEvent.State == EventRunState.Done && Station == 1, "Báo to leave (station 1, no jump)");
            yield return Frames(2);
            Story.Journey.AdvanceTo(Station + 1, "test: station clock (DL-581)");
            yield return AdvanceUntilChoice("Không");
            Assert.That(Story.Runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.RequestDialogue));
        }

        private static Seat FindSeat(string seatId)
        {
            foreach (Seat seat in Object.FindObjectsByType<Seat>(FindObjectsInactive.Exclude))
            {
                if (seat.Id.ToString() == seatId)
                {
                    return seat;
                }
            }

            Assert.Fail($"seat {seatId} in the scene");
            return null;
        }
    }
}
