using CongQuaExpress.Dialogue;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// How many stations a dialogue choice will cost (user 2026-12-11), for the "-1 ga" mark beside the choice. Plain C#.
    /// <list type="bullet">
    /// <item><c>SPEND_STATIONS</c>: its count, or 0 when its once key was already charged (<see cref="TrainJourney.HasSpent"/>).</item>
    /// <item><c>GIRL_CONFRONT_QUAN</c> (exposing Quân through Nhi): the girl's event cost, charged by <see cref="GirlSeatChangeFlow"/>
    /// after the confrontation; 0 once charged.</item>
    /// </list>
    /// </summary>
    public static class ChoiceTimeCost
    {
        /// <summary>True for a command whose choice charges time itself (the talk-time rule then charges nothing more).</summary>
        public static bool IsTimeCommand(string command) =>
            command == CommandIds.SpendStations || command == CommandIds.GirlConfrontQuan;

        public static int Of(DialogueChoice choice, TrainJourney journey, EventConfig config)
        {
            if (choice == null)
            {
                return 0;
            }

            int total = 0;
            foreach (DialogueEffect effect in choice.Effects)
            {
                if (effect.Kind != DialogueEffectKind.Command)
                {
                    continue;
                }

                string command = effect.Command.Value;
                if (command == CommandIds.SpendStations)
                {
                    if (TrainJourney.TryParseCost(effect.CommandArgument, out int stations, out string onceKey)
                        && (journey == null || !journey.HasSpent(onceKey)))
                    {
                        total += stations;
                    }
                }
                else if (command == CommandIds.GirlConfrontQuan && (journey == null || !journey.HasSpent(EventIds.GirlSeatChange)))
                {
                    total += EventConfig.Stations(config, c => c.GirlSeatChangeStationCost, 1);
                }
            }

            return total;
        }
    }
}
