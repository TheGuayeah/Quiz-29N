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

        /// <summary>The promise comes from an election program (2023 general or 2024 European). Default when empty.</summary>
        public const string SourceProgram = "program";
        /// <summary>A public statement with a verifiable record (video, transcript, Diario de Sesiones, literal quote in the press).</summary>
        public const string SourceStatement = "statement";

        public string id;
        public string partyId;
        /// <summary>Optional for program promises; for statements, who said it (required).</summary>
        public string candidate;
        public string text;
        public string madeOn;
        public string sourceUrl;
        /// <summary>program (default) or statement.</summary>
        public string sourceType;
        public string verdict;
        public string verdictSourceUrl;
        /// <summary>
        /// Short, neutral clarification shown under the verdict: what was done and what was not. It comes from the
        /// verdict source. Required for partial verdicts, optional for the others.
        /// </summary>
        public string verdictNote;
        public string status;
        public string kind;

        // Only when kind == vote. Only final-text or whole-bill votes, never isolated amendments.
        public string chamber;
        public string voteDate;
        public string initiative;
        /// <summary>sí, no, abstención, dividido.</summary>
        public string groupVote;
        public string voteUrl;

        // Optional, only shown for broken or partial verdicts: the reason the party or candidate gave, quoted
        // briefly, and where they gave it. Without a source the validator drops it.
        public string justification;
        public string justificationSourceUrl;

        public bool IsVote => kind == KindVote;

        public bool IsStatement => sourceType == SourceStatement;

        public static bool IsValidSourceType(string sourceType) =>
            string.IsNullOrEmpty(sourceType) || sourceType == SourceProgram || sourceType == SourceStatement;

        public bool HasJustification =>
            verdict != VerdictFulfilled && !string.IsNullOrWhiteSpace(justification) && !string.IsNullOrEmpty(justificationSourceUrl);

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
