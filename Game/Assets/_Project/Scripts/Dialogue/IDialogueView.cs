using System;
using System.Collections.Generic;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Runner ↔ view contract that breaks the P1-22 ↔ P1-25 cycle (EXECUTION_ROADMAP, "Dependency cycles").
    /// The view never evaluates conditions or flags (DL-112). Implemented by the dialogue UI (P1-22) and by test stubs.
    /// </summary>
    public interface IDialogueView
    {
        /// <summary>Advance: click, Space or Enter (DL-112, DL-417). No auto-advance.</summary>
        event Action AdvanceRequested;

        /// <summary>Index into the list given to the last <see cref="ShowChoices"/> call. Left click (DL-112).</summary>
        event Action<int> ChoiceSelected;

        void ShowLine(string speaker, string text);

        /// <summary>Shows only the choices that passed the runner's condition filter.</summary>
        void ShowChoices(IReadOnlyList<string> choiceTexts);

        void Hide();
    }
}
