using System.Collections.Generic;
using System.Linq;
using Quiz29N.Data;

namespace Quiz29N.Content
{
    /// <summary>
    /// Filters downloaded content down to what may be shown, and enforces the neutrality rules that
    /// can be checked mechanically: verified only, both sources present, same count per party and topic.
    /// </summary>
    public static class ContentValidator
    {
        public const int MinBlindTextLength = 120;
        public const int MaxBlindTextLength = 220;

        /// <param name="previewDrafts">Draft preview only (Editor, or a test build with drafts): also accepts entries that are not verified yet.</param>
        public static List<Proposal> ValidateProposals(ProposalBank bank, IList<string> partyIds, List<string> warnings,
            bool previewDrafts = false)
        {
            var result = new List<Proposal>();
            if (bank?.proposals == null)
                return result;

            var seen = new HashSet<string>();
            foreach (var p in bank.proposals)
            {
                if (p == null || !(p.status == ContentStatus.Verified || previewDrafts))
                    continue;
                if (string.IsNullOrEmpty(p.id) || !seen.Add(p.id))
                {
                    warnings.Add($"Propuesta sin id o duplicada: '{p.id}'.");
                    continue;
                }
                if (!partyIds.Contains(p.partyId) || !Topics.IsValid(p.topic))
                {
                    warnings.Add($"Propuesta {p.id}: partido '{p.partyId}' o tema '{p.topic}' desconocido.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(p.blindText) || string.IsNullOrEmpty(p.sourceUrl))
                {
                    warnings.Add($"Propuesta {p.id}: falta texto o fuente.");
                    continue;
                }
                // A statement must say who made it and when, so the reveal can attribute it.
                if (!PastPromise.IsValidSourceType(p.sourceType) ||
                    (p.IsStatement && (string.IsNullOrWhiteSpace(p.candidate) || string.IsNullOrWhiteSpace(p.madeOn))))
                {
                    warnings.Add($"Propuesta {p.id}: tipo de fuente no válido o declaración sin autor o fecha.");
                    continue;
                }
                var length = p.blindText.Length;
                if (length < MinBlindTextLength || length > MaxBlindTextLength)
                    warnings.Add($"Propuesta {p.id}: {length} caracteres (objetivo {MinBlindTextLength}–{MaxBlindTextLength}).");
                result.Add(p);
            }

            return EqualizeByTopic(result, partyIds, warnings);
        }

        /// <summary>
        /// Draft preview only: the parties that have at least one proposal in the bank. A party missing from the
        /// draft would otherwise empty every topic, because <see cref="EqualizeByTopic"/> levels down.
        /// </summary>
        public static List<string> PartiesWithProposals(ProposalBank bank, IList<string> partyIds, List<string> warnings)
        {
            var result = partyIds.Where(id => bank?.proposals != null && bank.proposals.Any(p => p?.partyId == id)).ToList();
            foreach (var id in partyIds.Except(result))
                warnings.Add($"Vista previa: {id} no tiene propuestas y queda fuera de Clásico, Por tema y A ciegas.");
            return result;
        }

        /// <summary>
        /// Keeps, for every topic, the same number of proposals for every party: the minimum across parties.
        /// A topic where one party has nothing ends up empty for everyone ("se iguala por abajo").
        /// </summary>
        public static List<Proposal> EqualizeByTopic(List<Proposal> proposals, IList<string> partyIds, List<string> warnings)
        {
            var result = new List<Proposal>();
            if (partyIds.Count == 0)
                return result;
            foreach (var topic in Topics.All)
            {
                var byParty = partyIds.ToDictionary(
                    id => id,
                    id => proposals.Where(p => p.topic == topic && p.partyId == id).OrderBy(p => p.id).ToList());
                var keep = byParty.Values.Min(list => list.Count);
                foreach (var pair in byParty)
                {
                    if (pair.Value.Count > keep)
                        warnings.Add($"Tema {topic}: {pair.Key} tiene {pair.Value.Count} propuestas, se usan {keep} para igualar.");
                    result.AddRange(pair.Value.Take(keep));
                }
            }
            return result;
        }

        public static List<AffinityQuestion> ValidateAffinity(AffinityBank bank, IReadOnlyList<Proposal> validProposals,
            IList<string> partyIds, List<string> warnings)
        {
            var result = new List<AffinityQuestion>();
            if (bank?.questions == null)
                return result;

            var byId = validProposals.ToDictionary(p => p.id);
            foreach (var q in bank.questions)
            {
                if (q?.proposalIds == null || q.proposalIds.Count == 0)
                    continue;
                if (q.proposalIds.Any(id => !byId.ContainsKey(id)))
                {
                    warnings.Add($"Pregunta de A ciegas {q.id}: usa propuestas no verificadas o inexistentes.");
                    continue;
                }
                var counts = partyIds.Select(party => q.proposalIds.Count(id => byId[id].partyId == party)).ToList();
                if (counts.Distinct().Count() != 1 || counts[0] == 0)
                {
                    warnings.Add($"Pregunta de A ciegas {q.id}: no tiene el mismo número de opciones por partido.");
                    continue;
                }
                result.Add(q);
            }
            return result;
        }

        /// <param name="previewDrafts">
        /// Draft preview only: also accepts unreviewed entries and keeps the ones that still miss a source or the
        /// vote record, with a warning, so the real drafts can be played before the double review.
        /// </param>
        public static List<PastPromise> ValidatePromises(PromiseBank bank, IList<string> partyIds, List<string> warnings,
            bool previewDrafts = false)
        {
            var result = new List<PastPromise>();
            if (bank?.promises == null)
                return result;

            foreach (var p in bank.promises)
            {
                if (p == null || !(p.status == ContentStatus.Verified || previewDrafts))
                    continue;
                if (!partyIds.Contains(p.partyId) || !PastPromise.IsValidVerdict(p.verdict) || string.IsNullOrWhiteSpace(p.text))
                {
                    warnings.Add($"Promesa {p.id}: partido, veredicto o texto no válido.");
                    continue;
                }
                // No promise is published without both sources.
                if (string.IsNullOrEmpty(p.sourceUrl) || string.IsNullOrEmpty(p.verdictSourceUrl))
                {
                    warnings.Add($"Promesa {p.id}: faltan las dos fuentes.");
                    if (!previewDrafts)
                        continue;
                }
                // A statement must say who made it, so the reveal can attribute it.
                if (!PastPromise.IsValidSourceType(p.sourceType) || (p.IsStatement && string.IsNullOrWhiteSpace(p.candidate)))
                {
                    warnings.Add($"Promesa {p.id}: tipo de fuente no válido o declaración sin autor.");
                    continue;
                }
                if (p.IsVote && (string.IsNullOrEmpty(p.voteUrl) || string.IsNullOrEmpty(p.chamber) || string.IsNullOrEmpty(p.voteDate)))
                {
                    warnings.Add($"Promesa {p.id}: ronda de voto sin cámara, fecha o registro oficial.");
                    if (!previewDrafts || string.IsNullOrEmpty(p.chamber) || string.IsNullOrEmpty(p.voteDate))
                        continue;
                }
                // "A medias" alone does not say which half: a partial verdict always carries its clarification.
                if (p.verdict == PastPromise.VerdictPartial && string.IsNullOrWhiteSpace(p.verdictNote))
                {
                    warnings.Add($"Promesa {p.id}: veredicto «a medias» sin aclaración.");
                    if (!previewDrafts)
                        continue;
                }
                // A justification is a claim too: without its source it is not shown.
                if (!string.IsNullOrWhiteSpace(p.justification) && string.IsNullOrEmpty(p.justificationSourceUrl))
                {
                    warnings.Add($"Promesa {p.id}: justificación sin fuente, no se mostrará.");
                    p.justification = null;
                }
                result.Add(p);
            }
            return result;
        }
    }
}
