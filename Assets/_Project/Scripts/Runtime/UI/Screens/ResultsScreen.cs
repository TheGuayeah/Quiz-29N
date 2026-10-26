using Quiz29N.Data;
using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>Shared layout of the end-of-game summaries: details list, share and play again.</summary>
    public abstract class ResultsScreen : AppScreen
    {
        protected readonly ScrollView Details;
        readonly Label toast;

        protected ResultsScreen(AppController app, string title, bool canShare) : base(app)
        {
            Root = Ui.Load("Results");
            Q<Label>("title").text = title;
            Details = Q<ScrollView>("details");
            toast = Q<Label>("toast");
            Ui.SetVisible(toast, false);
            Q<Button>("back").clicked += OnBack;
            Q<Button>("again").clicked += PlayAgain;

            var share = Q<Button>("share");
            Ui.SetVisible(share, canShare);
            share.clicked += () =>
            {
                var copied = ShareService.Share(ShareText());
                if (!copied)
                    return;
                Ui.SetVisible(toast, true);
                Ui.After(toast, 2000, () => Ui.SetVisible(toast, false));
            };
        }

        public override MusicCue Music => MusicCue.Results;

        protected abstract void PlayAgain();

        protected virtual string ShareText() => "";

        protected string WithLink(string text) =>
            string.IsNullOrEmpty(App.Config.shareUrl) ? text : $"{text} {App.Config.shareUrl}";

        protected void AddHeadline(string text) => Details.Add(Ui.MakeLabel(text, "results__headline"));
        protected void AddSection(string text) => Details.Add(Ui.MakeLabel(text, "results__section"));
        protected void AddLine(string text) => Details.Add(Ui.MakeLabel(text, "results__line"));
        protected void AddNote(string text) => Details.Add(Ui.MakeLabel(text, "results__note"));

        /// <summary>A party chip followed by its value, e.g. hits per party. Chips share a fixed width so values align.</summary>
        protected void AddPartyLine(PartyDefinition party, string value)
        {
            var row = new VisualElement();
            row.AddToClassList("results__party-row");
            row.Add(Ui.MakePartyChip(party));
            row.Add(Ui.MakeLabel(value, "results__party-value"));
            Details.Add(row);
        }

        /// <summary>
        /// One row of a horizontal bar chart: party chip, a bar filled to <paramref name="percent"/> (0–100) in the
        /// party color, the value in text and an optional detail line under the bar.
        /// </summary>
        protected void AddPartyBar(PartyDefinition party, float percent, string detail)
        {
            var row = new VisualElement();
            row.AddToClassList("results__bar-row");
            row.Add(Ui.MakePartyChip(party, compact: true));

            var body = new VisualElement();
            body.AddToClassList("results__bar-body");
            var line = new VisualElement();
            line.AddToClassList("results__bar-line");
            var track = new VisualElement();
            track.AddToClassList("results__bar-track");
            var fill = new VisualElement();
            fill.AddToClassList("results__bar-fill");
            fill.style.width = Length.Percent(UnityEngine.Mathf.Clamp(percent, 0f, 100f));
            fill.style.backgroundColor = party.brandColor;
            track.Add(fill);
            line.Add(track);
            line.Add(Ui.MakeLabel($"{UnityEngine.Mathf.RoundToInt(percent)} %", "results__bar-value"));
            body.Add(line);
            if (!string.IsNullOrEmpty(detail))
                body.Add(Ui.MakeLabel(detail, "results__bar-detail"));

            row.Add(body);
            Details.Add(row);
        }

        /// <summary>A sentence mixing text and party chips, wrapped as one line.</summary>
        protected void AddRichLine(params object[] parts)
        {
            var row = new VisualElement();
            row.AddToClassList("results__rich");
            foreach (var part in parts)
                row.Add(part as VisualElement ?? Ui.MakeLabel(part.ToString(), "results__line"));
            Details.Add(row);
        }

        protected VisualElement Chip(string partyId) => Ui.MakePartyChip(App.Catalog, partyId);
    }
}
