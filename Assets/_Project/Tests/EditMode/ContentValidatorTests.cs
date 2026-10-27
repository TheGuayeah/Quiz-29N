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
        public void ValidateProposals_DraftsOnlyInPreview()
        {
            var bank = new ProposalBank { proposals = TestData.Bank(1, Topics.Housing) };
            bank.proposals.ForEach(p => p.status = ContentStatus.Draft);

            Assert.IsEmpty(ContentValidator.ValidateProposals(bank, TestData.Parties, new List<string>()));
            Assert.AreEqual(TestData.Parties.Length,
                ContentValidator.ValidateProposals(bank, TestData.Parties, new List<string>(), previewDrafts: true).Count);
        }

        [Test]
        public void PartiesWithProposals_KeepsTopicsWhenOnePartyHasNoProgram()
        {
            var bank = new ProposalBank { proposals = TestData.Bank(2, Topics.Housing, Topics.Health) };
            bank.proposals.RemoveAll(p => p.partyId == "salf");

            var warnings = new List<string>();
            var parties = ContentValidator.PartiesWithProposals(bank, TestData.Parties, warnings);
            var valid = ContentValidator.ValidateProposals(bank, parties, warnings);

            CollectionAssert.AreEqual(TestData.Parties.Where(id => id != "salf").ToList(), parties);
            Assert.AreEqual(20, valid.Count, "without the filter, levelling down would empty both topics");
            Assert.AreEqual(1, warnings.Count);
        }

        [Test]
        public void DraftProposalsFile_IsBalancedAndSourced()
        {
            var path = System.IO.Path.Combine(UnityEngine.Application.dataPath, "..", ContentService.DraftProposalsPath);
            Assume.That(System.IO.File.Exists(path), "no draft file in this checkout");
            var bank = UnityEngine.JsonUtility.FromJson<ProposalBank>(System.IO.File.ReadAllText(path));

            Assert.IsFalse(bank.isSample);
            Assert.IsTrue(bank.proposals.All(p => p.status == ContentStatus.Draft), "drafts stay draft until reviewed");
            // Programs cite their page; statements (SALF has no program) cite the author and date instead.
            foreach (var p in bank.proposals)
                Assert.IsTrue(!string.IsNullOrEmpty(p.sourceExcerpt) && !string.IsNullOrEmpty(p.sourceUrl)
                              && (p.IsStatement
                                  ? !string.IsNullOrEmpty(p.candidate) && System.DateTime.TryParseExact(p.madeOn, "yyyy-MM-dd",
                                        null, System.Globalization.DateTimeStyles.None, out _)
                                  : p.sourcePage > 0 && !string.IsNullOrEmpty(p.program)), p.id);
            CollectionAssert.AreEquivalent(TestData.Parties, bank.proposals.Select(p => p.partyId).Distinct());
            foreach (var topic in Topics.All)
            foreach (var party in TestData.Parties)
                Assert.AreEqual(3, bank.proposals.Count(p => p.topic == topic && p.partyId == party), $"{topic}/{party}");

            var warnings = new List<string>();
            var valid = ContentValidator.ValidateProposals(bank, TestData.Parties, warnings, previewDrafts: true);
            Assert.AreEqual(bank.proposals.Count, valid.Count);
            Assert.IsEmpty(warnings, string.Join("\n", warnings));
        }

        [Test]
        public void ValidateProposals_StatementNeedsAuthorAndDate()
        {
            var bank = new ProposalBank { proposals = TestData.Bank(1, Topics.Housing) };
            foreach (var p in bank.proposals)
            {
                p.sourceType = PastPromise.SourceStatement;
                p.candidate = "Portavoz";
                p.madeOn = "2026-01-01";
            }
            bank.proposals[0].madeOn = "";

            var warnings = new List<string>();
            var valid = ContentValidator.ValidateProposals(bank, TestData.Parties, warnings);

            Assert.IsFalse(valid.Any(p => p.topic == Topics.Housing), "the topic levels down without the undated statement");
            Assert.IsTrue(warnings.Any(w => w.Contains(bank.proposals[0].id)));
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

        [Test]
        public void ValidatePromises_DropsJustificationWithoutSource()
        {
            var sourced = TestData.Promise("pp", 1, PastPromise.VerdictBroken);
            sourced.justification = "Motivo";
            sourced.justificationSourceUrl = "https://example.org/motivo";
            var unsourced = TestData.Promise("psoe", 1, PastPromise.VerdictPartial);
            unsourced.justification = "Motivo sin fuente";
            var bank = new PromiseBank { promises = new List<PastPromise> { sourced, unsourced } };

            var warnings = new List<string>();
            var valid = ContentValidator.ValidatePromises(bank, TestData.Parties, warnings);

            Assert.AreEqual(2, valid.Count);
            Assert.IsTrue(valid[0].HasJustification);
            Assert.IsFalse(valid[1].HasJustification);
            Assert.AreEqual(1, warnings.Count);
        }

        [Test]
        public void ValidatePromises_DropsPartialVerdictWithoutClarification()
        {
            var clarified = TestData.Promise("pp", 1, PastPromise.VerdictPartial);
            var bare = TestData.Promise("psoe", 1, PastPromise.VerdictPartial);
            bare.verdictNote = " ";
            var bank = new PromiseBank { promises = new List<PastPromise> { clarified, bare } };

            var warnings = new List<string>();
            var valid = ContentValidator.ValidatePromises(bank, TestData.Parties, warnings);

            Assert.AreEqual(1, valid.Count);
            Assert.AreEqual("pp", valid[0].partyId);
            Assert.AreEqual(1, warnings.Count);
        }

        [Test]
        public void ValidatePromises_DraftsOnlyInPreview()
        {
            var draft = TestData.Promise("pp", 1, PastPromise.VerdictBroken);
            draft.status = ContentStatus.Draft;
            draft.verdictSourceUrl = "";
            var bank = new PromiseBank { promises = new List<PastPromise> { draft } };

            Assert.AreEqual(0, ContentValidator.ValidatePromises(bank, TestData.Parties, new List<string>()).Count);

            var warnings = new List<string>();
            var preview = ContentValidator.ValidatePromises(bank, TestData.Parties, warnings, previewDrafts: true);
            Assert.AreEqual(1, preview.Count, "the preview keeps the draft so it can be played");
            Assert.AreEqual(1, warnings.Count, "but still warns about the missing source");
        }

        [Test]
        public void ValidatePromises_RequiresAuthorForStatements()
        {
            var attributed = TestData.Promise("pp", 1, PastPromise.VerdictBroken);
            attributed.sourceType = PastPromise.SourceStatement;
            attributed.candidate = "Portavoz";
            var anonymous = TestData.Promise("psoe", 1, PastPromise.VerdictBroken);
            anonymous.sourceType = PastPromise.SourceStatement;
            var unknownType = TestData.Promise("vox", 1, PastPromise.VerdictBroken);
            unknownType.sourceType = "rumor";
            var bank = new PromiseBank { promises = new List<PastPromise> { attributed, anonymous, unknownType } };

            var warnings = new List<string>();
            var valid = ContentValidator.ValidatePromises(bank, TestData.Parties, warnings);

            Assert.AreEqual(1, valid.Count);
            Assert.IsTrue(valid[0].IsStatement);
            Assert.AreEqual(2, warnings.Count);
        }
    }
}
