using CongQuaExpress.Core;
using CongQuaExpress.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Test-scene stand-in for a clickable world object (P1-21 / P1-22 leakage check; not P1-19 picking). Counts left clicks that
    /// reach it, and clicks that were stopped by UI (<see cref="UiPointerGuard"/>) or by the input lock.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class WorldClickProbe : MonoBehaviour
    {
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private Camera _camera;

        private Collider2D _collider;

        public int WorldClicks { get; private set; }

        public int BlockedByUi { get; private set; }

        public int BlockedByLock { get; private set; }

        /// <summary>Evaluates one click at a screen position, exactly as a real click would be (also used by tools).</summary>
        public void HandleClick(Vector2 screenPosition)
        {
            if (UiPointerGuard.IsOverUi(screenPosition))
            {
                BlockedByUi++;
                return;
            }

            if (_gameStateHost != null && _gameStateHost.InputLock.IsLocked)
            {
                BlockedByLock++;
                return;
            }

            Vector2 world = _camera.ScreenToWorldPoint(screenPosition);
            if (_collider.OverlapPoint(world))
            {
                WorldClicks++;
            }
        }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                HandleClick(mouse.position.ReadValue());
            }
        }
    }
}
