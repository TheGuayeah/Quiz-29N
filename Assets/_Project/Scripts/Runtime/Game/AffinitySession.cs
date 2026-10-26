using System;
using System.Collections.Generic;
using System.Linq;
using Quiz29N.Data;

namespace Quiz29N.Game
{
    public class AffinityRound
    {
        public readonly string Topic;
        public readonly string Prompt;
        /// <summary>Blind options, the same number per party, in random order.</summary>
        public readonly IReadOnlyList<Proposal> Options;
        /// <summary>Null when the player picked "ninguna".</summary>
        public Proposal Choice { get; internal set; }
        public bool Answered { get; internal set; }

        public AffinityRound(string topic, string prompt, IReadOnlyList<Proposal> options)
        {
            Topic = topic;
            Prompt = prompt;
            Options = options;
        }
    }

    /// <summary>
    /// Afinidad: per topic, pick the preferred blind proposal (or none). Scores: +1 to the party of each pick,
    /// shown as % of questions. Computed and stored only on the device, never sent.
    /// </summary>
    public class AffinitySession
    {
        public readonly IReadOnlyList<AffinityRound> Rounds;
        readonly IList<string> partyIds;

        public int Index { get; private set; }
        public bool IsFinished => Index >= Rounds.Count;
        public AffinityRound Current => IsFinished ? null : Rounds[Index];

        public AffinitySession(IReadOnlyList<Proposal> pool, IReadOnlyList<AffinityQuestion> curated, IList<string> partyIds,
            int optionsPerParty, Random rng)
        {
            this.partyIds = partyIds;
            var rounds = curated != null && curated.Count > 0
                ? FromCurated(pool, curated, rng)
                : FromBank(pool, partyIds, optionsPerParty, rng);
            PartyOrderShuffler.Shuffle(rounds, rng);
            Rounds = rounds;
        }

        public static string DefaultPrompt(string topic) => $"¿Qué propuesta sobre {Topics.DisplayName(topic).ToLowerInvariant()} prefieres?";

        static List<AffinityRound> FromCurated(IReadOnlyList<Proposal> pool, IReadOnlyList<AffinityQuestion> curated, Random rng)
        {
            var byId = pool.ToDictionary(p => p.id);
            return curated
                .Select(q => new AffinityRound(q.topic, string.IsNullOrEmpty(q.prompt) ? DefaultPrompt(q.topic) : q.prompt,
                    PartyOrderShuffler.Shuffled(q.proposalIds.Select(id => byId[id]), rng)))
                .ToList();
        }

        /// <summary>One question per topic where every party has enough proposals; other topics are skipped for all.</summary>
        static List<AffinityRound> FromBank(IReadOnlyList<Proposal> pool, IList<string> partyIds, int optionsPerParty, Random rng)
        {
            var rounds = new List<AffinityRound>();
            if (partyIds.Count == 0 || optionsPerParty <= 0)
                return rounds;

            foreach (var topic in Topics.All)
            {
                var options = new List<Proposal>();
                var complete = true;
                foreach (var party in partyIds)
                {
                    var candidates = PartyOrderShuffler.Shuffled(pool.Where(p => p.topic == topic && p.partyId == party), rng);
                    if (candidates.Count < optionsPerParty)
                    {
                        complete = false;
                        break;
                    }
                    options.AddRange(candidates.Take(optionsPerParty));
                }
                if (!complete)
                    continue;
                PartyOrderShuffler.Shuffle(options, rng);
                rounds.Add(new AffinityRound(topic, DefaultPrompt(topic), options));
            }
            return rounds;
        }

        /// <param name="choice">The picked option, or null for "ninguna".</param>
        public void Choose(Proposal choice)
        {
            if (IsFinished)
                throw new InvalidOperationException("La partida ya ha terminado.");
            if (choice != null && !Current.Options.Contains(choice))
                throw new ArgumentException("La propuesta no está entre las opciones de esta pregunta.", nameof(choice));
            Current.Choice = choice;
            Current.Answered = true;
        }

        public void Next()
        {
            if (!Current.Answered)
                throw new InvalidOperationException("Hay que elegir antes de pasar a la siguiente.");
            Index++;
        }

        /// <summary>Share of questions whose pick belongs to each party, 0–100.</summary>
        public Dictionary<string, float> PercentByParty()
        {
            var result = partyIds.ToDictionary(id => id, _ => 0f);
            if (Rounds.Count == 0)
                return result;
            foreach (var round in Rounds)
            {
                if (round.Choice != null && result.ContainsKey(round.Choice.partyId))
                    result[round.Choice.partyId] += 100f / Rounds.Count;
            }
            return result;
        }
    }
}
