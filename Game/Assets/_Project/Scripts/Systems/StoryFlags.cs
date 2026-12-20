using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The approved Story Flag IDs of Prototype 1 and the catalogue that <see cref="StoryState"/> uses (P1-26).
    /// <list type="bullet">
    /// <item>IDs: CONFIRMED by DL-114 (GDD §10.4) plus <c>D1_KHANH_CONNECTED</c> (DL-215) and <c>D1_GF_FLIRT_REJECTED</c> (DL-504).</item>
    /// <item>Composite rules: CONFIRMED by DL-123 (GDD §9.2/§10.4).</item>
    /// <item>Quân / girl flags (GDD §10.4): added by the integrated slice at the user's request (DL-489), overriding DL-102 for them.</item>
    /// <item>Not included: the GDD §10.4 flags of the worker and Chương (DL-102),
    /// and any flag for "biết bạn gái đang ở toa khác" (TBD; addressed by D1_KHANH_CONNECTED, whose trigger is TBD, ST-01).</item>
    /// <item>Where each flag is set is decided by the story tasks (P1-32 – P1-36), not here.</item>
    /// </list>
    /// </summary>
    public static class StoryFlags
    {
        // Báo event outcomes (GDD §10.4; DL-117).
        public static readonly StoryFlagId BaoSeatGiven = new StoryFlagId("D1_BAO_SEAT_GIVEN");
        public static readonly StoryFlagId BaoSeatRefused = new StoryFlagId("D1_BAO_SEAT_REFUSED");
        public static readonly StoryFlagId BaoWatchFound = new StoryFlagId("D1_BAO_WATCH_FOUND");
        public static readonly StoryFlagId BaoExposed = new StoryFlagId("D1_BAO_EXPOSED");

        // Quân and the girl with the pink hair clip (GDD §10.4 IDs verbatim; added to the catalogue by the integrated slice, DL-489).
        public static readonly StoryFlagId QuanGalleryFound = new StoryFlagId("D1_QUAN_GALLERY_FOUND");
        public static readonly StoryFlagId QuanIdentityConfirmed = new StoryFlagId("D1_QUAN_IDENTITY_CONFIRMED");
        public static readonly StoryFlagId QuanSeatGiven = new StoryFlagId("D1_QUAN_SEAT_GIVEN");
        public static readonly StoryFlagId QuanInterventionBlocked = new StoryFlagId("D1_QUAN_INTERVENTION_BLOCKED");
        public static readonly StoryFlagId GirlWarned = new StoryFlagId("D1_GIRL_WARNED");

        /// <summary>Quân took the free seat beside the girl by himself (the player had stood up after Báo's event; user 2026-12-12).</summary>
        public static readonly StoryFlagId QuanSatBesideGirl = new StoryFlagId("D1_QUAN_SAT_BESIDE_GIRL");

        // Khánh side discovery (DL-114: PROPOSAL_INFO after "Thời gian...", MEETING_INFO after "Địa điểm..."; caveat ST-07).
        public static readonly StoryFlagId KhanhProposalInfo = new StoryFlagId("D1_KHANH_PROPOSAL_INFO");
        public static readonly StoryFlagId KhanhMeetingInfo = new StoryFlagId("D1_KHANH_MEETING_INFO");
        public static readonly StoryFlagId KhanhStoryDiscovered = new StoryFlagId("D1_KHANH_STORY_DISCOVERED");

        // Girlfriend side discovery (set points: P1-34 girlfriend dialogue).
        public static readonly StoryFlagId GfMeetingInfo = new StoryFlagId("D1_GF_MEETING_INFO");
        public static readonly StoryFlagId GfStudyAbroad = new StoryFlagId("D1_GF_STUDY_ABROAD");
        public static readonly StoryFlagId GfBreakupIntent = new StoryFlagId("D1_GF_BREAKUP_INTENT");
        public static readonly StoryFlagId GfStoryDiscovered = new StoryFlagId("D1_GF_STORY_DISCOVERED");

        // Set when the girlfriend turns down the "tình yêu sét đánh" line; a repeat then shows only a thought (DL-504, PROPOSED ID).
        public static readonly StoryFlagId GfFlirtRejected = new StoryFlagId("D1_GF_FLIRT_REJECTED");

        // Girlfriend's follow-up menu (DL-514, PROPOSED IDs): which of the three follow-ups was already picked, so the menu offers only
        // the remaining ones (plus "Vậy thôi..").
        public static readonly StoryFlagId GfAskedTalked = new StoryFlagId("D1_GF_ASKED_TALKED");
        public static readonly StoryFlagId GfAskedBreakup = new StoryFlagId("D1_GF_ASKED_BREAKUP");
        public static readonly StoryFlagId GfRainbowSaid = new StoryFlagId("D1_GF_RAINBOW_SAID");

        // Connection (DL-215; what sets it is TBD, ST-01).
        public static readonly StoryFlagId KhanhConnected = new StoryFlagId("D1_KHANH_CONNECTED");

        // Ending results (set by Ending logic, P1-36).
        public static readonly StoryFlagId KhanhProposalEnding = new StoryFlagId("D1_KHANH_PROPOSAL_ENDING");
        public static readonly StoryFlagId KhanhOpenEnding = new StoryFlagId("D1_KHANH_OPEN_ENDING");

        // Anh công nhân (GDD §8.4, §10.4) and Chương (GDD §8.5, §10.4); DL-501. D1_CHUONG_BADGE_FOUND is PROPOSED (no source ID).
        public static readonly StoryFlagId WorkerHelped = new StoryFlagId("D1_WORKER_HELPED");
        public static readonly StoryFlagId WorkerRefused = new StoryFlagId("D1_WORKER_REFUSED");
        public static readonly StoryFlagId WorkerBandageFound = new StoryFlagId("D1_WORKER_BANDAGE_FOUND");
        public static readonly StoryFlagId ChuongBadgeFound = new StoryFlagId("D1_CHUONG_BADGE_FOUND");
        public static readonly StoryFlagId ChuongLcKnowledge = new StoryFlagId("D1_CHUONG_LC_KNOWLEDGE");

        // Day 3, Xuân – Bi – Dũng (DL-512, PROPOSED IDs). D3_DUNG_IS_BI_FATHER is stored but set only by Day3StoryRules (gift AND badge seen).
        public static readonly StoryFlagId SunOnDrawing = new StoryFlagId("D3_SUN_ON_DRAWING");
        public static readonly StoryFlagId BiBadgeGift = new StoryFlagId("D3_BI_BADGE_GIFT");
        public static readonly StoryFlagId DungBadgeSeen = new StoryFlagId("D3_DUNG_BADGE_SEEN");
        public static readonly StoryFlagId DungIsBiFather = new StoryFlagId("D3_DUNG_IS_BI_FATHER");
        public static readonly StoryFlagId DungConvinced = new StoryFlagId("D3_DUNG_CONVINCED");

        // Day 3, Anh Dũng's talk from the new draw.io design (DL-533, PROPOSED IDs). CONVINCED (above) = "END hòa giải" (Merit, he goes
        // to his family); GOES_UNADVISED = "BAD END" ("Anh đi đi...": he goes without advice, tense mood); TALK_ENDED = any of the 6
        // endings; WITH_FAMILY is set by Day3DungFindsFamily after he reaches Chị Xuân.
        public static readonly StoryFlagId DungTalkEnded = new StoryFlagId("D3_DUNG_TALK_ENDED");
        public static readonly StoryFlagId DungGoesUnadvised = new StoryFlagId("D3_DUNG_GOES_UNADVISED");
        public static readonly StoryFlagId DungWithFamily = new StoryFlagId("D3_DUNG_WITH_FAMILY");

        // Day 3, Xuân – Bi seat request and talk (DL-528, PROPOSED IDs): "Nhường ghế" picked (later clicks open the menu), the seat
        // given (after the transfer), "Không để tâm", the "Hỏi thăm" and "Bức tranh" topics used (hidden once picked).
        public static readonly StoryFlagId XuanSeatOffered = new StoryFlagId("D3_XUAN_SEAT_OFFERED");
        public static readonly StoryFlagId XuanSeatGiven = new StoryFlagId("D3_XUAN_SEAT_GIVEN");
        public static readonly StoryFlagId XuanIgnored = new StoryFlagId("D3_XUAN_IGNORED");
        public static readonly StoryFlagId BiTripAsked = new StoryFlagId("D3_BI_TRIP_ASKED");
        public static readonly StoryFlagId BiDrawingAsked = new StoryFlagId("D3_BI_DRAWING_ASKED");
        public static readonly StoryFlagId BiDadAsked = new StoryFlagId("D3_BI_DAD_ASKED");

        // Day 3, pickpockets (DL-513, rearranged by DL-528; PROPOSED IDs). Investigate clues: Huy's bandage / tattoo, Bảo's tattoo / wallet.
        // WALLET_IS_AN = Thiên Ân told the player about his lost black wallet with a cat. Huy: asked about his injury, exposed by the
        // bandage question, seat given. Bảo: "Hỏi về cái ví..." used, confronted with the wallet (THIEVES_ACCUSED); wallet recovered after
        // Chú Chương's arrest; wallet returned to Thiên Ân (AN_HELPED).
        public static readonly StoryFlagId HuyBandageMismatch = new StoryFlagId("D3_HUY_BANDAGE_MISMATCH");
        public static readonly StoryFlagId HuyTattoo = new StoryFlagId("D3_HUY_TATTOO");
        public static readonly StoryFlagId BaoTattoo = new StoryFlagId("D3_BAO_TATTOO");
        public static readonly StoryFlagId BaoWallet = new StoryFlagId("D3_BAO_WALLET");
        public static readonly StoryFlagId HuyWalkingIntroSeen = new StoryFlagId("D3_HUY_WALKING_INTRO_SEEN");
        public static readonly StoryFlagId HuyAtCatch = new StoryFlagId("D3_HUY_AT_CATCH");
        public static readonly StoryFlagId WalletIsAn = new StoryFlagId("D3_WALLET_IS_AN");
        public static readonly StoryFlagId HuyHurtAsked = new StoryFlagId("D3_HUY_HURT_ASKED");
        public static readonly StoryFlagId HuyExposed = new StoryFlagId("D3_HUY_EXPOSED");
        public static readonly StoryFlagId HuySeatGiven = new StoryFlagId("D3_HUY_SEAT_GIVEN");
        public static readonly StoryFlagId BaoWalletAsked = new StoryFlagId("D3_BAO_WALLET_ASKED");
        public static readonly StoryFlagId ThievesAccused = new StoryFlagId("D3_THIEVES_ACCUSED");
        public static readonly StoryFlagId WalletTheftReported = new StoryFlagId("D3_WALLET_THEFT_REPORTED");
        public static readonly StoryFlagId WalletRecovered = new StoryFlagId("D3_WALLET_RECOVERED");
        public static readonly StoryFlagId AnHelped = new StoryFlagId("D3_AN_HELPED");

        /// <summary>The player only wished Thiên Ân luck ("Chúc may mắn"): no "Hỏi về cái ví..." at Thiên Bảo (user 2026-12-05).</summary>
        public static readonly StoryFlagId AnLuckWished = new StoryFlagId("D3_AN_LUCK_WISHED");

        // Cô gái nhờ chụp ảnh (DL-507, PROPOSED IDs): the photo mini game was played, and how many of the 3 shots were sharp (exactly one
        // of SHARP_1..3 is set; none means 0 sharp shots).
        public static readonly StoryFlagId PhotoDone = new StoryFlagId("D1_PHOTO_DONE");
        public static readonly StoryFlagId PhotoSharp1 = new StoryFlagId("D1_PHOTO_SHARP_1");
        public static readonly StoryFlagId PhotoSharp2 = new StoryFlagId("D1_PHOTO_SHARP_2");
        public static readonly StoryFlagId PhotoSharp3 = new StoryFlagId("D1_PHOTO_SHARP_3");

        // Day 2 (DL-517, PROPOSED IDs; user 2026-11-28). Seat requests: Cô Hạnh, Nguyên, Cô Lan (given / refused) (Chú Bảy removed, DL-603);
        // Khang exposed (needs D1_CHUONG_LC_KNOWLEDGE); talked to Chú Trần (one of the two day 4 conditions); Anh Hưng's
        // clock mini game won (watch, Achievement and +30 s once the Timer exists).
        public static readonly StoryFlagId HanhSeatGiven = new StoryFlagId("D2_HANH_SEAT_GIVEN");
        public static readonly StoryFlagId HanhRefused = new StoryFlagId("D2_HANH_REFUSED");
        public static readonly StoryFlagId NguyenSeatGiven = new StoryFlagId("D2_NGUYEN_SEAT_GIVEN");
        public static readonly StoryFlagId NguyenRefused = new StoryFlagId("D2_NGUYEN_REFUSED");
        public static readonly StoryFlagId LanSeatGiven = new StoryFlagId("D2_LAN_SEAT_GIVEN");
        public static readonly StoryFlagId LanRefused = new StoryFlagId("D2_LAN_REFUSED");
        public static readonly StoryFlagId KhangExposed = new StoryFlagId("D2_KHANG_EXPOSED");
        public static readonly StoryFlagId ChuTranTalked = new StoryFlagId("D2_CHU_TRAN_TALKED");
        public static readonly StoryFlagId HungClockFixed = new StoryFlagId("D2_HUNG_CLOCK_FIXED");
        public static readonly StoryFlagId ThuDeclined = new StoryFlagId("D2_THU_DECLINED");
        public static readonly StoryFlagId ThuShipperCompleted = new StoryFlagId("D2_THU_SHIPPER_COMPLETED");
        /// <summary>Legacy day-2 certificate, retained for existing saves and their journal entry.</summary>
        public static readonly StoryFlagId ThuCertificateReceived = new StoryFlagId("D2_THU_CERTIFICATE_RECEIVED");
        public static readonly StoryFlagId ThuScoreUpdateSeen = new StoryFlagId("D2_THU_SCORE_UPDATE_SEEN");

        // Cô Hạnh's spilled things after a refusal (DAY2_PLAN §3.2, DL-610, PROPOSED IDs): spilled, the player helped (catch game won),
        // a lost try, the player left it to her.
        public static readonly StoryFlagId HanhSpilled = new StoryFlagId("D2_HANH_SPILLED");
        public static readonly StoryFlagId HanhCleaned = new StoryFlagId("D2_HANH_CLEANED");
        public static readonly StoryFlagId HanhCleanLost = new StoryFlagId("D2_HANH_CLEAN_LOST");
        public static readonly StoryFlagId HanhSpillSkipped = new StoryFlagId("D2_HANH_SPILL_SKIPPED");

        // Day 2 Investigate clues (user 2026-11-30, PROPOSED IDs): Khang's staff badge (with D1_CHUONG_LC_KNOWLEDGE it opens the "LC"
        // exposing choice); Cô Hạnh's bag (opens "Túi đồ?" in her seat request).
        public static readonly StoryFlagId KhangBadgeFound = new StoryFlagId("D2_KHANG_BADGE_FOUND");
        public static readonly StoryFlagId HanhBagFound = new StoryFlagId("D2_HANH_BAG_FOUND");

        // Day 2 plan (DAY2_PLAN.md §3.3 / §3.5, user 2026-12-13; IDs PROPOSED). Nguyên: the two papers found, their comparison and the exposure. Khang: the milk tea talk was heard (opens the argument),
        // the argument was lost (locked for the day), he backed off without the LC code (+1), the player paid the "fine" for Hoa Mai.
        public static readonly StoryFlagId NguyenWatchFound = new StoryFlagId("D2_NGUYEN_WATCH_FOUND");
        public static readonly StoryFlagId NguyenLabelFound = new StoryFlagId("D2_NGUYEN_LABEL_FOUND");
        public static readonly StoryFlagId NguyenWatchSaid = new StoryFlagId("D2_NGUYEN_WATCH_SAID");
        public static readonly StoryFlagId NguyenLabelSaid = new StoryFlagId("D2_NGUYEN_LABEL_SAID");
        public static readonly StoryFlagId NguyenPapersFound = new StoryFlagId("D2_NGUYEN_PAPERS_FOUND");
        public static readonly StoryFlagId NguyenPapersCompared = new StoryFlagId("D2_NGUYEN_PAPERS_COMPARED");
        public static readonly StoryFlagId NguyenExposed = new StoryFlagId("D2_NGUYEN_EXPOSED");
        public static readonly StoryFlagId KhangFoodHeard = new StoryFlagId("D2_KHANG_FOOD_HEARD");
        public static readonly StoryFlagId KhangArgueLost = new StoryFlagId("D2_KHANG_ARGUE_LOST");
        public static readonly StoryFlagId KhangBackedOff = new StoryFlagId("D2_KHANG_BACKED_OFF");
        public static readonly StoryFlagId KhangPaidByPlayer = new StoryFlagId("D2_KHANG_PAID_BY_PLAYER");

        // DL-602 (user 2026-12-13): the clock game was started at least once (his talk then offers a retry, 1 station like the first try).
        public static readonly StoryFlagId HungClockTried = new StoryFlagId("D2_HUNG_CLOCK_TRIED");

        // User 2026-12-13: the player has read a metro rules sign (set by DialogueProp; Khang only talks again after it, ID PROPOSED).
        public static readonly StoryFlagId MetroRulesRead = new StoryFlagId("D0_METRO_RULES_READ");

        // Day 3 (user 2026-11-28): the player picked up Ánh Dương's notebook at the second-to-last station. The Day 3 event that sets it
        // is not built yet; it is the second day 4 condition (DayRules).
        public static readonly StoryFlagId AnhDuongNotebookPicked = new StoryFlagId("D3_ANH_DUONG_NOTEBOOK_PICKED");

        // Day 3, the kid's phone game (user 2026-11-30, DL-527; IDs PROPOSED). WON = he will introduce his sister at the station (a later
        // scene / ending reads it); LOST = he called the player "gà" (his later greeting).
        public static readonly StoryFlagId GamerKidWon = new StoryFlagId("D3_GAMER_KID_WON");
        public static readonly StoryFlagId GamerKidLost = new StoryFlagId("D3_GAMER_KID_LOST");

        // Day 3, Mướp the cat (user 2026-12-14; IDs PROPOSED). ACCEPTED = the player offered to catch it; CAUGHT = won the red light /
        // green light chase (holds the cat); ESCAPED = the last try was lost (cleared when a new try starts); RETURNED = given back.
        public static readonly StoryFlagId CatHelpAccepted = new StoryFlagId("D3_CAT_HELP_ACCEPTED");
        public static readonly StoryFlagId CatCaught = new StoryFlagId("D3_CAT_CAUGHT");
        public static readonly StoryFlagId CatEscaped = new StoryFlagId("D3_CAT_ESCAPED");
        public static readonly StoryFlagId CatReturned = new StoryFlagId("D3_CAT_RETURNED");

        /// <summary>A new list with the 59 flag definitions (the 46 below up to the photo flags, the 10 Day 2 flags and the Day 3
        /// notebook flag, DL-517, and the 2 Day 2 Investigate clue flags, DL-526). Earlier: 46 flag definitions (14 of Prototype 1, the 5 Quân / girl flags, DL-489, the 5 worker / Chương flags, DL-501, the flirt flag, DL-504, the 3 girlfriend follow-up flags, DL-514, the 4 photo flags, DL-507, the 5 Day 3 Xuân – Bi – Dũng flags, DL-512, and the 9 Day 3 Móc túi flags, DL-513).</summary>
        public static IReadOnlyList<StoryFlagDefinition> CreatePrototype1Catalog() => new[]
        {
            StoryFlagDefinition.Stored(BaoSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BaoSeatRefused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BaoWatchFound, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BaoExposed, StoryFlagCategory.EventOutcome),

            StoryFlagDefinition.Stored(QuanGalleryFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(QuanIdentityConfirmed, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(QuanSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(QuanInterventionBlocked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GirlWarned, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(QuanSatBesideGirl, StoryFlagCategory.EventOutcome),

            StoryFlagDefinition.Stored(KhanhProposalInfo, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(KhanhMeetingInfo, StoryFlagCategory.Discovery),
            StoryFlagDefinition.CompositeAnyOf(KhanhStoryDiscovered, StoryFlagCategory.Discovery, KhanhProposalInfo, KhanhMeetingInfo),

            StoryFlagDefinition.Stored(GfMeetingInfo, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(GfStudyAbroad, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(GfBreakupIntent, StoryFlagCategory.Discovery),
            StoryFlagDefinition.CompositeAnyOf(GfStoryDiscovered, StoryFlagCategory.Discovery, GfMeetingInfo, GfStudyAbroad, GfBreakupIntent),
            StoryFlagDefinition.Stored(GfFlirtRejected, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GfAskedTalked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GfAskedBreakup, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GfRainbowSaid, StoryFlagCategory.EventOutcome),

            StoryFlagDefinition.Stored(KhanhConnected, StoryFlagCategory.Connection),

            StoryFlagDefinition.Stored(KhanhProposalEnding, StoryFlagCategory.EndingResult),
            StoryFlagDefinition.Stored(KhanhOpenEnding, StoryFlagCategory.EndingResult),

            StoryFlagDefinition.Stored(WorkerHelped, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(WorkerRefused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(WorkerBandageFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(ChuongBadgeFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(ChuongLcKnowledge, StoryFlagCategory.Discovery),

            StoryFlagDefinition.Stored(SunOnDrawing, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(BiBadgeGift, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(DungBadgeSeen, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(DungIsBiFather, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(DungConvinced, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(DungTalkEnded, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(DungGoesUnadvised, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(DungWithFamily, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(XuanSeatOffered, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(XuanSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(XuanIgnored, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BiTripAsked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BiDrawingAsked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BiDadAsked, StoryFlagCategory.EventOutcome),

            StoryFlagDefinition.Stored(HuyBandageMismatch, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(HuyTattoo, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(BaoTattoo, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(BaoWallet, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(WalletIsAn, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(HuyWalkingIntroSeen, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(HuyAtCatch, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(HuyHurtAsked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HuyExposed, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HuySeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(BaoWalletAsked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(ThievesAccused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(WalletTheftReported, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(WalletRecovered, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(AnHelped, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(AnLuckWished, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(PhotoDone, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(PhotoSharp1, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(PhotoSharp2, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(PhotoSharp3, StoryFlagCategory.EventOutcome),

            StoryFlagDefinition.Stored(HanhSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HanhRefused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(NguyenSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(NguyenRefused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(LanSeatGiven, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(LanRefused, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(KhangExposed, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(ChuTranTalked, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(ThuDeclined, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(ThuShipperCompleted, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(ThuCertificateReceived, StoryFlagCategory.EndingResult),
            StoryFlagDefinition.Stored(ThuScoreUpdateSeen, StoryFlagCategory.EndingResult),
            StoryFlagDefinition.Stored(HungClockFixed, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HanhSpilled, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HanhCleaned, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HanhCleanLost, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HanhSpillSkipped, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(KhangBadgeFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(HanhBagFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(NguyenWatchFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(NguyenLabelFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(NguyenWatchSaid, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(NguyenLabelSaid, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(NguyenPapersFound, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(NguyenPapersCompared, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(NguyenExposed, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(KhangFoodHeard, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(KhangArgueLost, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(KhangBackedOff, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(KhangPaidByPlayer, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(HungClockTried, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(MetroRulesRead, StoryFlagCategory.Discovery),
            StoryFlagDefinition.Stored(AnhDuongNotebookPicked, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GamerKidWon, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(GamerKidLost, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(CatHelpAccepted, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(CatCaught, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(CatEscaped, StoryFlagCategory.EventOutcome),
            StoryFlagDefinition.Stored(CatReturned, StoryFlagCategory.EventOutcome),
        };
    }
}
