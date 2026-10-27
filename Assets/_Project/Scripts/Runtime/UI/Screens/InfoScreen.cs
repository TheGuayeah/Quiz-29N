using Quiz29N.Data;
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

        /// <summary>Closing clarification, set apart from the list above it, one label per paragraph.</summary>
        void Note(params string[] paragraphs)
        {
            for (var i = 0; i < paragraphs.Length; i++)
                body.Add(Ui.MakeLabel(paragraphs[i], "info__text", i == 0 ? "info__note" : "info__note-paragraph"));
        }

        void Link(string text, string url)
        {
            if (!string.IsNullOrEmpty(url))
                body.Add(Ui.MakeButton(text, () => Ui.OpenUrl(url), "link-button", "link-button--left"));
        }

        /// <summary>A party chip followed by a value: text, or a link button when <paramref name="url"/> is set.</summary>
        void PartyRow(PartyDefinition party, string value, string url = null)
        {
            var row = new VisualElement();
            row.AddToClassList("info__party-row");
            row.Add(Ui.MakePartyChip(party));
            if (string.IsNullOrEmpty(url))
                row.Add(Ui.MakeLabel(value, "info__party-value"));
            else
                row.Add(Ui.MakeButton(value, () => Ui.OpenUrl(url), "link-button", "link-button--left", "info__party-link"));
            body.Add(row);
        }

        void BuildLegal()
        {
            Section("JUEGO INDEPENDIENTE");
            Paragraph("Este juego es independiente y no tiene afiliación con ningún partido político. No recomienda el voto.");
            Section("NO RECOPILAMOS DATOS");
            Paragraph("No hay cuentas ni se recogen datos personales ni datos de uso de la aplicación. " +
                      "Las puntuaciones y estadísticas que ves se calculan en tu dispositivo y no quedan registradas en ningún servidor.");
            Paragraph("El resultado del modo A ciegas se calcula y se guarda solo en tu dispositivo. Nunca se envía, se agrega ni se publica.");
            Paragraph("El Barómetro es una simulación del jugador, no una encuesta: no carga sondeos en ninguna fecha, " +
                      "tu reparto de escaños no se guarda ni se envía y las simulaciones nunca se agregan.");
            Section("MARCAS Y TEXTOS");
            Paragraph("Los logos y colores de los partidos son marcas de sus titulares. Se usan solo para identificar a cada partido, sin modificarlos.");
            Paragraph("Las propuestas son resúmenes fieles de los programas electorales (o de declaraciones públicas, para el partido sin programa), " +
                      "con un extracto breve y enlace a la fuente original (derecho de cita). " +
                      "El juego no reproduce los programas completos.");
        }

        void BuildMethodology()
        {
            Section("CÓMO SE ELIGEN LAS PROPUESTAS");
            Paragraph("Solo se usan los programas estatales de cada partido para las elecciones generales del 29 de noviembre de 2026.");
            Paragraph("SALF no ha publicado programa estatal ni europeo. Mientras no lo publique, sus propuestas salen de declaraciones públicas " +
                      "de su líder o de un portavoz oficial: medidas concretas, con la fecha y el enlace a la publicación original. " +
                      "Al revelar se indica «Declaración pública», con el autor y la fecha, en lugar del programa y la página.");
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
                PartyRow(party, App.Content.CountProposals(party.id).ToString());
            if (App.Content.IsSample)
                Paragraph("Ahora mismo el juego usa datos de prueba: las propuestas no son reales.");

            Section("HIPOCRESÍA");
            Paragraph("Las promesas salen de los programas de las generales de 2023, para los partidos que se presentaron, " +
                      "y de los programas europeos de 2024. En 2023, los partidos del Frente Amplio y Podemos se presentaron dentro de Sumar, " +
                      "así que para ellos se usa el programa de Sumar de 2023.");
            Paragraph("También se usan declaraciones públicas con hemeroteca verificable: compromisos concretos del candidato, el líder " +
                      "o un portavoz oficial, hechos desde la campaña de 2023, con la grabación, la transcripción o una cita literal como fuente " +
                      "y en su contexto. Todos los partidos tienen el mismo número de declaraciones, y al revelar se indica si la promesa " +
                      "viene del programa o de una declaración.");
            Paragraph("SALF no existía en 2023 y no publicó programa para las europeas de 2024, así que sus promesas son solo declaraciones.");
            Paragraph("Cada promesa necesita dos fuentes: la original y la del veredicto. En las rondas de voto, la fuente es el registro oficial " +
                      "de votaciones y solo se usan votaciones de texto final o de totalidad, nunca enmiendas sueltas.");
            Paragraph("Los historiales no son comparables: no todos los partidos han gobernado, y algunos no tienen escaños en el Congreso. " +
                      "El Frente Amplio no ha votado como tal: se usan los votos de sus partidos dentro del grupo Sumar.");

            Section("BARÓMETRO");
            Paragraph("Tú repartes los 350 escaños: todos empiezan a cero y el juego no usa encuestas ni resultados. " +
                      "El hemiciclo pone siempre a PP, VOX y SALF a la derecha y al resto a la izquierda, y «Otros» va en gris.");
            Paragraph("En los pactos solo se hace la cuenta: en primera votación hacen falta 176 síes y en segunda, más síes que noes. " +
                      "El juego no sugiere pactos ni marca ninguno como probable, y no hay botón de compartir.");

            Section("CORRECCIONES");
            Paragraph("Si una propuesta no es fiel al original o su fuente es errónea, usa el botón «Reportar propuesta» al revelarla.");
            Link("Registro público de correcciones", App.Config.correctionsUrl);
        }

        void BuildCredits()
        {
            Section("PROGRAMAS · GENERALES 29N");
            foreach (var party in App.PartyOrder)
                ProgramRow(party, party.programUrl, "Pendiente de publicación");

            // Past elections: an empty link means no official program was found, not that it is pending.
            Section("PROGRAMAS · GENERALES 2023");
            foreach (var party in App.PartyOrder)
            {
                if (party.ranInGeneral2023)
                    ProgramRow(party, party.program2023Url, "Programa oficial no localizado");
                else
                    PartyRow(party, "No se presentó");
            }

            Section("PROGRAMAS · EUROPEAS 2024");
            foreach (var party in App.PartyOrder)
                ProgramRow(party, party.europeanProgramUrl, "Programa oficial no localizado");

            Note("Las propuestas salen de los programas estatales de las generales del 29N. Las de SALF, mientras no publique programa, " +
                 "salen de declaraciones públicas de su líder o de un portavoz oficial, cada una enlazada a su publicación original.",
                 "Las promesas de Hipocresía salen de los programas de las generales de 2023, para los partidos que se presentaron, " +
                 "de los programas europeos de 2024 y de declaraciones públicas con hemeroteca verificable, cada una con su fuente.",
                 "En 2023, los partidos del Frente Amplio y Podemos se presentaron dentro de Sumar: para ellos se usa el programa de Sumar de 2023.",
                 "SALF se presentó a las europeas de 2024 como agrupación de electores y no se ha localizado ningún programa publicado. " +
                 "Por eso, sus promesas son solo declaraciones públicas.",
                 "El Frente Amplio y Podemos concurren juntos en Canarias y la Comunitat Valenciana; el juego no usa esos programas " +
                 "conjuntos ni los autonómicos.");
        }

        void ProgramRow(PartyDefinition party, string url, string missingText)
        {
            if (string.IsNullOrEmpty(url))
                PartyRow(party, missingText);
            else
                PartyRow(party, "Programa oficial", url);
        }
    }
}
