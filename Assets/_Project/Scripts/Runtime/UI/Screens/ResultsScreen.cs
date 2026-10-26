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
    }
}
