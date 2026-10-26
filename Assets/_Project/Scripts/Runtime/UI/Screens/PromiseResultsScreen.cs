using Quiz29N.Game;

namespace Quiz29N.UI.Screens
{
    public class PromiseResultsScreen : ResultsScreen
    {
        readonly PromiseSession session;

        public PromiseResultsScreen(AppController app, PromiseSession session) : base(app, "HIPOCRESÍA", true)
        {
            this.session = session;
            AddHeadline($"{session.Hits}/{session.Rounds.Count} ACIERTOS");
            var isNewBest = app.Store.RecordScore(GameMode.Hypocrisy, session.Hits);
            app.Store.Save();
            if (isNewBest)
                AddLine("¡Nuevo récord!");

            // Open neutrality decision in the design: histories are not comparable between parties.
            if (app.Config.showPromiseBalanceByParty)
            {
                AddSection("BALANCE DE LAS PROMESAS MOSTRADAS");
                var balance = session.BalanceByParty();
                foreach (var party in app.PartyOrder)
                {
                    var b = balance[party.id];
                    if (b.Total > 0)
                        AddLine($"{party.displayName}: {b.Fulfilled} cumplidas · {b.Broken} no cumplidas · {b.Partial} a medias");
                }
            }
            AddNote("Los historiales no son comparables entre partidos: no todos han gobernado ni tienen escaños en las mismas cámaras. " +
                    "La metodología explica cómo se eligen las promesas y las votaciones.");
        }

        protected override void PlayAgain() => App.StartHypocrisy();

        protected override string ShareText() =>
            WithLink($"He acertado {session.Hits}/{session.Rounds.Count} en el modo Hipocresía de «¿De quién es la propuesta?» (Quiz 29N).");
    }
}
