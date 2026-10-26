using UnityEngine;

namespace Quiz29N.Content
{
    /// <summary>Game-wide settings that should be changeable without touching code.</summary>
    [CreateAssetMenu(menuName = "Quiz 29N/Quiz Config", fileName = "QuizConfig")]
    public class QuizConfig : ScriptableObject
    {
        [Header("Content")]
        [Tooltip("Base URL of the remote content (CDN). Empty = only cache + StreamingAssets fallback.")]
        public string remoteContentBaseUrl = "";

        [Tooltip("Seconds before a remote download is abandoned in favor of the cache.")]
        public int remoteTimeoutSeconds = 8;

        [Header("Links")]
        [Tooltip("Form or page to report a proposal. The proposal id is appended as ?id=. Empty hides the button.")]
        public string reportUrl = "";

        [Tooltip("Public link of the game, used when sharing results.")]
        public string shareUrl = "";

        [Tooltip("Public corrections log. Empty hides the link.")]
        public string correctionsUrl = "";

        [Header("Clásico / Por tema")]
        public int roundsPerGame = 12;

        [Tooltip("Proposal ids remembered to avoid repeats in the next games (about 5 games).")]
        public int recentHistorySize = 60;

        [Header("Afinidad")]
        [Tooltip("Blind options per party in each question. Design: 3 per party, 18 cards.")]
        public int affinityOptionsPerParty = 3;

        [Header("Hipocresía")]
        public int promisesPerParty = 3;

        [Tooltip("Open neutrality decision in the design: show each party's promise balance at the end, or only the player's hits.")]
        public bool showPromiseBalanceByParty;
    }
}
