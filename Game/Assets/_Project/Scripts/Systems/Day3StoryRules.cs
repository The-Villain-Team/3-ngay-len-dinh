using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 clue rules (DL-508, PROPOSED; decision D2 of PLAN_DAY3). Dialogue conditions hold one flag only, so a clue that needs
    /// several flags is derived here. Plain C#, built by <see cref="StorySystemsHost"/>.
    /// <list type="bullet">
    /// <item><c>D3_DUNG_IS_BI_FATHER</c> = <c>D3_BI_BADGE_GIFT</c> (Bi said the badge is her gift) AND <c>D3_DUNG_BADGE_SEEN</c> (Dũng's badge investigated).</item>
    /// <item><c>D3_THIEVES_LINKED</c> = both tattoos AND the wallet in Thiên Bảo's pocket AND that wallet is Thiên Ân's (DL-509).</item>
    /// <item><c>D3_THIEN_AN_REFERRAL_OK</c> = <c>D3_AN_HELPED</c> AND day-3 Merit at or above the threshold (DL-509, D4/D5). Re-checked via <see cref="Evaluate"/>.</item>
    /// </list>
    /// </summary>
    public sealed class Day3StoryRules : IDisposable
    {
        private readonly IStoryState _state;
        private readonly Func<int> _dayMerit;
        private readonly int _referralThreshold;

        /// <param name="dayMerit">Merit earned today; null = the referral rule never fires.</param>
        public Day3StoryRules(IStoryState state, Func<int> dayMerit = null, int referralThreshold = 3)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _dayMerit = dayMerit;
            _referralThreshold = referralThreshold;
            _state.FlagChanged += OnFlagChanged;
            Evaluate();
        }

        public void Dispose() => _state.FlagChanged -= OnFlagChanged;

        private void OnFlagChanged(StoryFlagChangedArgs args) => Evaluate();

        /// <summary>Re-checks every derived flag (the host calls it when Merit or the day changes).</summary>
        public void Evaluate()
        {
            if (!_state.Get(StoryFlags.DungIsBiFather) && _state.Get(StoryFlags.BiBadgeGift) && _state.Get(StoryFlags.DungBadgeSeen))
            {
                _state.Set(StoryFlags.DungIsBiFather, true);
            }

            if (!_state.Get(StoryFlags.ThievesLinked) && _state.Get(StoryFlags.HuyTattoo) && _state.Get(StoryFlags.BaoTattoo)
                && _state.Get(StoryFlags.BaoWallet) && _state.Get(StoryFlags.WalletIsAn))
            {
                _state.Set(StoryFlags.ThievesLinked, true);
            }

            if (!_state.Get(StoryFlags.ThienAnReferralOk) && _dayMerit != null && _state.Get(StoryFlags.AnHelped)
                && _dayMerit() >= _referralThreshold)
            {
                _state.Set(StoryFlags.ThienAnReferralOk, true);
            }
        }
    }
}
