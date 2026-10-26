using System;
using System.Linq;
using NUnit.Framework;
using Quiz29N.Data;
using Quiz29N.Game;

namespace Quiz29N.Tests
{
    public class QuizSessionTests
    {
        [TestCase(0, 0)]
        [TestCase(1, 100)]
        [TestCase(2, 120)]
        [TestCase(6, 200)]
        [TestCase(10, 200)]
        public void PointsFor_AddsStreakBonusUpToCap(int streak, int expected)
        {
            Assert.AreEqual(expected, ScoreRules.PointsFor(streak));
        }

        [Test]
        public void PickRounds_PrefersProposalsNotSeenRecently()
        {
            var pool = TestData.Bank(2, Topics.Housing);
            var recent = pool.Take(6).Select(p => p.id).ToList();

            var rounds = QuizSession.PickRounds(pool, recent, null, 6, new Random(1));

            Assert.AreEqual(6, rounds.Count);
            Assert.IsFalse(rounds.Any(p => recent.Contains(p.id)));
        }

        [Test]
        public void PickRounds_FillsFromSeenWhenFreshRunOut()
        {
            var pool = TestData.Bank(1, Topics.Housing);
            var recent = pool.Select(p => p.id).ToList();

            var rounds = QuizSession.PickRounds(pool, recent, null, 12, new Random(1));

            Assert.AreEqual(pool.Count, rounds.Count);
        }

        [Test]
        public void PickRounds_ByTopicOnlyUsesThatTopic()
        {
            var pool = TestData.Bank(2, Topics.Housing, Topics.Health);

            var rounds = QuizSession.PickRounds(pool, Array.Empty<string>(), Topics.Health, 12, new Random(3));

            Assert.AreEqual(12, rounds.Count);
            Assert.IsTrue(rounds.All(p => p.topic == Topics.Health));
        }

        [Test]
        public void Answer_TracksScoreStreakAndConfusions()
        {
            var session = new QuizSession(TestData.Bank(1, Topics.Housing), Array.Empty<string>(), null, 3, new Random(2));

            var first = session.Answer(session.Current.partyId);
            session.Next();
            var second = session.Answer(session.Current.partyId);
            session.Next();
            var actual = session.Current.partyId;
            var wrong = TestData.Parties.First(p => p != actual);
            var third = session.Answer(wrong);
            session.Next();

            Assert.AreEqual(100, first.Points);
            Assert.AreEqual(120, second.Points);
            Assert.IsFalse(third.IsCorrect);
            Assert.AreEqual(220, session.Score);
            Assert.AreEqual(2, session.Hits);
            Assert.AreEqual(2, session.BestStreak);
            Assert.AreEqual(0, session.Streak);
            Assert.AreEqual(1, session.Confusions.Count(actual, wrong));
            Assert.IsTrue(session.IsFinished);
        }

        [Test]
        public void Answer_TwiceInSameRoundThrows()
        {
            var session = new QuizSession(TestData.Bank(1, Topics.Housing), Array.Empty<string>(), null, 2, new Random(2));
            session.Answer("pp");
            Assert.Throws<InvalidOperationException>(() => session.Answer("pp"));
        }

        [Test]
        public void ConfusionMatrix_MergesBothDirections()
        {
            var matrix = new ConfusionMatrix();
            matrix.Record("psoe", "fa");
            matrix.Record("fa", "psoe");
            matrix.Record("pp", "vox");

            var top = matrix.TopPairs(5);

            Assert.AreEqual(2, top.Count);
            Assert.AreEqual(2, top[0].Count);
            Assert.AreEqual("fa", top[0].PartyA);
            Assert.AreEqual("psoe", top[0].PartyB);
        }

        [Test]
        public void Shuffle_KeepsAllItems()
        {
            var shuffled = PartyOrderShuffler.Shuffled(TestData.Parties, new Random(7));
            CollectionAssert.AreEquivalent(TestData.Parties, shuffled);
        }
    }
}
