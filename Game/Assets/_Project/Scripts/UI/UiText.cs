using TMPro;

namespace CongQuaExpress.UI
{
    /// <summary>Text settings shared by the views that show approved text.</summary>
    internal static class UiText
    {
        /// <summary>
        /// Shows text literally: no rich-text tags and no escape-sequence parsing, so approved text is never altered on screen
        /// (DL-113: Vietnamese text, punctuation and ellipses preserved exactly).
        /// </summary>
        internal static void ShowLiterally(TMP_Text label)
        {
            if (label == null)
            {
                return;
            }

            label.richText = false;
            label.parseCtrlCharacters = false;
        }
    }
}
