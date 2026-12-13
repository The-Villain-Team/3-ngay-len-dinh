using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    public sealed class ShipperMapSession
    {
        public const int MaxLives = 3;
        public const string Answer = "C4";
        public const string Hint = "Tìm nhà thuốc rồi dò ngược chiều shipper chạy. Lùi qua đúng một ngã tư và xem đoạn ngay sau đó.";

        public int Lives { get; private set; } = MaxLives;
        public string Selected { get; private set; }
        public string Feedback { get; private set; }
        public bool Solved { get; private set; }
        public bool CanConfirm => Selected != null && Lives > 0 && !Solved;

        public void Select(string pin)
        {
            if (Lives > 0 && !Solved && (pin == Answer || WrongPinFeedback(pin) != null))
            {
                Selected = pin;
                Feedback = null;
            }
        }

        public void Confirm()
        {
            if (!CanConfirm)
            {
                return;
            }

            Solved = Selected == Answer;
            if (!Solved)
            {
                Lives--;
                Feedback = WrongPinFeedback(Selected);
                Selected = null;
            }
        }

        private static string WrongPinFeedback(string pin)
        {
            switch (pin)
            {
                case "A1":
                    return "Ảnh vừa qua chợ thì mới thấy rào.";
                case "A2": case "A3": case "A4": case "A5": case "A6":
                    return "Ảnh đã rẽ khỏi đường có rào rồi.";
                case "B1": case "B2":
                    return "Ảnh đứng trên đường chạy ngang, song song với Hoa Sứ. Đường này cắt ngang Hoa Sứ.";
                case "D1": case "D2": case "D3": case "D4": case "D5": case "D6":
                    return "Ảnh rẽ vào đường song song đầu tiên gặp khi chạy xuống Bàng. Mình dò lại từ Hoa Sứ thử.";
                case "C1": case "C3":
                    return "Ảnh tấp lề giữa đoạn. Ghim này nằm ngay ngã tư rồi.";
                case "C5":
                    return "Đây là ngã tư Cau. Ảnh tấp lề trước khi tới ngã tư này.";
                case "C2":
                    return "Từ cổng trường đi tới nhà thuốc phải qua cả Trúc lẫn Cau.";
                case "C6":
                    return "Nhà thuốc là mốc ở phía trước. Ảnh vẫn còn cách đó một ngã tư.";
                default:
                    return null;
            }
        }
    }

    public interface IShipperMapView
    {
        void Show(ShipperMapSession session, Action finish);
        void Hide();
    }

    public sealed class ThuShipperFlow : IDisposable
    {
        public static readonly NpcId Thu = NpcIds.Of(NpcIds.Thu);
        public static readonly DialogueId Intro = new DialogueId("D2_THU");
        public static readonly DialogueId Win = new DialogueId("D2_THU_WIN");
        private static readonly DialogueId Pause = new DialogueId("D2_THU_PAUSE");
        private static readonly DialogueId Resume = new DialogueId("D2_THU_RESUME");
        private static readonly DialogueId OutOfLives = new DialogueId("D2_THU_OUT_OF_LIVES");

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IMeritLedger _merit;
        private readonly IGameState _gameState;
        private readonly IShipperMapView _view;
        private GameModeHandle _mode;
        private ShipperMapSession _session;

        public ThuShipperFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit,
            IGameState gameState, IShipperMapView view)
        {
            _runner = runner;
            _story = story;
            _merit = merit;
            _gameState = gameState;
            _view = view;
            director.RegisterDeferredCommand(new CommandId(CommandIds.OpenShipperMap), _ => OpenMap(), false);
            _runner.DialogueEnded += OnDialogueEnded;
        }

        public bool TryHandleClick(NpcId npc)
        {
            if (npc != Thu)
            {
                return false;
            }

            DialogueId dialogue = Intro;
            if (!_story.Get(StoryFlags.ThuShipperCompleted) && _session != null)
            {
                dialogue = _session.Solved ? Win : _session.Lives == 0 ? OutOfLives : Resume;
            }

            StartDialogue(dialogue, DialogueStartSource.PlayerInteraction);
            return true;
        }

        private void OpenMap()
        {
            if (_mode != null || _story.Get(StoryFlags.ThuShipperCompleted) || (_session != null && _session.Solved))
            {
                return;
            }

            if (_session == null || _session.Lives == 0)
            {
                _session = new ShipperMapSession();
            }

            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            _view.Show(_session, FinishMap);
        }

        private void FinishMap()
        {
            if (_mode == null)
            {
                return;
            }

            _view.Hide();
            ReleaseMode();
            StartDialogue(_session.Solved ? Win : _session.Lives == 0 ? OutOfLives : Pause, DialogueStartSource.EventDirector);
        }

        private void StartDialogue(DialogueId dialogue, DialogueStartSource source)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Thu, source));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[ThuShipper] '{dialogue}' did not start: {result}.");
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (args.Context.Npc != Thu || args.Reason != DialogueEndReason.Completed)
            {
                return;
            }

            if (args.Dialogue == Resume)
            {
                OpenMap();
            }
            else if (args.Dialogue == Win && _session != null && _session.Solved && !_story.Get(StoryFlags.ThuShipperCompleted))
            {
                _merit.Award(MeritAwards.ThuShipperHelped);
                _story.Set(StoryFlags.ThuShipperCompleted, true);
            }
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            mode?.Dispose();
        }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _view.Hide();
            ReleaseMode();
        }
    }
}
