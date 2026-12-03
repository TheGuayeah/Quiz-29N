using System.IO;
using Quiz29N.Content;
using UnityEditor;
using UnityEngine;

namespace Quiz29N.Editor
{
    /// <summary>
    /// The unverified drafts a test build carries (closed testing on Play, a restricted itch.io page): copied into
    /// StreamingAssets/drafts just before the build and deleted right after, so a normal build never ships them.
    /// The app plays them like the Editor preview does, with every round marked as a draft.
    /// </summary>
    static class BuildDrafts
    {
        const string Folder = "Assets/StreamingAssets/" + ContentService.BuildDraftsFolder;

        public static bool Copy()
        {
            var root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            Directory.CreateDirectory(Folder);
            foreach (var draft in new[] { ContentService.DraftProposalsPath, ContentService.DraftPromisesPath })
            {
                var source = Path.Combine(root, draft);
                if (!File.Exists(source))
                {
                    Debug.LogError($"[Build] Falta el borrador {draft}.");
                    return false;
                }
                File.Copy(source, Path.Combine(Folder, Path.GetFileName(draft)), true);
            }
            AssetDatabase.Refresh();
            return true;
        }

        public static void Delete()
        {
            FileUtil.DeleteFileOrDirectory(Folder);
            FileUtil.DeleteFileOrDirectory(Folder + ".meta");
            AssetDatabase.Refresh();
        }
    }
}
