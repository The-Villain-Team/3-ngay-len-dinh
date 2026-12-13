using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CongQuaExpress.UI.ShipperMapView;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The journal button + page of Thư's day-2 reward: the "Người tốt việc tốt" certificate her mother (the player's teacher) put him
    /// up for (user 2026-12-13; replaced the practice set). The page shows the certificate picture (a blank paper by ChatGPT,
    /// <see cref="DayEndPhoneArt.PhotoCertificate"/>) with the text written by code; without the picture a plain paper stands in.
    /// </summary>
    public sealed class ThuJournalView : MonoBehaviour
    {
        public const string ItemName = DayEndChatScript.CertificateItem;

        private static readonly Color Ink = new Color32(30, 51, 58, 255);
        private static readonly Color Paper = new Color32(255, 252, 242, 255);
        private static readonly Color Teal = new Color32(23, 105, 95, 255);
        private static readonly Color CertPaper = new Color32(250, 238, 214, 255);
        private static readonly Color CertRed = new Color32(156, 60, 60, 255);

        private IStoryState _story;
        private IGameState _game;
        private GameModeHandle _mode;
        private Button _open;
        private RectTransform _overlay;

        public static ThuJournalView Create(Transform parent, TMP_FontAsset font, IStoryState story, IGameState game, Sprite certificate = null)
        {
            var root = new GameObject("ThuJournalCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(parent, false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            root.GetComponent<Canvas>().sortingOrder = 930;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referenceResolution = new Vector2(1600, 900);
            var view = root.AddComponent<ThuJournalView>();
            view._story = story;
            view._game = game;
            view.Build((RectTransform)root.transform, font, certificate);
            return view;
        }

        private void Build(RectTransform root, TMP_FontAsset font, Sprite certificate)
        {
            _open = CreateButton(root, "Nhật ký", -193, 86, 165, 48, Teal, Paper, font, Open, out _, Vector2.one);
            _open.gameObject.SetActive(false);
            _overlay = Box(root, "Overlay", 0, 0, 0, 0);
            _overlay.anchorMin = Vector2.zero;
            _overlay.anchorMax = Vector2.one;
            _overlay.offsetMin = _overlay.offsetMax = Vector2.zero;
            Fill(_overlay, new Color(0.05f, 0.09f, 0.13f, 0.84f)).raycastTarget = true;

            RectTransform page = Box(_overlay, "Nhật ký", -510, -346, 1020, 692, new Vector2(0.5f, 0.5f));
            Fill(page, Paper);
            Label(page, "Title", ItemName, 44, 24, 766, 61, 34, Ink, font, true);
            CreateButton(page, "Đóng", 832, 29, 144, 48, Teal, Paper, font, Close, out _);
            Label(page, "Source", DayEndChatScript.CertificateSource, 44, 87, 932, 36, 24, Teal, font);

            // The certificate under the title: 760 wide, as tall as its picture says (the plain stand-in is A4 landscape).
            const float w = 760f;
            float h = certificate != null ? Mathf.Round(w * certificate.rect.height / certificate.rect.width) : 537f;
            RectTransform cert = Box(page, "Certificate", (1020f - w) * 0.5f, 136f + (537f - h) * 0.5f, w, h);
            if (certificate != null)
            {
                Image picture = Fill(cert, Color.white);
                picture.sprite = certificate;
                picture.preserveAspect = true;
            }
            else
            {
                Fill(cert, CertRed);
                Fill(Box(cert, "Paper", 10f, 10f, w - 20f, h - 20f), CertPaper);
            }

            CertificateText(cert, font, w, h, 1f);
            _overlay.gameObject.SetActive(false);
        }

        /// <summary>The certificate's words over its picture, in a <paramref name="w"/> × <paramref name="h"/> box (scale 1 = 760 px wide).</summary>
        internal static void CertificateText(Transform cert, TMP_FontAsset font, float w, float h, float scale)
        {
            float s = scale;
            Label(cert, "Head", DayEndChatScript.CertificateTitle, 0f, h * 0.17f, w, 70f * s, 56f * s, CertRed, font, true,
                TextAlignmentOptions.Center).characterSpacing = 8f;
            Label(cert, "Honour", DayEndChatScript.CertificateHonour, 0f, h * 0.33f, w, 50f * s, 36f * s, Ink, font, true,
                TextAlignmentOptions.Center);
            Label(cert, "Recipient", DayEndChatScript.CertificateRecipient, 0f, h * 0.47f, w, 40f * s, 28f * s, Ink, font, false,
                TextAlignmentOptions.Center);
            TMP_Text reason = Label(cert, "Reason", DayEndChatScript.CertificateReason, w * 0.15f, h * 0.56f, w * 0.7f, 70f * s, 22f * s, Ink,
                font, false, TextAlignmentOptions.Top);
            reason.textWrappingMode = TextWrappingModes.Normal;
            reason.fontStyle = FontStyles.Italic;
            Label(cert, "Signer", DayEndChatScript.CertificateSigner, w * 0.55f, h * 0.76f, w * 0.35f, 36f * s, 22f * s, Ink, font, true,
                TextAlignmentOptions.Center);
        }

        private void Update()
        {
            _open.gameObject.SetActive(_story.Get(StoryFlags.ThuCertificateReceived)
                && _game.CurrentMode == GameMode.Gameplay && !_game.InputLock.IsLocked);
            if (_mode != null && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Close();
            }
        }

        private void Open()
        {
            if (_mode != null || !_story.Get(StoryFlags.ThuCertificateReceived) || _game.InputLock.IsLocked)
            {
                return;
            }

            _mode = _game.EnterMode(GameMode.Cutscene, this);
            _overlay.gameObject.SetActive(true);
        }

        private void Close()
        {
            _overlay.gameObject.SetActive(false);
            _mode?.Dispose();
            _mode = null;
        }

        private void OnDisable()
        {
            if (_overlay != null) Close();
        }
    }
}
