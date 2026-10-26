using System;
using System.Linq;
using Quiz29N.Data;
using Quiz29N.Game;
using Quiz29N.Platform;

namespace Quiz29N.UI.Screens
{
    /// <summary>
    /// Reveals the party of every pick and draws the hexagonal radar. The result is kept on the device only:
    /// no share button, no upload, no aggregation (it would work as a voting-intention poll).
    /// </summary>
    public class AffinityResultsScreen : ResultsScreen
    {
        // No fanfare here: it could sound like celebrating the party at the top.
        public override MusicCue Music => MusicCue.Quiet;

        public AffinityResultsScreen(AppController app, AffinitySession session) : base(app, "TU AFINIDAD", false)
        {
            var percents = session.PercentByParty();

            var chart = new HexRadarChart();
            chart.SetData(app.PartyOrder.Select(p => new HexRadarChart.Axis(p.displayName, percents[p.id], p.brandColor)));
            Details.Add(chart);
            AddNote("Coincidencias con propuestas concretas, no una recomendación de voto. " +
                    "Este resultado solo se guarda en tu dispositivo.");

            AddSection("TUS ELECCIONES");
            foreach (var round in session.Rounds)
            {
                var topic = Topics.DisplayName(round.Topic);
                if (round.Choice == null)
                    AddLine($"{topic}: ninguna");
                else
                    AddLine($"{topic}: {Ui.PartyName(app.Catalog, round.Choice.partyId)} — «{round.Choice.blindText}»");
            }

            app.Store.Data.lastAffinity = new AffinityResult
            {
                date = DateTime.Now.ToString("yyyy-MM-dd"),
                partyIds = app.PartyOrder.Select(p => p.id).ToList(),
                percents = app.PartyOrder.Select(p => percents[p.id]).ToList(),
            };
            app.Store.Save();
        }

        protected override void PlayAgain() => App.StartAffinity();
    }
}
