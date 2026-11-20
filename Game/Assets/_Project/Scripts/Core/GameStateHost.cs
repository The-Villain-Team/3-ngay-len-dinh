using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Scene entry point for the P1-07 module: creates one <see cref="Core.InputLock"/> and one <see cref="Core.GameState"/>
    /// and exposes them to components that reference this host in the Inspector (DL-302). No singleton, no static state.
    /// Once per frame it runs the leak safety net (requests whose owner was destroyed are released with a warning).
    /// Rule (DL-439, added with the first scene that composes gameplay systems): exactly one GameStateHost per scene; a second
    /// one logs an error in <c>Awake</c>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameStateHost : MonoBehaviour
    {
        private InputLock _inputLock;
        private GameState _gameState;

        public IGameState GameState
        {
            get
            {
                EnsureCreated();
                return _gameState;
            }
        }

        public IInputLock InputLock
        {
            get
            {
                EnsureCreated();
                return _inputLock;
            }
        }

        private void Awake()
        {
            int count = 0;
            foreach (GameStateHost host in FindObjectsByType<GameStateHost>(FindObjectsInactive.Include))
            {
                if (host.gameObject.scene == gameObject.scene)
                {
                    count++;
                }
            }

            if (count > 1)
            {
                Debug.LogError($"[GameStateHost] {count} GameStateHost components in scene '{gameObject.scene.name}'. Exactly one is allowed (DL-439).", this);
            }

            EnsureCreated();
        }

        private void LateUpdate()
        {
            if (_gameState == null)
            {
                return;
            }

            // Modes first: exiting a mode also releases the lock it holds.
            _gameState.ExitModesOfDestroyedOwners();
            _inputLock.ReleaseLocksOfDestroyedOwners();
        }

        // Lazy, so that a component whose Awake runs before this one still gets the instances.
        private void EnsureCreated()
        {
            if (_gameState != null)
            {
                return;
            }

            _inputLock = new InputLock();
            _gameState = new GameState(_inputLock);
        }
    }
}
