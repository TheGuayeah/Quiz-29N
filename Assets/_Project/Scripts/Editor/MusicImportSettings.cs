using Quiz29N.Platform;
using UnityEditor;
using UnityEngine;

namespace Quiz29N.Editor
{
    /// <summary>
    /// Import settings for the theme music in Resources/Audio/Music, applied on (re)import so they don't depend
    /// on someone setting them by hand: Vorbis everywhere, the long menu loop kept compressed in memory and the
    /// short jingles decompressed on load so they start without delay.
    /// </summary>
    class MusicImportSettings : AssetPostprocessor
    {
        const string MusicFolder = "/Resources/" + MusicPlan.Folder;

        void OnPreprocessAudio()
        {
            if (!assetPath.Replace('\\', '/').Contains(MusicFolder))
                return;

            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            settings.loadType = assetPath.Contains(MusicPlan.LoopClip)
                ? AudioClipLoadType.CompressedInMemory
                : AudioClipLoadType.DecompressOnLoad;
            importer.defaultSampleSettings = settings;
        }
    }
}
