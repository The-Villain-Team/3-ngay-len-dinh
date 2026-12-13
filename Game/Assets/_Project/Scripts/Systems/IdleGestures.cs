using System.Collections.Generic;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Idle gestures (team feedback 2026-12-13, PROPOSED): every story NPC whose <c>Body</c> shows the base sprite of a gesture in
    /// <see cref="TalkExpressionSet.IdleGestures"/> plays one of those gestures after a random pause
    /// (<see cref="TalkExpressionSet.IdleMinPause"/> … <see cref="TalkExpressionSet.IdleMaxPause"/>), then shows its base sprite again.
    /// <list type="bullet">
    /// <item>Nothing plays while a dialogue runs (a running gesture is put back at once), so talk expressions are never covered.</item>
    /// <item>If another system changes the body sprite during a gesture (walk frame, sit / stand swap, an expression), the gesture
    /// stops and leaves that sprite alone.</item>
    /// </list>
    /// Visual only, changes no state. Runs just before <see cref="DialogueActing"/>. Built by the story host.
    /// </summary>
    [DefaultExecutionOrder(190)]
    public sealed class IdleGestures : MonoBehaviour
    {
        private readonly List<IdleGesturePlayer> _players = new List<IdleGesturePlayer>();
        private DialogueRunner _runner;
        private TalkExpressionSet _set;
        private bool _built;

        public static IdleGestures Create(GameObject host, DialogueRunner runner, TalkExpressionSet set)
        {
            IdleGestures gestures = host.AddComponent<IdleGestures>();
            gestures._runner = runner;
            gestures._set = set;
            return gestures;
        }

        private void LateUpdate()
        {
            if (_set == null || _set.IdleGestures.Count == 0)
            {
                return;
            }

            if (!_built)
            {
                _built = true;
                foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Include))
                {
                    Transform body = actor.transform.Find("Body");
                    SpriteRenderer renderer = body != null ? body.GetComponent<SpriteRenderer>() : null;
                    if (renderer != null)
                    {
                        _players.Add(new IdleGesturePlayer(renderer, _set.IdleGestures, _set.IdleMinPause, _set.IdleMaxPause, Random.value));
                    }
                }
            }

            bool paused = _runner != null && _runner.IsRunning;
            foreach (IdleGesturePlayer player in _players)
            {
                if (player.Renderer != null && player.Renderer.gameObject.activeInHierarchy)
                {
                    player.Tick(Time.deltaTime, paused, Random.value);
                }
            }
        }

        private void OnDisable()
        {
            foreach (IdleGesturePlayer player in _players)
            {
                player.Stop();
            }
        }
    }

    /// <summary>Plays <see cref="IdleGesture"/>s on one renderer (plain C#, see <see cref="IdleGestures"/>; tests drive it directly).</summary>
    public sealed class IdleGesturePlayer
    {
        private readonly IReadOnlyList<IdleGesture> _gestures;
        private readonly float _minPause;
        private readonly float _maxPause;
        private readonly List<IdleGesture> _candidates = new List<IdleGesture>();

        private float _wait;
        private IdleGesture _playing;
        private Sprite _base;
        private Sprite _shown;
        private int _step;
        private float _stepLeft;

        /// <param name="firstRoll">0..1: where in the pause range the first wait ends (so characters never move in step).</param>
        public IdleGesturePlayer(SpriteRenderer renderer, IReadOnlyList<IdleGesture> gestures, float minPause, float maxPause, float firstRoll)
        {
            Renderer = renderer;
            _gestures = gestures ?? new IdleGesture[0];
            _minPause = minPause;
            _maxPause = maxPause;
            _wait = Pause(firstRoll, minPause, maxPause);
        }

        public SpriteRenderer Renderer { get; }

        public bool IsPlaying => _playing != null;

        /// <summary>Pure rule: the pause before the next gesture for a 0..1 roll (min ≤ max, at least 0.5 s).</summary>
        public static float Pause(float roll, float minPause, float maxPause)
        {
            float lo = Mathf.Max(0.5f, Mathf.Min(minPause, maxPause));
            float hi = Mathf.Max(lo, Mathf.Max(minPause, maxPause));
            return Mathf.Lerp(lo, hi, Mathf.Clamp01(roll));
        }

        public void Tick(float deltaTime, bool paused, float roll)
        {
            if (Renderer == null)
            {
                return;
            }

            if (_playing != null)
            {
                if (Renderer.sprite != _shown)
                {
                    End(false, roll); // another system changed the body: leave its sprite
                    return;
                }

                if (paused)
                {
                    End(true, roll);
                    return;
                }

                _stepLeft -= deltaTime;
                while (_stepLeft <= 0f)
                {
                    _step++;
                    if (_step >= _playing.Steps.Count)
                    {
                        End(true, roll);
                        return;
                    }

                    _stepLeft += Mathf.Max(0.02f, _playing.Steps[_step].Seconds);
                    Show();
                }

                return;
            }

            if (paused)
            {
                return;
            }

            _wait -= deltaTime;
            if (_wait > 0f)
            {
                return;
            }

            _candidates.Clear();
            foreach (IdleGesture gesture in _gestures)
            {
                if (gesture != null && gesture.Base != null && gesture.Base == Renderer.sprite && gesture.Steps.Count > 0 && Valid(gesture))
                {
                    _candidates.Add(gesture);
                }
            }

            if (_candidates.Count == 0)
            {
                _wait = Pause(roll, _minPause, _maxPause);
                return;
            }

            _playing = _candidates[Mathf.Min(_candidates.Count - 1, Mathf.FloorToInt(roll * _candidates.Count))];
            _base = Renderer.sprite;
            _step = 0;
            _stepLeft = Mathf.Max(0.02f, _playing.Steps[0].Seconds);
            Show();
        }

        /// <summary>Stops a running gesture and puts the base sprite back if a gesture frame is still showing.</summary>
        public void Stop()
        {
            if (_playing != null)
            {
                End(true, 0.5f);
            }
        }

        private static bool Valid(IdleGesture gesture)
        {
            foreach (IdleGestureStep step in gesture.Steps)
            {
                if (step == null || step.Sprite == null)
                {
                    return false;
                }
            }

            return true;
        }

        private void Show()
        {
            _shown = _playing.Steps[_step].Sprite;
            Renderer.sprite = _shown;
        }

        private void End(bool restore, float roll)
        {
            if (restore && Renderer != null && _base != null && Renderer.sprite == _shown)
            {
                Renderer.sprite = _base;
            }

            _playing = null;
            _base = null;
            _shown = null;
            _wait = Pause(roll, _minPause, _maxPause);
        }
    }
}
