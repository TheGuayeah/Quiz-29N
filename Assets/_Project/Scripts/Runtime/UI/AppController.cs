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
    /// Entry point: builds the UI Toolkit root, loads content, keeps the per-session party order
    /// and navigates between screens. Flow: Inicio → Modo (y tema) → Partida → Resumen → Fuentes y créditos.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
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

        VisualElement app;
        VisualElement safe;
        VisualElement screenContainer;
        AppScreen current;
        Rect lastSafeArea;

        void Start()
        {
            var document = GetComponent<UIDocument>();
            var root = document.rootVisualElement;
            var sheet = Resources.Load<StyleSheet>("UI/Quiz29N");
            if (sheet != null)
                root.styleSheets.Add(sheet);
            else
                Debug.LogError("[UI] Falta Resources/UI/Quiz29N.uss");

            app = new VisualElement();
            app.AddToClassList("app");
            app.Add(new RaysBackground());
            safe = new VisualElement();
            safe.AddToClassList("safe");
            screenContainer = new VisualElement();
            screenContainer.AddToClassList("screen-container");
            safe.Add(screenContainer);
            app.Add(safe);
            root.Add(app);
            app.RegisterCallback<GeometryChangedEvent>(_ => OnLayoutChanged());
            Music = gameObject.AddComponent<MusicPlayer>();

            Store = new PlayerDataStore();
            Haptics.Enabled = Store.Data.hapticsEnabled;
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
            Show(new AffinityScreen(this, new AffinitySession(Content.Proposals, Content.AffinityQuestions, PartyIds,
                config.affinityOptionsPerParty, Rng)));

        public void StartHypocrisy() =>
            Show(new PromiseScreen(this, new PromiseSession(Content.Promises, PartyIds, config.promisesPerParty, Rng)));

        public void ShowInfo(InfoScreen.Page page) => Show(new InfoScreen(this, page));
    }
}
