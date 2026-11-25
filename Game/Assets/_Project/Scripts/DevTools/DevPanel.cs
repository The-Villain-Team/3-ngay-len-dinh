using System.Text;
using CongQuaExpress.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// In-game developer panel for test scenes (not gameplay). F1 shows or hides it. Every button calls an existing API of the
    /// production <see cref="StorySystemsHost"/>: reload the scene (full reset), new day, Investigate budget, advance one station,
    /// the opening departure (<see cref="StationArrivalStub"/>), and toggling story flags. It also shows the day's state read-only
    /// (station, Merit, budget, event states). It replaces the old F5 (departure) and F9 (new day) keys.
    /// <para>Compiled to nothing outside the Editor and debug (Development) builds (the component stays so scenes keep their reference).
    /// Clicks on the panel also reach the game behind it: hide the panel before testing clicks.</para>
    /// </summary>
    public sealed class DevPanel : MonoBehaviour
    {
        [SerializeField] private StorySystemsHost _story;

#if UNITY_EDITOR || DEBUG
        private const float Width = 340f;

        private bool _visible;
        private bool _showFlags;
        private Vector2 _scroll;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _visible = !_visible;
            }
        }

        private void OnGUI()
        {
            if (!_visible || _story == null || _story.StoryState == null || _story.Journey == null)
            {
                return;
            }

            // Scale the whole IMGUI up so the buttons are easy to hit (about 2.7x at 1080p).
            float scale = Mathf.Max(1f, Screen.height / 400f);
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUILayout.BeginArea(new Rect(8f, 8f, Width, Screen.height / scale - 16f), GUI.skin.box);
            _scroll = GUILayout.BeginScrollView(_scroll);
            GUILayout.Label("DEV PANEL (F1 to hide)");

            GUILayout.Label(BuildStatus());

            GUILayout.Space(6f);
            if (GUILayout.Button("Reload scene (full reset)"))
            {
                ReloadScene();
            }

            if (GUILayout.Button("Trigger departure (Bến Thành)"))
            {
                StationArrivalStub stub = FindAnyObjectByType<StationArrivalStub>();
                if (stub != null)
                {
                    stub.Fire();
                }
                else
                {
                    Debug.LogWarning("[DevPanel] No StationArrivalStub in the scene.", this);
                }
            }

            if (GUILayout.Button("Advance 1 station"))
            {
                _story.Journey.Spend(1, "dev panel");
            }

            if (GUILayout.Button("New day (day +1, restores Investigate budget)"))
            {
                _story.BeginNewDay();
            }

            GUILayout.BeginHorizontal();
            for (int day = 1; day <= StorySystemsHost.LastDay; day++)
            {
                if (GUILayout.Button("Set day " + day))
                {
                    _story.SetDay(day);
                }
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            _showFlags = GUILayout.Toggle(_showFlags, "Story flags (changing one can trigger events)");
            if (_showFlags)
            {
                StoryState flags = _story.StoryState;
                foreach (StoryFlagDefinition definition in flags.Definitions)
                {
                    if (definition.IsComposite)
                    {
                        continue;
                    }

                    bool value = flags.Get(definition.Id);
                    bool toggled = GUILayout.Toggle(value, definition.Id.ToString());
                    if (toggled != value)
                    {
                        flags.Set(definition.Id, toggled);
                    }
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
            GUI.matrix = previous;
        }

        private string BuildStatus()
        {
            var text = new StringBuilder();
            text.Append("Day: ").Append(_story.CurrentDay).Append('\n');
            text.AppendLine(_story.Journey.Describe());
            text.Append("Merit today: ").Append(_story.Merit.DailyMerit).Append(" (read-only; reload the scene to reset)\n");
            text.Append("Investigate: ").Append(_story.InvestigateBudget.Remaining).Append('/').Append(_story.InvestigateBudget.Limit)
                .Append(" (day ").Append(_story.InvestigateBudget.Day).Append(")\n");
            text.Append(_story.Director.DescribeEvents());
            return text.ToString();
        }

        private static void ReloadScene()
        {
            Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            // Test scenes are not in the build settings, so the plain LoadScene would fail in the Editor.
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }
#endif
    }
}
