using Quiz29N.Data;
using Quiz29N.Game;

namespace Quiz29N.UI.Screens
{
    /// <summary>Clásico / Por tema summary: total hits, hits per party and the simple confusion matrix.</summary>
    public class QuizResultsScreen : ResultsScreen
    {
        readonly QuizSession session;
        readonly GameMode mode;

        public QuizResultsScreen(AppController app, QuizSession session, GameMode mode, bool isNewBest)
            : base(app, mode == GameMode.ByTopic ? $"RESULTADO · {Topics.DisplayName(session.Topic).ToUpperInvariant()}" : "RESULTADO", true)
        {
            this.session = session;
            this.mode = mode;

            AddHeadline($"{session.Hits}/{session.Rounds.Count} ACIERTOS");
            AddLine($"{session.Score} puntos · racha máxima {session.BestStreak}");
            AddLine(isNewBest ? "¡Nuevo récord!" : $"Récord: {app.Store.BestScore(mode)} puntos");

            AddSection("ACIERTOS POR PARTIDO");
            foreach (var party in app.PartyOrder)
            {
                var shown = session.ShownFor(party.id);
                if (shown > 0)
                    AddLine($"{party.displayName}: {session.HitsFor(party.id)}/{shown}");
            }

            AddSection("CONFUSIONES");
            var pairs = session.Confusions.TopPairs(3);
            if (pairs.Count == 0)
                AddLine("Sin confusiones. ¡Impecable!");
            foreach (var pair in pairs)
            {
                var times = pair.Count == 1 ? "1 vez" : $"{pair.Count} veces";
                AddLine($"Confundiste {Ui.PartyName(app.Catalog, pair.PartyA)} con {Ui.PartyName(app.Catalog, pair.PartyB)} {times}");
            }
        }

        protected override void PlayAgain()
        {
            if (mode == GameMode.ByTopic)
                App.StartByTopic(session.Topic);
            else
                App.StartClassic();
        }

        // Only the player's own hits; no per-party data, so a shared result never reads as a poll.
        protected override string ShareText() =>
            WithLink($"He acertado {session.Hits}/{session.Rounds.Count} en «¿De quién es la propuesta?» (Quiz 29N).");
    }
}
