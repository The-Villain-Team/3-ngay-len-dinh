using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static CongQuaExpress.UI.ClockRepairUi;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Stage 1 screen of the clock repair (<see cref="GearPuzzle"/>; look PROPOSED, greybox). The crank turns all the time; every gear
    /// meshed with it turns too, live. Mouse only: drag a loose gear from the tray onto an empty shaft (it snaps when released near
    /// one), drag a placed gear away to take it off. The output shows the direction its pawl needs with a green arrow and a saw-tooth
    /// ratchet. The movement sits in a round clock case (2026-11-30: "like repairing a real clock"); a short status under the case
    /// only speaks up when something is wrong (jammed / turning the wrong way). The gear rules are never written on screen.
    /// </summary>
    internal sealed class ClockGearStage
    {
        private const float MaxBoardScale = 1.1f;
        private const float ScreenTop = 445f; // canvas units: top of the clock case
        private const float ScreenHeight = 950f; // canvas units available for case + status + tray
        private const float ScreenWidth = 1250f;
        private const float CaseRim = 58f; // wood + bezel + shadow around the movement plate (see ClockRepairUi.AddClockCase)
        private const float StatusStrip = 44f;
        private const float SnapDistance = 80f;
        private const float RimSpeed = 150f; // UI units per second at the pitch circle
        private const float Margin = 30f;
        private const float TrayGap = 30f;
        private const float ToothDegrees = 30f; // ratchet has 12 teeth
        private const float GrindRepeatSeconds = 1.2f;

        private static readonly Color CrankColor = new Color(0.5f, 0.6f, 0.75f);
        private static readonly Color OutputColor = new Color(0.86f, 0.64f, 0.25f);
        private static readonly Color PieceColor = new Color(0.8f, 0.72f, 0.5f);
        private static readonly Color Good = new Color(0.45f, 1f, 0.5f);
        private static readonly Color Bad = new Color(1f, 0.5f, 0.4f);

        private readonly Component _owner;
        private readonly Action<ClockSound> _play;
        private readonly TMP_Text _fontSource;
        private readonly RectTransform _root;
        private readonly RectTransform _board;
        private readonly List<RectTransform> _built = new List<RectTransform>();

        private GearPuzzle _puzzle;
        private RectTransform _mechanism;
        private RectTransform[] _fixedGears;
        private RectTransform[] _pieces;
        private float[] _pieceAngle;
        private float[] _fixedAngle;
        private Vector2[] _trayPositions;
        private readonly List<RectTransform> _onTop = new List<RectTransform>();
        private RectTransform[] _pawls;
        private float[] _pawlBase;
        private int[] _mirror; // per output: +1 when it must turn counter-clockwise (base sprites), −1 when clockwise
        private float[] _outputTravel;
        private TMP_Text _status;
        private int _dragging = -1;
        private Vector2 _dragOffset;
        private float _shake;
        private float _grindTimer;
        private bool _inputEnabled;
        private string _lastStatus;

        public ClockGearStage(Component owner, RectTransform parent, TMP_Text fontSource, Action<ClockSound> play)
        {
            _owner = owner;
            _play = play;
            _fontSource = fontSource;
            _root = NewRect("GearStage", parent);
            Stretch(_root);
            _board = Place(NewRect("Board", _root), Vector2.zero, new Vector2(100f, 100f));
            AddButton(_root, "ClearButton", new Vector2(720f, -200f), new Vector2(220f, 64f), "Gỡ hết", new Color(0.3f, 0.3f, 0.36f), fontSource,
                OnClear);
            _root.gameObject.SetActive(false);
        }

        /// <summary>The level was solved (the output ran engaged long enough).</summary>
        public bool Completed => _puzzle != null && _puzzle.IsSolved;

        public void Show(GearPuzzle puzzle)
        {
            _puzzle = puzzle ?? throw new ArgumentNullException(nameof(puzzle));
            _dragging = -1;
            _grindTimer = 0f;
            _inputEnabled = false;
            _lastStatus = null;
            Rebuild();
            Animate(0f);
            _root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (_dragging >= 0 && _puzzle != null)
            {
                _pieces[_dragging].anchoredPosition = _trayPositions[_dragging];
            }

            _dragging = -1;
            _root.gameObject.SetActive(false);
        }

        /// <param name="inputEnabled">Dragging allowed; the train keeps turning either way (also during the intro card).</param>
        public void Update(Mouse mouse, float deltaTime, bool inputEnabled)
        {
            if (_puzzle == null)
            {
                return;
            }

            _inputEnabled = inputEnabled;
            if (inputEnabled && !_puzzle.IsSolved)
            {
                HandleMouse(mouse);
                _puzzle.Tick(deltaTime);
            }

            Animate(deltaTime);
        }

        private void OnClear()
        {
            if (_puzzle == null || !_inputEnabled || _puzzle.IsSolved || _dragging >= 0)
            {
                return;
            }

            _puzzle.Clear();
            for (int i = 0; i < _pieces.Length; i++)
            {
                _pieces[i].anchoredPosition = _trayPositions[i];
            }

            _play(ClockSound.Place);
        }

        private void HandleMouse(Mouse mouse)
        {
            if (mouse == null || !PointerLocal(_owner, _mechanism, mouse, out Vector2 pointer))
            {
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _dragging = PieceAt(pointer);
                if (_dragging >= 0)
                {
                    _dragOffset = _pieces[_dragging].anchoredPosition - pointer;
                    _pieces[_dragging].SetAsLastSibling();
                    if (_puzzle.ShaftOfPiece(_dragging) >= 0)
                    {
                        _puzzle.Remove(_dragging); // lifting a gear off its shaft breaks the chain at once
                    }
                }
            }
            else if (_dragging >= 0 && mouse.leftButton.isPressed)
            {
                _pieces[_dragging].anchoredPosition = pointer + _dragOffset;
            }
            else if (_dragging >= 0)
            {
                Drop(_dragging, _pieces[_dragging].anchoredPosition);
                _dragging = -1;
            }
        }

        private void Animate(float deltaTime)
        {
            GearTestReport report = _puzzle.Report;
            bool jammed = report.Result == GearTestResult.Jammed;
            _shake += deltaTime;
            for (int shaft = 0; shaft < _puzzle.ShaftCount; shaft++)
            {
                int spin = report.Spin[shaft];
                GearSize? size = _puzzle.GearOn(shaft);
                if (spin == 0 || size == null)
                {
                    continue;
                }

                ref float angle = ref AngleOf(shaft);
                float wobble = 0f;
                if (jammed)
                {
                    wobble = Mathf.Sin(_shake * 70f + shaft) * 2.5f;
                }
                else
                {
                    float step = spin * RimSpeed / GearPuzzle.Radius[(int)size.Value] * Mathf.Rad2Deg * deltaTime;
                    angle += step;
                    int output = OutputOf(shaft);
                    if (output >= 0)
                    {
                        OutputTurned(output, Mathf.Abs(step), report.Outputs[output]);
                    }
                }

                RectTransform image = GearImage(shaft);
                if (image != null)
                {
                    image.localEulerAngles = new Vector3(0f, 0f, -angle + wobble);
                }
            }

            for (int output = 0; output < _puzzle.OutputCount; output++)
            {
                UpdatePawl(output, report.Outputs[output]);
            }

            UpdateStatus(report, deltaTime);
        }

        private int OutputOf(int shaft)
        {
            for (int i = 0; i < _puzzle.OutputCount; i++)
            {
                if (_puzzle.OutputIndices[i] == shaft)
                {
                    return i;
                }
            }

            return -1;
        }

        private string OutputName(int output) => _puzzle.OutputCount == 1 ? "Bánh ra" : output == 0 ? "Kim phút" : "Kim giờ";

        private void OutputTurned(int output, float degrees, GearTestResult result)
        {
            int before = Mathf.FloorToInt(_outputTravel[output] / ToothDegrees);
            _outputTravel[output] += degrees;
            if (Mathf.FloorToInt(_outputTravel[output] / ToothDegrees) > before)
            {
                _play(result == GearTestResult.Engaged ? ClockSound.PawlClack : ClockSound.PawlSlip);
            }
        }

        private void UpdatePawl(int output, GearTestResult result)
        {
            float tooth = Mathf.Repeat(_outputTravel[output] / ToothDegrees, 1f);
            float lift;
            switch (result)
            {
                case GearTestResult.Engaged: lift = (1f - tooth) * 3f; break; // drops into each tooth: clack
                case GearTestResult.WrongDirection: lift = tooth * 16f; break; // rides up every tooth and falls off: slipping
                default: lift = 0f; break;
            }

            // Lifting raises the tip; the tip points back towards the output, so the sign follows the mirror.
            _pawls[output].localEulerAngles = new Vector3(0f, 0f, _pawlBase[output] - _mirror[output] * lift);
        }

        private void UpdateStatus(GearTestReport report, float deltaTime)
        {
            if (report.Result == GearTestResult.Jammed)
            {
                _grindTimer -= deltaTime;
                if (_grindTimer <= 0f)
                {
                    _play(ClockSound.Grind);
                    _grindTimer = GrindRepeatSeconds;
                }
            }

            string text = string.Empty;
            if (report.Result == GearTestResult.Jammed)
            {
                text = "Kẹt cứng!";
            }
            else
            {
                for (int i = 0; i < _puzzle.OutputCount; i++)
                {
                    if (report.Outputs[i] == GearTestResult.WrongDirection)
                    {
                        text = _puzzle.OutputCount == 1 ? "Quay ngược chiều!" : $"{OutputName(i)} quay ngược chiều!";
                        break;
                    }
                }
            }

            if (text == _lastStatus)
            {
                return;
            }

            _lastStatus = text;
            _status.text = text;
            _status.color = Bad;
        }

        private void Drop(int piece, Vector2 at)
        {
            int target = -1;
            float best = SnapDistance;
            for (int shaft = 0; shaft < _puzzle.ShaftCount; shaft++)
            {
                GearShaft info = _puzzle.Shaft(shaft);
                int occupant = _puzzle.PieceOnShaft(shaft);
                float distance = Vector2.Distance(info.Position, at);
                if (!info.IsFixed && (occupant < 0 || occupant == piece) && distance < best)
                {
                    best = distance;
                    target = shaft;
                }
            }

            if (target >= 0 && _puzzle.Place(piece, target))
            {
                _pieces[piece].anchoredPosition = _puzzle.Shaft(target).Position;
            }
            else
            {
                _puzzle.Remove(piece);
                _pieces[piece].anchoredPosition = _trayPositions[piece];
            }

            _grindTimer = 0f;
            _play(ClockSound.Place);
        }

        private int PieceAt(Vector2 pointer)
        {
            int found = -1;
            int foundOrder = -1;
            for (int i = 0; i < _pieces.Length; i++)
            {
                float radius = GearPuzzle.Radius[(int)_puzzle.Piece(i)];
                int order = _pieces[i].GetSiblingIndex();
                if (Vector2.Distance(_pieces[i].anchoredPosition, pointer) <= radius && order > foundOrder)
                {
                    found = i;
                    foundOrder = order;
                }
            }

            return found;
        }

        private RectTransform GearImage(int shaft)
        {
            if (_puzzle.Shaft(shaft).IsFixed)
            {
                return _fixedGears[shaft];
            }

            int piece = _puzzle.PieceOnShaft(shaft);
            return piece < 0 ? null : _pieces[piece];
        }

        private ref float AngleOf(int shaft)
        {
            if (_puzzle.Shaft(shaft).IsFixed)
            {
                return ref _fixedAngle[shaft];
            }

            return ref _pieceAngle[_puzzle.PieceOnShaft(shaft)];
        }

        // ---------- Layout ----------

        private void Rebuild()
        {
            foreach (RectTransform rect in _built)
            {
                if (rect != null)
                {
                    UnityEngine.Object.Destroy(rect.gameObject);
                }
            }

            _built.Clear();
            _onTop.Clear();
            int shafts = _puzzle.ShaftCount;
            int outputs = _puzzle.OutputCount;
            _fixedGears = new RectTransform[shafts];
            _fixedAngle = new float[shafts];
            _pawls = new RectTransform[outputs];
            _pawlBase = new float[outputs];
            _outputTravel = new float[outputs];
            _mirror = new int[outputs];
            for (int i = 0; i < outputs; i++)
            {
                _mirror[i] = _puzzle.RequiredSpin(i) < 0 ? 1 : -1;
            }

            // The movement plate is a disc around the mechanism (gear teeth, the arrows around the fixed gears and the output names
            // included); the clock case goes around it, the status line and the tray of loose gears under it.
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int shaft = 0; shaft < shafts; shaft++)
            {
                Vector2 p = _puzzle.Shaft(shaft).Position;
                minX = Mathf.Min(minX, p.x);
                maxX = Mathf.Max(maxX, p.x);
                minY = Mathf.Min(minY, p.y);
                maxY = Mathf.Max(maxY, p.y);
            }

            var centre = new Vector2((minX + maxX) / 2f, (minY + maxY) / 2f);
            float plateRadius = 0f;
            for (int shaft = 0; shaft < shafts; shaft++)
            {
                GearShaft info = _puzzle.Shaft(shaft);
                float r = GearPuzzle.Radius[(int)info.Size];
                float reach = info.IsFixed ? r * 1.45f : r / 0.92f; // arrows around the fixed gears
                if (_puzzle.IsOutput(shaft))
                {
                    plateRadius = Mathf.Max(plateRadius, Vector2.Distance(info.Position + new Vector2(0f, r / 0.92f + 40f), centre)); // name
                }

                plateRadius = Mathf.Max(plateRadius, Vector2.Distance(info.Position, centre) + reach);
            }

            plateRadius += Margin;
            float caseDiameter = (plateRadius + CaseRim) * 2f;

            float largest = 0f, trayWidth = -TrayGap;
            for (int i = 0; i < _puzzle.PieceCount; i++)
            {
                float r = GearPuzzle.Radius[(int)_puzzle.Piece(i)];
                largest = Mathf.Max(largest, r);
                trayWidth += r * 2f + TrayGap;
            }

            float trayHeight = largest * 2f / 0.92f + 40f;
            float trayRectWidth = Mathf.Max(trayWidth + 80f, 600f);

            // Scale the whole board so small levels are not tiny and big ones still fit.
            float scale = Mathf.Min(MaxBoardScale, ScreenHeight / (caseDiameter + StatusStrip + trayHeight),
                ScreenWidth / Mathf.Max(caseDiameter, trayRectWidth));
            _board.localScale = Vector3.one * scale;
            float top = ScreenTop / scale;

            var caseCentre = new Vector2(0f, top - caseDiameter / 2f);
            Vector2 mechanismCentre = caseCentre - centre;
            Track(AddClockCase(_board, "Case", caseCentre, plateRadius, BrassDark, out _));
            float statusY = top - caseDiameter - StatusStrip / 2f + 6f;
            float trayCentreY = top - caseDiameter - StatusStrip - trayHeight / 2f;
            RectTransform tray = Track(Place(NewRect("Tray", _board), new Vector2(0f, trayCentreY), new Vector2(trayRectWidth, trayHeight)));
            AddImage(tray, new Color(0.2f, 0.3f, 0.24f, 0.9f)); // a green work mat

            _mechanism = Track(Place(NewRect("Mechanism", _board), mechanismCentre, new Vector2(100f, 100f)));
            for (int shaft = 0; shaft < shafts; shaft++)
            {
                GearShaft info = _puzzle.Shaft(shaft);
                if (!info.IsFixed)
                {
                    AddImage(Place(NewRect("EmptyShaft" + shaft, _mechanism), info.Position, new Vector2(70f, 70f)),
                        new Color(0.7f, 0.7f, 0.65f, 0.7f), Ring());
                    AddImage(Place(NewRect("Pin" + shaft, _mechanism), info.Position, new Vector2(14f, 14f)), new Color(0.5f, 0.5f, 0.5f), Circle());
                }
            }

            for (int shaft = 0; shaft < shafts; shaft++)
            {
                GearShaft info = _puzzle.Shaft(shaft);
                if (shaft == _puzzle.DriverIndex)
                {
                    BuildCrank(info);
                }
                else if (OutputOf(shaft) >= 0)
                {
                    BuildOutput(info, OutputOf(shaft));
                }
            }

            int count = _puzzle.PieceCount;
            _pieces = new RectTransform[count];
            _pieceAngle = new float[count];
            _trayPositions = new Vector2[count];
            float x = -trayWidth / 2f;
            for (int i = 0; i < count; i++)
            {
                float radius = GearPuzzle.Radius[(int)_puzzle.Piece(i)];
                x += radius;
                // Tray positions are kept in mechanism coordinates (the pieces live there).
                _trayPositions[i] = new Vector2(x, trayCentreY - 10f) - mechanismCentre;
                x += radius + TrayGap;
                int shaft = _puzzle.ShaftOfPiece(i);
                Vector2 at = shaft >= 0 ? _puzzle.Shaft(shaft).Position : _trayPositions[i];
                _pieces[i] = GearRect("Piece" + i, at, _puzzle.Piece(i), PieceColor);
                AddImage(Place(NewRect("Pin", _pieces[i]), Vector2.zero, new Vector2(16f, 16f)), new Color(0.2f, 0.15f, 0.1f), Circle());
            }

            // Arrows, pawls and names must stay visible over any gear placed next to an output.
            foreach (RectTransform rect in _onTop)
            {
                rect.SetAsLastSibling();
            }

            // A short status between the case and the tray (empty while nothing is wrong).
            _status = AddText(Track(Place(NewRect("Status", _board), new Vector2(0f, statusY), new Vector2(trayRectWidth, 40f))), _fontSource,
                string.Empty, 30f, Bad);
        }

        private void BuildCrank(GearShaft info)
        {
            float radius = GearPuzzle.Radius[(int)info.Size];
            RectTransform arrow = Place(NewRect("CrankArrow", _mechanism), info.Position, Vector2.one * radius * 2.9f);
            arrow.localScale = new Vector3(_puzzle.DriverSpin < 0 ? 1f : -1f, 1f, 1f);
            arrow.localEulerAngles = new Vector3(0f, 0f, 90f); // arc on the left side
            AddImage(arrow, new Color(1f, 1f, 1f, 0.75f), CurvedArrow());

            RectTransform gear = GearRect("Crank", info.Position, info.Size, CrankColor);
            _fixedGears[_puzzle.DriverIndex] = gear;
            RectTransform handle = NewRect("Handle", gear);
            handle.anchorMin = handle.anchorMax = new Vector2(0.5f, 0.5f);
            handle.pivot = new Vector2(0.5f, 0f);
            handle.sizeDelta = new Vector2(14f, radius * 0.9f);
            handle.anchoredPosition = Vector2.zero;
            AddImage(handle, new Color(0.25f, 0.25f, 0.3f));
            AddImage(Place(NewRect("Knob", handle), new Vector2(0f, handle.sizeDelta.y * 0.5f), new Vector2(34f, 34f)), new Color(0.6f, 0.2f, 0.15f),
                Circle());
            AddImage(Place(NewRect("Pin", gear), Vector2.zero, new Vector2(20f, 20f)), new Color(0.1f, 0.1f, 0.1f), Circle());
        }

        private void BuildOutput(GearShaft info, int output)
        {
            float radius = GearPuzzle.Radius[(int)info.Size];
            int mirror = _mirror[output];
            var arrowColor = new Color(0.35f, 0.95f, 0.45f);
            RectTransform arrow = Place(NewRect("RequiredArrow", _mechanism), info.Position, Vector2.one * radius * 2.9f);
            _onTop.Add(arrow);
            arrow.localScale = new Vector3(mirror, 1f, 1f);
            arrow.localEulerAngles = new Vector3(0f, 0f, 180f); // arc under the gear
            AddImage(arrow, arrowColor, CurvedArrow());

            RectTransform gear = GearRect("Output", info.Position, info.Size, OutputColor);
            _fixedGears[_puzzle.OutputIndices[output]] = gear;
            RectTransform name = Place(NewRect("Name", _mechanism), info.Position + new Vector2(0f, radius / 0.92f + 22f), new Vector2(200f, 34f));
            AddText(name, _fontSource, OutputName(output), 26f, new Color(1f, 0.85f, 0.5f));
            _onTop.Add(name);
            RectTransform ratchet = Place(NewRect("Ratchet", gear), Vector2.zero, gear.sizeDelta * 0.62f);
            ratchet.localScale = new Vector3(mirror, 1f, 1f);
            AddImage(ratchet, new Color(0.3f, 0.24f, 0.12f), Ratchet());
            // A short hand on the ratchet: shows that the clock movement turns.
            RectTransform hand = NewRect("Hand", ratchet);
            hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f);
            hand.pivot = new Vector2(0.5f, 0f);
            hand.sizeDelta = new Vector2(8f, ratchet.sizeDelta.x * 0.36f);
            hand.anchoredPosition = Vector2.zero;
            AddImage(hand, new Color(0.95f, 0.9f, 0.75f));
            AddImage(Place(NewRect("Pin", gear), Vector2.zero, new Vector2(20f, 20f)), new Color(0.1f, 0.1f, 0.1f), Circle());

            // Pawl: a lever pivoted beside the top of the ratchet, its tip resting on the teeth.
            float ratchetRadius = ratchet.sizeDelta.x / 2f;
            Vector2 pivot = info.Position + new Vector2(mirror * (ratchetRadius + 34f), ratchetRadius + 30f);
            Vector2 tip = info.Position + new Vector2(mirror * 6f, ratchetRadius * 0.86f);
            Vector2 along = tip - pivot;
            RectTransform pawl = NewRect("Pawl", _mechanism);
            pawl.anchorMin = pawl.anchorMax = new Vector2(0.5f, 0.5f);
            pawl.pivot = new Vector2(0f, 0.5f);
            pawl.sizeDelta = new Vector2(along.magnitude + 6f, 16f);
            pawl.anchoredPosition = pivot;
            _pawlBase[output] = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
            pawl.localEulerAngles = new Vector3(0f, 0f, _pawlBase[output]);
            AddImage(pawl, new Color(0.82f, 0.84f, 0.9f));
            _pawls[output] = pawl;
            _onTop.Add(pawl);
            RectTransform pawlPin = Place(NewRect("PawlPin", _mechanism), pivot, new Vector2(22f, 22f));
            AddImage(pawlPin, new Color(0.25f, 0.25f, 0.28f), Circle());
            _onTop.Add(pawlPin);
        }

        /// <summary>A gear image whose pitch circle is the size's radius (the teeth reach a little past it).</summary>
        private RectTransform GearRect(string name, Vector2 position, GearSize size, Color color)
        {
            float diameter = GearPuzzle.Radius[(int)size] * 2f / 0.92f;
            RectTransform rect = Place(NewRect(name, _mechanism), position, new Vector2(diameter, diameter));
            AddImage(rect, color, Gear());
            return rect;
        }

        private RectTransform Track(RectTransform rect)
        {
            _built.Add(rect);
            return rect;
        }
    }
}
