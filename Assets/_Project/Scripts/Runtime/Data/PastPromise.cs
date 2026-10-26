using System;
using System.Collections.Generic;

namespace Quiz29N.Data
{
    /// <summary>
    /// A past promise for the Hipocresía mode. <c>kind = promise</c> asks whether it was kept;
    /// <c>kind = vote</c> asks whether a later parliamentary vote was coherent with it.
    /// </summary>
    [Serializable]
    public class PastPromise
    {
        public const string KindPromise = "promise";
        public const string KindVote = "vote";

        /// <summary>Kept (promise) or coherent vote (vote).</summary>
        public const string VerdictFulfilled = "fulfilled";
        /// <summary>Broken (promise) or vote against it (vote).</summary>
        public const string VerdictBroken = "broken";
        /// <summary>Partially kept, or abstention / split group vote.</summary>
        public const string VerdictPartial = "partial";

        public string id;
        public string partyId;
        /// <summary>Optional.</summary>
        public string candidate;
        public string text;
        public string madeOn;
        public string sourceUrl;
        public string verdict;
        public string verdictSourceUrl;
        public string status;
        public string kind;

        // Only when kind == vote. Only final-text or whole-bill votes, never isolated amendments.
        public string chamber;
        public string voteDate;
        public string initiative;
        /// <summary>sí, no, abstención, dividido.</summary>
        public string groupVote;
        public string voteUrl;

        public bool IsVote => kind == KindVote;

        public static bool IsValidVerdict(string verdict) =>
            verdict == VerdictFulfilled || verdict == VerdictBroken || verdict == VerdictPartial;
    }

    [Serializable]
    public class PromiseBank
    {
        public int contentVersion;
        public bool isSample;
        public List<PastPromise> promises = new List<PastPromise>();
    }
}
