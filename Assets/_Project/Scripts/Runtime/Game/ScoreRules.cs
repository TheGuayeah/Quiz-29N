using System;

namespace Quiz29N.Game
{
    /// <summary>100 per hit, +20 for each consecutive hit (streak), bonus capped at +100.</summary>
    public static class ScoreRules
    {
        public const int PointsPerHit = 100;
        public const int StreakBonusStep = 20;
        public const int MaxStreakBonus = 100;

        /// <param name="streak">Consecutive hits including the current one.</param>
        public static int PointsFor(int streak) =>
            streak <= 0 ? 0 : PointsPerHit + Math.Min(StreakBonusStep * (streak - 1), MaxStreakBonus);
    }
}
