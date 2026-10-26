using System.Linq;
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

            // Design decision (Docs/Diseno.md): a per-party honesty chart from the verified verdicts of the promises
            // shown in this game only, from most to least honest. Ties keep the Congreso seat order.
            if (app.Config.showPromiseBalanceByParty)
            {
                AddSection("GRADO DE HONESTIDAD POR PARTIDO");
                var balance = session.BalanceByParty();
                var fixedOrder = app.Config.promiseChartPartyOrder;
                var rows = fixedOrder.Select(id => app.Catalog.Find(id)).Where(p => p != null && balance.ContainsKey(p.id))
                    .Concat(app.PartyOrder.Where(p => !fixedOrder.Contains(p.id)))
                    .Where(p => balance[p.id].Total > 0)
                    .OrderByDescending(p => balance[p.id].HonestyPercent);
                foreach (var party in rows)
                {
                    var b = balance[party.id];
                    AddPartyBar(party, b.HonestyPercent,
                        $"{Plural(b.Fulfilled, "cumplida")} · {b.Partial} a medias · {Plural(b.Broken, "no cumplida")}");
                }
                AddNote("Porcentaje de promesas cumplidas (o votos coherentes) entre las que has visto de cada partido; " +
                        "las cumplidas a medias cuentan la mitad.");
            }
            AddNote("Los historiales no son comparables entre partidos: no todos han gobernado ni tienen escaños en las mismas cámaras. " +
                    "La metodología explica cómo se eligen las promesas y las votaciones.");
            if (app.Config.showPromiseBalanceByParty)
                AddNote("Estos resultados se basan solo en las preguntas que has respondido en esta partida. " +
                        "Si vuelves a jugar con preguntas diferentes, los resultados pueden variar.");
        }

        static string Plural(int count, string singular) => count == 1 ? $"1 {singular}" : $"{count} {singular}s";

        protected override void PlayAgain() => App.StartHypocrisy();

        protected override string ShareText() =>
            WithLink($"He acertado {session.Hits}/{session.Rounds.Count} en el modo Hipocresía de «¿De quién es la propuesta?» (Quiz 29N).");
    }
}
