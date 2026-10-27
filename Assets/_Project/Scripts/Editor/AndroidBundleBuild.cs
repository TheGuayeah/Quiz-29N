using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Quiz29N.Editor
{
    /// <summary>
    /// Builds the Android App Bundle (.aab) for Google Play into Builds/Android: IL2CPP, ARM64 (Play requires
    /// 64-bit), signed with the project's upload keystore. Unity never stores keystore passwords, so they must be
    /// typed in Project Settings → Player → Publishing Settings in the same Editor session; without them it stops
    /// instead of signing with the debug key, which Play rejects. Builds never load the Editor-only drafts: they ship
    /// whatever is in StreamingAssets/content.
    /// Run it from the "Quiz 29N" menu, or from outside the Editor by creating Temp/quiz29n-aab.request.
    /// </summary>
    [InitializeOnLoad]
    public static class AndroidBundleBuild
    {
        const string RequestPath = "Temp/quiz29n-aab.request";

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
            File.Delete(RequestPath);
            Build();
        }

        [MenuItem("Quiz 29N/Compilar app bundle (Google Play)")]
        static void Build()
        {
            if (!PlayerSettings.Android.useCustomKeystore || !File.Exists(PlayerSettings.Android.keystoreName) ||
                string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName) ||
                string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
            {
                Debug.LogError("[AAB] Falta la clave de subida. En Project Settings → Player → Android → Publishing Settings, " +
                               "activa Custom Keystore, elige el keystore y el alias y escribe sus contraseñas (Unity no las guarda entre sesiones).");
                return;
            }

            // What Play requires: an app bundle, 64-bit code (IL2CPP for ARM64).
            EditorUserBuildSettings.buildAppBundle = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var version = PlayerSettings.bundleVersion;
            var code = PlayerSettings.Android.bundleVersionCode;
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Android"));
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, $"QuizElectoral-{version}-{code}.aab");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            });

            var summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
                Debug.Log($"[AAB] Compilado: {path} ({summary.totalSize / (1024f * 1024f):0.0} MB, versión {version}, código {code}, " +
                          $"{summary.totalTime.TotalMinutes:0.0} min)");
            else
                Debug.LogError($"[AAB] La compilación ha fallado ({summary.result}, {summary.totalErrors} errores). Revisa la consola.");
        }
    }
}
