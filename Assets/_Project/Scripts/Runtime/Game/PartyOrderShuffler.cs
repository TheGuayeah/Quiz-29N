using System;
using System.Collections.Generic;

namespace Quiz29N.Game
{
    /// <summary>
    /// Random order for party buttons, drawn once per app session and kept for every game,
    /// so no party gets a privileged position and the player is not confused mid-game.
    /// </summary>
    public static class PartyOrderShuffler
    {
        public static List<T> Shuffled<T>(IEnumerable<T> items, Random rng)
        {
            var list = new List<T>(items);
            Shuffle(list, rng);
            return list;
        }

        /// <summary>Fisher–Yates, in place.</summary>
        public static void Shuffle<T>(IList<T> list, Random rng)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
