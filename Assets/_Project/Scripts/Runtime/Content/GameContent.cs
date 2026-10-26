using System.Collections.Generic;
using Quiz29N.Data;

namespace Quiz29N.Content
{
    /// <summary>Validated, verified-only content ready for the game modes.</summary>
    public class GameContent
    {
        public readonly List<Proposal> Proposals;
        public readonly List<AffinityQuestion> AffinityQuestions;
        public readonly List<PastPromise> Promises;
        /// <summary>True when any loaded file is placeholder data.</summary>
        public readonly bool IsSample;
        public readonly int ContentVersion;
        public readonly List<string> Warnings;

        public GameContent(List<Proposal> proposals, List<AffinityQuestion> affinityQuestions, List<PastPromise> promises,
            bool isSample, int contentVersion, List<string> warnings)
        {
            Proposals = proposals;
            AffinityQuestions = affinityQuestions;
            Promises = promises;
            IsSample = isSample;
            ContentVersion = contentVersion;
            Warnings = warnings;
        }

        public Proposal FindProposal(string id)
        {
            foreach (var proposal in Proposals)
            {
                if (proposal.id == id)
                    return proposal;
            }
            return null;
        }

        public int CountProposals(string partyId)
        {
            var count = 0;
            foreach (var proposal in Proposals)
            {
                if (proposal.partyId == partyId)
                    count++;
            }
            return count;
        }
    }
}
