using System;
using System.Collections.Generic;
using System.Linq;
using Quiz29N.Data;

namespace Quiz29N.Game
{
    /// <summary>Hipocresía: judge past promises (kept / broken / partial) or vote coherence, then see the verdict and its source.</summary>
    public class PromiseSession
    {
        public readonly struct Balance
        {
            public readonly int Fulfilled;
            public readonly int Broken;
            public readonly int Partial;

            public Balance(int fulfilled, int broken, int partial)
            {
                Fulfilled = fulfilled;
                Broken = broken;
                Partial = partial;
            }

            public int Total => Fulfilled + Broken + Partial;

            /// <summary>
            /// Honesty degree, 0–100: kept promises (or coherent votes) count fully, partial ones half,
            /// over the promises shown in this game. 0 when the party had none.
            /// </summary>
            public float HonestyPercent => Total == 0 ? 0f : (Fulfilled + Partial * 0.5f) * 100f / Total;
        }

        public readonly IReadOnlyList<PastPromise> Rounds;
        readonly IList<string> partyIds;

        public int Index { get; private set; }
        public int Hits { get; private set; }
        public bool HasAnsweredCurrent { get; private set; }
        public bool IsFinished => Index >= Rounds.Count;
        public PastPromise Current => IsFinished ? null : Rounds[Index];

        public PromiseSession(IReadOnlyList<PastPromise> pool, IList<string> partyIds, int perParty, Random rng)
        {
            this.partyIds = partyIds;
            var rounds = new List<PastPromise>();
            foreach (var party in partyIds)
                rounds.AddRange(PartyOrderShuffler.Shuffled(pool.Where(p => p.partyId == party), rng).Take(perParty));
            PartyOrderShuffler.Shuffle(rounds, rng);
            Rounds = rounds;
        }

        /// <returns>True when the player's verdict matches the verified one.</returns>
        public bool Answer(string verdict)
        {
            if (IsFinished || HasAnsweredCurrent)
                throw new InvalidOperationException("La ronda actual ya tiene respuesta.");
            HasAnsweredCurrent = true;
            var correct = verdict == Current.verdict;
            if (correct)
                Hits++;
            return correct;
        }

        public void Next()
        {
            if (!HasAnsweredCurrent)
                throw new InvalidOperationException("Hay que responder antes de pasar a la siguiente.");
            Index++;
            HasAnsweredCurrent = false;
        }

        /// <summary>Verdicts of the promises shown in this game, per party.</summary>
        public Dictionary<string, Balance> BalanceByParty()
        {
            return partyIds.ToDictionary(party => party, party =>
            {
                var shown = Rounds.Where(p => p.partyId == party).ToList();
                return new Balance(
                    shown.Count(p => p.verdict == PastPromise.VerdictFulfilled),
                    shown.Count(p => p.verdict == PastPromise.VerdictBroken),
                    shown.Count(p => p.verdict == PastPromise.VerdictPartial));
            });
        }
    }
}
