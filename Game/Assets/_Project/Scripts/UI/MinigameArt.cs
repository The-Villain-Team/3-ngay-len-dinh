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
