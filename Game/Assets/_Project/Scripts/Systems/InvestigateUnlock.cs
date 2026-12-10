using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The "Investigate" skill unlock (user 2026-12-10). Investigate is locked on day 1 until Báo's first line: then the "Hệ thống Tích
    /// Đức" window (same view as the opening scene, DL-530) announces the skill and its daily limit, and Báo's choices follow. While it
    /// is locked, every dialogue choice that opens Investigate (an <c>OPEN_INVESTIGATE</c> command) is hidden
    /// (<see cref="DialogueRunner.ChoiceFilter"/>). It is unlocked once the window has played (or been skipped) and always when
    /// <c>isUnlockedAnyway</c> holds (the host: day 2 or later, no Báo in the scene, Báo's event over). Not saved: a day change reloads
    /// the scene and day 2+ is always unlocked. Wording PROPOSED.
    /// </summary>
    public sealed class InvestigateUnlock : IDisposable
    {
        private readonly OpeningSystemFlow _scene;
        private readonly Func<bool> _isUnlockedAnyway;
        private readonly IInvestigateSession _investigate;
        private Action _done;
        private bool _unlocked;
        private bool _used;

        /// <param name="dailyLimit">The Investigate uses per day shown in the window (<c>InvestigateBudget</c>, DL-503).</param>
        /// <param name="isUnlockedAnyway">Extra unlock rule (day 2+, no Báo, ...). Null = only the window unlocks.</param>
        /// <param name="investigate">Its first start ends the tutorial hint (<see cref="HintWanted"/>). Null = the hint never ends by itself.</param>
        public InvestigateUnlock(IGameState gameState, IOpeningSystemView view, int dailyLimit, Func<bool> isUnlockedAnyway = null,
            IInvestigateSession investigate = null)
        {
            if (gameState == null) { throw new ArgumentNullException(nameof(gameState)); }
            if (view == null) { throw new ArgumentNullException(nameof(view)); }

            _isUnlockedAnyway = isUnlockedAnyway;
            _scene = new OpeningSystemFlow(gameState, view, Script(dailyLimit));
            _scene.Finished += OnFinished;
            _investigate = investigate;
            if (_investigate != null)
            {
                _investigate.Started += OnInvestigateStarted;
            }
        }

        /// <summary>
        /// DL-558: true after the unlock window has played until Investigate is opened for the first time; the dialogue box then marks
        /// the magnifier icon ("Bấm vào đây để Investigate").
        /// </summary>
        public bool HintWanted => _unlocked && !_used;

        public bool IsUnlocked => _unlocked || (_isUnlockedAnyway != null && _isUnlockedAnyway());

        /// <summary>True while the unlock window is on screen.</summary>
        public bool IsPlaying => _scene.IsPlaying;

        /// <summary>The window text (PROPOSED, user-approved draft 2026-12-10; edit here).</summary>
        public static IReadOnlyList<OpeningSystemStep> Script(int dailyLimit) => new[]
        {
            new OpeningSystemStep(OpeningSystemStepKind.QuickChime), // right after Báo's line (user 2026-12-10: faster)
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "[Mở khóa Kỹ năng: Investigate]\n\nKý chủ có thể dò xét vài điểm chi tiết\ntrên người đối phương để phát hiện\nđiều bất thường."),
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "Thông tin thu được sẽ hỗ trợ Ký chủ\nđưa ra quyết định chính xác." +
                (dailyLimit >= 0 ? "\n\nGiới hạn: " + dailyLimit + " lượt mỗi ngày.\n" : "\n\n") +
                "Bấm vào biểu tượng kính lúp để sử dụng."),
            new OpeningSystemStep(OpeningSystemStepKind.CloseWindow),
        };

        /// <summary>True when the choice opens Investigate (an <c>OPEN_INVESTIGATE</c> command effect).</summary>
        public static bool OpensInvestigate(DialogueChoice choice)
        {
            if (choice == null)
            {
                return false;
            }

            foreach (DialogueEffect effect in choice.Effects)
            {
                if (effect.Kind == DialogueEffectKind.Command && effect.Command.Value == CommandIds.OpenInvestigate)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The dialogue choice filter: hides Investigate choices while the skill is locked.</summary>
        public bool IsChoiceAvailable(DialogueChoice choice) => IsUnlocked || !OpensInvestigate(choice);

        /// <summary>
        /// Plays the unlock window when the skill is still locked; <paramref name="done"/> is called once when it ends (finished or
        /// skipped). False (and no callback) when it is already unlocked or cannot play; the skill is then unlocked.
        /// </summary>
        public bool TryPlay(Action done)
        {
            if (IsUnlocked)
            {
                return false;
            }

            _done = done;
            if (_scene.Start())
            {
                return true;
            }

            _done = null;
            _unlocked = true;
            return false;
        }

        /// <summary>Ends the window at once (tests, dev panel); it still unlocks. False when it is not playing.</summary>
        public bool Skip() => _scene.Skip();

        public void Dispose()
        {
            _scene.Finished -= OnFinished;
            if (_investigate != null)
            {
                _investigate.Started -= OnInvestigateStarted;
            }

            _done = null;
            _scene.Dispose();
        }

        private void OnInvestigateStarted(NpcId npc) => _used = true;

        private void OnFinished()
        {
            _unlocked = true;
            Action done = _done;
            _done = null;
            done?.Invoke();
        }
    }
}
