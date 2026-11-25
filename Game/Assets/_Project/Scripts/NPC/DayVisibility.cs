using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Shows its child GameObjects only on one in-game day (Phase B; the Day 2 NPCs). Put it on an always-active parent: the children are
    /// switched on or off when <see cref="StorySystemsHost.CurrentDay"/> changes. It does not move or script the NPCs.
    /// </summary>
    public sealed class DayVisibility : MonoBehaviour
    {
        [SerializeField] private StorySystemsHost _story;
        [Min(1)] [SerializeField] private int _day = 2;

        private int _applied;

        private void Update()
        {
            int current = _story != null ? _story.CurrentDay : 1;
            if (current == _applied)
            {
                return;
            }

            _applied = current;
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(current == _day);
            }
        }
    }
}
