using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_ANDROID
using UnityEditor.Android;
#endif

namespace Quiz29N.Editor
{
    /// <summary>
    /// Builds the Android App Bundle (.aab) for Google Play into Builds/Android: IL2CPP, ARM64 (Play requires
    /// 64-bit), signed with the project's upload keystore. Unity never stores keystore passwords, so they must be
    /// typed in Project Settings → Player → Publishing Settings in the same Editor session; without them it stops
    /// instead of signing with the debug key, which Play rejects. A normal build ships only StreamingAssets/content.
    /// The test build with drafts (for closed testing only, never production) also carries the unverified drafts
    /// (<see cref="BuildDrafts"/>). Before building it sets the adaptive launcher icon from
    /// Icons/Android (made by Tools/generate_android_icons.py): every supported Android version draws that one, and
    /// without it the launcher shows Unity's logo even with a default icon set.
    /// Run it from the "Quiz 29N" menu, or from outside the Editor by creating Temp/quiz29n-aab.request. Words in it:
    /// "bump" raises the version code first (Play rejects a code it has already received), "version=X" sets the
    /// version name, and "drafts" makes the test build with drafts.
    /// </summary>
    [InitializeOnLoad]
    public static class AndroidBundleBuild
    {
        const string RequestPath = "Temp/quiz29n-aab.request";
        const string IconBackground = "Assets/_Project/Icons/Android/icon_background.png";
        const string IconForeground = "Assets/_Project/Icons/Android/icon_foreground.png";

        static double nextRequestCheck;

        static AndroidBundleBuild()
        {
            EditorApplication.update += CheckRequest;
        }

        static void CheckRequest()
        {
            if (EditorApplication.timeSinceStartup < nextRequestCheck)
                return;
            nextRequestCheck = EditorApplication.timeSinceStartup + 1;
            if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(RequestPath))
                return;
            var words = File.ReadAllText(RequestPath).Trim().ToLowerInvariant().Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
            File.Delete(RequestPath);
            foreach (var word in words.Where(w => w.StartsWith("version=")))
                PlayerSettings.bundleVersion = word.Substring("version=".Length);
            if (words.Contains("bump"))
                PlayerSettings.Android.bundleVersionCode++;
            Build(words.Contains("drafts"));
        }

        [MenuItem("Quiz 29N/Compilar app bundle (Google Play)")]
        static void BuildRelease() => Build(false);

        [MenuItem("Quiz 29N/Compilar app bundle de prueba con borradores (solo prueba cerrada)")]
        static void BuildWithDrafts() => Build(true);

        static void Build(bool withDrafts)
        {
            if (!PlayerSettings.Android.useCustomKeystore || !File.Exists(PlayerSettings.Android.keystoreName) ||
                string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName) ||
                string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
            {
                Debug.LogError("[AAB] Falta la clave de subida. En Project Settings → Player → Android → Publishing Settings, " +
                               "activa Custom Keystore, elige el keystore y el alias y escribe sus contraseñas (Unity no las guarda entre sesiones).");
                return;
            }

            if (!ApplyIcons())
                return;

            // What Play requires: an app bundle, 64-bit code (IL2CPP for ARM64).
            EditorUserBuildSettings.buildAppBundle = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var version = PlayerSettings.bundleVersion;
            var code = PlayerSettings.Android.bundleVersionCode;
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Android"));
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, $"QuizElectoral-{version}-{code}{(withDrafts ? "-borradores" : "")}.aab");

            BuildReport report;
            try
            {
                if (withDrafts && !BuildDrafts.Copy())
                    return;
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = path,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,
                });
            }
            finally
            {
                // The drafts must never stay in StreamingAssets: the next normal build would ship them.
                if (withDrafts)
                    BuildDrafts.Delete();
            }

            var summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
                Debug.Log($"[AAB] Compilado: {path} ({summary.totalSize / (1024f * 1024f):0.0} MB, versión {version}, código {code}, " +
                          $"{summary.totalTime.TotalMinutes:0.0} min{(withDrafts ? ", con borradores: solo para prueba cerrada" : "")})");
            else
                Debug.LogError($"[AAB] La compilación ha fallado ({summary.result}, {summary.totalErrors} errores). Revisa la consola.");
        }

        /// <summary>The adaptive icon's two layers (background first, then foreground), at every density.</summary>
        static bool ApplyIcons()
        {
#if UNITY_ANDROID
            var background = AssetDatabase.LoadAssetAtPath<Texture2D>(IconBackground);
            var foreground = AssetDatabase.LoadAssetAtPath<Texture2D>(IconForeground);
            if (background == null || foreground == null)
            {
                Debug.LogError($"[AAB] Faltan las capas del icono en {Path.GetDirectoryName(IconBackground)}. " +
                               "Genéralas con python3 Tools/generate_android_icons.py.");
                return false;
            }
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            foreach (var icon in icons)
                icon.SetTextures(background, foreground);
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, icons);
            return true;
#else
            Debug.LogError("[AAB] Cambia la plataforma a Android en Build Profiles antes de compilar el app bundle.");
            return false;
#endif
        }
    }
}
