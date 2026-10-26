using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>Legal information, methodology (neutrality guarantees) and sources/credits.</summary>
    public class InfoScreen : AppScreen
    {
        public enum Page
        {
            Legal,
            Methodology,
            Credits,
        }

        readonly ScrollView body;

        public InfoScreen(AppController app, Page page) : base(app)
        {
            Root = Ui.Load("Info");
            body = Q<ScrollView>("body");
            Q<Button>("back").clicked += OnBack;

            var title = Q<Label>("title");
            switch (page)
            {
                case Page.Legal:
                    title.text = "INFORMACIÓN LEGAL";
                    BuildLegal();
                    break;
                case Page.Methodology:
                    title.text = "METODOLOGÍA";
                    BuildMethodology();
                    break;
                default:
                    title.text = "FUENTES Y CRÉDITOS";
                    BuildCredits();
                    break;
            }
        }

        void Section(string text) => body.Add(Ui.MakeLabel(text, "info__section"));
        void Paragraph(string text) => body.Add(Ui.MakeLabel(text, "info__text"));

        void Link(string text, string url)
        {
            if (!string.IsNullOrEmpty(url))
                body.Add(Ui.MakeButton(text, () => Ui.OpenUrl(url), "link-button", "link-button--left"));
        }

        void BuildLegal()
        {
            Section("JUEGO INDEPENDIENTE");
            Paragraph("Este juego es independiente y no tiene afiliación con ningún partido político. No recomienda el voto.");
            Section("NO RECOPILAMOS DATOS");
            Paragraph("No hay cuentas ni se recogen datos personales ni datos de uso de la aplicación. " +
                      "Las puntuaciones y estadísticas que ves se calculan en tu dispositivo y no quedan registradas en ningún servidor.");
            Paragraph("El resultado del modo Afinidad se calcula y se guarda solo en tu dispositivo. Nunca se envía, se agrega ni se publica.");
            Section("MARCAS Y TEXTOS");
            Paragraph("Los logos y colores de los partidos son marcas de sus titulares. Se usan solo para identificar a cada partido, sin modificarlos.");
            Paragraph("Las propuestas son resúmenes fieles de los programas electorales, con un extracto breve y enlace a la fuente original (derecho de cita). " +
                      "El juego no reproduce los programas completos.");
        }

        void BuildMethodology()
        {
            Section("CÓMO SE ELIGEN LAS PROPUESTAS");
            Paragraph("Solo se usan los programas estatales de cada partido para las elecciones generales del 29 de noviembre de 2026.");
            Paragraph("Cada propuesta se redacta a ciegas: sin nombres de partidos, líderes, eslóganes ni menciones a rivales, " +
                      "en infinitivo y sin adjetivos que no estén en el original. Las cifras y plazos se mantienen.");
            Paragraph("Una segunda persona, idealmente de sensibilidad política distinta, compara cada propuesta con el original. " +
                      "Solo se publican las propuestas verificadas, y cada una enlaza a su página del programa.");
            Section("MISMAS REGLAS PARA TODOS");
            Paragraph("Todos los partidos tienen el mismo número de propuestas por tema. Si un partido no tiene propuesta clara en un tema, " +
                      "ese tema queda con menos propuestas para todos.");
            Paragraph("El orden de los botones de partido se sortea al abrir el juego y no cambia durante la sesión.");

            Section("PROPUESTAS VERIFICADAS POR PARTIDO");
            foreach (var party in App.PartyOrder)
                Paragraph($"{party.displayName}: {App.Content.CountProposals(party.id)}");
            if (App.Content.IsSample)
                Paragraph("Ahora mismo el juego usa datos de prueba: las propuestas no son reales.");

            Section("HIPOCRESÍA");
            Paragraph("Cada promesa necesita dos fuentes: la original y la del veredicto. En las rondas de voto, la fuente es el registro oficial " +
                      "de votaciones y solo se usan votaciones de texto final o de totalidad, nunca enmiendas sueltas.");
            Paragraph("Los historiales no son comparables: no todos los partidos han gobernado, y algunos no tienen escaños en el Congreso. " +
                      "El Frente Amplio no ha votado como tal: se usan los votos de sus partidos dentro del grupo Sumar.");

            Section("CORRECCIONES");
            Paragraph("Si una propuesta no es fiel al original o su fuente es errónea, usa el botón «Reportar propuesta» al revelarla.");
            Link("Registro público de correcciones", App.Config.correctionsUrl);
        }

        void BuildCredits()
        {
            Section("PROGRAMAS ELECTORALES");
            foreach (var party in App.PartyOrder)
            {
                if (string.IsNullOrEmpty(party.programUrl))
                    Paragraph($"{party.displayName}: programa pendiente de publicación");
                else
                    Link($"{party.displayName}: programa oficial", party.programUrl);
            }
            Paragraph("El Frente Amplio y Podemos concurren juntos en Canarias y la Comunitat Valenciana; el juego usa solo los programas estatales.");
        }
    }
}
