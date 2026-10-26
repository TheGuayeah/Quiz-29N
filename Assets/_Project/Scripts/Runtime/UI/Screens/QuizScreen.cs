using System.Collections.Generic;
using System.Linq;
using Quiz29N.Game;
using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>
    /// Clásico / Por tema round loop: card with the proposal, 6 party buttons (2×3 portrait, 3×2 landscape),
    /// reveal, then "Siguiente" (no auto-advance, so there is time to read the source).
    /// </summary>
    public class QuizScreen : AppScreen
    {
        // Silence during rounds, so the player reads in peace.
        public override MusicCue Music => MusicCue.Game;

        readonly QuizSession session;
        readonly GameMode mode;
        readonly RevealCard card;
        readonly List<PartyButtonView> buttons = new List<PartyButtonView>();
        readonly Label progress;
        readonly Label score;
        readonly Label streak;
        readonly Button next;

        public QuizScreen(AppController app, QuizSession session, GameMode mode) : base(app)
        {
            this.session = session;
            this.mode = mode;
            Root = Ui.Load("Quiz");
            progress = Q<Label>("progress");
            score = Q<Label>("score");
            streak = Q<Label>("streak");
            next = Q<Button>("next");
            Q<Button>("back").clicked += OnBack;
            next.clicked += OnNext;

            card = new RevealCard(app.Config.reportUrl);
            Q<VisualElement>("card-slot").Add(card.Root);

            var grid = Q<VisualElement>("party-grid");
            foreach (var party in app.ProposalParties)
            {
                var view = new PartyButtonView(party, OnPartyClicked);
                buttons.Add(view);
                grid.Add(view.Root);
            }

            if (session.Rounds.Count == 0)
            {
                // Runs once this screen is on the panel, so it is not overwritten by App.Show(this).
                Ui.After(Root, 0, app.ShowHome);
                return;
            }
            ShowRound();
        }

        void ShowRound()
        {
            card.ShowFront(session.Current);
            foreach (var view in buttons)
                view.SetState(PartyButtonView.State.Idle);
            Ui.SetShown(next, false);
            UpdateHud();
        }

        void UpdateHud()
        {
            progress.text = $"{session.Index + 1}/{session.Rounds.Count}";
            score.text = $"{session.Score} PTS";
            streak.text = $"RACHA {session.Streak}";
        }

        void OnPartyClicked(PartyButtonView clicked)
        {
            if (session.IsFinished || session.HasAnsweredCurrent)
                return;

            var outcome = session.Answer(clicked.Party.id);
            foreach (var view in buttons)
            {
                if (view.Party.id == outcome.CorrectPartyId)
                    view.SetState(PartyButtonView.State.Correct);
                else if (view == clicked)
                    view.SetState(PartyButtonView.State.Wrong);
                else
                    view.SetState(PartyButtonView.State.Faded);
            }
            Haptics.Pulse();
            UiSounds.Play(outcome.IsCorrect ? UiSound.Hit : UiSound.Miss);
            card.Reveal(App.Catalog.Find(outcome.CorrectPartyId), outcome.IsCorrect, outcome.Points);
            next.text = session.Index + 1 >= session.Rounds.Count ? "VER RESULTADO" : "SIGUIENTE";
            Ui.SetShown(next, true);
            UpdateHud();
        }

        void OnNext()
        {
            if (!session.HasAnsweredCurrent)
                return;
            session.Next();
            if (!session.IsFinished)
            {
                ShowRound();
                return;
            }

            App.Store.AddRecent(session.Rounds.Select(p => p.id), App.Config.recentHistorySize);
            var isNewBest = App.Store.RecordScore(mode, session.Score);
            App.Store.Save();
            App.Show(new QuizResultsScreen(App, session, mode, isNewBest));
        }
    }
}
