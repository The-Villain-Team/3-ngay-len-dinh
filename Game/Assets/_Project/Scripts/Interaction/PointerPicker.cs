using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Player;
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
    /// <para>The mouse is for interaction (DL-566: walking is A/D, W / S stand and sit), decided at the press with <see cref="PointerGesture"/>:</para>
    /// <list type="bullet">
    /// <item>Press on an NPC or prop: interaction at once (as before).</item>
    /// <item>Click on the seated player: stand up at once (DL-565).</item>
    /// <item>Click on a seat while standing: the player's sit request (prompt "sit here?", then walk there and sit, DL-565).</item>
    /// <item>Empty space, the standing player's own body, and seats while seated do nothing.</item>
    /// </list>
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
            Vector2 world = ToWorld(screenPosition);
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

        /// <summary>
        /// Handles one left press at a screen position as an immediate click (also used by tools): the target goes straight to the
        /// router, seats included. The real input path is <see cref="Press"/>.
        /// </summary>
        public InteractionResult? Click(Vector2 screenPosition)
        {
            if (!AcceptsPress(screenPosition))
            {
                return null;
            }

            IInteractable target = Pick(screenPosition);
            return target != null ? _router.Router.TryInteract(target) : (InteractionResult?)null;
        }

        /// <summary>A real left press: interacts, stands up or asks to sit (DL-565 / DL-566). Returns what it did.</summary>
        public PointerPressKind Press(Vector2 screenPosition)
        {
            if (!AcceptsPress(screenPosition))
            {
                return PointerPressKind.None;
            }

            IInteractable target = Pick(screenPosition);
            if (_gameStateHost.InputLock.IsLocked)
            {
                if (target != null)
                {
                    _router.Router.TryInteract(target); // rejected as RejectedInputLocked, as before
                }

                return PointerPressKind.None;
            }

            bool hitSeat = target != null && target.Kind == InteractableKind.Seat;
            if (target != null && !hitSeat)
            {
                _router.Router.TryInteract(target);
                return PointerPressKind.None;
            }

            PlayerController player = _router.Player;
            if (player == null)
            {
                return PointerPressKind.None;
            }

            Vector2 world = ToWorld(screenPosition);
            bool onPlayer = player.TryGetComponent(out Collider2D body) && body.OverlapPoint(world);
            bool seated = player.CurrentSeat.HasValue || player.Pose == PlayerPose.Sitting || player.Pose == PlayerPose.StandingUp;
            PointerPressKind kind = PointerGesture.Classify(false, hitSeat, onPlayer, seated);
            switch (kind)
            {
                case PointerPressKind.Stand:
                    player.RequestStandUp(); // one click stands up (DL-565)
                    break;

                case PointerPressKind.Seat:
                    if (target.IsInteractable)
                    {
                        player.RequestSitFromPointer(target.Seat); // prompt, then walk there and sit (DL-565)
                    }

                    break;
            }

            return kind;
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
                Press(screen);
            }

        }

        private void LateUpdate()
        {
            _lockedLastFrame = _gameStateHost != null && _gameStateHost.InputLock.IsLocked;
        }

        private bool AcceptsPress(Vector2 screenPosition)
        {
            if (UiPointerGuard.IsOverUi(screenPosition))
            {
                return false;
            }

            // The click that closes a dialogue cannot also act on the world behind it.
            return _gameStateHost.InputLock.IsLocked || !_lockedLastFrame;
        }

        private Vector2 ToWorld(Vector2 screen) =>
            _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));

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
