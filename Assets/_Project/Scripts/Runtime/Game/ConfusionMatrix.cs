using System;
using System.Collections.Generic;
using System.Linq;

namespace Quiz29N.Game
{
    /// <summary>Counts which parties the player mixed up. Favors no one, so it is safe to show.</summary>
    public class ConfusionMatrix
    {
        public readonly struct Confusion
        {
            public readonly string PartyA;
            public readonly string PartyB;
            public readonly int Count;

            public Confusion(string partyA, string partyB, int count)
            {
                PartyA = partyA;
                PartyB = partyB;
                Count = count;
            }
        }

        readonly Dictionary<(string actual, string chosen), int> counts = new Dictionary<(string, string), int>();

        public void Record(string actualPartyId, string chosenPartyId)
        {
            if (actualPartyId == chosenPartyId)
                return;
            var key = (actualPartyId, chosenPartyId);
            counts.TryGetValue(key, out var count);
            counts[key] = count + 1;
        }

        public int Count(string actualPartyId, string chosenPartyId) =>
            counts.TryGetValue((actualPartyId, chosenPartyId), out var count) ? count : 0;

        /// <summary>
        /// Mix-ups in both directions merged ("confundiste PSOE con Frente Amplio 2 veces"), most frequent first.
        /// </summary>
        public List<Confusion> TopPairs(int max)
        {
            var merged = new Dictionary<(string, string), int>();
            foreach (var pair in counts)
            {
                var a = pair.Key.actual;
                var b = pair.Key.chosen;
                var key = string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a);
                merged.TryGetValue(key, out var count);
                merged[key] = count + pair.Value;
            }
            return merged
                .OrderByDescending(p => p.Value)
                .ThenBy(p => p.Key.Item1, StringComparer.Ordinal)
                .ThenBy(p => p.Key.Item2, StringComparer.Ordinal)
                .Take(max)
                .Select(p => new Confusion(p.Key.Item1, p.Key.Item2, p.Value))
                .ToList();
        }
    }
}
