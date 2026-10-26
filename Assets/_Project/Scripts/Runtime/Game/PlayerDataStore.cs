using System;
using System.Collections.Generic;
using UnityEngine;

namespace Quiz29N.Game
{
    /// <summary>Saves <see cref="PlayerData"/> as JSON in PlayerPrefs (works the same on mobile and WebGL).</summary>
    public class PlayerDataStore
    {
        const string Key = "quiz29n.player";

        public PlayerData Data { get; private set; }

        public PlayerDataStore()
        {
            Data = Load();
        }

        static PlayerData Load()
        {
            var json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json))
                return new PlayerData();
            try
            {
                return JsonUtility.FromJson<PlayerData>(json) ?? new PlayerData();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[PlayerData] Datos locales no válidos, se reinician: {e.Message}");
                return new PlayerData();
            }
        }

        public void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        /// <summary>Remembers the proposals of a finished game, keeping only the newest <paramref name="max"/>.</summary>
        public void AddRecent(IEnumerable<string> proposalIds, int max)
        {
            var recent = Data.recentProposalIds;
            foreach (var id in proposalIds)
            {
                recent.Remove(id);
                recent.Add(id);
            }
            if (recent.Count > max)
                recent.RemoveRange(0, recent.Count - max);
        }

        public int BestScore(GameMode mode)
        {
            var entry = Data.bestScores.Find(b => b.mode == mode.ToString());
            return entry?.score ?? 0;
        }

        /// <returns>True when <paramref name="score"/> is a new best for the mode.</returns>
        public bool RecordScore(GameMode mode, int score)
        {
            var entry = Data.bestScores.Find(b => b.mode == mode.ToString());
            if (entry == null)
            {
                Data.bestScores.Add(new ModeBest { mode = mode.ToString(), score = score });
                return score > 0;
            }
            if (score <= entry.score)
                return false;
            entry.score = score;
            return true;
        }
    }
}
