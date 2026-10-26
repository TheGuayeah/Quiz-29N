using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Quiz29N.Content;
using Quiz29N.Data;

namespace Quiz29N.Tests
{
    public class ContentValidatorTests
    {
        [Test]
        public void ValidateProposals_DropsUnverifiedAndUnknown()
        {
            var bank = new ProposalBank { proposals = TestData.Bank(1, Topics.Housing) };
            bank.proposals.Add(TestData.Proposal("pp", Topics.Housing, 9, ContentStatus.Draft));
            bank.proposals.Add(TestData.Proposal("otro", Topics.Housing, 1));
            bank.proposals.Add(TestData.Proposal("pp", "deportes", 1));

            var valid = ContentValidator.ValidateProposals(bank, TestData.Parties, new List<string>());

            Assert.AreEqual(TestData.Parties.Length, valid.Count);
            Assert.IsTrue(valid.All(p => p.status == ContentStatus.Verified));
        }

        [Test]
        public void EqualizeByTopic_LevelsDownToTheSmallestParty()
        {
            var proposals = TestData.Bank(3, Topics.Housing);
            proposals.RemoveAll(p => p.partyId == "salf" && p.id.EndsWith("03"));

            var warnings = new List<string>();
            var result = ContentValidator.EqualizeByTopic(proposals, TestData.Parties, warnings);

            foreach (var party in TestData.Parties)
                Assert.AreEqual(2, result.Count(p => p.partyId == party));
            Assert.IsNotEmpty(warnings);
        }

        [Test]
        public void EqualizeByTopic_EmptiesTopicWhenOnePartyHasNothing()
        {
            var proposals = TestData.Bank(2, Topics.Housing, Topics.Health);
            proposals.RemoveAll(p => p.partyId == "vox" && p.topic == Topics.Health);

            var result = ContentValidator.EqualizeByTopic(proposals, TestData.Parties, new List<string>());

            Assert.IsFalse(result.Any(p => p.topic == Topics.Health));
            Assert.AreEqual(12, result.Count(p => p.topic == Topics.Housing));
        }

        [Test]
        public void ValidatePromises_RequiresBothSources()
        {
            var missing = TestData.Promise("pp", 1);
            missing.verdictSourceUrl = "";
            var bank = new PromiseBank { promises = new List<PastPromise> { TestData.Promise("pp", 2), missing } };

            var valid = ContentValidator.ValidatePromises(bank, TestData.Parties, new List<string>());

            Assert.AreEqual(1, valid.Count);
        }

        [Test]
        public void ValidateAffinity_RejectsUnequalOptions()
        {
            var proposals = TestData.Bank(1, Topics.Housing);
            var balanced = new AffinityQuestion { id = "a", topic = Topics.Housing, proposalIds = proposals.Select(p => p.id).ToList() };
            var unbalanced = new AffinityQuestion { id = "b", topic = Topics.Housing, proposalIds = proposals.Skip(1).Select(p => p.id).ToList() };
            var bank = new AffinityBank { questions = new List<AffinityQuestion> { balanced, unbalanced } };

            var valid = ContentValidator.ValidateAffinity(bank, proposals, TestData.Parties, new List<string>());

            Assert.AreEqual(1, valid.Count);
            Assert.AreEqual("a", valid[0].id);
        }
    }
}
