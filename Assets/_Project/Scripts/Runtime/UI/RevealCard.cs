using System;
using Quiz29N.Data;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// The proposal card. Front: topic chip and blind text. Back (after a flip): party, short literal
    /// excerpt, "Programa, pág. N" (or the author and date of a public statement), link to the source and "Reportar propuesta".
    /// </summary>
    public class RevealCard
    {
        const long FlipHalfMs = 160;

        public readonly VisualElement Root;
        readonly Label topic;
        readonly Label text;
        readonly VisualElement back;
        readonly Label verdict;
        readonly Label party;
        readonly Label excerpt;
        readonly Label page;
        readonly Button source;
        readonly Button report;

        Proposal proposal;

        public RevealCard(string reportUrl)
        {
            Root = new VisualElement();
            Root.AddToClassList("card");

            topic = Ui.MakeLabel("", "chip");
            text = Ui.MakeLabel("", "card__text");
            Root.Add(topic);
            Root.Add(text);

            back = new VisualElement();
            back.AddToClassList("card__back");
            verdict = Ui.MakeLabel("", "card__verdict");
            party = Ui.MakeLabel("", "card__party");
            excerpt = Ui.MakeLabel("", "card__excerpt");
            page = Ui.MakeLabel("", "card__page");
            var links = new VisualElement();
            links.AddToClassList("card__links");
            source = Ui.MakeButton("VER FUENTE", () => Ui.OpenUrl(proposal?.sourceUrl), "btn", "btn--small");
            report = Ui.MakeButton("REPORTAR PROPUESTA", () =>
                Ui.OpenUrl($"{reportUrl}{(reportUrl.Contains("?") ? "&" : "?")}id={Uri.EscapeDataString(proposal?.id ?? "")}"),
                "btn", "btn--small", "btn--ghost");
            Ui.SetVisible(report, !string.IsNullOrEmpty(reportUrl));
            links.Add(source);
            links.Add(report);
            back.Add(verdict);
            back.Add(party);
            back.Add(excerpt);
            back.Add(page);
            back.Add(links);
            Root.Add(back);
        }

        public void ShowFront(Proposal value)
        {
            proposal = value;
            topic.text = Topics.DisplayName(value.topic).ToUpperInvariant();
            text.text = value.blindText;
            Ui.SetVisible(text, true);
            Ui.SetVisible(back, false);
            Root.RemoveFromClassList("card--revealed");
        }

        public void Reveal(PartyDefinition partyDefinition, bool correct, int points)
        {
            Root.AddToClassList("card--flipping");
            Ui.After(Root, FlipHalfMs, () =>
            {
                verdict.text = correct ? $"¡ACIERTO!  +{points}" : "¡FALLO!";
                verdict.EnableInClassList("card__verdict--hit", correct);
                verdict.EnableInClassList("card__verdict--miss", !correct);
                party.text = partyDefinition != null ? partyDefinition.displayName.ToUpperInvariant() : proposal.partyId;
                // The text stays white with a shadow (.card__party--brand); only the background is the party's.
                party.EnableInClassList("card__party--brand", partyDefinition != null);
                if (partyDefinition != null)
                    party.style.backgroundColor = partyDefinition.brandColor;
                excerpt.text = string.IsNullOrEmpty(proposal.sourceExcerpt) ? "" : $"«{proposal.sourceExcerpt}»";
                if (proposal.IsStatement)
                    page.text = $"Declaración pública · {proposal.candidate} · {proposal.madeOn}";
                else
                {
                    var program = string.IsNullOrEmpty(proposal.program) ? "Programa" : proposal.program;
                    page.text = proposal.sourcePage > 0 ? $"{program}, pág. {proposal.sourcePage}" : program;
                }
                if (proposal.status != ContentStatus.Verified)
                    page.text += " · BORRADOR";
                Ui.SetVisible(text, false);
                Ui.SetVisible(back, true);
                Root.AddToClassList("card--revealed");
                Root.RemoveFromClassList("card--flipping");
            });
        }
    }
}
