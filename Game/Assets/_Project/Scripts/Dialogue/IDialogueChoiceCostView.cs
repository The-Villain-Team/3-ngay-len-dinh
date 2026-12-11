using System.Collections.Generic;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Optional, additive to the frozen <see cref="IDialogueView"/> (user 2026-12-11): a view that can mark choices that cost time.
    /// Right after <see cref="IDialogueView.ShowChoices"/> the runner passes one station cost per shown choice (same order; 0 = free),
    /// computed by <see cref="DialogueRunner.ChoiceStationCost"/>. Presentation only.
    /// </summary>
    public interface IDialogueChoiceCostView
    {
        void ShowChoiceCosts(IReadOnlyList<int> stationCosts);
    }
}
