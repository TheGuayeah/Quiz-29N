using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Quiz29N.Editor
{
    /// <summary>
    /// Web build for itch.io, played in the browser: Builds/Web/QuizElectoral-{version}, plus a zip of its contents
    /// with index.html at the root, which is what itch.io expects. Brotli with decompression fallback, because
    /// itch.io does not send the Content-Encoding header Brotli needs. The minimal template, only the canvas: the
    /// default one adds a footer that the frame would cut, and itch.io has its own fullscreen button. 450×800 is
    /// portrait 9:16, like the app, and short enough for a laptop screen under itch.io's header; the itch.io page
    /// must embed it at that same size. The test build with drafts (<see cref="BuildDrafts"/>) is only for a
    /// restricted or password-protected page, never a public one. Afterwards the Editor goes back to the platform it was on.
    /// Run it from the "Quiz 29N" menu, or from outside the Editor by creating Temp/quiz29n-web.request
    /// (write "drafts" in it for the build with drafts), or in batch mode with
    /// -executeMethod Quiz29N.Editor.WebBuild.BuildFromCommandLine (add -drafts for the build with drafts).
    /// </summary>
    [InitializeOnLoad]
    public static class WebBuild
    {
        const string RequestPath = "Temp/quiz29n-web.request";
        const int CanvasWidth = 450;
        const int CanvasHeight = 800;

        static double nextRequestCheck;

        static WebBuild()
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
            var withDrafts = File.ReadAllText(RequestPath).Trim().ToLowerInvariant() == "drafts";
            File.Delete(RequestPath);
            Build(withDrafts);
        }

        public static void BuildFromCommandLine() =>
            EditorApplication.Exit(Build(System.Environment.GetCommandLineArgs().Contains("-drafts")) ? 0 : 1);

        [MenuItem("Quiz 29N/Compilar build Web (itch.io)")]
        static void BuildRelease() => Build(false);

        [MenuItem("Quiz 29N/Compilar build Web con borradores (itch.io, página restringida)")]
        static void BuildWithDrafts() => Build(true);

        static bool Build(bool withDrafts)
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.template = "APPLICATION:Minimal";
            PlayerSettings.defaultWebScreenWidth = CanvasWidth;
            PlayerSettings.defaultWebScreenHeight = CanvasHeight;

            var name = $"QuizElectoral-{PlayerSettings.bundleVersion}{(withDrafts ? "-borradores" : "")}";
            var root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Web"));
            var dir = Path.Combine(root, name);
            var zip = Path.Combine(root, name + ".zip");
            if (Directory.Exists(dir))
                Directory.Delete(dir, true);
            Directory.CreateDirectory(root);

            var previousTarget = EditorUserBuildSettings.activeBuildTarget;
            var previousGroup = BuildPipeline.GetBuildTargetGroup(previousTarget);
            BuildReport report;
            try
            {
                if (withDrafts && !BuildDrafts.Copy())
                    return false;
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = dir,
                    target = BuildTarget.WebGL,
                    targetGroup = BuildTargetGroup.WebGL,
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
            var succeeded = summary.result == BuildResult.Succeeded;
            if (succeeded)
            {
                if (File.Exists(zip))
                    File.Delete(zip);
                ZipFile.CreateFromDirectory(dir, zip);
                Debug.Log($"[Web] Compilado: {zip} ({new FileInfo(zip).Length / (1024f * 1024f):0.0} MB, versión " +
                          $"{PlayerSettings.bundleVersion}, {summary.totalTime.TotalMinutes:0.0} min" +
                          $"{(withDrafts ? ", con borradores: solo para una página restringida" : "")})");
            }
            else
            {
                Debug.LogError($"[Web] La compilación ha fallado ({summary.result}, {summary.totalErrors} errores). Revisa la consola.");
            }

            if (EditorUserBuildSettings.activeBuildTarget != previousTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(previousGroup, previousTarget);
            return succeeded;
        }
    }
}
