using System.Collections.Generic;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// HUD Merit feedback (DL-504, PROPOSED, temporary HUD before P1-42), plain C#. Turns each new daily Merit total into a
    /// "+N" / "-N" popup that lives for a fixed time; the view only draws <see cref="Active"/>. Changes of the same sign that come
    /// within the merge window of the newest popup add up into it and restart it (one "+5" instead of "+2" and "+3" on top of each other).
    /// </summary>
    public sealed class MeritPopupQueue
    {
        private readonly float _lifetime;
        private readonly int _maxActive;
        private readonly float _mergeSeconds;
        private readonly List<MeritPopup> _active = new List<MeritPopup>();

        public MeritPopupQueue(float lifetimeSeconds, int maxActive = 4, float mergeSeconds = 0f)
        {
            _lifetime = lifetimeSeconds > 0f ? lifetimeSeconds : 1f;
            _maxActive = maxActive > 0 ? maxActive : 1;
            _mergeSeconds = mergeSeconds > 0f ? mergeSeconds : 0f;
        }

        public int Total { get; private set; }

        public float Lifetime => _lifetime;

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
            Show(delta);
        }

        /// <summary>Adds a popup of <paramref name="delta"/> without changing <see cref="Total"/> (dev preview).</summary>
        public void Show(int delta)
        {
            if (delta == 0)
            {
                return;
            }

            if (_active.Count > 0)
            {
                MeritPopup newest = _active[_active.Count - 1];
                if (newest.Age < _mergeSeconds && (newest.Delta > 0) == (delta > 0))
                {
                    newest.Delta += delta;
                    newest.Age = 0f;
                    return;
                }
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

        public static string Format(int delta) => FormatNumber(delta) + " Công đức";

        /// <summary>The signed number alone ("+3", "-2").</summary>
        public static string FormatNumber(int delta) => (delta > 0 ? "+" : "-") + System.Math.Abs(delta);
    }

    public sealed class MeritPopup
    {
        public MeritPopup(int delta)
        {
            Delta = delta;
        }

        public int Delta { get; internal set; }

        public float Age { get; internal set; }
    }
}
