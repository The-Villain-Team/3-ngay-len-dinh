using System;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Sprites of the shared minigame frame (mockup v2 approved by the user 2026-12-13; fe-experiment/work/minigame_ui). Kit v1 sprites
    /// (Frontend/UI/Kit) are reused; the rest is Frontend/UI/Minigame. An empty slot shows a plain coloured rectangle.
    /// </summary>
    [Serializable]
    public sealed class MinigameFrameArt
    {
        [Tooltip("UI_Kit_Panel: navy panel, 9-slice (shadow margin 28 px inside the sprite).")]
        public Sprite Panel;
        [Tooltip("UI_Kit_Pill: navy pill, 9-slice (shadow margin 18 px).")]
        public Sprite Pill;
        [Tooltip("UI_Kit_PillAmber.")]
        public Sprite PillAmber;
        [Tooltip("UI_Minigame_PillCoral.")]
        public Sprite PillCoral;
        [Tooltip("UI_Kit_PillOutline: cream outline pill, 9-slice.")]
        public Sprite PillOutline;
        [Tooltip("UI_DayEnd_Round: white rounded square, 9-slice; used as a mask.")]
        public Sprite Round;
        [Tooltip("UI_Minigame_StampAmber: drawn Tiled so the dotted edge stays round.")]
        public Sprite StampAmber;
        [Tooltip("UI_Minigame_StampCoral.")]
        public Sprite StampCoral;
        public Sprite Heart;
        public Sprite HeartEmpty;
        public Sprite PipDone;
        public Sprite PipNow;
        public Sprite PipTodo;
        [Tooltip("UI_Minigame_IconTimer.")]
        public Sprite IconTimer;
        [Tooltip("UI_Minigame_IconClose (give-up cross).")]
        public Sprite IconClose;
        [Tooltip("UI_Kit_IconMouseLeft.")]
        public Sprite IconMouse;
        [Tooltip("UI_Kit_ArrowRight (tinted navy on the start button).")]
        public Sprite ArrowRight;
        public Sprite ResultWin;
        public Sprite ResultLose;
        [Tooltip("UI_Minigame_PortraitRing: amber ring around an NPC face.")]
        public Sprite PortraitRing;
        [Tooltip("UI_Minigame_PortraitMask: white disc (mask of the NPC face).")]
        public Sprite PortraitMask;
        [Tooltip("UI_Minigame_IconClock / IconCamera / IconBag / IconPhone: title chip icons.")]
        public Sprite IconClock;
        public Sprite IconCamera;
        public Sprite IconBag;
        public Sprite IconPhone;
        public Sprite TokenCameraOn;
        public Sprite TokenCameraOff;
    }

    /// <summary>
    /// Sprites of Anh Hưng's clock repair (Frontend/UI/ClockMinigame, user 2026-12-13: his wooden mantel clock, drawn by ChatGPT from
    /// fe-experiment/work/minigame_ui/PROMPT_02_clock.md). Front and Back share one canvas (1112 × 1132 px, same outline); the pixel
    /// geometry they were cut to is in <see cref="ClockArtGeometry"/>. Empty slots fall back to the old round greybox clock.
    /// </summary>
    [Serializable]
    public sealed class ClockMinigameArt
    {
        [Tooltip("UI_ClockMinigame_Front: the clock face without hands.")]
        public Sprite Front;
        [Tooltip("UI_ClockMinigame_Back: the back with the cover off (empty brass plate in the round opening).")]
        public Sprite Back;
        [Tooltip("UI_ClockMinigame_Cover: the round brass back cover with 4 empty screw holes (912 × 912).")]
        public Sprite Cover;
        [Tooltip("NPC_ANH_HUNG_Stand: his face is cut from it for the instruction card.")]
        public Sprite Hung;
    }

    /// <summary>Pixel measurements of the clock sprites (measured 2026-12-13; they belong to THOSE images).</summary>
    internal static class ClockArtGeometry
    {
        /// <summary>Front / Back canvas size (px).</summary>
        public static readonly Vector2 Size = new Vector2(1112f, 1132f);

        /// <summary>Front: centre of the dial from the image centre (px, y up) and the radius of its cream face.</summary>
        public static readonly Vector2 DialOffset = new Vector2(-4f, 5f);
        public const float DialRadius = 297f;

        /// <summary>Back: centre of the round opening from the image centre (px, y up) and its radius (the brass plate).</summary>
        public static readonly Vector2 OpeningOffset = new Vector2(-10f, -4f);
        public const float OpeningRadius = 328f;

        /// <summary>Top of the arch from the image centre (px, y up).</summary>
        public const float ArchTop = 562f;

        /// <summary>Cover: radius of the disc in its own 912 px image, and of the screw holes' circle.</summary>
        public const float CoverRadius = 454f;
        public const float CoverHoleRadius = 355f;

        /// <summary>His face in NPC_ANH_HUNG_Stand (px from the top-left).</summary>
        public static readonly Rect HungFace = new Rect(35f, 70f, 210f, 210f);
    }

    /// <summary>
    /// Sprites of Cô Hạnh's catch game (Frontend/UI/HanhCatchMinigame, user 2026-12-13: her cream cloth bag held open + 8 falling items,
    /// drawn by ChatGPT from fe-experiment/work/minigame_ui/PROMPT_03_hanh.md). Empty slots fall back to flat coloured shapes.
    /// </summary>
    [Serializable]
    public sealed class HanhCatchMinigameArt
    {
        [Tooltip("UI_HanhCatch_Bag: her cream cloth bag, mouth open, front view (the mouth line is 20 % below the top).")]
        public Sprite Bag;
        [Tooltip("UI_HanhCatch_RiceBox / Fruit / WaterBottle: her things.")]
        public Sprite RiceBox;
        public Sprite Fruit;
        public Sprite WaterBottle;
        [Tooltip("UI_HanhCatch_BananaPeel / EmptyCan / Slipper: litter.")]
        public Sprite BananaPeel;
        public Sprite EmptyCan;
        public Sprite Slipper;
        [Tooltip("UI_HanhCatch_Rat: falling, front view. UI_HanhCatch_RatDash: dashing, side view facing right.")]
        public Sprite Rat;
        public Sprite RatDash;
        [Tooltip("NPC_CO_HANH_Stand: her face is cut from it for the instruction card.")]
        public Sprite Hanh;
    }

    /// <summary>
    /// Sprites of the kid's phone game (Frontend/UI/PhoneGameMinigame, user 2026-12-14: his black phone, the game world inside its screen,
    /// drawn by ChatGPT from fe-experiment/work/minigame_ui/PROMPT_04_phone.md). Empty slots fall back to flat coloured shapes.
    /// </summary>
    [Serializable]
    public sealed class PhoneGameMinigameArt
    {
        [Tooltip("UI_PhoneGame_Body: the phone held sideways; its screen is a transparent hole (see PhoneArtGeometry).")]
        public Sprite Body;
        [Tooltip("UI_PhoneGame_Background: volcano dusk, ground strip = bottom 8 %.")]
        public Sprite Background;
        [Tooltip("UI_PhoneGame_HeroNormal / HeroHurt: the chibi knight (empty fists; the sword is drawn apart).")]
        public Sprite HeroNormal;
        public Sprite HeroHurt;
        [Tooltip("UI_PhoneGame_BossNormal / BossEnraged (last band).")]
        public Sprite BossNormal;
        public Sprite BossEnraged;
        [Tooltip("UI_PhoneGame_Sword: horizontal, hilt left, tip right.")]
        public Sprite Sword;
        [Tooltip("UI_PhoneGame_Fireball: head right, tail left. UI_PhoneGame_Rock. UI_PhoneGame_Slash: crescent.")]
        public Sprite Fireball;
        public Sprite Rock;
        public Sprite Slash;
        [Tooltip("NPC_GAMER_KID_Stand: his face is cut from it for the instruction card.")]
        public Sprite Kid;
    }

    /// <summary>
    /// Art of Mướp's red light / green light chase (user 2026-12-14, fe-experiment/work/minigame_ui/INPUT_05_cat.md): the cat's four
    /// world poses (Frontend/WorldArt/Characters, drawn by ChatGPT from PROMPT_05_cat.md; pivot = bottom of the paws) and the kit pieces
    /// Claude drew (Frontend/UI/Minigame, cat_kit.js). Empty pose slots keep the greybox cat; empty icons fall back to flat shapes.
    /// </summary>
    [Serializable]
    public sealed class CatChaseMinigameArt
    {
        [Tooltip("After the handoff, Granny holds the sleeping cat in her basket.")]
        public Sprite GrannyWithCat;
        [Tooltip("NPC_D3_CAT_Away: sits facing right (away from the player), licking a paw. Green light.")]
        public Sprite Away;
        [Tooltip("NPC_D3_CAT_Turn: body right, head turned back to the left. The short warning.")]
        public Sprite Turn;
        [Tooltip("NPC_D3_CAT_Watch: sits facing left, staring at the player. Red light; also beside the old woman afterwards.")]
        public Sprite Watch;
        [Tooltip("NPC_D3_CAT_Run: gallops to the right. While it runs farther away.")]
        public Sprite Run;
        [Tooltip("UI_Minigame_IconCat: title chip icon.")]
        public Sprite IconCat;
        [Tooltip("UI_Minigame_EyeClosed / EyeHalf / EyeOpen: white, tinted by the status pill.")]
        public Sprite EyeClosed;
        public Sprite EyeHalf;
        public Sprite EyeOpen;
        [Tooltip("UI_Minigame_CatAlertTurn (amber '!') / CatAlertWatch (coral eye): bubbles above the cat in the world.")]
        public Sprite AlertTurn;
        public Sprite AlertWatch;

        public bool HasPoses => Away != null && Turn != null && Watch != null && Run != null;
    }

    /// <summary>Pixel measurements of UI_PhoneGame_Body (measured 2026-12-14; they belong to THAT image).</summary>
    internal static class PhoneArtGeometry
    {
        public static readonly Vector2 BodySize = new Vector2(1475f, 766f);

        /// <summary>The transparent screen hole (px from the top-left of the picture).</summary>
        public static readonly Rect Hole = new Rect(113f, 54f, 1248f, 670f);
    }

    /// <summary>Sprites of the photo minigame (Frontend/UI/PhotoMinigame, user 2026-12-13). Empty slots fall back to the old code-drawn art.</summary>
    [Serializable]
    public sealed class PhotoMinigameArt
    {
        [Tooltip("UI_PhotoMinigame_Background: the carriage window seen through the camera (3:2).")]
        public Sprite Background;
        [Tooltip("UI_PhotoMinigame_Girl: Quỳnh Anh posing, full body, transparent.")]
        public Sprite Girl;
        [Tooltip("UI_DayEnd_AvatarQuynhAnh: round face (shot 2 icon, intro card, selfie poster).")]
        public Sprite Avatar;
        [Tooltip("UI_DayEnd_PhotoSelfie: the selfie of the player and her.")]
        public Sprite Selfie;
    }
}
