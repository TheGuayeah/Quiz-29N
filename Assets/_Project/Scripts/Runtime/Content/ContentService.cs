using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Quiz29N.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace Quiz29N.Content
{
    /// <summary>
    /// Loads the content JSON files. Order: remote CDN (then cached in persistentDataPath), else the newest
    /// of cache and the StreamingAssets copy, so the game works offline or if the CDN is down.
    /// </summary>
    public class ContentService
    {
        public const string ProposalsFile = "proposals.json";
        public const string AffinityFile = "affinity.json";
        public const string PromisesFile = "promises.json";

        readonly QuizConfig config;
        readonly IList<string> partyIds;

        public ContentService(QuizConfig config, IList<string> partyIds)
        {
            this.config = config;
            this.partyIds = partyIds;
        }

        static string CacheDirectory => Path.Combine(Application.persistentDataPath, "content");

        public IEnumerator Load(Action<GameContent> onLoaded)
        {
            ProposalBank proposals = null;
            AffinityBank affinity = null;
            PromiseBank promises = null;

            yield return LoadFile<ProposalBank>(ProposalsFile, b => b.contentVersion, b => proposals = b);
            yield return LoadFile<AffinityBank>(AffinityFile, b => b.contentVersion, b => affinity = b);
            yield return LoadFile<PromiseBank>(PromisesFile, b => b.contentVersion, b => promises = b);

            var warnings = new List<string>();
            var validProposals = ContentValidator.ValidateProposals(proposals, partyIds, warnings);
            var validAffinity = ContentValidator.ValidateAffinity(affinity, validProposals, partyIds, warnings);
            var validPromises = ContentValidator.ValidatePromises(promises, partyIds, warnings);
            foreach (var warning in warnings)
                Debug.LogWarning($"[Content] {warning}");

            var isSample = (proposals?.isSample ?? false) || (affinity?.isSample ?? false) || (promises?.isSample ?? false);
            onLoaded(new GameContent(validProposals, validAffinity, validPromises, isSample,
                proposals?.contentVersion ?? 0, warnings));
        }

        IEnumerator LoadFile<T>(string fileName, Func<T, int> versionOf, Action<T> onDone) where T : class
        {
            if (!string.IsNullOrEmpty(config.remoteContentBaseUrl))
            {
                string remoteJson = null;
                var url = config.remoteContentBaseUrl.TrimEnd('/') + "/" + fileName;
                yield return Download(url, config.remoteTimeoutSeconds, json => remoteJson = json);
                var remote = Parse<T>(remoteJson, url);
                if (remote != null)
                {
                    WriteCache(fileName, remoteJson);
                    onDone(remote);
                    yield break;
                }
            }

            var cached = Parse<T>(ReadCache(fileName), "cache/" + fileName);

            string fallbackJson = null;
            yield return Download(StreamingAssetsUrl(fileName), 0, json => fallbackJson = json);
            var fallback = Parse<T>(fallbackJson, "StreamingAssets/" + fileName);

            if (cached != null && (fallback == null || versionOf(cached) >= versionOf(fallback)))
                onDone(cached);
            else
                onDone(fallback);
        }

        static string StreamingAssetsUrl(string fileName)
        {
            var path = Path.Combine(Application.streamingAssetsPath, "content", fileName);
            // Android and WebGL already return a URL; desktop and iOS return a plain path.
            return path.Contains("://") ? path : new Uri(path).AbsoluteUri;
        }

        static IEnumerator Download(string url, int timeoutSeconds, Action<string> onDone)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                if (timeoutSeconds > 0)
                    request.timeout = timeoutSeconds;
                yield return request.SendWebRequest();
                onDone(request.result == UnityWebRequest.Result.Success ? request.downloadHandler.text : null);
            }
        }

        static T Parse<T>(string json, string origin) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;
            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Content] JSON no válido en {origin}: {e.Message}");
                return null;
            }
        }

        static string ReadCache(string fileName)
        {
            try
            {
                var path = Path.Combine(CacheDirectory, fileName);
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Content] No se pudo leer la caché: {e.Message}");
                return null;
            }
        }

        static void WriteCache(string fileName, string json)
        {
            try
            {
                Directory.CreateDirectory(CacheDirectory);
                File.WriteAllText(Path.Combine(CacheDirectory, fileName), json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Content] No se pudo guardar la caché: {e.Message}");
            }
        }
    }
}
