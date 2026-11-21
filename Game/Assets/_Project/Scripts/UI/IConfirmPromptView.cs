using System;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// A yes/no prompt (integrated slice, DL-492; implementation detail, not a shared contract). The view only shows texts and reports
    /// the answer once; the caller owns the consequences.
    /// </summary>
    public interface IConfirmPromptView
    {
        bool IsShowing { get; }

        /// <summary>Shows the prompt. Exactly one of the callbacks is invoked once, after the prompt has been hidden.</summary>
        void Show(string title, string body, string confirmLabel, string cancelLabel, Action onConfirm, Action onCancel);

        /// <summary>Hides the prompt without invoking a callback.</summary>
        void Hide();
    }
}
