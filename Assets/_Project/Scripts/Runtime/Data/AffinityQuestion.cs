using System;
using System.Collections.Generic;

namespace Quiz29N.Data
{
    /// <summary>
    /// A curated Afinidad question. When affinity.json has none for a topic, questions are built from the
    /// proposal bank instead (see <see cref="Game.AffinitySession"/>).
    /// </summary>
    [Serializable]
    public class AffinityQuestion
    {
        public string id;
        public string topic;
        /// <summary>The question shown above the cards.</summary>
        public string prompt;
        /// <summary>Proposal ids shown blind, the same number for every party.</summary>
        public List<string> proposalIds = new List<string>();
    }

    [Serializable]
    public class AffinityBank
    {
        public int contentVersion;
        public bool isSample;
        public List<AffinityQuestion> questions = new List<AffinityQuestion>();
    }
}
