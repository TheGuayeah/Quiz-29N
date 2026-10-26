using System;
using System.Collections.Generic;
using System.Linq;
using Quiz29N.Data;

namespace Quiz29N.Game
{
    public readonly struct RoundOutcome
    {
        public readonly bool IsCorrect;
        public readonly int Points;
        public readonly int Streak;
        public readonly string CorrectPartyId;
        public readonly string ChosenPartyId;

        public RoundOutcome(bool isCorrect, int points, int streak, string correctPartyId, string chosenPartyId)
        {
            IsCorrect = isCorrect;
            Points = points;
            Streak = streak;
            CorrectPartyId = correctPartyId;
            ChosenPartyId = chosenPartyId;
        }
    }

    /// <summary>A Clásico (any topic) or Por tema (one topic) game: N random proposals, score, streak, mix-ups.</summary>
    public class QuizSession
    {
        /// <summary>Null in Clásico.</summary>
        public readonly string Topic;
        public readonly IReadOnlyList<Proposal> Rounds;
        public readonly ConfusionMatrix Confusions = new ConfusionMatrix();

        readonly Dictionary<string, int> shownByParty = new Dictionary<string, int>();
        readonly Dictionary<string, int> hitsByParty = new Dictionary<string, int>();

        public int Index { get; private set; }
        public int Score { get; private set; }
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        public int Hits { get; private set; }
        public bool HasAnsweredCurrent { get; private set; }

        public bool IsFinished => Index >= Rounds.Count;
        public Proposal Current => IsFinished ? null : Rounds[Index];

        public QuizSession(IReadOnlyList<Proposal> pool, ICollection<string> recentlySeen, string topic, int roundCount, Random rng)
        {
            Topic = topic;
            Rounds = PickRounds(pool, recentlySeen, topic, roundCount, rng);
        }

        /// <summary>Random proposals of the topic (or all), preferring ones not seen in the player's last games.</summary>
        public static List<Proposal> PickRounds(IReadOnlyList<Proposal> pool, ICollection<string> recentlySeen, string topic,
            int count, Random rng)
        {
            var candidates = pool.Where(p => topic == null || p.topic == topic).ToList();
            var fresh = PartyOrderShuffler.Shuffled(candidates.Where(p => !recentlySeen.Contains(p.id)), rng);
            var seen = PartyOrderShuffler.Shuffled(candidates.Where(p => recentlySeen.Contains(p.id)), rng);
            return fresh.Concat(seen).Take(count).ToList();
        }

        public RoundOutcome Answer(string partyId)
        {
            if (IsFinished || HasAnsweredCurrent)
                throw new InvalidOperationException("La ronda actual ya tiene respuesta.");

            HasAnsweredCurrent = true;
            var correctParty = Current.partyId;
            Increment(shownByParty, correctParty);

            var isCorrect = partyId == correctParty;
            var points = 0;
            if (isCorrect)
            {
                Streak++;
                BestStreak = Math.Max(BestStreak, Streak);
                Hits++;
                Increment(hitsByParty, correctParty);
                points = ScoreRules.PointsFor(Streak);
                Score += points;
            }
            else
            {
                Streak = 0;
                Confusions.Record(correctParty, partyId);
            }
            return new RoundOutcome(isCorrect, points, Streak, correctParty, partyId);
        }

        public void Next()
        {
            if (!HasAnsweredCurrent)
                throw new InvalidOperationException("Hay que responder antes de pasar a la siguiente.");
            Index++;
            HasAnsweredCurrent = false;
        }

        public int ShownFor(string partyId) => shownByParty.TryGetValue(partyId, out var n) ? n : 0;
        public int HitsFor(string partyId) => hitsByParty.TryGetValue(partyId, out var n) ? n : 0;

        static void Increment(Dictionary<string, int> map, string key)
        {
            map.TryGetValue(key, out var n);
            map[key] = n + 1;
        }
    }
}
