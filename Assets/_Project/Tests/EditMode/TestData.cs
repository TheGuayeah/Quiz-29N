using System.Collections.Generic;
using Quiz29N.Data;

namespace Quiz29N.Tests
{
    static class TestData
    {
        public static readonly string[] Parties = { "pp", "psoe", "vox", "fa", "podemos", "salf" };

        public static Proposal Proposal(string party, string topic, int n, string status = ContentStatus.Verified) => new Proposal
        {
            id = $"{topic}-{party}-{n:00}",
            partyId = party,
            topic = topic,
            blindText = new string('x', 150),
            sourceUrl = "https://example.org",
            sourcePage = n,
            status = status,
        };

        /// <summary><paramref name="perParty"/> proposals for every party in every listed topic.</summary>
        public static List<Proposal> Bank(int perParty, params string[] topics)
        {
            var list = new List<Proposal>();
            foreach (var topic in topics)
                foreach (var party in Parties)
                    for (var n = 1; n <= perParty; n++)
                        list.Add(Proposal(party, topic, n));
            return list;
        }

        public static PastPromise Promise(string party, int n, string verdict = PastPromise.VerdictFulfilled) => new PastPromise
        {
            id = $"pro-{party}-{n:00}",
            partyId = party,
            text = "Promesa",
            sourceUrl = "https://example.org/a",
            verdict = verdict,
            verdictSourceUrl = "https://example.org/b",
            verdictNote = verdict == PastPromise.VerdictPartial ? "Aclaración" : null,
            status = ContentStatus.Verified,
            kind = PastPromise.KindPromise,
        };
    }
}
