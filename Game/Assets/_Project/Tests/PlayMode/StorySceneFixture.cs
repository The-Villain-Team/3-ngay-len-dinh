using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.Tests.PlayMode
{
    /// <summary>
    /// Base fixture for Play Mode tests in the integrated test scene <c>BaoEvent_Test.unity</c>. Loads the real scene, drives it with a
    /// virtual keyboard and mouse (Input System test fixture: real input events through the project-wide actions and the UI event
    /// system) and fails the test on any warning or error logged while it runs. Each test starts with <c>yield return StartScene();</c>.
    /// </summary>
    public abstract class StorySceneFixture : InputTestFixture
    {
        protected const string ScenePath = "Assets/_Project/Scenes/Test/BaoEvent_Test.unity";
        private const float DefaultTimeout = 30f;

        private readonly List<string> _problems = new List<string>();

        protected Keyboard Keyboard { get; private set; }

        protected Mouse Mouse { get; private set; }

        protected StorySystemsHost Story { get; private set; }

        protected DialogueBoxView Dialogue { get; private set; }

        protected FocusView Focus { get; private set; }

        protected ThoughtView Thought { get; private set; }

        protected ConfirmPromptView Prompt { get; private set; }

        protected PlayerController Player { get; private set; }

        protected NpcMoverHost Npcs { get; private set; }

        protected GameStateHost GameState { get; private set; }

        protected int Station => Story.Journey.CurrentStationIndex;

        protected IEnumerator StartScene()
        {
            Keyboard = InputSystem.AddDevice<Keyboard>();
            Mouse = InputSystem.AddDevice<Mouse>();
            Application.logMessageReceived += OnLog;

#if UNITY_EDITOR
            // Editor-only loading: the test scene does not have to be in the Build Settings.
            AsyncOperation load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return load;
#else
            Assert.Ignore("Play Mode scene tests run in the Editor only.");
#endif

            // Start() of the hosts runs on the first frame after loading.
            yield return null;
            yield return null;

            Story = Find<StorySystemsHost>();
            Dialogue = Find<DialogueBoxView>();
            Focus = Find<FocusView>();
            Thought = Find<ThoughtView>();
            Prompt = Find<ConfirmPromptView>();
            Player = Find<PlayerController>();
            Npcs = Find<NpcMoverHost>();
            GameState = Find<GameStateHost>();
            Assert.That(Story.StoryState, Is.Not.Null, "StorySystemsHost built its systems");
            Story.SkipIntroFade(); // DL-560: the black-to-game fade holds input and then starts the opening system
            Story.OpeningSystem?.Skip(); // DL-530: the opening system scene would hold the Cutscene mode
            foreach (TrainCameraShake shake in UnityEngine.Object.FindObjectsByType<TrainCameraShake>(FindObjectsInactive.Include))
            {
                shake.enabled = false; // DL-560: the sway would move world points a few pixels between frames; tested on its own
            }
            if (Story.InvestigateGuide != null)
            {
                Story.InvestigateGuide.Enabled = false; // DL-559: its window would block the Focus View; tested on its own
            }
        }

        public override void TearDown()
        {
            Application.logMessageReceived -= OnLog;

            // Disable the scene before the input system is restored, so no component keeps using the test devices.
            Scene scene = SceneManager.GetActiveScene();
            if (scene.IsValid() && scene.path == ScenePath)
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    root.SetActive(false);
                }
            }

            base.TearDown();

            string[] problems = _problems.ToArray();
            _problems.Clear();
            Assert.That(problems, Is.Empty, "no warnings or errors while the test ran");
        }

        // ---------- Waiting ----------

        protected IEnumerator WaitUntil(Func<bool> condition, string what, float timeoutSeconds = DefaultTimeout)
        {
            float end = Time.realtimeSinceStartup + timeoutSeconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > end)
                {
                    Assert.Fail($"Timed out after {timeoutSeconds:0}s waiting for: {what}\n{DescribeScene()}");
                }

                yield return null;
            }
        }

        /// <summary>A one-glance text snapshot of the scene for failure messages (instead of screenshots).</summary>
        protected string DescribeScene()
        {
            if (Story == null || Story.StoryState == null)
            {
                return "(scene not loaded)";
            }

            PointerPicker picker = UnityEngine.Object.FindAnyObjectByType<PointerPicker>();
            InteractionRouterHost router = UnityEngine.Object.FindAnyObjectByType<InteractionRouterHost>();
            return $"Station {Station} | Mode {GameState.GameState.CurrentMode} | Player x {Player.transform.position.x:0.00} {Player.Pose} " +
                   $"seat {(Player.CurrentSeat.HasValue ? Player.CurrentSeat.Value.ToString() : "-")}\n" +
                   $"{Story.BaoEvent?.Describe()}\n{Story.QuanEvent?.Describe()}\n" +
                   $"Dialogue {(Dialogue.IsShowing ? $"'{Dialogue.BodyText}' [{string.Join(" | ", Choices)}]" : "hidden")} | " +
                   $"Prompt {(Prompt.IsShowing ? Prompt.Title : "hidden")} | Focus {Focus.IsShowing} | Thought {Thought.IsShowing}\n" +
                   $"Mouse {Mouse.position.ReadValue()} | Picker target {(picker != null && picker.CurrentTarget != null ? $"{picker.CurrentTarget.Kind} {picker.CurrentTarget.Seat} {picker.CurrentTarget.Npc}" : "none")} " +
                   $"| Pointer over UI {(picker != null && picker.PointerOverUi)}" +
                   $" | Router last {(router != null ? router.Router.LastResult?.ToString() : "-")} seat click {(router != null && router.SeatClicks != null ? router.SeatClicks.LastResult?.ToString() : "-")}" +
                   $"\nLast click: {_lastClick}";
        }

        private string _lastClick = "none";

        private static string UiUnder(Vector2 screen)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return "no EventSystem";
            }

            var results = new List<RaycastResult>();
            eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = screen }, results);
            return results.Count == 0 ? "no UI" : string.Join(", ", results.Select(r => r.gameObject.name));
        }

        protected static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        // ---------- Keyboard and mouse ----------

        protected IEnumerator Tap(ButtonControl key)
        {
            Press(key, queueEventOnly: true);
            yield return Frames(2);
            Release(key, queueEventOnly: true);
            yield return Frames(2);
        }

        protected IEnumerator ClickScreen(Vector2 screen)
        {
            Set(Mouse.position, screen, queueEventOnly: true);
            yield return Frames(2);
            _lastClick = $"{screen} frame {Time.frameCount}, UI under it: {UiUnder(screen)}, locked {GameState.GameState.InputLock.IsLocked}";
            Press(Mouse.leftButton, queueEventOnly: true);
            yield return Frames(2);
            Release(Mouse.leftButton, queueEventOnly: true);
            yield return Frames(2);
        }

        protected IEnumerator ClickWorld(Vector2 world)
        {
            Camera camera = Camera.main;
            Assert.That(camera, Is.Not.Null, "main camera");
            yield return ClickScreen(camera.WorldToScreenPoint(world));
        }

        protected IEnumerator ClickNpc(NpcId npc)
        {
            NpcActor actor = UnityEngine.Object.FindObjectsByType<NpcActor>(FindObjectsInactive.Exclude).FirstOrDefault(a => a.Npc == npc);
            Assert.That(actor, Is.Not.Null, $"NPC {npc} in the scene");
            Collider2D collider = actor.GetComponent<Collider2D>();
            yield return ClickWorld(collider != null ? (Vector2)collider.bounds.center : actor.Position);
        }

        protected IEnumerator ClickSeat(string seatId)
        {
            Seat seat = UnityEngine.Object.FindObjectsByType<Seat>(FindObjectsInactive.Exclude).FirstOrDefault(s => s.Id.ToString() == seatId);
            Assert.That(seat, Is.Not.Null, $"seat {seatId} in the scene");
            Collider2D collider = seat.GetComponent<Collider2D>();
            Vector2 world = collider != null ? (Vector2)collider.bounds.center : seat.AnchorPosition;
            yield return HoldScreen(Camera.main.WorldToScreenPoint(world), HoldSeconds + 0.3f); // DL-529: hold on a seat to sit
        }

        /// <summary>Hold time for stand-up and seat holds (config).</summary>
        protected float HoldSeconds => Player.HoldToStandSeconds;

        /// <summary>Presses the left button at a screen point, keeps it held for <paramref name="seconds"/>, then releases.</summary>
        protected IEnumerator HoldScreen(Vector2 screen, float seconds)
        {
            Set(Mouse.position, screen, queueEventOnly: true);
            yield return Frames(2);
            Press(Mouse.leftButton, queueEventOnly: true);
            float end = Time.time + seconds;
            while (Time.time < end)
            {
                yield return null;
            }

            Release(Mouse.leftButton, queueEventOnly: true);
            yield return Frames(2);
        }

        /// <summary>Presses and holds the mouse on the protagonist until <paramref name="until"/> holds (DL-529 stand-up).</summary>
        protected IEnumerator HoldOnPlayer(Func<bool> until, string what)
        {
            Collider2D body = Player.GetComponent<Collider2D>();
            Set(Mouse.position, (Vector2)Camera.main.WorldToScreenPoint(body.bounds.center), queueEventOnly: true);
            yield return Frames(2);
            Press(Mouse.leftButton, queueEventOnly: true);
            yield return WaitUntil(until, what, 10f);
            Release(Mouse.leftButton, queueEventOnly: true);
            yield return Frames(2);
        }

        /// <summary>
        /// Holds the left button on empty floor beside the player (DL-529: the side of the player decides the direction) until
        /// the player stands within <paramref name="tolerance"/> of <paramref name="x"/>. The time allowed grows with
        /// the distance (2 s per unit, at least <see cref="DefaultTimeout"/>) so a slower tuned walk speed does not fail the walk.
        /// </summary>
        protected IEnumerator WalkTo(float x, float tolerance = 0.2f)
        {
            float distance = Mathf.Abs(Player.transform.position.x - x);
            float end = Time.realtimeSinceStartup + Mathf.Max(DefaultTimeout, distance * 2f + 10f); // longer train (DL-553): 2 s per unit
            Camera camera = Camera.main;
            while (Mathf.Abs(Player.transform.position.x - x) > tolerance)
            {
                float direction = Player.transform.position.x < x ? 1f : -1f;
                Vector2 screen = camera.WorldToScreenPoint(Player.transform.position);
                screen.x = Mathf.Clamp(screen.x + direction * 60f, 1f, Screen.width - 1f);
                screen.y = Mathf.Clamp(screen.y - 20f, 1f, Screen.height - 1f); // just below the feet: no NPC, seat or UI there
                Set(Mouse.position, screen, queueEventOnly: true);
                Press(Mouse.leftButton, queueEventOnly: true);
                yield return null;
                Release(Mouse.leftButton, queueEventOnly: true);
                yield return null;
                if (Time.realtimeSinceStartup > end)
                {
                    Assert.Fail($"Player could not walk to x {x} (at {Player.transform.position.x})");
                }
            }
        }

        // ---------- Dialogue ----------

        protected string[] Choices => ChoiceButtons().Select(Label).ToArray();

        /// <summary>Advances lines with Space until a choice list containing <paramref name="choice"/> is shown.</summary>
        protected IEnumerator AdvanceUntilChoice(string choice, float timeoutSeconds = DefaultTimeout)
        {
            float end = Time.realtimeSinceStartup + timeoutSeconds;
            bool skippedWindow = false;
            while (!(Dialogue.IsShowing && Choices.Contains(choice)))
            {
                // The Investigate unlock window after Báo's first line (user 2026-12-10).
                skippedWindow |= Story.InvestigateUnlock != null && Story.InvestigateUnlock.Skip();
                if (Time.realtimeSinceStartup > end)
                {
                    Assert.Fail($"Timed out waiting for the choice '{choice}' (shown: [{string.Join(" | ", Choices)}], line: '{Dialogue.BodyText}')");
                }

                if (Dialogue.IsShowing && Dialogue.ChoiceCount == 0)
                {
                    yield return Tap(Keyboard.spaceKey);
                }
                else
                {
                    yield return null;
                }
            }

            if (skippedWindow)
            {
                yield return Frames(2); // the choices appeared in the same frame: let the layout place the buttons before a click
            }
        }

        /// <summary>Advances lines with Space until the dialogue box closes. Fails if a choice list appears.</summary>
        protected IEnumerator AdvanceUntilClosed(float timeoutSeconds = DefaultTimeout)
        {
            float end = Time.realtimeSinceStartup + timeoutSeconds;
            yield return null;
            while (Dialogue.IsShowing)
            {
                Assert.That(Dialogue.ChoiceCount, Is.Zero, $"unexpected choices: [{string.Join(" | ", Choices)}]");
                if (Time.realtimeSinceStartup > end)
                {
                    Assert.Fail($"Timed out waiting for the dialogue to close (line: '{Dialogue.BodyText}')");
                }

                yield return Tap(Keyboard.spaceKey);
            }
        }

        /// <summary>Left-clicks the shown choice with this text.</summary>
        protected IEnumerator Choose(string text)
        {
            Button button = ChoiceButtons().FirstOrDefault(b => Label(b) == text);
            Assert.That(button, Is.Not.Null, $"'{text}' in [{string.Join(" | ", Choices)}]");
            yield return ClickScreen(ScreenCenter(button));
        }

        /// <summary>Left-clicks the confirmation prompt's button with this label.</summary>
        protected IEnumerator ClickPromptButton(string label)
        {
            Button button = Prompt.GetComponentsInChildren<Button>(false).FirstOrDefault(b => Label(b) == label);
            Assert.That(button, Is.Not.Null, $"prompt button '{label}'");
            yield return ClickScreen(ScreenCenter(button));
        }

        // ---------- Investigate (Focus View) ----------

        /// <summary>Presses and holds the mouse on a spot until its thought appears, then releases.</summary>
        protected IEnumerator HoldSpot(string spotId)
        {
            Rect? rect = Focus.GetSpotScreenRect(spotId);
            Assert.That(rect.HasValue, Is.True, $"spot {spotId} on screen");
            Set(Mouse.position, rect.Value.center, queueEventOnly: true);
            yield return Frames(2);
            Press(Mouse.leftButton, queueEventOnly: true);
            yield return WaitUntil(() => Thought.IsShowing, $"the thought of {spotId}", 10f);
            Release(Mouse.leftButton, queueEventOnly: true);
            yield return Frames(2);
        }

        // ---------- Helpers ----------

        protected bool TryGetNpcPosition(NpcId npc, out Vector2 position) => Npcs.Mover.TryGetPosition(npc, out position);

        private IEnumerable<Button> ChoiceButtons() =>
            Dialogue.GetComponentsInChildren<Button>(false).Where(b => b.gameObject.name.StartsWith("Choice ", StringComparison.Ordinal));

        private static string Label(Button button)
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            return label != null ? label.text : string.Empty;
        }

        private static Vector2 ScreenCenter(Button button)
        {
            var rect = (RectTransform)button.transform;
            Canvas canvas = button.GetComponentInParent<Canvas>();
            Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            return RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
        }

        private static T Find<T>() where T : UnityEngine.Object
        {
            T found = UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
            Assert.That(found, Is.Not.Null, $"{typeof(T).Name} in {ScenePath}");
            return found;
        }

        private void OnLog(string message, string stackTrace, LogType type)
        {
            if (type != LogType.Log)
            {
                _problems.Add($"{type}: {message}");
            }
        }
    }
}
