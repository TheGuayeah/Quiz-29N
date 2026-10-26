using System;
using System.Collections.Generic;

namespace Quiz29N.Data
{
    /// <summary>A proposal from a party's national program, rewritten blind (no names, slogans or hints).</summary>
    [Serializable]
    public class Proposal
    {
        /// <summary>Stable id, e.g. "viv-pp-03".</summary>
        public string id;
        /// <summary>Correct answer.</summary>
        public string partyId;
        /// <summary>One of <see cref="Topics.All"/>.</summary>
        public string topic;
        /// <summary>Text shown to the player, 120–220 characters.</summary>
        public string blindText;
        /// <summary>Short literal excerpt shown on reveal.</summary>
        public string sourceExcerpt;
        public string sourceUrl;
        public int sourcePage;
        /// <summary>1–3, set by editors and later recalibrated with real hit rates.</summary>
        public int difficulty;
        public string status;
        public int contentVersion;
    }

    /// <summary>Root object of proposals.json (JsonUtility cannot parse a top-level array).</summary>
    [Serializable]
    public class ProposalBank
    {
        public int contentVersion;
        /// <summary>True for placeholder data; the UI shows a "datos de prueba" banner.</summary>
        public bool isSample;
        public List<Proposal> proposals = new List<Proposal>();
    }
}
