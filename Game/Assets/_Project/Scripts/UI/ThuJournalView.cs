using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CongQuaExpress.UI.ShipperMapView;

namespace CongQuaExpress.UI
{
    public sealed class ThuJournalView : MonoBehaviour
    {
        public const string ItemName = "Bộ đề suy luận có lời giải";

        private static readonly Color Ink = new Color32(30, 51, 58, 255);
        private static readonly Color Paper = new Color32(255, 252, 242, 255);
        private static readonly Color Teal = new Color32(23, 105, 95, 255);

        private IStoryState _story;
        private IGameState _game;
        private GameModeHandle _mode;
        private Button _open;
        private RectTransform _overlay;
        private GameObject _solutions;

        public static ThuJournalView Create(Transform parent, TMP_FontAsset font, IStoryState story, IGameState game)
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
            view.Build((RectTransform)root.transform, font);
            return view;
        }

        private void Build(RectTransform root, TMP_FontAsset font)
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
            Label(page, "Title", ItemName, 44, 24, 766, 61, 38, Ink, font, true);
            CreateButton(page, "Đóng", 832, 29, 144, 48, Teal, Paper, font, Close, out _);
            Label(page, "Source", "Cô giáo gửi sau chuyến metro ngày 2", 44, 87, 932, 36, 24, Teal, font);

            const string exercises =
                "<b>Câu 1</b>  Ba đường Bàng, Trúc, Cau cắt Mộc Lan từ Tây sang Đông theo thứ tự đó. Nhà thuốc nằm phía Đông đường Cau. Bạn đứng trên Mộc Lan và đi về phía Đông đến nhà thuốc, qua đúng một ngã tư. Bạn đang ở giữa hai đường nào?\n\n" +
                "<b>Câu 2</b>  Một người đi về phía Tây trên Hoa Sứ, qua Trúc rồi rẽ trái ở Bàng. Tới Mộc Lan, người đó lại rẽ trái. Lúc này người đó đang đi theo hướng nào?";
            var questionText = Label(page, "Đề bài", exercises, 44, 140, 932, 242, 26, Ink, font, align: TextAlignmentOptions.TopLeft);
            questionText.textWrappingMode = TextWrappingModes.Normal;
            CreateButton(page, "Xem lời giải", 44, 394, 220, 48, Teal, Paper, font, RevealSolutions, out _);

            const string answers =
                "<b>Câu 1</b>  Giữa Trúc và Cau. Ngã tư duy nhất phía trước là Cau. Nếu bắt đầu giữa Bàng và Trúc thì sẽ đi qua cả Trúc lẫn Cau.\n\n" +
                "<b>Câu 2</b>  Hướng Đông. Rẽ trái khi đang đi về Tây đưa người đó xuống hướng Nam. Rẽ trái thêm một lần khi đang đi về Nam thì quay sang hướng Đông.";
            var solutionText = Label(page, "Lời giải", answers, 44, 468, 932, 180, 26, Ink, font, align: TextAlignmentOptions.TopLeft);
            solutionText.textWrappingMode = TextWrappingModes.Normal;
            _solutions = solutionText.gameObject;
            _overlay.gameObject.SetActive(false);
        }

        private void Update()
        {
            _open.gameObject.SetActive(_story.Get(StoryFlags.ThuPracticeSetReceived)
                && _game.CurrentMode == GameMode.Gameplay && !_game.InputLock.IsLocked);
            if (_mode != null && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Close();
            }
        }

        private void Open()
        {
            if (_mode != null || !_story.Get(StoryFlags.ThuPracticeSetReceived) || _game.InputLock.IsLocked)
            {
                return;
            }

            _mode = _game.EnterMode(GameMode.Cutscene, this);
            _solutions.SetActive(false);
            _overlay.gameObject.SetActive(true);
        }

        private void RevealSolutions() => _solutions.SetActive(true);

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
