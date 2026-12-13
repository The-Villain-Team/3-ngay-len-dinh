using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CongQuaExpress.UI.ClockRepairUi;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Stage 2 screen of the clock repair: oiling (<see cref="OilPuzzle"/>, DL-522; reworked DL-523, DL-524; look and values
    /// PROPOSED, flat vector greybox). The opened clock shows its round brass movement: a train of meshed wheels (holes on them move)
    /// and two fixed pivots.
    /// <list type="bullet">
    /// <item>Each hole has a small glass tube beside it (it stays upright, also on a turning wheel): the oil rises in it drop by drop;
    /// the green zone is "enough", the red cap on top is "spilled".</item>
    /// <item>An oil can follows the mouse; a ring under its spout shows where the drops land and turns green while a hole is under it
    /// (that hole lights up too). Holding the left button pours; every drop is seen falling from the spout.</item>
    /// <item>Now and then the train jolts ("RẦM!"): the can and the clock shake, drops land off target.</item>
    /// <item>Overfilling a hole makes the clock sneeze ("HẮT XÌ!"): oil sprays across the screen, then the hole is wiped empty.</item>
    /// <item>A finished hole: "NGON!" and its tube turns green. The last one: a cuckoo pops out of the case ("CÚC CU!").</item>
    /// </list>
    /// </summary>
    internal sealed class ClockOilStage
    {
        // UI pass 2026-12-13: with the wooden clock art (much taller than the round case) the whole stage is drawn at PictureScale, the
        // clock centred between the top bar and the hint pill; amber = enough / done, coral = spilled (no green / red).
        private const float PictureScale = 0.72f;
        private static readonly Vector2 PicturePlateCentre = new Vector2(-10f, -15f);
        private static readonly Vector2 RoundPlateCentre = new Vector2(0f, -40f);
        private const float SqueakSeconds = 1.7f;

        // Tube beside each hole.
        private const float TubeWidth = 24f;
        private const float TubeHeight = 92f;
        private static readonly Vector2 TubeOffset = new Vector2(46f, 18f);

        // The can: the spout tip floats this high above the landing point; a drop takes this long to fall.
        private const float DropHeight = 70f;
        private const float DropFallSeconds = 0.12f;

        // Train jolts (PROPOSED): every 3.5 – 6.5 s, 0.7 s long, the spout swings up to 45 units.
        private const float JoltMinGap = 3.5f;
        private const float JoltMaxGap = 6.5f;
        private const float JoltSeconds = 0.7f;
        private const float JoltAmplitude = 45f;

        private const float SneezeShakeSeconds = 0.6f;
        private const float BlobSeconds = 2.2f;
        private const int SneezeBlobs = 16;
        private const float CuckooSeconds = 1.6f;

        private static readonly Color Good = MinigameFrame.Amber;
        private static readonly Color Bad = MinigameFrame.Coral;
        private static readonly Color OilColor = new Color(0.98f, 0.72f, 0.15f);
        private static readonly Color HoleRim = new Color(0.45f, 0.36f, 0.22f);
        private static readonly Color Glass = new Color(0.85f, 0.92f, 1f, 0.28f);

        private readonly Component _owner;
        private readonly Action<ClockSound> _play;
        private readonly Action<string, bool> _stamp;
        private readonly ClockMinigameArt _art;
        private Vector2 _caseHome;
        private Vector2 _cuckooHome;
        private readonly RectTransform _root;
        private readonly RectTransform _can;
        private readonly RectTransform _target;
        private readonly Image _targetImage;
        private readonly List<GameObject> _built = new List<GameObject>();
        private readonly List<Blob> _blobs = new List<Blob>();

        private OilPuzzle _puzzle;
        private RectTransform _case;
        private RectTransform _plate;
        private RectTransform _cuckoo;
        private RectTransform[] _wheels;
        private RectTransform[] _bushings;
        private Image[] _rings;
        private RectTransform[] _fills;
        private Image[] _fillImages;
        private Image[] _tubeFrames;
        private float[] _shownLevel;
        private int _hovered = -1;
        private float _squeak;
        private float _nextJolt;
        private float _jolt;
        private float _sneezeShake;
        private float _cuckooTime = -1f;

        private struct Blob
        {
            public Image Image;
            public Vector2 Velocity;
            public float Flight; // seconds still moving; then it sticks and fades
            public float Life;
            public float FadeFrom; // seconds of life where fading starts
        }

        public ClockOilStage(Component owner, RectTransform parent, Action<ClockSound> play, Action<string, bool> stamp, ClockMinigameArt art)
        {
            _owner = owner;
            _play = play;
            _stamp = stamp;
            _art = art ?? new ClockMinigameArt();
            _root = NewRect("OilStage", parent);
            Stretch(_root);
            _root.localScale = Vector3.one * (_art.Back != null ? PictureScale : 1f);

            // Where the drops land: a ring the size of the catch area.
            _target = Place(NewRect("Target", _root), Vector2.zero, Vector2.one * 64f);
            _targetImage = AddImage(_target, new Color(1f, 1f, 1f, 0.6f), Ring());

            _can = BuildCan(_root);
            _root.gameObject.SetActive(false);
        }

        public bool Completed => _puzzle != null && _puzzle.IsSolved;

        /// <summary>Centre of the movement plate in this stage's units.</summary>
        private Vector2 PlateCentre => _art.Back != null ? PicturePlateCentre : RoundPlateCentre;

        public void Show(OilPuzzle puzzle)
        {
            _puzzle = puzzle ?? throw new ArgumentNullException(nameof(puzzle));
            Rebuild();
            _can.gameObject.SetActive(false);
            _target.gameObject.SetActive(false);
            _nextJolt = UnityEngine.Random.Range(JoltMinGap, JoltMaxGap);
            _jolt = 0f;
            _sneezeShake = 0f;
            _cuckooTime = -1f;
            _hovered = -1;
            Refresh(0f);
            _root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            _root.gameObject.SetActive(false);
            ClearBlobs();
        }

        public void Update(Mouse mouse, float deltaTime, bool inputEnabled)
        {
            if (_puzzle == null)
            {
                return;
            }

            Vector2 joltOffset = UpdateJolt(deltaTime, inputEnabled && !_puzzle.IsSolved);
            bool inside = false;
            Vector2 pointer = Vector2.zero;
            if (inputEnabled && !_puzzle.IsSolved && mouse != null && PointerLocal(_owner, _plate, mouse, out pointer))
            {
                inside = pointer.magnitude <= OilPuzzle.PlateRadius + 40f;
            }

            _can.gameObject.SetActive(inside);
            _target.gameObject.SetActive(inside);
            bool pouring = inside && mouse.leftButton.isPressed;
            Vector2 spout = pointer + joltOffset;
            _hovered = inside ? _puzzle.HoleUnder(spout) : -1;
            if (inside)
            {
                _target.anchoredPosition = PlateCentre + spout;
                _targetImage.color = _hovered >= 0 ? Good : new Color(MinigameFrame.Cream.r, MinigameFrame.Cream.g, MinigameFrame.Cream.b, 0.6f);
                _can.anchoredPosition = PlateCentre + spout + new Vector2(0f, DropHeight);
                _can.localEulerAngles = new Vector3(0f, 0f, pouring ? 12f : 0f);
            }

            OilTickEvents events = inputEnabled ? _puzzle.Tick(deltaTime, pouring, spout) : default;
            if (events.DropFell)
            {
                FallingDrop(spout, events.DropLandedOn >= 0);
                _play(events.DropLandedOn >= 0 ? ClockSound.Drip : ClockSound.Splat);
            }

            if (events.Spilled >= 0)
            {
                Sneeze(_puzzle.PositionOf(events.Spilled));
            }

            if (events.JustSolved)
            {
                _cuckooTime = 0f;
                _play(ClockSound.Cuckoo);
                _stamp("CÚC CU!", true);
            }
            else if (events.Done >= 0)
            {
                _play(ClockSound.SyncChime);
                _stamp("NGON!", true);
            }

            if (inputEnabled && !_puzzle.IsSolved)
            {
                _squeak -= deltaTime;
                if (_squeak <= 0f)
                {
                    _squeak = SqueakSeconds;
                    _play(ClockSound.Squeak);
                }
            }

            Refresh(deltaTime);
        }

        /// <summary>The spout offset of a train jolt now (zero between jolts); also counts down to the next one.</summary>
        private Vector2 UpdateJolt(float deltaTime, bool active)
        {
            if (!active)
            {
                _jolt = 0f;
                return Vector2.zero;
            }

            if (_jolt > 0f)
            {
                _jolt = Mathf.Max(0f, _jolt - deltaTime);
            }
            else
            {
                _nextJolt -= deltaTime;
                if (_nextJolt <= 0f)
                {
                    _jolt = JoltSeconds;
                    _nextJolt = UnityEngine.Random.Range(JoltMinGap, JoltMaxGap);
                    _play(ClockSound.Thud);
                    _stamp("RẦM!", false);
                }
            }

            if (_jolt <= 0f)
            {
                return Vector2.zero;
            }

            float strength = JoltAmplitude * (_jolt / JoltSeconds);
            float t = JoltSeconds - _jolt;
            return new Vector2(Mathf.Sin(t * 55f), Mathf.Cos(t * 43f) * 0.6f) * strength;
        }

        private void Sneeze(Vector2 hole)
        {
            _play(ClockSound.Sneeze);
            _stamp("HẮT XÌ!", false);
            _sneezeShake = SneezeShakeSeconds;
            Vector2 from = PlateCentre + hole;
            for (int i = 0; i < SneezeBlobs; i++)
            {
                float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float speed = UnityEngine.Random.Range(500f, 1300f);
                float size = UnityEngine.Random.Range(16f, 46f);
                Image image = AddImage(Place(NewRect("SneezeOil", _root), from, Vector2.one * size), OilColor, Circle());
                _blobs.Add(new Blob
                {
                    Image = image,
                    Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                    Flight = UnityEngine.Random.Range(0.25f, 0.45f),
                    Life = BlobSeconds,
                    FadeFrom = 0.6f,
                });
            }

            KeepCanOnTop();
        }

        /// <summary>A drop falls from the spout tip to where it lands and fades there (oil-coloured into a hole, grey onto the plate).</summary>
        private void FallingDrop(Vector2 at, bool landed)
        {
            Vector2 from = PlateCentre + at + new Vector2(0f, DropHeight);
            Image drop = AddImage(Place(NewRect("Drop", _root), from, new Vector2(12f, 16f)), landed ? OilColor : new Color(0.6f, 0.55f, 0.45f), Circle());
            _blobs.Add(new Blob
            {
                Image = drop,
                Velocity = new Vector2(0f, -DropHeight / DropFallSeconds),
                Flight = DropFallSeconds,
                Life = DropFallSeconds + 0.3f,
                FadeFrom = 0.3f,
            });
            KeepCanOnTop();
        }

        private void KeepCanOnTop()
        {
            _target.SetAsLastSibling();
            _can.SetAsLastSibling();
        }

        private void Refresh(float deltaTime)
        {
            // The case rattles during a jolt and shakes hard on a sneeze.
            float shake = (_jolt > 0f ? 6f * _jolt / JoltSeconds : 0f) + (_sneezeShake > 0f ? 14f * _sneezeShake / SneezeShakeSeconds : 0f);
            _sneezeShake = Mathf.Max(0f, _sneezeShake - deltaTime);
            float time = _puzzle.Time;
            _case.anchoredPosition = _caseHome
                + (shake > 0f ? new Vector2(Mathf.Sin(time * 61f), Mathf.Cos(time * 47f)) * shake : Vector2.zero);

            for (int i = 0; i < _puzzle.PointCount; i++)
            {
                OilPoint point = _puzzle.Point(i);
                if (_wheels[i] != null)
                {
                    float extra = _puzzle.IsSolved ? 3f : 1f;
                    _wheels[i].localEulerAngles = new Vector3(0f, 0f, point.OrbitDegreesPerSecond * time * extra);
                }

                // Holes sit on the plate above every wheel and follow their wheel by position (the tube stays upright).
                _bushings[i].anchoredPosition = _puzzle.IsSolved ? point.PositionAt(time * 3f) : _puzzle.PositionOf(i);

                bool done = _puzzle.IsDone(i);
                bool wiping = _puzzle.IsWiping(i);
                bool hovered = i == _hovered;
                _rings[i].color = done ? Good : wiping ? Bad : hovered ? Color.white : HoleRim;
                float pulse = hovered ? 1.15f + 0.08f * Mathf.Sin(time * 14f) : 1f;
                _rings[i].rectTransform.localScale = Vector3.one * pulse;

                // The oil column eases towards the level (capacity = band max + 1; the last unit is the red "spilled" cap).
                float capacity = point.BandMax + 1f;
                _shownLevel[i] = Mathf.MoveTowards(_shownLevel[i], _puzzle.Level(i), deltaTime * 12f);
                if (deltaTime <= 0f)
                {
                    _shownLevel[i] = _puzzle.Level(i);
                }

                float height = Mathf.Clamp01(_shownLevel[i] / capacity) * TubeHeight;
                _fills[i].sizeDelta = new Vector2(TubeWidth - 8f, height);
                bool inBand = _puzzle.Level(i) >= point.BandMin && _puzzle.Level(i) <= point.BandMax;
                _fillImages[i].color = wiping ? Bad : done || inBand ? Good : OilColor;
                _tubeFrames[i].color = done ? Good : hovered ? Color.white : new Color(0.15f, 0.12f, 0.1f);
            }

            UpdateBlobs(deltaTime);
            UpdateCuckoo(deltaTime);
        }

        private void UpdateBlobs(float deltaTime)
        {
            for (int i = _blobs.Count - 1; i >= 0; i--)
            {
                Blob blob = _blobs[i];
                blob.Life -= deltaTime;
                if (blob.Life <= 0f || blob.Image == null)
                {
                    if (blob.Image != null)
                    {
                        UnityEngine.Object.Destroy(blob.Image.gameObject);
                    }

                    _blobs.RemoveAt(i);
                    continue;
                }

                if (blob.Flight > 0f)
                {
                    blob.Flight -= deltaTime;
                    blob.Image.rectTransform.anchoredPosition += blob.Velocity * deltaTime;
                    if (blob.FadeFrom >= 0.5f)
                    {
                        blob.Velocity *= 0.9f; // sneeze oil slows down
                    }
                }

                Color color = blob.Image.color;
                color.a = Mathf.Clamp01(blob.Life / blob.FadeFrom) * 0.95f;
                blob.Image.color = color;
                _blobs[i] = blob;
            }
        }

        private void ClearBlobs()
        {
            foreach (Blob blob in _blobs)
            {
                if (blob.Image != null)
                {
                    UnityEngine.Object.Destroy(blob.Image.gameObject);
                }
            }

            _blobs.Clear();
        }

        /// <summary>The bird slides out of its door at the top of the case and bobs while it calls.</summary>
        private void UpdateCuckoo(float deltaTime)
        {
            if (_cuckooTime < 0f)
            {
                _cuckoo.localScale = Vector3.zero;
                return;
            }

            _cuckooTime += deltaTime;
            float pop = Mathf.Clamp01(_cuckooTime / 0.2f);
            float bob = _cuckooTime < CuckooSeconds ? Mathf.Abs(Mathf.Sin(_cuckooTime * Mathf.PI / 0.3f)) * 10f : 0f;
            _cuckoo.localScale = Vector3.one * pop;
            _cuckoo.anchoredPosition = _cuckooHome + new Vector2(0f, bob);
        }

        // ---------- Construction ----------

        /// <summary>A red oil can; the rect's origin is the spout tip, the body sits up and to the right of it.</summary>
        private static RectTransform BuildCan(RectTransform parent)
        {
            RectTransform can = Place(NewRect("OilCan", parent), Vector2.zero, new Vector2(10f, 10f));
            Color red = MinigameFrame.Coral; // kit coral instead of the greybox red (UI pass 2026-12-13)
            var redDark = new Color(0.68f, 0.33f, 0.3f);

            RectTransform spout = NewRect("Spout", can);
            spout.anchorMin = spout.anchorMax = new Vector2(0.5f, 0.5f);
            spout.pivot = new Vector2(0f, 0.5f);
            spout.sizeDelta = new Vector2(92f, 9f);
            spout.anchoredPosition = Vector2.zero;
            spout.localEulerAngles = new Vector3(0f, 0f, 38f);
            AddImage(spout, Brass);
            AddImage(Place(NewRect("Tip", can), Vector2.zero, new Vector2(13f, 13f)), BrassDark, Circle());

            RectTransform handle = Place(NewRect("Handle", can), new Vector2(150f, 78f), new Vector2(70f, 70f));
            AddImage(handle, redDark, Ring());
            AddImage(Place(NewRect("Body", can), new Vector2(108f, 64f), new Vector2(96f, 84f)), red, Circle());
            AddImage(Place(NewRect("Base", can), new Vector2(108f, 34f), new Vector2(92f, 22f)), redDark);
            AddImage(Place(NewRect("Shine", can), new Vector2(88f, 84f), new Vector2(24f, 16f)), new Color(1f, 1f, 1f, 0.45f), Circle());
            AddImage(Place(NewRect("Neck", can), new Vector2(108f, 108f), new Vector2(30f, 18f)), Brass);
            AddImage(Place(NewRect("Cap", can), new Vector2(108f, 120f), new Vector2(40f, 12f)), BrassDark);
            return can;
        }

        private void Rebuild()
        {
            foreach (GameObject go in _built)
            {
                if (go != null)
                {
                    UnityEngine.Object.Destroy(go);
                }
            }

            _built.Clear();
            ClearBlobs();

            if (_art.Back != null)
            {
                // Anh Hưng's clock from the back, its opening = the plate; the bird pops up over the top of the arch.
                float pxScale = OilPuzzle.PlateRadius / ClockArtGeometry.OpeningRadius;
                _case = AddClockPicture(_root, "Case", _art.Back, PlateCentre, OilPuzzle.PlateRadius, ClockArtGeometry.OpeningOffset,
                    ClockArtGeometry.OpeningRadius);
                _plate = Place(NewRect("Plate", _case), ClockArtGeometry.OpeningOffset * pxScale, Vector2.one * OilPuzzle.PlateRadius * 2f);
                _cuckooHome = new Vector2(0f, ClockArtGeometry.ArchTop * pxScale - 8f);
                _cuckoo = AddCuckoo(_case, _cuckooHome);
            }
            else
            {
                _case = AddClockCase(_root, "Case", PlateCentre, OilPuzzle.PlateRadius, BrassDark, out _plate);
                // Plate decoration: an engraved ring and four screws.
                AddImage(Place(NewRect("Engraving", _plate), Vector2.zero, Vector2.one * (OilPuzzle.PlateRadius - 22f) * 2f),
                    new Color(0.68f, 0.53f, 0.27f, 0.6f), Ring());
                for (int s = 0; s < 4; s++)
                {
                    float a = (45f + 90f * s) * Mathf.Deg2Rad;
                    AddScrew(_plate, "PlateScrew" + s, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (OilPuzzle.PlateRadius - 30f), 22f)
                        .localEulerAngles = new Vector3(0f, 0f, 30f * s);
                }

                // The cuckoo's door on top of the case; the bird sits behind it until the end.
                RectTransform wood = (RectTransform)_plate.parent;
                AddImage(Place(NewRect("Door", wood), new Vector2(0f, OilPuzzle.PlateRadius + 36f), new Vector2(64f, 40f)), WoodDark);
                _cuckooHome = new Vector2(0f, OilPuzzle.PlateRadius + 44f);
                _cuckoo = AddCuckoo(wood, _cuckooHome);
            }

            _caseHome = _case.anchoredPosition;
            _built.Add(_case.gameObject);
            _cuckoo.localScale = Vector3.zero;

            int count = _puzzle.PointCount;
            _wheels = new RectTransform[count];
            _bushings = new RectTransform[count];
            _rings = new Image[count];
            _fills = new RectTransform[count];
            _fillImages = new Image[count];
            _tubeFrames = new Image[count];
            _shownLevel = new float[count];
            var wheelColors = new[] { Color.white, new Color(1f, 0.9f, 0.82f) };
            int wheelIndex = 0;
            for (int i = 0; i < count; i++)
            {
                OilPoint point = _puzzle.Point(i);
                if (point.Moves)
                {
                    float wheelRadius = point.OrbitRadius + OilPuzzle.WheelRim;
                    RectTransform wheel = Place(NewRect("Wheel" + i, _plate), point.Centre, Vector2.one * wheelRadius * 2f / 0.92f);
                    Color color = wheelColors[wheelIndex++ % 2];
                    AddImage(wheel, color, BrassGear()); // brass wheel with spokes (the plate shows through them)
                    AddImage(Place(NewRect("Arbor", wheel), Vector2.zero, new Vector2(20f, 20f)), Steel, Knob());
                    _wheels[i] = wheel;
                }
            }

            for (int i = 0; i < count; i++)
            {
                OilPoint point = _puzzle.Point(i);
                RectTransform bushing = Place(NewRect("Hole" + i, _plate), _puzzle.PositionOf(i), new Vector2(48f, 48f));
                _bushings[i] = bushing;
                _rings[i] = AddImage(Place(NewRect("Rim", bushing), Vector2.zero, new Vector2(48f, 48f)), HoleRim, Circle());
                AddImage(Place(NewRect("Jewel", _rings[i].rectTransform), Vector2.zero, new Vector2(30f, 30f)), new Color(0.75f, 0.15f, 0.25f), Circle());
                AddImage(Place(NewRect("Pit", _rings[i].rectTransform), Vector2.zero, new Vector2(14f, 14f)), new Color(0.08f, 0.05f, 0.05f), Circle());
                BuildTube(i, bushing, point);
            }

            KeepCanOnTop();
        }

        /// <summary>The glass tube beside a hole: green zone = enough, red cap = spilled; the oil column rises from the bottom.</summary>
        private void BuildTube(int index, RectTransform bushing, OilPoint point)
        {
            float capacity = point.BandMax + 1f;
            RectTransform tube = Place(NewRect("Tube", bushing), TubeOffset, new Vector2(TubeWidth + 6f, TubeHeight + 6f));
            _tubeFrames[index] = AddImage(tube, new Color(0.15f, 0.12f, 0.1f));
            AddImage(Place(NewRect("Glass", tube), Vector2.zero, new Vector2(TubeWidth, TubeHeight)), new Color(0.1f, 0.1f, 0.12f));
            AddImage(Place(NewRect("GlassTint", tube), Vector2.zero, new Vector2(TubeWidth, TubeHeight)), Glass);

            float bottom = -TubeHeight / 2f;
            float bandLow = (point.BandMin - 0.5f) / capacity * TubeHeight;
            float bandHigh = (point.BandMax + 0.5f) / capacity * TubeHeight;
            AddImage(Place(NewRect("EnoughZone", tube), new Vector2(0f, bottom + (bandLow + bandHigh) / 2f), new Vector2(TubeWidth, bandHigh - bandLow)),
                new Color(Good.r, Good.g, Good.b, 0.4f));
            AddImage(Place(NewRect("SpillCap", tube), new Vector2(0f, bottom + (bandHigh + TubeHeight) / 2f), new Vector2(TubeWidth, TubeHeight - bandHigh)),
                new Color(Bad.r, Bad.g, Bad.b, 0.5f));

            RectTransform fill = NewRect("Oil", tube);
            fill.anchorMin = fill.anchorMax = new Vector2(0.5f, 0.5f);
            fill.pivot = new Vector2(0.5f, 0f);
            fill.anchoredPosition = new Vector2(0f, bottom);
            fill.sizeDelta = new Vector2(TubeWidth - 8f, 0f);
            _fills[index] = fill;
            _fillImages[index] = AddImage(fill, OilColor);

            // Edge lines of the green zone so the target reads even with oil over it.
            AddImage(Place(NewRect("LineLow", tube), new Vector2(0f, bottom + bandLow), new Vector2(TubeWidth + 10f, 3f)), Good);
            AddImage(Place(NewRect("LineHigh", tube), new Vector2(0f, bottom + bandHigh), new Vector2(TubeWidth + 10f, 3f)), Bad);
            AddImage(Place(NewRect("Shine", tube), new Vector2(-TubeWidth / 2f + 5f, 0f), new Vector2(3f, TubeHeight - 10f)), new Color(1f, 1f, 1f, 0.35f));
        }
    }
}
