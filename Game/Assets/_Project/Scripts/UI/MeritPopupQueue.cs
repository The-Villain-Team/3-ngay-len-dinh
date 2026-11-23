using System.Collections.Generic;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// HUD Merit feedback (DL-504, PROPOSED, temporary HUD before P1-42), plain C#. Turns each new daily Merit total into a
    /// "+N" / "-N" popup that lives for a fixed time; the view only draws <see cref="Active"/>.
    /// </summary>
    public sealed class MeritPopupQueue
    {
        private readonly float _lifetime;
        private readonly int _maxActive;
        private readonly List<MeritPopup> _active = new List<MeritPopup>();

        public MeritPopupQueue(float lifetimeSeconds, int maxActive = 4)
        {
            _lifetime = lifetimeSeconds > 0f ? lifetimeSeconds : 1f;
            _maxActive = maxActive > 0 ? maxActive : 1;
        }

        public int Total { get; private set; }

        public IReadOnlyList<MeritPopup> Active => _active;

        /// <summary>Sets the starting total without a popup.</summary>
        public void Reset(int total)
        {
            Total = total;
            _active.Clear();
        }

        /// <summary>Records a new total; a non-zero change adds a popup (the oldest is dropped beyond the limit).</summary>
        public void OnTotalChanged(int total)
        {
            int delta = total - Total;
            Total = total;
            if (delta == 0)
            {
                return;
            }

            if (_active.Count >= _maxActive)
            {
                _active.RemoveAt(0);
            }

            _active.Add(new MeritPopup(delta));
        }

        /// <summary>Ages the popups and removes expired ones. Returns true if anything changed.</summary>
        public bool Tick(float deltaTime)
        {
            if (_active.Count == 0 || deltaTime <= 0f)
            {
                return false;
            }

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].Age += deltaTime;
                if (_active[i].Age >= _lifetime)
                {
                    _active.RemoveAt(i);
                }
            }

            return true;
        }

        /// <summary>0 … 1 progress of a popup through its lifetime.</summary>
        public float Progress(MeritPopup popup) => popup.Age / _lifetime;

        public static string Format(int delta) => (delta > 0 ? "+" : "-") + System.Math.Abs(delta) + " Công đức";
    }

    public sealed class MeritPopup
    {
        public MeritPopup(int delta)
        {
            Delta = delta;
        }

        public int Delta { get; }

        public float Age { get; internal set; }
    }
}
