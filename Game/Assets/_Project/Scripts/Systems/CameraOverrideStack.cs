using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Camera override stack (P1-17), implementing <see cref="ICameraOverride"/>. Plain C#. Same rules as game-mode handles:
    /// the newest active override wins; disposing a handle removes that override only (any order, idempotent); when the stack
    /// is empty the camera returns to following the player (P1-16). The camera never decides when Focus View or an Ending
    /// happens: the requesting system pushes and disposes.
    /// </summary>
    public sealed class CameraOverrideStack : ICameraOverride
    {
        private readonly List<Entry> _entries = new List<Entry>();
        private int _nextId = 1;

        /// <summary>Raised when the active view changes (push, or pop of the top entry).</summary>
        public event Action Changed;

        public int Count => _entries.Count;

        public bool HasOverride => _entries.Count > 0;

        /// <summary>The view to show; only meaningful when <see cref="HasOverride"/>.</summary>
        public CameraView Current => _entries.Count > 0 ? _entries[_entries.Count - 1].View : default;

        public IDisposable Push(CameraView view, object owner) => Push(view, null, owner);

        public IDisposable Track(Func<CameraView> view, object owner) =>
            Push(default, view ?? throw new ArgumentNullException(nameof(view)), owner);

        private IDisposable Push(CameraView view, Func<CameraView> trackedView, object owner)
        {
            if (owner == null || OwnerUtility.IsDestroyed(owner))
            {
                throw new ArgumentNullException(nameof(owner), "A camera override needs an owner that disposes it.");
            }

            var entry = new Entry(this, _nextId++, view, trackedView, owner);
            _entries.Add(entry);
            Changed?.Invoke();
            return entry;
        }

        /// <summary>Pops every override owned by <paramref name="owner"/> (owner cleanup in OnDisable). Returns the number removed.</summary>
        public int PopAllOwnedBy(object owner)
        {
            int removed = _entries.RemoveAll(entry => ReferenceEquals(entry.Owner, owner));
            if (removed > 0)
            {
                Changed?.Invoke();
            }

            return removed;
        }

        /// <summary>One line per active override, oldest first (debug view).</summary>
        public string Describe()
        {
            var lines = new List<string>();
            foreach (Entry entry in _entries)
            {
                lines.Add($"#{entry.Id} {entry.View} owner={entry.Owner}");
            }

            return string.Join("\n", lines);
        }

        private void Remove(Entry entry)
        {
            int index = _entries.IndexOf(entry);
            if (index < 0)
            {
                return;
            }

            bool wasTop = index == _entries.Count - 1;
            _entries.RemoveAt(index);
            if (wasTop)
            {
                Changed?.Invoke();
            }
        }

        private sealed class Entry : IDisposable
        {
            private CameraOverrideStack _stack;
            private readonly CameraView _view;
            private readonly Func<CameraView> _trackedView;

            public Entry(CameraOverrideStack stack, int id, CameraView view, Func<CameraView> trackedView, object owner)
            {
                _stack = stack;
                Id = id;
                _view = view;
                _trackedView = trackedView;
                Owner = owner;
            }

            public int Id { get; }

            public CameraView View => _trackedView?.Invoke() ?? _view;

            public object Owner { get; }

            public void Dispose()
            {
                CameraOverrideStack stack = _stack;
                _stack = null;
                stack?.Remove(this);
            }
        }
    }
}
