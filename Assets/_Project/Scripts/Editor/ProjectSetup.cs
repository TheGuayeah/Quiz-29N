using System.IO;
using Quiz29N.Content;
using Quiz29N.Data;
using Quiz29N.UI;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Quiz29N.Editor
{
    /// <summary>
    /// Generates the assets that are not hand-written: panel settings, the six party definitions, catalog,
    /// config and the Main scene, plus player settings and the Test Framework package. Runs automatically
    /// the first time the project is opened (when the scene is missing) and from the "Quiz 29N" menu.
    /// Existing assets are never overwritten.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string SettingsDir = Root + "/Settings";
        const string PartiesDir = SettingsDir + "/Parties";
        const string ScenesDir = Root + "/Scenes";
        const string ScenePath = ScenesDir + "/Main.unity";
        const string ThemePath = SettingsDir + "/Quiz29NTheme.tss";
        const string PanelSettingsPath = SettingsDir + "/QuizPanelSettings.asset";
        const string CatalogPath = SettingsDir + "/PartyCatalog.asset";
        const string ConfigPath = SettingsDir + "/QuizConfig.asset";
        const string TestFrameworkPackage = "com.unity.test-framework";

        static AddRequest addRequest;

        // Reference colors from the design doc. Hex values are approximate until each party's press kit
        // confirms them; edit the assets, not this table. Text colors chosen for WCAG AA contrast.
        static readonly (string id, string name, string brand, string text, bool shadow)[] Parties =
        {
            ("pp", "PP", "#1D84CE", "#FFFFFF", true),               // Neither white (4.0:1) nor dark text reaches AA: white + shadow.
            ("psoe", "PSOE", "#E30613", "#FFFFFF", false),          // 4.9:1
            ("vox", "VOX", "#63BE21", "#18181B", false),            // 7.5:1
            ("fa", "Frente Amplio", "#F03C00", "#18181B", false),   // 4.5:1; white would be 3.9:1
            ("podemos", "Podemos", "#6B2D6F", "#FFFFFF", false),    // 9.4:1
            ("salf", "SALF", "#785A46", "#FFFFFF", false),          // 6.3:1
        };

        static ProjectSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(ScenePath))
                    return;
                Run();
            };
        }

        [MenuItem("Quiz 29N/Configurar proyecto")]
        public static void Run()
        {
            EnsureFolder(SettingsDir);
            EnsureFolder(PartiesDir);
            EnsureFolder(ScenesDir);

            var panelSettings = CreatePanelSettings();
            var catalog = CreateCatalog();
            var config = LoadOrCreate<QuizConfig>(ConfigPath);
            CreateScene(panelSettings, catalog, config);
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            InstallTestFramework();
            Debug.Log("[Quiz 29N] Proyecto configurado: escena, partidos, PanelSettings y ajustes de jugador.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static PanelSettings CreatePanelSettings()
        {
            var existing = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (existing != null)
                return existing;

            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(540, 960);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            AssetDatabase.CreateAsset(settings, PanelSettingsPath);
            return settings;
        }

        static PartyCatalog CreateCatalog()
        {
            var catalog = LoadOrCreate<PartyCatalog>(CatalogPath);
            foreach (var p in Parties)
            {
                var path = $"{PartiesDir}/{p.id}.asset";
                var party = AssetDatabase.LoadAssetAtPath<PartyDefinition>(path);
                if (party == null)
                {
                    party = ScriptableObject.CreateInstance<PartyDefinition>();
                    party.id = p.id;
                    party.displayName = p.name;
                    party.brandColor = Hex(p.brand);
                    party.textColor = Hex(p.text);
                    party.textShadow = p.shadow;
                    AssetDatabase.CreateAsset(party, path);
                }
                if (catalog.Find(p.id) == null)
                    catalog.parties.Add(party);
            }
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.magenta;

        static void CreateScene(PanelSettings panelSettings, PartyCatalog catalog, QuizConfig config)
        {
            if (File.Exists(ScenePath))
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("#1E2A44");
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";

            var appObject = new GameObject("App");
            var document = appObject.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            var controller = appObject.AddComponent<AppController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("catalog").objectReferenceValue = catalog;
            serialized.FindProperty("config").objectReferenceValue = config;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.productName = "Quiz 29N";
            // Portrait locked on mobile; the web build adapts to both orientations through the .landscape class.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        }

        static void InstallTestFramework()
        {
            if (File.ReadAllText("Packages/manifest.json").Contains($"\"{TestFrameworkPackage}\""))
                return;
            addRequest = Client.Add(TestFrameworkPackage);
            EditorApplication.update += WaitForPackage;
        }

        static void WaitForPackage()
        {
            if (addRequest == null || !addRequest.IsCompleted)
                return;
            if (addRequest.Status == StatusCode.Success)
                Debug.Log($"[Quiz 29N] Instalado {addRequest.Result.packageId}");
            else
                Debug.LogWarning($"[Quiz 29N] No se pudo instalar {TestFrameworkPackage}: {addRequest.Error?.message}");
            EditorApplication.update -= WaitForPackage;
            addRequest = null;
        }
    }
}
