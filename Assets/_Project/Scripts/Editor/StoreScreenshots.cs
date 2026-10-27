using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Quiz29N.Data;
using Quiz29N.Game;
using Quiz29N.Platform;
using Quiz29N.UI;
using Quiz29N.UI.Screens;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Quiz29N.Editor
{
    /// <summary>
    /// Google Play store images: every screen at 1080×1920 for phones, plus the 1024×500 feature graphic, or at
    /// 1440×2560 for tablets (Screenshots/GooglePlay/Tablet). Both are 9:16, as Play requires, because the app is
    /// portrait-only on mobile; 1440×2560 fits both the 7-inch and the 10-inch tablet rules (sides from 1080 px).
    /// Google Play Games on PC wants landscape images (sides from 720 to 7680 px): there each screen is rendered in
    /// portrait at 810×1440 and centered, with an ink frame, on a 2560×1440 canvas of the game's rays
    /// (Screenshots/GooglePlay/PC), the way a portrait game shows in a PC window.
    /// It enters Play mode on Main.unity, renders the UI into a RenderTexture of the exact size (whatever the Game view
    /// size), drives each screen through its real session and buttons, and writes 24-bit PNGs (no alpha, as Play
    /// requires) to Screenshots/GooglePlay, outside Assets. The player's local data is restored when it ends.
    /// It plays whatever content QuizConfig loads, drafts included. Neutral on purpose: an equal seat split in the
    /// Barómetro, no pact votes, and A ciegas picks spread evenly over the parties.
    /// Run it from the "Quiz 29N" menu, or from outside the Editor by creating Temp/quiz29n-capturas.request
    /// (write "tablet" or "pc" in it for those sets).
    /// </summary>
    [InitializeOnLoad]
    public static class StoreScreenshots
    {
        const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        const string PendingKey = "Quiz29N.StoreScreenshots.Pending";
        const string DeviceKey = "Quiz29N.StoreScreenshots.Device";
        const string PlayerDataKey = "quiz29n.player";
        // Lets a script or an agent start the capture in an open Editor: create this file and focus Unity.
        const string RequestPath = "Temp/quiz29n-capturas.request";
        const int Seed = 29;
        static readonly Vector2Int Phone = new Vector2Int(1080, 1920);
        static readonly Vector2Int Tablet = new Vector2Int(1440, 2560);
        static readonly Vector2Int PcColumn = new Vector2Int(810, 1440);
        static readonly Vector2Int PcCanvas = new Vector2Int(2560, 1440);
        const int PcFrame = 6;
        static readonly Vector2Int FeatureGraphic = new Vector2Int(1024, 500);
        static readonly Color Night = new Color32(0x1E, 0x2A, 0x44, 0xFF);

        enum Device
        {
            Phone,
            Tablet,
            Pc,
        }

        static Device device;

        static string OutputDir
        {
            get
            {
                var root = Path.Combine(Application.dataPath, "..", "Screenshots", "GooglePlay");
                switch (device)
                {
                    case Device.Tablet: return Path.GetFullPath(Path.Combine(root, "Tablet"));
                    case Device.Pc: return Path.GetFullPath(Path.Combine(root, "PC"));
                    default: return Path.GetFullPath(root);
                }
            }
        }

        static Vector2Int ScreenSize => device == Device.Tablet ? Tablet : device == Device.Pc ? PcColumn : Phone;

        static Vector2Int ImageSize => device == Device.Pc ? PcCanvas : ScreenSize;

        static double nextRequestCheck;

        static StoreScreenshots()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += CheckRequest;
        }

        static void CheckRequest()
        {
            if (EditorApplication.timeSinceStartup < nextRequestCheck)
                return;
            nextRequestCheck = EditorApplication.timeSinceStartup + 1;
            if (EditorApplication.isCompiling || !File.Exists(RequestPath))
                return;
            // A fresh start: leave Play mode first and take the request on the next check.
            if (EditorApplication.isPlaying)
            {
                EditorApplication.ExitPlaymode();
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            var request = File.ReadAllText(RequestPath).Trim().ToLowerInvariant();
            File.Delete(RequestPath);
            Run(request == "tablet" ? Device.Tablet : request == "pc" ? Device.Pc : Device.Phone);
        }

        [MenuItem("Quiz 29N/Capturas para Google Play (teléfono)")]
        static void RunPhone() => Run(Device.Phone);

        [MenuItem("Quiz 29N/Capturas para Google Play (tablet)")]
        static void RunTablet() => Run(Device.Tablet);

        [MenuItem("Quiz 29N/Capturas para Google Play Games (PC)")]
        static void RunPc() => Run(Device.Pc);

        static void Run(Device target)
        {
            device = target;
            if (EditorApplication.isPlaying)
            {
                Begin();
                return;
            }
            if (SceneManager.GetActiveScene().path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                EditorSceneManager.OpenScene(ScenePath);
            }
            // Entering Play mode reloads the domain: the flags survive it.
            SessionState.SetBool(PendingKey, true);
            SessionState.SetInt(DeviceKey, (int)target);
            EditorApplication.EnterPlaymode();
        }

        static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(PendingKey, false))
                return;
            SessionState.EraseBool(PendingKey);
            device = (Device)SessionState.GetInt(DeviceKey, 0);
            Begin();
        }

        static void Begin()
        {
            var app = Object.FindAnyObjectByType<AppController>();
            if (app == null)
            {
                Debug.LogError("[Capturas] No hay AppController en la escena. Abre Main.unity.");
                return;
            }
            app.StartCoroutine(CaptureAll(app));
        }

        static IEnumerator CaptureAll(AppController app)
        {
            while (app.Content == null)
                yield return null;

            Directory.CreateDirectory(OutputDir);
            var playerData = PlayerPrefs.GetString(PlayerDataKey, "");
            var sound = UiSounds.Enabled;
            var music = app.Music.Enabled;
            UiSounds.Enabled = false;
            app.Music.Enabled = false;

            // The app keeps one shell element for its whole life, and a PanelRenderer releases its tree when its
            // settings change. So the game's renderer stays as it is, and the shell moves for a while to a second
            // renderer that draws into a texture of the exact size.
            var renderer = app.GetComponent<PanelRenderer>();
            VisualElement home = null;
            PanelRenderer.VersionedUIReloadCallback onHome = (_, root, __) => home = root;
            renderer.RegisterUIReloadCallback(onHome);
            while (home == null)
                yield return null;
            var shell = home.Q(className: "app");

            var count = 0;
            var failed = false;
            Target target = null;
            Texture2D background = null;
            try
            {
                // PC: the rays alone, full size, to center each portrait screen on.
                if (device == Device.Pc)
                {
                    target = new Target(renderer.panelSettings, PcCanvas, shell);
                    while (target.Root == null)
                        yield return null;
                    app.Show(new BlankScreen(app));
                    yield return new WaitForSecondsRealtime(0.5f);
                    yield return new WaitForEndOfFrame();
                    background = Read(target.Texture);
                    target.Dispose();
                }

                target = new Target(renderer.panelSettings, ScreenSize, shell);
                while (target.Root == null)
                    yield return null;

                using (var steps = PhoneScreens(app).GetEnumerator())
                {
                    while (true)
                    {
                        Step step;
                        try
                        {
                            if (!steps.MoveNext())
                                break;
                            step = steps.Current;
                        }
                        catch (System.Exception e)
                        {
                            Debug.LogException(e);
                            failed = true;
                            break;
                        }
                        yield return new WaitForSecondsRealtime(step.Wait);
                        if (step.Name == null)
                            continue;
                        yield return new WaitForEndOfFrame();
                        Save(target.Texture, background, $"{++count:00}_{step.Name}.png");
                    }
                }

                // The feature graphic is the same for every device: it comes with the phone set.
                if (!failed && device == Device.Phone)
                {
                    target.Dispose();
                    target = new Target(renderer.panelSettings, FeatureGraphic, shell);
                    while (target.Root == null)
                        yield return null;
                    app.Show(new FeatureGraphicScreen(app));
                    yield return new WaitForSecondsRealtime(0.8f);
                    yield return new WaitForEndOfFrame();
                    Save(target.Texture, null, "grafico_de_funciones_1024x500.png");
                }
            }
            finally
            {
                target?.Dispose();
                if (background != null)
                    Object.Destroy(background);
                home.Add(shell);
                renderer.UnregisterUIReloadCallback(onHome);
                PlayerPrefs.SetString(PlayerDataKey, playerData);
                PlayerPrefs.Save();
                UiSounds.Enabled = sound;
                app.Music.Enabled = music;
                Debug.Log(failed
                    ? $"[Capturas] Se ha parado por un error tras {count} capturas. Están en {OutputDir}"
                    : $"[Capturas] {count} capturas de {ImageSize.x}×{ImageSize.y}{(device == Device.Phone ? " y el gráfico de funciones" : "")} en {OutputDir}");
                EditorApplication.ExitPlaymode();
            }
        }

        /// <summary>A temporary PanelRenderer that draws into a texture of a given size and takes the app's shell.</summary>
        sealed class Target
        {
            public readonly RenderTexture Texture;
            public VisualElement Root { get; private set; }
            readonly GameObject host;
            readonly PanelSettings settings;
            readonly PanelRenderer renderer;
            readonly VisualElement shell;
            readonly StyleSheet sheet = Resources.Load<StyleSheet>("UI/Quiz29N");

            public Target(PanelSettings original, Vector2Int size, VisualElement shell)
            {
                this.shell = shell;
                Texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
                Texture.Create();
                settings = Object.Instantiate(original);
                settings.targetTexture = Texture;
                settings.clearColor = true;
                settings.colorClearValue = Night;
                host = new GameObject("Capturas Google Play");
                renderer = host.AddComponent<PanelRenderer>();
                renderer.panelSettings = settings;
                renderer.RegisterUIReloadCallback(OnReload);
            }

            void OnReload(PanelRenderer _, VisualElement root, int __)
            {
                if (sheet != null && !root.styleSheets.Contains(sheet))
                    root.styleSheets.Add(sheet);
                root.Add(shell);
                Root = root;
            }

            /// <summary>Takes the shell out first, so destroying the renderer never releases it.</summary>
            public void Dispose()
            {
                renderer.UnregisterUIReloadCallback(OnReload);
                shell.RemoveFromHierarchy();
                Object.Destroy(host);
                Object.Destroy(settings);
                Object.Destroy(Texture);
            }
        }

        static Texture2D Read(RenderTexture source)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = source;
            var image = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            return image;
        }

        /// <summary>
        /// Writes the screen as a PNG. With a <paramref name="background"/> (PC), the screen goes in its middle
        /// inside an ink frame, the way a portrait game shows in a landscape window.
        /// </summary>
        static void Save(RenderTexture source, Texture2D background, string fileName)
        {
            var screen = Read(source);
            var image = screen;
            if (background != null)
            {
                image = new Texture2D(background.width, background.height, TextureFormat.RGB24, false);
                image.SetPixels32(background.GetPixels32());
                var x = (background.width - screen.width) / 2;
                var y = (background.height - screen.height) / 2;
                var frame = new Color32[(screen.width + 2 * PcFrame) * screen.height];
                for (var i = 0; i < frame.Length; i++)
                    frame[i] = Ui.Ink;
                image.SetPixels32(x - PcFrame, y, screen.width + 2 * PcFrame, screen.height, frame);
                image.SetPixels32(x, y, screen.width, screen.height, screen.GetPixels32());
                image.Apply();
                Object.Destroy(screen);
            }
            File.WriteAllBytes(Path.Combine(OutputDir, fileName), image.EncodeToPNG());
            Object.Destroy(image);
        }

        readonly struct Step
        {
            public readonly string Name;
            public readonly float Wait;

            public Step(string name, float wait = 0.6f)
            {
                Name = name;
                Wait = wait;
            }
        }

        /// <summary>
        /// Each step shows a screen, or acts on the one shown, then yields the file name to save once it has settled
        /// (null to wait without saving).
        /// </summary>
        static IEnumerable<Step> PhoneScreens(AppController app)
        {
            var content = app.Content;
            var config = app.Config;
            var rng = new System.Random(Seed);

            app.ShowHome();
            yield return new Step("inicio");

            if (content.Proposals.Count > 0)
            {
                var quiz = new QuizSession(content.Proposals, new List<string>(), null, config.roundsPerGame, rng);
                var quizScreen = new QuizScreen(app, quiz, GameMode.Classic);
                app.Show(quizScreen);
                yield return new Step("clasico_propuesta");

                var party = app.Catalog.Find(quiz.Current.partyId);
                Submit(quizScreen.Root.Query<Button>(className: "party-button")
                    .Where(b => b.Q<Label>()?.text == party?.displayName.ToUpperInvariant()).First());
                yield return new Step("clasico_acierto", 1.2f);

                app.Show(new QuizResultsScreen(app, PlayedQuiz(app, rng), GameMode.Classic, false));
                yield return new Step("clasico_resultado");

                app.ShowTopicSelect();
                yield return new Step("por_tema");

                var parties = app.ProposalParties.Select(p => p.id).ToList();
                var blind = new AffinitySession(content.Proposals, content.AffinityQuestions, parties, config.affinityOptionsPerParty, rng);
                var blindScreen = new AffinityScreen(app, blind);
                app.Show(blindScreen);
                yield return new Step(null);
                Submit(blindScreen.Root.Query<Button>(className: "option").AtIndex(1));
                yield return new Step("a_ciegas_eleccion");

                app.Show(new AffinityResultsScreen(app, PlayedBlind(app, rng)));
                yield return new Step("a_ciegas_resultado", 1f);
            }

            if (content.Promises.Count > 0)
            {
                var promises = new PromiseSession(content.Promises, app.PartyIds, config.promisesPerParty, rng);
                var promiseScreen = new PromiseScreen(app, promises);
                app.Show(promiseScreen);
                yield return new Step("hipocresia_promesa");

                Submit(promiseScreen.Root.Q<Button>(VerdictButton(promises.Current.verdict)));
                yield return new Step("hipocresia_veredicto", 1f);

                app.Show(new PromiseResultsScreen(app, PlayedPromises(app, rng)));
                yield return new Step("hipocresia_resultado");
            }

            // An equal split, so no screenshot reads as a forecast; every vote stays at Abstención.
            var barometer = new BarometerSession(app.PartyIds, config.barometerOtherParties);
            var blocs = barometer.Seats.Blocs.ToList();
            foreach (var id in blocs)
                barometer.Seats.Set(id, SeatCounter.TotalSeats / blocs.Count);
            barometer.Seats.Set(blocs[0], barometer.Seats.Get(blocs[0]) + barometer.Seats.Remaining);
            foreach (var (step, name) in new[]
                     {
                         (BarometerScreen.Step.Seats, "escanos"),
                         (BarometerScreen.Step.Hemicycle, "hemiciclo"),
                         (BarometerScreen.Step.Pacts, "pactos"),
                     })
            {
                app.Show(new BarometerScreen(app, barometer, step));
                yield return new Step("barometro_" + name);
            }

            app.ShowInfo(InfoScreen.Page.Legal);
            yield return new Step("informacion_legal");
            app.ShowInfo(InfoScreen.Page.Methodology);
            yield return new Step("metodologia");
        }

        static string VerdictButton(string verdict)
        {
            switch (verdict)
            {
                case PastPromise.VerdictFulfilled: return "verdict-fulfilled";
                case PastPromise.VerdictBroken: return "verdict-broken";
                default: return "verdict-partial";
            }
        }

        /// <summary>A finished Clásico game: two hits out of every three rounds.</summary>
        static QuizSession PlayedQuiz(AppController app, System.Random rng)
        {
            var session = new QuizSession(app.Content.Proposals, new List<string>(), null, app.Config.roundsPerGame, rng);
            var parties = app.ProposalParties.Select(p => p.id).ToList();
            for (var i = 0; !session.IsFinished; i++)
            {
                var right = session.Current.partyId;
                session.Answer(i % 3 == 2 ? parties.First(id => id != right) : right);
                session.Next();
            }
            return session;
        }

        /// <summary>A finished A ciegas game whose picks go to each party in turn, so no party comes out ahead.</summary>
        static AffinitySession PlayedBlind(AppController app, System.Random rng)
        {
            var parties = app.ProposalParties.Select(p => p.id).ToList();
            var session = new AffinitySession(app.Content.Proposals, app.Content.AffinityQuestions, parties,
                app.Config.affinityOptionsPerParty, rng);
            for (var i = 0; !session.IsFinished; i++)
            {
                var options = session.Current.Options;
                session.Choose(options.FirstOrDefault(p => p.partyId == parties[i % parties.Count]) ?? options[0]);
                session.Next();
            }
            return session;
        }

        /// <summary>A finished Hipocresía game: two right verdicts out of every three.</summary>
        static PromiseSession PlayedPromises(AppController app, System.Random rng)
        {
            var session = new PromiseSession(app.Content.Promises, app.PartyIds, app.Config.promisesPerParty, rng);
            for (var i = 0; !session.IsFinished; i++)
            {
                var right = session.Current.verdict;
                session.Answer(i % 3 == 2
                    ? (right == PastPromise.VerdictFulfilled ? PastPromise.VerdictBroken : PastPromise.VerdictFulfilled)
                    : right);
                session.Next();
            }
            return session;
        }

        /// <summary>Clicks a button the way the keyboard or a gamepad would, so its own handler runs.</summary>
        static void Submit(Button button)
        {
            if (button == null)
                return;
            using (var e = NavigationSubmitEvent.GetPooled())
            {
                e.target = button;
                button.SendEvent(e);
            }
        }

        /// <summary>Nothing but the app's rays: the PC canvas behind each portrait screen.</summary>
        class BlankScreen : AppScreen
        {
            public BlankScreen(AppController app) : base(app)
            {
                Root = new VisualElement();
                Root.AddToClassList("screen");
            }
        }

        /// <summary>The 1024×500 feature graphic: the game's title over its rays, nothing from any party.</summary>
        class FeatureGraphicScreen : AppScreen
        {
            public FeatureGraphicScreen(AppController app) : base(app)
            {
                Root = new VisualElement();
                Root.AddToClassList("screen");
                Root.AddToClassList("screen--center");

                var ribbon = new VisualElement();
                ribbon.AddToClassList("ribbon-row");
                var flag = new VisualElement();
                flag.AddToClassList("flag-es");
                foreach (var stripe in new[] { "flag-es__red", "flag-es__yellow", "flag-es__red" })
                {
                    var part = new VisualElement();
                    part.AddToClassList(stripe);
                    flag.Add(part);
                }
                ribbon.Add(flag);
                ribbon.Add(Ui.MakeLabel("ELECCIONES GENERALES 29N", "ribbon"));
                Root.Add(ribbon);

                var title = Ui.MakeLabel("¿DE QUIÉN ES LA <color=#F4C430>PROPUESTA</color>?", "title");
                title.style.fontSize = 62;
                title.style.marginTop = 14;
                title.style.marginBottom = 10;
                Root.Add(title);

                var subtitle = Ui.MakeLabel("Lee la propuesta y adivina qué partido la firma.", "subtitle");
                subtitle.style.fontSize = 24;
                Root.Add(subtitle);
            }
        }
    }
}
