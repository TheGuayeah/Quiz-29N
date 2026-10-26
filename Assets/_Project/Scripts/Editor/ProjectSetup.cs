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
    /// the first time the project is opened (when the scene is missing), when the scene still uses a UIDocument,
    /// and from the "Quiz 29N" menu. Existing assets are never overwritten.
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
        static readonly (string id, string name, string brand, string text, bool shadow, bool ran2023)[] Parties =
        {
            ("pp", "PP", "#1D84CE", "#FFFFFF", true, true),               // Neither white (4.0:1) nor dark text reaches AA: white + shadow.
            ("psoe", "PSOE", "#E30613", "#FFFFFF", false, true),          // 4.9:1
            ("vox", "VOX", "#63BE21", "#18181B", false, true),            // 7.5:1
            ("fa", "Frente Amplio", "#F03C00", "#18181B", false, true),   // 4.5:1; white would be 3.9:1
            ("podemos", "Podemos", "#6B2D6F", "#FFFFFF", false, true),    // 9.4:1
            ("salf", "SALF", "#785A46", "#FFFFFF", false, false),         // 6.3:1; founded in 2024, not in the 2023 general election
        };

        static ProjectSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode)
                    return;
                // First open (no scene yet) or a scene from before the switch to PanelRenderer.
                if (!File.Exists(ScenePath) || File.ReadAllText(ScenePath).Contains("UnityEngine.UIElements.UIDocument"))
                    Run();
            };
        }

        [MenuItem("Quiz 29N/Configurar proyecto")]
        public static void Run()
        {
            EnsureFolder(SettingsDir);
            EnsureFolder(PartiesDir);
            EnsureFolder(ScenesDir);

            CreatePanelSettings();
            CreateCatalog();
            LoadOrCreate<QuizConfig>(ConfigPath);
            // Write the new assets to disk and reload them, so the scene stores references to persisted
            // assets. Wiring the in-memory instances right after CreateAsset left them as {fileID: 0}.
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            var catalog = AssetDatabase.LoadAssetAtPath<PartyCatalog>(CatalogPath);
            var config = AssetDatabase.LoadAssetAtPath<QuizConfig>(ConfigPath);

            if (File.Exists(ScenePath))
                RepairScene(panelSettings, catalog, config);
            else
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
                    party.ranInGeneral2023 = p.ran2023;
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
            appObject.AddComponent<PanelRenderer>();
            var controller = appObject.AddComponent<AppController>();
            WireApp(controller, panelSettings, catalog, config);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        /// <summary>
        /// Updates App in an existing scene: swaps a UIDocument for a PanelRenderer and fills empty references.
        /// Set references are kept.
        /// </summary>
        static void RepairScene(PanelSettings panelSettings, PartyCatalog catalog, QuizConfig config)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.isLoaded)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            var changed = false;
            foreach (var root in scene.GetRootGameObjects())
            foreach (var controller in root.GetComponentsInChildren<AppController>(true))
                changed |= WireApp(controller, panelSettings, catalog, config);

            if (changed)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("[Quiz 29N] Escena Main actualizada: PanelRenderer y referencias vacías.");
            }
        }

        /// <summary>
        /// Makes sure App renders through a PanelRenderer and assigns panel settings, catalog and config only where
        /// they are missing. Returns true if anything changed.
        /// </summary>
        static bool WireApp(AppController controller, PanelSettings panelSettings, PartyCatalog catalog, QuizConfig config)
        {
            var changed = false;
            var renderer = controller.GetComponent<PanelRenderer>();

            // Scenes made before the switch to PanelRenderer carry a UIDocument: replace it, keeping its panel settings.
            var document = controller.GetComponent<UIDocument>();
            if (document != null)
            {
                var documentSettings = document.panelSettings;
                Object.DestroyImmediate(document);
                if (renderer == null)
                    renderer = controller.gameObject.AddComponent<PanelRenderer>();
                if (renderer.panelSettings == null)
                    renderer.panelSettings = documentSettings;
                changed = true;
            }

            if (renderer == null)
            {
                renderer = controller.gameObject.AddComponent<PanelRenderer>();
                changed = true;
            }

            if (renderer.panelSettings == null)
            {
                renderer.panelSettings = panelSettings;
                changed = true;
            }
            if (changed)
                EditorUtility.SetDirty(renderer);

            var serialized = new SerializedObject(controller);
            changed |= AssignIfEmpty(serialized.FindProperty("catalog"), catalog);
            changed |= AssignIfEmpty(serialized.FindProperty("config"), config);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }

        static bool AssignIfEmpty(SerializedProperty property, Object value)
        {
            if (property.objectReferenceValue != null)
                return false;
            property.objectReferenceValue = value;
            return true;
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
