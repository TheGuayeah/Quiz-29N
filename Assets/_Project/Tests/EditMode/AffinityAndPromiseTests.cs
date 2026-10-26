using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Quiz29N.Data;
using Quiz29N.Game;

namespace Quiz29N.Tests
{
    public class AffinityAndPromiseTests
    {
        [Test]
        public void Affinity_EachQuestionHasSameOptionsPerParty()
        {
            var pool = TestData.Bank(5, Topics.Housing, Topics.Health);

            var session = new AffinitySession(pool, null, TestData.Parties, 3, new Random(4));

            Assert.AreEqual(2, session.Rounds.Count);
            foreach (var round in session.Rounds)
            {
                Assert.AreEqual(18, round.Options.Count);
                foreach (var party in TestData.Parties)
                    Assert.AreEqual(3, round.Options.Count(p => p.partyId == party));
            }
        }

        [Test]
        public void Affinity_SkipsTopicsWhereAPartyLacksOptions()
        {
            var pool = TestData.Bank(3, Topics.Housing, Topics.Health);
            pool.RemoveAll(p => p.partyId == "pp" && p.topic == Topics.Health && p.id.EndsWith("03"));

            var session = new AffinitySession(pool, null, TestData.Parties, 3, new Random(4));

            Assert.AreEqual(1, session.Rounds.Count);
            Assert.AreEqual(Topics.Housing, session.Rounds[0].Topic);
        }

        [Test]
        public void Affinity_PercentByPartyCountsPicks()
        {
            var pool = TestData.Bank(1, Topics.Housing, Topics.Health);
            var session = new AffinitySession(pool, null, TestData.Parties, 1, new Random(5));

            session.Choose(session.Current.Options.First(p => p.partyId == "vox"));
            session.Next();
            session.Choose(null);
            session.Next();

            var percents = session.PercentByParty();
            Assert.AreEqual(50f, percents["vox"], 0.01f);
            Assert.AreEqual(0f, percents["pp"], 0.01f);
            Assert.IsTrue(session.IsFinished);
        }

        [Test]
        public void Promise_TakesAtMostPerPartyAndScoresHits()
        {
            var pool = new List<PastPromise>();
            foreach (var party in TestData.Parties)
                for (var n = 1; n <= 5; n++)
                    pool.Add(TestData.Promise(party, n, PastPromise.VerdictBroken));

            var session = new PromiseSession(pool, TestData.Parties, 3, new Random(6));

            Assert.AreEqual(18, session.Rounds.Count);
            Assert.IsTrue(session.Answer(PastPromise.VerdictBroken));
            session.Next();
            Assert.IsFalse(session.Answer(PastPromise.VerdictFulfilled));
            Assert.AreEqual(1, session.Hits);
            Assert.AreEqual(3, session.BalanceByParty()["pp"].Broken);
        }

        [Test]
        public void Promise_HonestyCountsKeptFullyAndPartialHalf()
        {
            Assert.AreEqual(50f, new PromiseSession.Balance(1, 1, 0).HonestyPercent, 0.01f);
            Assert.AreEqual(50f, new PromiseSession.Balance(0, 1, 2).HonestyPercent, 0.01f);
            Assert.AreEqual(100f, new PromiseSession.Balance(3, 0, 0).HonestyPercent, 0.01f);
            Assert.AreEqual(0f, new PromiseSession.Balance(0, 3, 0).HonestyPercent, 0.01f);
            Assert.AreEqual(0f, new PromiseSession.Balance(0, 0, 0).HonestyPercent, 0.01f);
        }
    }
}
