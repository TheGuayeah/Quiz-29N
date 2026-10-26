using System;
using System.Collections.Generic;

namespace Quiz29N.Game
{
    /// <summary>
    /// Everything the game remembers about the player, stored only on the device.
    /// Nothing identifiable, and nothing from Afinidad ever leaves the device.
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        public List<string> recentProposalIds = new List<string>();
        public List<ModeBest> bestScores = new List<ModeBest>();
        public bool hapticsEnabled = true;
        public bool soundEnabled = true;
        public bool musicEnabled = true;
        public AffinityResult lastAffinity;
    }

    [Serializable]
    public class ModeBest
    {
        public string mode;
        public int score;
    }

    [Serializable]
    public class AffinityResult
    {
        /// <summary>ISO 8601 date.</summary>
        public string date;
        public List<string> partyIds = new List<string>();
        /// <summary>0–100, same order as <see cref="partyIds"/>.</summary>
        public List<float> percents = new List<float>();
    }
}
