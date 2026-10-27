using System;
using System.Collections.Generic;
using System.Linq;

namespace Quiz29N.Game
{
    /// <summary>
    /// Barómetro, step 1: the player's own split of the 350 seats in the Congreso. Every counter starts at zero and
    /// no poll is ever preloaded. "Otros" groups the smaller parties; split mode lets the player set each one.
    /// </summary>
    public class SeatCounter
    {
        public const int TotalSeats = 350;
        public const int Majority = 176;
        public const string OthersId = "otros";

        readonly List<string> partyIds;
        readonly List<string> otherIds;
        readonly Dictionary<string, int> seats = new Dictionary<string, int>();

        /// <param name="partyIds">The six parties of the game, in the order they are shown.</param>
        /// <param name="otherIds">The parties grouped in "Otros", adjustable one by one in split mode.</param>
        public SeatCounter(IEnumerable<string> partyIds, IEnumerable<string> otherIds)
        {
            this.partyIds = partyIds.ToList();
            this.otherIds = otherIds.Where(id => id != OthersId && !this.partyIds.Contains(id)).Distinct().ToList();
        }

        public IReadOnlyList<string> PartyIds => partyIds;
        public IReadOnlyList<string> OtherIds => otherIds;

        /// <summary>Whether "Otros" is set party by party instead of as one group.</summary>
        public bool SplitOthers { get; private set; }

        /// <summary>Goes up on every change, so whoever depends on the split can tell it changed.</summary>
        public int Version { get; private set; }

        /// <summary>The blocs that hold seats right now: the six parties, then "Otros" as a group or one by one.</summary>
        public IEnumerable<string> Blocs => SplitOthers ? partyIds.Concat(otherIds) : partyIds.Append(OthersId);

        public int Total => Blocs.Sum(Raw);

        public int Remaining => TotalSeats - Total;

        /// <summary>The player can move on only when the seats add up to exactly 350.</summary>
        public bool IsComplete => Total == TotalSeats;

        /// <summary>Seats of a party or of an "Otros" party; for <see cref="OthersId"/>, the whole group.</summary>
        public int Get(string id) => id == OthersId && SplitOthers ? otherIds.Sum(Raw) : Raw(id);

        int Raw(string id) => seats.TryGetValue(id, out var value) ? value : 0;

        /// <summary>
        /// Sets a bloc's seats, clamped so the total never goes over 350. Returns the value actually set.
        /// </summary>
        public int Set(string id, int value)
        {
            if (!Blocs.Contains(id))
                throw new ArgumentException($"'{id}' does not hold seats right now", nameof(id));
            var max = TotalSeats - (Total - Raw(id));
            var clamped = Math.Max(0, Math.Min(value, max));
            if (clamped != Raw(id))
            {
                seats[id] = clamped;
                Version++;
            }
            return clamped;
        }

        /// <summary>
        /// Switches "Otros" between one group and one counter per party. Splitting starts every party at zero (a group
        /// total cannot be divided for the player); joining keeps the sum, so the total does not change.
        /// </summary>
        public void SetSplitOthers(bool split)
        {
            if (split == SplitOthers)
                return;
            if (split)
            {
                seats.Remove(OthersId);
                foreach (var id in otherIds)
                    seats.Remove(id);
            }
            else
            {
                seats[OthersId] = otherIds.Sum(Raw);
                foreach (var id in otherIds)
                    seats.Remove(id);
            }
            SplitOthers = split;
            Version++;
        }
    }
}
