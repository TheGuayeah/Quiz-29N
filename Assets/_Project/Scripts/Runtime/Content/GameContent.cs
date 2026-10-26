using System.Collections.Generic;
using Quiz29N.Data;

namespace Quiz29N.Content
{
    /// <summary>Validated, verified-only content ready for the game modes (except the Editor draft preview).</summary>
    public class GameContent
    {
        public readonly List<Proposal> Proposals;
        public readonly List<AffinityQuestion> AffinityQuestions;
        public readonly List<PastPromise> Promises;
        /// <summary>True when any loaded file is placeholder data.</summary>
        public readonly bool IsSample;
        public readonly int ContentVersion;
        public readonly List<string> Warnings;
        /// <summary>
        /// Parties that take part in Clásico, Por tema and Afinidad: all of them, except in the Editor draft preview,
        /// where a party without any proposal is left out.
        /// </summary>
        public readonly IReadOnlyList<string> ProposalPartyIds;
        /// <summary>Editor only: the proposal modes play the unverified drafts (QuizConfig.previewDraftProposals).</summary>
        public readonly bool HasDraftProposals;
        /// <summary>Editor only: Hipocresía plays the unverified draft promises (QuizConfig.previewDraftPromises).</summary>
        public readonly bool HasDraftPromises;

        public bool IsDraftPreview => HasDraftProposals || HasDraftPromises;

        public GameContent(List<Proposal> proposals, List<AffinityQuestion> affinityQuestions, List<PastPromise> promises,
            bool isSample, int contentVersion, List<string> warnings, IReadOnlyList<string> proposalPartyIds,
            bool hasDraftProposals = false, bool hasDraftPromises = false)
        {
            Proposals = proposals;
            AffinityQuestions = affinityQuestions;
            Promises = promises;
            IsSample = isSample;
            ContentVersion = contentVersion;
            Warnings = warnings;
            ProposalPartyIds = proposalPartyIds;
            HasDraftProposals = hasDraftProposals;
            HasDraftPromises = hasDraftPromises;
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
