using System.Collections.Generic;
using System.Linq;

namespace Quiz29N.Game
{
    public enum PactVote
    {
        Yes,
        Abstain,
        No,
    }

    public enum InvestitureRound
    {
        /// <summary>Absolute majority: 176 yes votes.</summary>
        First,
        /// <summary>Simple majority: more yes than no votes.</summary>
        Second,
    }

    /// <summary>
    /// Barómetro, step 3: the player marks Sí, Abstención or No for each bloc and the investiture is counted.
    /// Every bloc starts in Abstención. It only does the sums: it never suggests a pact or marks one as likely.
    /// </summary>
    public class PactBuilder
    {
        readonly SeatCounter seats;
        readonly Dictionary<string, PactVote> votes = new Dictionary<string, PactVote>();

        public PactBuilder(SeatCounter seats)
        {
            this.seats = seats;
        }

        public SeatCounter Seats => seats;

        public PactVote Get(string id) => votes.TryGetValue(id, out var vote) ? vote : PactVote.Abstain;

        public void Set(string id, PactVote vote) => votes[id] = vote;

        /// <summary>The blocs with seats, the only ones whose vote counts.</summary>
        public IEnumerable<string> Voters => seats.Blocs.Where(id => seats.Get(id) > 0);

        public IEnumerable<string> Voting(PactVote vote) => Voters.Where(id => Get(id) == vote);

        public int SeatsVoting(PactVote vote) => Voting(vote).Sum(seats.Get);

        public int Yes => SeatsVoting(PactVote.Yes);
        public int No => SeatsVoting(PactVote.No);
        public int Abstain => SeatsVoting(PactVote.Abstain);

        public bool Passes(InvestitureRound round) => Passes(round, Yes, No);

        public static bool Passes(InvestitureRound round, int yes, int no) =>
            round == InvestitureRound.First ? yes >= SeatCounter.Majority : yes > no;
    }
}
