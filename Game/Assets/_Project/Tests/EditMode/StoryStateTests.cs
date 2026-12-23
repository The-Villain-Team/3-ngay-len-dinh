using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-26 StoryState: approved catalogue, Get/Set, Changed events, composite flags (DL-123) and debug output.</summary>
    public sealed class StoryStateTests
    {
        private StoryState _state;
        private List<StoryFlagChangedArgs> _changes;

        [SetUp]
        public void SetUp()
        {
            _state = new StoryState();
            _changes = new List<StoryFlagChangedArgs>();
            _state.FlagChanged += _changes.Add;
        }

        [Test]
        public void Catalog_ContainsExactlyTheApprovedFlags()
        {
            var expected = new[]
            {
                "D1_BAO_SEAT_GIVEN", "D1_BAO_SEAT_REFUSED", "D1_BAO_WATCH_FOUND", "D1_BAO_EXPOSED",
                "D1_QUAN_GALLERY_FOUND", "D1_QUAN_IDENTITY_CONFIRMED", "D1_QUAN_SEAT_GIVEN", "D1_QUAN_INTERVENTION_BLOCKED", "D1_GIRL_WARNED", // DL-489
                "D1_QUAN_SAT_BESIDE_GIRL", // user 2026-12-12
                "D1_KHANH_PROPOSAL_INFO", "D1_KHANH_MEETING_INFO", "D1_KHANH_STORY_DISCOVERED",
                "D1_GF_MEETING_INFO", "D1_GF_STUDY_ABROAD", "D1_GF_BREAKUP_INTENT", "D1_GF_STORY_DISCOVERED",
                "D1_GF_FLIRT_REJECTED", // DL-504
                "D1_GF_ASKED_TALKED", "D1_GF_ASKED_BREAKUP", "D1_GF_RAINBOW_SAID", // DL-514
                "D1_KHANH_CONNECTED", "D1_KHANH_PROPOSAL_ENDING", "D1_KHANH_OPEN_ENDING",
                "D1_WORKER_HELPED", "D1_WORKER_REFUSED", "D1_WORKER_BANDAGE_FOUND", "D1_CHUONG_BADGE_FOUND", "D1_CHUONG_LC_KNOWLEDGE",
                "D1_PHOTO_DONE", "D1_PHOTO_SHARP_1", "D1_PHOTO_SHARP_2", "D1_PHOTO_SHARP_3", // DL-507
                "D3_SUN_ON_DRAWING", "D3_BI_BADGE_GIFT", "D3_DUNG_BADGE_SEEN", "D3_DUNG_IS_BI_FATHER", "D3_DUNG_CONVINCED", // DL-512
                "D3_DUNG_TALK_ENDED", "D3_DUNG_GOES_UNADVISED", "D3_DUNG_WITH_FAMILY", // DL-533
                "D3_XUAN_SEAT_OFFERED", "D3_XUAN_SEAT_GIVEN", "D3_XUAN_IGNORED", "D3_BI_TRIP_ASKED", "D3_BI_DRAWING_ASKED", // DL-528
                "D3_BI_DAD_ASKED",
                "D3_HUY_BANDAGE_MISMATCH", "D3_HUY_TATTOO", "D3_BAO_TATTOO", "D3_BAO_WALLET", "D3_WALLET_IS_AN", // DL-513
                "D3_THIEVES_ACCUSED", "D3_AN_HELPED",
                "D3_HUY_HURT_ASKED", "D3_HUY_EXPOSED", "D3_HUY_SEAT_GIVEN", "D3_BAO_WALLET_ASKED", "D3_WALLET_RECOVERED", // DL-528
                "D3_HUY_WALKING_INTRO_SEEN", "D3_HUY_AT_CATCH", "D3_WALLET_THEFT_REPORTED",
                "D3_AN_LUCK_WISHED", // user 2026-12-05
                "D2_HANH_SEAT_GIVEN", "D2_HANH_REFUSED", "D2_NGUYEN_SEAT_GIVEN", "D2_NGUYEN_REFUSED", // DL-517
                "D2_LAN_SEAT_GIVEN", "D2_LAN_REFUSED", "D2_KHANG_EXPOSED", "D2_CHU_TRAN_TALKED", "D2_HUNG_CLOCK_FIXED",
                "D2_THU_DECLINED", "D2_THU_SHIPPER_COMPLETED", "D2_THU_CERTIFICATE_RECEIVED", "D2_THU_SCORE_UPDATE_SEEN",
                "D2_KHANG_BADGE_FOUND", "D2_HANH_BAG_FOUND", // DL-526
                "D2_NGUYEN_WATCH_FOUND", "D2_NGUYEN_LABEL_FOUND", "D2_NGUYEN_WATCH_SAID", "D2_NGUYEN_LABEL_SAID",
                "D2_NGUYEN_PAPERS_FOUND", "D2_NGUYEN_PAPERS_COMPARED", "D2_NGUYEN_EXPOSED", // DAY2_PLAN
                "D2_KHANG_FOOD_HEARD", "D2_KHANG_ARGUE_LOST", "D2_KHANG_BACKED_OFF", "D2_KHANG_PAID_BY_PLAYER", "D2_HUNG_CLOCK_TRIED",
                "D0_METRO_RULES_READ", // user 2026-12-13
                "D3_ANH_DUONG_NOTEBOOK_PICKED",
                "D3_GAMER_KID_WON", "D3_GAMER_KID_LOST", // DL-527
                "D3_CAT_HELP_ACCEPTED", "D3_CAT_CAUGHT", "D3_CAT_ESCAPED", "D3_CAT_RETURNED", // user 2026-12-14
                "D2_HANH_SPILLED", "D2_HANH_CLEANED", "D2_HANH_CLEAN_LOST", "D2_HANH_SPILL_SKIPPED", // DAY2_PLAN §3.2
            };

            Assert.That(_state.Definitions.Select(d => d.Id.Value), Is.EquivalentTo(expected));
        }

        [Test]
        public void Catalog_SeparatesDiscoveryFromEndingResults()
        {
            Dictionary<StoryFlagId, StoryFlagCategory> categories = _state.Definitions.ToDictionary(d => d.Id, d => d.Category);

            Assert.That(categories[StoryFlags.KhanhProposalEnding], Is.EqualTo(StoryFlagCategory.EndingResult));
            Assert.That(categories[StoryFlags.KhanhOpenEnding], Is.EqualTo(StoryFlagCategory.EndingResult));
            Assert.That(categories[StoryFlags.KhanhStoryDiscovered], Is.EqualTo(StoryFlagCategory.Discovery));
            Assert.That(categories[StoryFlags.GfStoryDiscovered], Is.EqualTo(StoryFlagCategory.Discovery));
            Assert.That(categories[StoryFlags.KhanhConnected], Is.EqualTo(StoryFlagCategory.Connection));
            Assert.That(categories[StoryFlags.BaoWatchFound], Is.EqualTo(StoryFlagCategory.EventOutcome));

            // No ending flag is derived from discovery: ending flags are stored flags set only by Ending logic.
            Assert.That(_state.Definitions.Where(d => d.Category == StoryFlagCategory.EndingResult).All(d => !d.IsComposite), Is.True);
        }

        [Test]
        public void AllFlags_StartFalse()
        {
            foreach (StoryFlagDefinition definition in _state.Definitions)
            {
                Assert.That(_state.Get(definition.Id), Is.False, definition.Id.ToString());
            }
        }

        [Test]
        public void Set_ThenGet_ReturnsTheValue_AndRaisesOneChange()
        {
            Assert.That(_state.Set(StoryFlags.BaoWatchFound, true), Is.True);

            Assert.That(_state.Get(StoryFlags.BaoWatchFound), Is.True);
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0].Flag, Is.EqualTo(StoryFlags.BaoWatchFound));
            Assert.That(_changes[0].OldValue, Is.False);
            Assert.That(_changes[0].NewValue, Is.True);

            Assert.That(_state.Set(StoryFlags.BaoWatchFound, false), Is.True);
            Assert.That(_state.Get(StoryFlags.BaoWatchFound), Is.False);
            Assert.That(_changes.Count, Is.EqualTo(2));
        }

        [Test]
        public void SettingTheSameValue_RaisesNothing()
        {
            _state.Set(StoryFlags.BaoSeatGiven, true);
            _changes.Clear();

            Assert.That(_state.Set(StoryFlags.BaoSeatGiven, true), Is.True);
            Assert.That(_state.Set(StoryFlags.BaoSeatRefused, false), Is.True);

            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void UnknownFlag_IsRejected_AndLogged()
        {
            var unknown = new StoryFlagId("D1_GF_IN_OTHER_CAR");

            Assert.That(_state.IsKnown(unknown), Is.False);
            Assert.That(_state.Get(unknown), Is.False);

            LogAssert.Expect(LogType.Error, new Regex(@"\[StoryState\] Unknown Story Flag 'D1_GF_IN_OTHER_CAR'"));
            Assert.That(_state.Set(unknown, true), Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void OutOfScopeGddFlag_IsNotAvailable()
        {
            // The worker and Chương joined the slice by the user decision (DL-501); a flag no source defines stays unknown.
            Assert.That(_state.IsKnown(new StoryFlagId("D1_TAN_OBSERVED")), Is.False);
            Assert.That(_state.IsKnown(new StoryFlagId("D1_WORKER_HELPED")), Is.True);
            Assert.That(_state.IsKnown(new StoryFlagId("D1_QUAN_SEAT_GIVEN")), Is.True);
            Assert.That(_state.IsKnown(new StoryFlagId("D1_GIRL_WARNED")), Is.True);
        }

        [Test]
        public void KhanhStoryDiscovered_IsProposalInfoOrMeetingInfo()
        {
            Assert.That(_state.Get(StoryFlags.KhanhStoryDiscovered), Is.False);

            _state.Set(StoryFlags.KhanhMeetingInfo, true);
            Assert.That(_state.Get(StoryFlags.KhanhStoryDiscovered), Is.True);

            _state.Set(StoryFlags.KhanhMeetingInfo, false);
            _state.Set(StoryFlags.KhanhProposalInfo, true);
            Assert.That(_state.Get(StoryFlags.KhanhStoryDiscovered), Is.True);
        }

        [TestCase("D1_GF_MEETING_INFO")]
        [TestCase("D1_GF_STUDY_ABROAD")]
        [TestCase("D1_GF_BREAKUP_INTENT")]
        public void GfStoryDiscovered_IsTrueForAnyGirlfriendSource(string source)
        {
            _state.Set(new StoryFlagId(source), true);

            Assert.That(_state.Get(StoryFlags.GfStoryDiscovered), Is.True);
            Assert.That(_state.Get(StoryFlags.KhanhStoryDiscovered), Is.False);
        }

        [Test]
        public void CompositeChange_IsReportedAfterItsSource_OnlyWhenItsValueChanges()
        {
            _state.Set(StoryFlags.GfMeetingInfo, true);

            Assert.That(_changes.Select(c => c.Flag), Is.EqualTo(new[] { StoryFlags.GfMeetingInfo, StoryFlags.GfStoryDiscovered }));
            Assert.That(_changes[1].OldValue, Is.False);
            Assert.That(_changes[1].NewValue, Is.True);

            _changes.Clear();
            _state.Set(StoryFlags.GfStudyAbroad, true);
            Assert.That(_changes.Select(c => c.Flag), Is.EqualTo(new[] { StoryFlags.GfStudyAbroad }));

            _changes.Clear();
            _state.Set(StoryFlags.GfMeetingInfo, false);
            _state.Set(StoryFlags.GfStudyAbroad, false);
            Assert.That(_changes.Select(c => c.Flag),
                Is.EqualTo(new[] { StoryFlags.GfMeetingInfo, StoryFlags.GfStudyAbroad, StoryFlags.GfStoryDiscovered }));
            Assert.That(_state.Get(StoryFlags.GfStoryDiscovered), Is.False);
        }

        [Test]
        public void CompositeFlag_CannotBeSetDirectly()
        {
            LogAssert.Expect(LogType.Error, new Regex(@"'D1_KHANH_STORY_DISCOVERED' is a composite flag"));

            Assert.That(_state.Set(StoryFlags.KhanhStoryDiscovered, true), Is.False);
            Assert.That(_state.Get(StoryFlags.KhanhStoryDiscovered), Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void ThrowingSubscriber_IsLogged_AndTheFlagIsStillSet()
        {
            var late = new List<StoryFlagChangedArgs>();
            _state.FlagChanged += _ => throw new InvalidOperationException("flag subscriber failure");
            _state.FlagChanged += late.Add;

            LogAssert.Expect(LogType.Exception, new Regex("flag subscriber failure"));
            Assert.That(_state.Set(StoryFlags.BaoExposed, true), Is.True);

            Assert.That(_state.Get(StoryFlags.BaoExposed), Is.True);
            Assert.That(late.Count, Is.EqualTo(1));
        }

        [Test]
        public void DescribeFlags_ListsEveryFlagWithItsValue()
        {
            _state.Set(StoryFlags.KhanhMeetingInfo, true);

            string description = _state.DescribeFlags();

            Assert.That(description, Does.Contain("D1_KHANH_MEETING_INFO = true"));
            Assert.That(description, Does.Contain("D1_KHANH_STORY_DISCOVERED = true (composite"));
            Assert.That(description, Does.Contain("D1_KHANH_OPEN_ENDING = false"));
            Assert.That(description.Split('\n').Length, Is.EqualTo(_state.Definitions.Count));
        }

        [Test]
        public void InvalidCatalog_IsRejected()
        {
            var a = new StoryFlagId("TEST_A");
            var b = new StoryFlagId("TEST_B");

            Assert.Throws<ArgumentException>(() => new StoryState(new[]
            {
                StoryFlagDefinition.Stored(a, StoryFlagCategory.Discovery),
                StoryFlagDefinition.Stored(a, StoryFlagCategory.Discovery),
            }));
            Assert.Throws<ArgumentException>(() => new StoryState(new[]
            {
                StoryFlagDefinition.CompositeAnyOf(b, StoryFlagCategory.Discovery, a),
            }));
            Assert.Throws<ArgumentException>(() => StoryFlagDefinition.CompositeAnyOf(b, StoryFlagCategory.Discovery));
        }
    }
}
