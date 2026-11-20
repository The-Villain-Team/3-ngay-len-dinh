using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Pointer picking and hover (P1-19). Each frame: finds the <see cref="IInteractable"/> colliders under the mouse on layers
    /// <c>NPC</c> and <c>Interactable</c> (DL-418), chooses one with <see cref="PickRules"/>, shows hover on it if it is
    /// interactable, and on a left press passes exactly that target to the router (P1-20). It never checks range, never
    /// opens dialogue and never shows Too Far (P1-19 boundary). No E key.
    /// <list type="bullet">
    /// <item>A pointer over UI picks nothing (SHARED_INTERFACES v1.3 §11 rule; checked with <see cref="UiPointerGuard"/>).</item>
    /// <item>While gameplay input is locked there is no hover. A click while locked is passed on, so the router rejects it
    /// (<c>RejectedInputLocked</c>); a click in the first frame after a lock ended is dropped, so the click that closes a dialogue
    /// cannot also click the NPC behind it.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PointerPicker : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private InteractionRouterHost _router;
        [SerializeField] private InputActionReference _point;
        [SerializeField] private InputActionReference _click;

        private readonly List<Collider2D> _colliders = new List<Collider2D>();
        private readonly List<IInteractable> _candidates = new List<IInteractable>();
        private HoverHighlight _shownHighlight;
        private bool _lockedLastFrame;
        private int _mask;

        /// <summary>The target under the pointer this frame (after priority), or null.</summary>
        public IInteractable CurrentTarget { get; private set; }

        /// <summary>The target that shows hover this frame, or null (debug view).</summary>
        public IInteractable HoveredTarget { get; private set; }

        public bool PointerOverUi { get; private set; }

        /// <summary>Resolves the target at a screen position, exactly as a real pointer would (also used by tools).</summary>
        public IInteractable Pick(Vector2 screenPosition)
        {
            Vector2 world = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -_camera.transform.position.z));
            _colliders.Clear();
            _candidates.Clear();
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(_mask);
            Physics2D.OverlapPoint(world, filter, _colliders);
            foreach (Collider2D found in _colliders)
            {
                IInteractable interactable = found.GetComponentInParent<IInteractable>();
                if (interactable != null && !_candidates.Contains(interactable))
                {
                    _candidates.Add(interactable);
                }
            }

            return PickRules.Select(_candidates, world);
        }

        /// <summary>Handles one left press at a screen position (the real input path; also used by tools).</summary>
        public InteractionResult? Click(Vector2 screenPosition)
        {
            if (UiPointerGuard.IsOverUi(screenPosition))
            {
                return null;
            }

            bool locked = _gameStateHost.InputLock.IsLocked;
            if (!locked && _lockedLastFrame)
            {
                return null;
            }

            IInteractable target = Pick(screenPosition);
            if (target == null)
            {
                return null;
            }

            return _router.Router.TryInteract(target);
        }

        private void Awake()
        {
            _mask = LayerMask.GetMask("NPC", "Interactable");
            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void OnEnable()
        {
            Enable(_point);
            Enable(_click);
        }

        private void OnDisable()
        {
            ShowHover(null);
        }

        private void Update()
        {
            if (_point == null || _gameStateHost == null || _router == null)
            {
                return;
            }

            Vector2 screen = _point.action.ReadValue<Vector2>();
            PointerOverUi = UiPointerGuard.IsOverUi(screen);
            bool locked = _gameStateHost.InputLock.IsLocked;

            CurrentTarget = PointerOverUi ? null : Pick(screen);
            HoveredTarget = !locked && CurrentTarget != null && CurrentTarget.IsInteractable ? CurrentTarget : null;
            ShowHover(HoveredTarget);

            if (_click != null && _click.action.WasPressedThisFrame())
            {
                Click(screen);
            }
        }

        private void LateUpdate()
        {
            _lockedLastFrame = _gameStateHost != null && _gameStateHost.InputLock.IsLocked;
        }

        private void ShowHover(IInteractable target)
        {
            HoverHighlight highlight = target is Component component ? component.GetComponentInChildren<HoverHighlight>() : null;
            if (highlight == _shownHighlight)
            {
                return;
            }

            if (_shownHighlight != null)
            {
                _shownHighlight.SetShown(false);
            }

            _shownHighlight = highlight;
            if (_shownHighlight != null)
            {
                _shownHighlight.SetShown(true);
            }
        }

        private static void Enable(InputActionReference reference)
        {
            if (reference != null && reference.action != null)
            {
                reference.action.Enable();
            }
        }
    }
}
