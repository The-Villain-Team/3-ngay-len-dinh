using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.Systems
{
    // IDs are the stable scene numbers from the 19 December dialogue review.
    [Serializable]
    internal sealed class ApprovedRemarks
    {
        [Serializable]
        internal sealed class Line
        {
            public string speaker = "";
            public string text = "";
            public bool Mascot => speaker == "Lốp Trưởng";
        }

        [Serializable]
        internal sealed class Scene
        {
            public int id = 0;
            public Line[] lines = Array.Empty<Line>();
        }

        public Scene[] items = Array.Empty<Scene>();
        private static ApprovedRemarks _book;

        public static Line[] Lines(int id)
        {
            if (_book == null)
            {
                TextAsset file = Resources.Load<TextAsset>("ApprovedRemarks");
                _book = JsonUtility.FromJson<ApprovedRemarks>(file.text);
            }
            foreach (Scene scene in _book.items)
                if (scene.id == id) return scene.lines;
            throw new ArgumentOutOfRangeException(nameof(id), id, "Missing approved remark");
        }
    }

    /// <summary>Non-blocking reactions. Never start a dialogue or consume input while the player is moving.</summary>
    internal sealed class JourneyRemarks : IDisposable
    {
        private readonly StorySystemsHost _host;
        private readonly HashSet<int> _heard = new HashSet<int>();
        private readonly HashSet<int> _queued = new HashSet<int>();
        private readonly Queue<int> _pending = new Queue<int>();
        private readonly Func<bool> _free;
        private readonly RemarkBubble _bubble;
        private readonly HashSet<NpcId> _inspected = new HashSet<NpcId>();
        private int _current, _line, _escapes, _reads, _refusals, _priorCar, _lastCar, _crossings;
        private bool _foundClue, _gaveSeat, _firstGoodSeat;
        private float _standing, _timeLeft, _sinceCrossing, _ambientDelay;

        public IEnumerable<int> Heard => _heard;

        public JourneyRemarks(StorySystemsHost host, IEnumerable<int> heard, Func<bool> free,
            Transform canvas, TMP_FontAsset font, SystemMascotArt art)
        {
            _host = host;
            _free = free;
            if (heard != null) _heard.UnionWith(heard);
            _bubble = new RemarkBubble(canvas, font, art);
            host.Investigate.SpotCompleted += Found;
            host.Investigate.Exited += Exited;
            host.StoryState.FlagChanged += FlagChanged;
            host.Runner.DialogueEnded += Ended;
            host.Journey.StationHeld += Held;
        }

        public void Dispose()
        {
            _host.Investigate.SpotCompleted -= Found;
            _host.Investigate.Exited -= Exited;
            _host.StoryState.FlagChanged -= FlagChanged;
            _host.Runner.DialogueEnded -= Ended;
            _host.Journey.StationHeld -= Held;
            _bubble.Dispose();
        }

        // A split response has an independent trigger for its second part.
        private const int Tired = 401, CaseSolved = 2301;
        private void QueueOnce(int id)
        {
            if (!_heard.Contains(id) && _queued.Add(id)) _pending.Enqueue(id);
        }

        private void Found(SpotResult result) => _foundClue |= result.IsClue;

        private void Exited(NpcId npc)
        {
            if (_foundClue) QueueOnce(1);
            _foundClue = false;
            if (_host.InvestigateBudget.IsExhausted) QueueOnce(2);
            if (_inspected.Add(npc) && _inspected.Count == 3) QueueOnce(28);
        }

        private void Held(int station)
        {
            if (_host.ClockReward.HoldGranted) QueueOnce(15);
        }

        private void FlagChanged(StoryFlagChangedArgs change)
        {
            if (!change.NewValue) return;
            StoryFlagId flag = change.Flag;
            if (flag == StoryFlags.BaoExposed || flag == StoryFlags.NguyenExposed ||
                flag == StoryFlags.HuyExposed || flag == StoryFlags.KhangExposed) QueueOnce(3);
            if (flag == StoryFlags.KhangExposed) QueueOnce(11);
            if (flag == StoryFlags.KhangPaidByPlayer) QueueOnce(13);
            if (flag == StoryFlags.HungClockFixed) QueueOnce(14);
            if (flag == StoryFlags.CatReturned) QueueOnce(22);
            if (flag == StoryFlags.WalletRecovered) QueueOnce(CaseSolved);
            if ((flag == StoryFlags.HuyTattoo || flag == StoryFlags.BaoTattoo) &&
                _host.StoryState.Get(StoryFlags.HuyTattoo) && _host.StoryState.Get(StoryFlags.BaoTattoo))
                QueueOnce(23);
        }

        private void Ended(DialogueEndedArgs args)
        {
            if (args.Reason != DialogueEndReason.Completed) return;
            if (args.Dialogue == GamerKidFlow.LoseDialogue) QueueOnce(18);
            if (args.Dialogue == CatChaseFlow.EscapedDialogue)
            {
                _escapes++;
                if (_escapes <= 2) QueueOnce(_escapes == 1 ? 20 : 21);
            }
            if (args.Dialogue.Value == "D0_METRO_RULES" && ++_reads == 3) QueueOnce(33);
        }

        // Only a completed transfer with a positive award qualifies for the good deed line.
        public static bool GoodSeat(string request, MeritLedger ledger)
        {
            MeritAwardId award;
            switch (request)
            {
                case EventIds.BaoSeatRequest: award = MeritAwards.BaoSeatGiven; break;
                case EventIds.WorkerSeatRequest: award = MeritAwards.WorkerSeatGiven; break;
                case EventIds.HanhSeatRequest: award = MeritAwards.HanhSeatGiven; break;
                case EventIds.LanSeatRequest: award = MeritAwards.LanSeatGiven; break;
                case EventIds.XuanSeatRequest: award = MeritAwards.XuanSeatGiven; break;
                default: return false;
            }
            foreach (MeritEntry entry in ledger.Breakdown)
                if (entry.Award == award && entry.Value > 0) return true;
            return false;
        }

        public void SeatResolved(string request, string outcome)
        {
            if (request == EventIds.GirlSeatChange) return;
            if (outcome == "seat given")
            {
                _gaveSeat = true;
                _standing = 0;
                _refusals = 0;
                _firstGoodSeat = !_heard.Contains(4) && !_queued.Contains(4) && GoodSeat(request, _host.Merit);
                if (_firstGoodSeat) QueueOnce(4);
            }
            else if (outcome == "refused" || (request == EventIds.BaoSeatRequest &&
                _host.StoryState.Get(StoryFlags.BaoSeatRefused)))
            {
                QueueOnce(5);
                if (++_refusals == 3) QueueOnce(30);
            }
            else _refusals = 0;
        }

        public void Tick(float dt, bool standing, bool seated, int car)
        {
            if (seated)
            {
                _gaveSeat = false;
                _firstGoodSeat = false;
                if (_current == Tired || _current == 27)
                {
                    _current = 0;
                    _bubble.Visible = false;
                }
                _standing = 0;
            }
            if (!_free())
            {
                _bubble.Visible = false;
                return;
            }

            if (_host.CurrentDay == 3 && !_host.Greeting.IsPlaying) QueueOnce(17);
            if (_host.KhanhProposal != null && _host.KhanhProposal.Done &&
                _host.StoryState.Get(StoryFlags.KhanhProposalEnding)) QueueOnce(6);

            _sinceCrossing += dt;
            if (car > 0 && _lastCar != car)
            {
                // Count returns across the same connector, not a straight walk down the train.
                _crossings = _sinceCrossing <= 35f && car == _priorCar ? _crossings + 1 : 1;
                if (_crossings >= 4) QueueOnce(26);
                _priorCar = _lastCar;
                _lastCar = car;
                _sinceCrossing = 0;
            }

            if (standing && _gaveSeat)
            {
                _standing += dt;
                if (_standing >= 12f && _firstGoodSeat && _heard.Contains(4)) QueueOnce(Tired);
                if (_standing >= 45f) QueueOnce(27);
            }

            _ambientDelay -= dt;
            if (_current != 0)
            {
                _bubble.Visible = true;
                _timeLeft -= dt;
                if (_timeLeft > 0) return;
                _line++;
            }
            else
            {
                int count = _pending.Count;
                while (count-- > 0)
                {
                    int next = _pending.Dequeue();
                    if ((next == Tired && !_firstGoodSeat) || (next == 27 && !_gaveSeat)) continue;
                    if (next >= 26 && next <= 33 && _ambientDelay > 0)
                    {
                        _pending.Enqueue(next);
                        continue;
                    }
                    _current = next;
                    _line = next == Tired ? 1 : next == CaseSolved ? 2 : 0;
                    break;
                }
                if (_current == 0) return;
            }

            var lines = ApprovedRemarks.Lines(_current == Tired ? 4 : _current == CaseSolved ? 23 : _current);
            int end = _current == 4 ? 1 : _current == 23 ? 2 : lines.Length;
            if (_line >= end)
            {
                _heard.Add(_current);
                if (_current >= 26 && _current <= 33) _ambientDelay = 45f;
                _current = 0;
                _bubble.Visible = false;
                return;
            }
            var line = lines[_line];
            _bubble.Show(line);
            _timeLeft = Mathf.Clamp(1.3f + line.text.Length * 0.055f, 2.4f, 10f);
        }
    }

    internal sealed class RemarkBubble : IDisposable
    {
        private readonly GameObject _root;
        private readonly TextMeshProUGUI _text;
        private readonly SystemMascotView _mascot;
        private readonly float _width;

        public bool Visible
        {
            set { if (_root.activeSelf != value) _root.SetActive(value); }
        }

        public RemarkBubble(Transform parent, TMP_FontAsset font, SystemMascotArt art)
        {
            _root = new GameObject("JourneyRemarks", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(parent, false);
            var panel = (RectTransform)_root.transform;
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.8f);
            float canvasWidth = ((RectTransform)parent).rect.width;
            _width = canvasWidth > 0 ? Mathf.Min(920f, canvasWidth * 0.82f) : 920f;
            panel.sizeDelta = new Vector2(_width, 126f);
            _root.GetComponent<CanvasGroup>().blocksRaycasts = false;
            _root.GetComponent<Image>().color = new Color32(18, 33, 62, 242);
            var label = new GameObject("Remark", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(panel, false);
            _text = label.GetComponent<TextMeshProUGUI>();
            if (font != null) _text.font = font;
            _text.alignment = TextAlignmentOptions.Center;
            _text.enableAutoSizing = true;
            _text.fontSizeMin = 19;
            _text.fontSizeMax = 30;
            _text.rectTransform.anchorMin = Vector2.zero;
            _text.rectTransform.anchorMax = Vector2.one;
            _text.rectTransform.offsetMax = new Vector2(-22, -10);
            _mascot = SystemMascotView.Create(panel, art);
            Visible = false;
        }

        public void Show(ApprovedRemarks.Line line)
        {
            Visible = true;
            _root.transform.SetAsLastSibling();
            _text.rectTransform.offsetMin = new Vector2(line.Mascot ? 150 : 22, 10);
            _text.text = "<b><color=#FFCF77>" + line.speaker + "</color></b>  " + line.text;
            if (line.Mascot) _mascot.Appear(new Vector2(78 - _width / 2, 0), new Vector2(5, 3));
            else _mascot.Hide();
        }

        public void Dispose()
        {
            if (_root != null) UnityEngine.Object.Destroy(_root);
        }
    }
}
