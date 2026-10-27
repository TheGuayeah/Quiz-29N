using System.Collections.Generic;

namespace Quiz29N.Game
{
    /// <summary>
    /// One visit to the Barómetro: the player's seats and their pact, shared by its three steps.
    /// Kept in memory only: nothing is saved, sent or aggregated, and the next visit starts at zero again.
    /// </summary>
    public class BarometerSession
    {
        public readonly SeatCounter Seats;
        public readonly PactBuilder Pact;

        public InvestitureRound Round = InvestitureRound.First;

        public BarometerSession(IEnumerable<string> partyIds, IEnumerable<string> otherIds)
        {
            Seats = new SeatCounter(partyIds, otherIds);
            Pact = new PactBuilder(Seats);
        }
    }
}
