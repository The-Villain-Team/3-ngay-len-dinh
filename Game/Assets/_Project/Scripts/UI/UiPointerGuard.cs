using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// "Is this screen point over UI?" for world picking (P1-21 acceptance "Click vào UI không xuyên xuống NPC/ghế"). Implementation
    /// detail of P1-21, not a shared contract (DL-453). The shared rule in SHARED_INTERFACES v1.3 is that world picking (P1-19) ignores
    /// a click over UI; this helper is one way to check it (returns true over UI). It raycasts the UI explicitly,
    /// so it is safe to call from Input System callbacks (unlike <c>EventSystem.IsPointerOverGameObject</c>).
    /// </summary>
    public static class UiPointerGuard
    {
        private static readonly List<RaycastResult> Results = new List<RaycastResult>();

        /// <returns>True when any UI element that is a raycast target is under the screen position.</returns>
        public static bool IsOverUi(Vector2 screenPosition)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            var pointer = new PointerEventData(eventSystem) { position = screenPosition };
            Results.Clear();
            eventSystem.RaycastAll(pointer, Results);
            bool overUi = Results.Count > 0;
            Results.Clear();
            return overUi;
        }
    }
}
