using System.Collections.Generic;
using System.Linq;
using Quiz29N.Content;
using Quiz29N.Data;
using Quiz29N.Game;
using Quiz29N.Platform;
using Quiz29N.UI.Screens;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Entry point: builds the app shell and attaches it to the PanelRenderer root, loads content, keeps the per-session party order
    /// and navigates between screens. Flow: Inicio → Modo (y tema) → Partida → Resumen → Fuentes y créditos.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class AppController : MonoBehaviour
    {
        [SerializeField] PartyCatalog catalog;
        [SerializeField] QuizConfig config;

        public PartyCatalog Catalog => catalog;
        public QuizConfig Config => config;
        public GameContent Content { get; private set; }
        public PlayerDataStore Store { get; private set; }
        public System.Random Rng { get; private set; }
        public MusicPlayer Music { get; private set; }

        /// <summary>Random order drawn once per session and kept for every game.</summary>
        public IReadOnlyList<PartyDefinition> PartyOrder { get; private set; }

        public IList<string> PartyIds => PartyOrder.Select(p => p.id).ToList();

        /// <summary>
        /// <see cref="PartyOrder"/> limited to the parties of Clásico, Por tema and Afinidad. It only differs in the Editor
        /// draft preview, which leaves out a party without proposals.
        /// </summary>
        public IReadOnlyList<PartyDefinition> ProposalParties =>
            PartyOrder.Where(p => Content.ProposalPartyIds.Contains(p.id)).ToList();

        PanelRenderer panelRenderer;
        StyleSheet sheet;
        int uiVersion = -1;
        VisualElement app;
        VisualElement safe;
        VisualElement screenContainer;
        AppScreen current;
        Rect lastSafeArea;

        void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            sheet = Resources.Load<StyleSheet>("UI/Quiz29N");
            if (sheet == null)
                Debug.LogError("[UI] Falta Resources/UI/Quiz29N.uss");

            // The app shell lives outside the panel: OnUIReload attaches it to whatever root the PanelRenderer
            // hands over, so a reload keeps the current screen and its state.
            app = new VisualElement();
            app.AddToClassList("app");
            app.Add(new RaysBackground());
            safe = new VisualElement();
            safe.AddToClassList("safe");
            screenContainer = new VisualElement();
            screenContainer.AddToClassList("screen-container");
            safe.Add(screenContainer);
            app.Add(safe);
            app.RegisterCallback<GeometryChangedEvent>(_ => OnLayoutChanged());
            // One listener for every button's sound; the clicked control's USS classes pick which one.
            app.RegisterCallback<ClickEvent>(OnClick);
            UiSounds.Init(gameObject);
            Music = gameObject.AddComponent<MusicPlayer>();
        }

        void OnClick(ClickEvent evt)
        {
            if (evt.target is VisualElement target && ButtonSounds.TryClassify(target, app, out var sound))
                UiSounds.Play(sound);
        }

        void OnEnable()
        {
            if (panelRenderer == null)
            {
                Debug.LogError("[UI] Falta el PanelRenderer en App. Ejecuta Quiz 29N → Configurar proyecto.");
                return;
            }
            // Called right away if the root is already initialized, then on every UI reload.
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            if (panelRenderer != null)
                panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            // Same version: the root was not rebuilt (e.g. the component was disabled and enabled again).
            if (version == uiVersion)
                return;
            uiVersion = version;

            if (sheet != null && !root.styleSheets.Contains(sheet))
                root.styleSheets.Add(sheet);
            root.Add(app);
        }

        void Start()
        {
            if (catalog == null || config == null)
            {
                Debug.LogError("[UI] Faltan PartyCatalog o QuizConfig en el AppController. Ejecuta Quiz 29N → Configurar proyecto.");
                enabled = false;
                return;
            }

            Store = new PlayerDataStore();
            Haptics.Enabled = Store.Data.hapticsEnabled;
            UiSounds.Enabled = Store.Data.soundEnabled;
            Music.Enabled = Store.Data.musicEnabled;
            Rng = new System.Random();
            PartyOrder = PartyOrderShuffler.Shuffled(catalog.parties.Where(p => p != null), Rng);

            Show(new LoadingScreen(this));
            StartCoroutine(new ContentService(config, catalog.Ids()).Load(loaded =>
            {
                Content = loaded;
                ShowHome();
            }));
        }

        void Update()
        {
            if (Screen.safeArea != lastSafeArea)
                OnLayoutChanged();
#if ENABLE_LEGACY_INPUT_MANAGER
            // Android back button.
            if (Input.GetKeyDown(KeyCode.Escape))
                current?.OnBack();
#endif
        }

        void OnLayoutChanged()
        {
            lastSafeArea = Screen.safeArea;
            SafeArea.Apply(safe);
            var rect = app.contentRect;
            app.EnableInClassList("landscape", rect.width > rect.height);
        }

        public void Show(AppScreen screen)
        {
            screenContainer.Clear();
            current = screen;
            screenContainer.Add(screen.Root);
            Music.Enter(screen.Music);
        }

        public void ShowHome() => Show(new HomeScreen(this));
        public void ShowTopicSelect() => Show(new TopicSelectScreen(this));

        public void StartClassic() =>
            Show(new QuizScreen(this, new QuizSession(Content.Proposals, Store.Data.recentProposalIds, null, config.roundsPerGame, Rng),
                GameMode.Classic));

        public void StartByTopic(string topic) =>
            Show(new QuizScreen(this, new QuizSession(Content.Proposals, Store.Data.recentProposalIds, topic, config.roundsPerGame, Rng),
                GameMode.ByTopic));

        public void StartAffinity() =>
            Show(new AffinityScreen(this, new AffinitySession(Content.Proposals, Content.AffinityQuestions,
                ProposalParties.Select(p => p.id).ToList(),
                config.affinityOptionsPerParty, Rng)));

        public void StartHypocrisy() =>
            Show(new PromiseScreen(this, new PromiseSession(Content.Promises, PartyIds, config.promisesPerParty, Rng)));

        /// <summary>Every visit starts at zero: the seats are never saved or preloaded.</summary>
        public void StartBarometer() =>
            Show(new BarometerScreen(this, new BarometerSession(PartyIds, config.barometerOtherParties), BarometerScreen.Step.Seats));

        public void ShowInfo(InfoScreen.Page page) => Show(new InfoScreen(this, page));
    }
}
