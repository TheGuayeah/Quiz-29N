using System.Collections.Generic;
using Quiz29N.Data;
using Quiz29N.Game;
using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>Afinidad: blind cards per topic, pick one or "ninguna". Parties are revealed only at the end.</summary>
    public class AffinityScreen : AppScreen
    {
        // Silence during rounds, so the player reads in peace.
        public override MusicCue Music => MusicCue.Game;

        readonly AffinitySession session;
        readonly Label progress;
        readonly Label topic;
        readonly Label prompt;
        readonly ScrollView options;
        readonly Button none;
        readonly Button next;
        readonly Dictionary<Proposal, Button> optionButtons = new Dictionary<Proposal, Button>();

        Proposal selected;
        bool noneSelected;

        public AffinityScreen(AppController app, AffinitySession session) : base(app)
        {
            this.session = session;
            Root = Ui.Load("Affinity");
            progress = Q<Label>("progress");
            topic = Q<Label>("topic");
            prompt = Q<Label>("prompt");
            options = Q<ScrollView>("options");
            none = Q<Button>("none");
            next = Q<Button>("next");
            Q<Button>("back").clicked += OnBack;
            none.clicked += () => Select(null);
            next.clicked += OnNext;

            if (session.Rounds.Count == 0)
            {
                Ui.After(Root, 0, app.ShowHome);
                return;
            }
            ShowRound();
        }

        void ShowRound()
        {
            var round = session.Current;
            progress.text = $"{session.Index + 1}/{session.Rounds.Count}";
            topic.text = Topics.DisplayName(round.Topic).ToUpperInvariant();
            prompt.text = round.Prompt;

            options.Clear();
            optionButtons.Clear();
            foreach (var proposal in round.Options)
            {
                var button = Ui.MakeButton(proposal.blindText, () => Select(proposal), "option");
                optionButtons[proposal] = button;
                options.Add(button);
            }
            options.scrollOffset = UnityEngine.Vector2.zero;

            selected = null;
            noneSelected = false;
            RefreshSelection();
        }

        void Select(Proposal proposal)
        {
            selected = proposal;
            noneSelected = proposal == null;
            RefreshSelection();
        }

        void RefreshSelection()
        {
            foreach (var pair in optionButtons)
                pair.Value.EnableInClassList("option--selected", pair.Key == selected);
            none.EnableInClassList("btn--selected", noneSelected);
            next.SetEnabled(selected != null || noneSelected);
            next.text = session.Index + 1 >= session.Rounds.Count ? "VER RESULTADO" : "SIGUIENTE";
        }

        void OnNext()
        {
            if (selected == null && !noneSelected)
                return;
            session.Choose(selected);
            session.Next();
            if (session.IsFinished)
                App.Show(new AffinityResultsScreen(App, session));
            else
                ShowRound();
        }
    }
}
