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

        /// <summary>Real Hipocresía promises awaiting review, relative to the project folder. Editor preview only.</summary>
        public const string DraftPromisesPath = "Docs/Hipocresia/promesas_borrador.json";
        /// <summary>Real proposals from the 2023 and 2024 programs awaiting review. Editor preview only.</summary>
        public const string DraftProposalsPath = "Docs/Propuestas/propuestas_borrador.json";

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

            var draftProposals = false;
            var draftPromises = false;
#if UNITY_EDITOR
            if (config.previewDraftProposals)
            {
                var draft = LoadDraft<ProposalBank>(DraftProposalsPath, "QuizConfig.previewDraftProposals", ProposalsFile);
                if (draft != null)
                {
                    Debug.LogWarning($"[Content] Clásico, Por tema y Afinidad usan el BORRADOR sin verificar ({draft.proposals.Count} propuestas).");
                    proposals = draft;
                    // The curated questions point at the placeholder ids; Afinidad builds its rounds from the drafts instead.
                    affinity = null;
                    draftProposals = true;
                }
            }
            if (config.previewDraftPromises)
            {
                var draft = LoadDraft<PromiseBank>(DraftPromisesPath, "QuizConfig.previewDraftPromises", PromisesFile);
                if (draft != null)
                {
                    Debug.LogWarning($"[Content] Hipocresía usa el BORRADOR sin verificar ({draft.promises.Count} promesas).");
                    promises = draft;
                    draftPromises = true;
                }
            }
#endif

            var warnings = new List<string>();
            var proposalPartyIds = draftProposals
                ? ContentValidator.PartiesWithProposals(proposals, partyIds, warnings)
                : new List<string>(partyIds);
            var validProposals = ContentValidator.ValidateProposals(proposals, proposalPartyIds, warnings, draftProposals);
            var validAffinity = ContentValidator.ValidateAffinity(affinity, validProposals, proposalPartyIds, warnings);
            var validPromises = ContentValidator.ValidatePromises(promises, partyIds, warnings, draftPromises);
            foreach (var warning in warnings)
                Debug.LogWarning($"[Content] {warning}");

            var isSample = (proposals?.isSample ?? false) || (affinity?.isSample ?? false) || (promises?.isSample ?? false);
            onLoaded(new GameContent(validProposals, validAffinity, validPromises, isSample,
                proposals?.contentVersion ?? 0, warnings, proposalPartyIds, draftProposals, draftPromises));
        }

#if UNITY_EDITOR
        /// <param name="relativePath">Relative to the project folder.</param>
        static T LoadDraft<T>(string relativePath, string flagName, string fallbackFile) where T : class
        {
            var path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", relativePath));
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[Content] No hay borrador en {relativePath}; se usa {fallbackFile}.");
                return null;
            }
            var bank = Parse<T>(File.ReadAllText(path), relativePath);
            if (bank != null)
                Debug.LogWarning($"[Content] Vista previa de borradores activa. Desactiva {flagName} para volver a {fallbackFile}.");
            return bank;
        }
#endif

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
