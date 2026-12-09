using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 clue rules (DL-512, PROPOSED; decision D2 of PLAN_DAY3). Plain C#, built by <see cref="StorySystemsHost"/>.
    /// <list type="bullet">
    /// <item><c>D3_DUNG_IS_BI_FATHER</c> = <c>D3_BI_BADGE_GIFT</c> (Bé Bi explained the sun badge) AND <c>D3_DUNG_BADGE_SEEN</c> (Anh Dũng's badge
    /// investigated). User 2026-12-05 (DL-528): both are needed for the "Chị Xuân bé Bi..." choice after "Chào hỏi..." (DL-533; was "Ảo thuật..."), in any order.</item>
    /// </list>
    /// DL-528 removed the DL-513 rules (thieves linked by both tattoos, Thiên Ân referral): the draw.io design has neither.
    /// </summary>
    public sealed class Day3StoryRules : IDisposable
    {
        private readonly IStoryState _state;

        public Day3StoryRules(IStoryState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _state.FlagChanged += OnFlagChanged;
            Evaluate();
        }

        public void Dispose() => _state.FlagChanged -= OnFlagChanged;

        private void OnFlagChanged(StoryFlagChangedArgs args) => Evaluate();

        /// <summary>Re-checks every derived flag (the host also calls it when the day changes).</summary>
        public void Evaluate()
        {
            if (!_state.Get(StoryFlags.DungIsBiFather) && _state.Get(StoryFlags.BiBadgeGift) && _state.Get(StoryFlags.DungBadgeSeen))
            {
                _state.Set(StoryFlags.DungIsBiFather, true);
            }
        }
    }
}
