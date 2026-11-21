using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Test-scene status text for <c>BaoEvent_Test.unity</c> (not gameplay): reads the production <see cref="StorySystemsHost"/> and shows
    /// the station (journey time), the mode, locks, the player's seat and pose, the Báo / Quân / girl event steps, the story flags that
    /// matter in this slice, Merit, the day's Investigate budget, and the debug keys. Hidden while Investigate is open so the inspection
    /// window stays clean. Test-only key: F9 = start a new in-game day (calls the host's day-transition hook, DL-495; no Day End exists).
    /// </summary>
    public sealed class StoryDebugStatus : MonoBehaviour
    {
        [SerializeField] private StorySystemsHost _story;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private PlayerController _player;
        [SerializeField] private TMP_Text _text;

        private void Update()
        {
            if (_text == null || _story == null || _story.StoryState == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame)
            {
                _story.BeginNewDay();
            }

            _text.enabled = !_story.Investigate.IsActive;
            IGameState state = _gameStateHost.GameState;
            StoryState flags = _story.StoryState;
            var text = new StringBuilder();
            text.Append(_story.Journey.Describe())
                .Append(" | Investigate today: ").Append(_story.InvestigateBudget.Remaining).Append('/').Append(_story.InvestigateBudget.Limit)
                .Append(" (day ").Append(_story.InvestigateBudget.Day).Append(')').Append('\n');
            text.Append("Mode: ").Append(state.CurrentMode).Append(" | Locked: ").Append(state.InputLock.IsLocked)
                .Append(" | Player: ").Append(_player.Pose).Append(" on ")
                .Append(_player.CurrentSeat.HasValue ? _player.CurrentSeat.Value.ToString() : "-")
                .Append(" | Daily Merit: ").Append(_story.Merit.DailyMerit).Append('\n');
            text.Append(_story.BaoEvent != null ? _story.BaoEvent.Describe() : "Báo event: no Báo NPC in the scene").Append('\n');
            text.Append(_story.QuanEvent != null ? _story.QuanEvent.Describe() : "Quân event: no Quân NPC in the scene").Append('\n');
            if (_story.GirlSeatChange != null)
            {
                text.Append(_story.GirlSeatChange.Describe()).Append('\n');
            }

            text.Append("Báo: GIVEN=").Append(Short(flags, StoryFlags.BaoSeatGiven)).Append(" REFUSED=").Append(Short(flags, StoryFlags.BaoSeatRefused))
                .Append(" WATCH=").Append(Short(flags, StoryFlags.BaoWatchFound)).Append(" EXPOSED=").Append(Short(flags, StoryFlags.BaoExposed))
                .Append(" | Quân: GALLERY=").Append(Short(flags, StoryFlags.QuanGalleryFound))
                .Append(" ID=").Append(Short(flags, StoryFlags.QuanIdentityConfirmed))
                .Append(" GIVEN=").Append(Short(flags, StoryFlags.QuanSeatGiven))
                .Append(" | GIRL_WARNED=").Append(Short(flags, StoryFlags.GirlWarned)).Append('\n');
            text.Append("F5: departure from Bến Thành now (temporary stub; also fires by itself after the configured delay) · F9: new day (test only)");
            _text.text = text.ToString();
        }

        private static char Short(StoryState flags, StoryFlagId flag) => flags.Get(flag) ? '1' : '0';
    }
}
