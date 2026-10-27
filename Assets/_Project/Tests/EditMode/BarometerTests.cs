using System.Linq;
using NUnit.Framework;
using Quiz29N.Game;
using Quiz29N.UI;

namespace Quiz29N.Tests
{
    public class BarometerTests
    {
        static readonly string[] Others = { "ERC", "Junts", "PNV" };

        static BarometerSession Session(params (string id, int seats)[] split)
        {
            var session = new BarometerSession(TestData.Parties, Others);
            foreach (var (id, seats) in split)
                session.Seats.Set(id, seats);
            return session;
        }

        [Test]
        public void SeatCounter_StartsAtZeroAndNeverGoesOver350()
        {
            var session = Session();
            var seats = session.Seats;

            Assert.AreEqual(0, seats.Total, "no poll is ever preloaded");
            Assert.IsFalse(seats.IsComplete);

            seats.Set("pp", 200);
            Assert.AreEqual(150, seats.Set("psoe", 400), "clamped to what is left");
            Assert.IsTrue(seats.IsComplete);
            Assert.AreEqual(0, seats.Set(SeatCounter.OthersId, 10));
            Assert.AreEqual(0, seats.Set("vox", -5));
        }

        [Test]
        public void SeatCounter_SplittingOthersStartsEachAtZeroAndJoiningKeepsTheSum()
        {
            var seats = Session(("pp", 300), (SeatCounter.OthersId, 50)).Seats;

            seats.SetSplitOthers(true);
            Assert.AreEqual(300, seats.Total);
            CollectionAssert.AreEqual(TestData.Parties.Concat(Others), seats.Blocs);
            seats.Set("ERC", 30);
            seats.Set("PNV", 20);
            Assert.AreEqual(50, seats.Get(SeatCounter.OthersId));

            seats.SetSplitOthers(false);
            Assert.AreEqual(350, seats.Total);
            Assert.AreEqual(50, seats.Get(SeatCounter.OthersId));
        }

        [Test]
        public void PactBuilder_StartsInAbstentionAndCountsBothRounds()
        {
            var session = Session(("pp", 150), ("psoe", 120), ("vox", 40), (SeatCounter.OthersId, 40));
            var pact = session.Pact;

            Assert.IsTrue(pact.Voters.All(id => pact.Get(id) == PactVote.Abstain));
            Assert.AreEqual(350, pact.Abstain);

            pact.Set("pp", PactVote.Yes);
            pact.Set("vox", PactVote.Yes);
            pact.Set("psoe", PactVote.No);
            Assert.AreEqual(190, pact.Yes);
            Assert.IsTrue(pact.Passes(InvestitureRound.First));

            pact.Set("vox", PactVote.Abstain);
            Assert.IsFalse(pact.Passes(InvestitureRound.First), "150 yes is short of 176");
            Assert.IsTrue(pact.Passes(InvestitureRound.Second), "150 yes against 120 no");
        }

        [Test]
        public void HemicycleLayout_PlacesEverySeatOnceFromLeftToRight()
        {
            var seats = HemicycleView.Layout(SeatCounter.TotalSeats);

            Assert.AreEqual(SeatCounter.TotalSeats, seats.Count);
            for (var i = 1; i < seats.Count; i++)
                Assert.GreaterOrEqual(seats[i - 1].Angle, seats[i].Angle, "ordered from the left (180°) to the right (0°)");
            Assert.IsTrue(seats.All(s => s.Radius > 0f && s.Radius <= 1f));
        }
    }
}
