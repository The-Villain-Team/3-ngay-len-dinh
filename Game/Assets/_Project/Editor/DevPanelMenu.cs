using CongQuaExpress.DevTools;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.EditorTools
{
    internal static class DevPanelMenu
    {
        private const string MenuPath = "Tools/Dev Panel";

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            DevPanel panel = Object.FindFirstObjectByType<DevPanel>();
            if (panel != null)
            {
                panel.Toggle();
            }
        }

        [MenuItem(MenuPath, true)]
        private static bool CanToggle()
        {
            return EditorApplication.isPlaying && Object.FindFirstObjectByType<DevPanel>() != null;
        }
    }
}
