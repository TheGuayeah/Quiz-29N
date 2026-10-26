using Quiz29N.Data;
using Quiz29N.Game;
using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>
    /// Hipocresía: neutral verdict buttons (no party colors). Promise rounds ask Cumplida / No cumplida / A medias;
    /// vote rounds ask Coherente / Incoherente / A medias. The reveal always links to the verdict's source.
    /// </summary>
    public class PromiseScreen : AppScreen
    {
        // Silence during rounds, so the player reads in peace.
        public override MusicCue Music => MusicCue.Game;

        readonly PromiseSession session;
        readonly Label progress;
        readonly Label hits;
        readonly Label kind;
        readonly Label who;
        readonly Label text;
        readonly Label madeOn;
        readonly Label vote;
        readonly VisualElement reveal;
        readonly Label verdict;
        readonly Label groupVote;
        readonly VisualElement verdicts;
        readonly Button fulfilled;
        readonly Button broken;
        readonly Button partial;
        readonly Button next;

        public PromiseScreen(AppController app, PromiseSession session) : base(app)
        {
            this.session = session;
            Root = Ui.Load("Promise");
            progress = Q<Label>("progress");
            hits = Q<Label>("hits");
            kind = Q<Label>("kind");
            who = Q<Label>("who");
            text = Q<Label>("text");
            madeOn = Q<Label>("made-on");
            vote = Q<Label>("vote");
            reveal = Q<VisualElement>("reveal");
            verdict = Q<Label>("verdict");
            groupVote = Q<Label>("group-vote");
            verdicts = Q<VisualElement>("verdicts");
            fulfilled = Q<Button>("verdict-fulfilled");
            broken = Q<Button>("verdict-broken");
            partial = Q<Button>("verdict-partial");
            next = Q<Button>("next");

            Q<Button>("back").clicked += OnBack;
            fulfilled.clicked += () => OnVerdict(PastPromise.VerdictFulfilled);
            broken.clicked += () => OnVerdict(PastPromise.VerdictBroken);
            partial.clicked += () => OnVerdict(PastPromise.VerdictPartial);
            Q<Button>("promise-source").clicked += () => Ui.OpenUrl(session.Current?.sourceUrl);
            Q<Button>("verdict-source").clicked += () =>
                Ui.OpenUrl(session.Current == null ? null : session.Current.IsVote ? session.Current.voteUrl : session.Current.verdictSourceUrl);
            next.clicked += OnNext;

            if (session.Rounds.Count == 0)
            {
                Ui.After(Root, 0, app.ShowHome);
                return;
            }
            ShowRound();
        }

        static string VerdictName(PastPromise promise, string value)
        {
            switch (value)
            {
                case PastPromise.VerdictFulfilled: return promise.IsVote ? "COHERENTE" : "CUMPLIDA";
                case PastPromise.VerdictBroken: return promise.IsVote ? "INCOHERENTE" : "NO CUMPLIDA";
                default: return "A MEDIAS";
            }
        }

        void ShowRound()
        {
            var p = session.Current;
            progress.text = $"{session.Index + 1}/{session.Rounds.Count}";
            hits.text = $"{session.Hits} ACIERTOS";
            kind.text = p.IsVote ? "COHERENCIA DE VOTO" : "PROMESA";

            var party = Ui.PartyName(App.Catalog, p.partyId);
            who.text = string.IsNullOrEmpty(p.candidate) ? party.ToUpperInvariant() : $"{p.candidate.ToUpperInvariant()} · {party.ToUpperInvariant()}";
            text.text = p.text;
            madeOn.text = string.IsNullOrEmpty(p.madeOn) ? "" : $"Prometido: {p.madeOn}";
            vote.text = p.IsVote ? $"Votación: {p.initiative} ({p.chamber}, {p.voteDate})" : "";
            Ui.SetVisible(vote, p.IsVote);

            fulfilled.text = VerdictName(p, PastPromise.VerdictFulfilled);
            broken.text = VerdictName(p, PastPromise.VerdictBroken);
            partial.text = VerdictName(p, PastPromise.VerdictPartial);
            Ui.SetVisible(verdicts, true);
            Ui.SetVisible(reveal, false);
            Ui.SetShown(next, false);
        }

        void OnVerdict(string value)
        {
            if (session.IsFinished || session.HasAnsweredCurrent)
                return;
            var p = session.Current;
            var correct = session.Answer(value);
            Haptics.Pulse();

            verdict.text = $"{(correct ? "¡ACIERTO!" : "¡FALLO!")}  VEREDICTO: {VerdictName(p, p.verdict)}";
            verdict.EnableInClassList("card__verdict--hit", correct);
            verdict.EnableInClassList("card__verdict--miss", !correct);
            groupVote.text = p.IsVote && !string.IsNullOrEmpty(p.groupVote) ? $"Voto del grupo: {p.groupVote}" : "";
            Q<Button>("verdict-source").text = p.IsVote ? "REGISTRO OFICIAL" : "FUENTE DEL VEREDICTO";

            hits.text = $"{session.Hits} ACIERTOS";
            Ui.SetVisible(verdicts, false);
            Ui.SetVisible(reveal, true);
            next.text = session.Index + 1 >= session.Rounds.Count ? "VER RESULTADO" : "SIGUIENTE";
            Ui.SetShown(next, true);
        }

        void OnNext()
        {
            if (!session.HasAnsweredCurrent)
                return;
            session.Next();
            if (session.IsFinished)
                App.Show(new PromiseResultsScreen(App, session));
            else
                ShowRound();
        }
    }
}
