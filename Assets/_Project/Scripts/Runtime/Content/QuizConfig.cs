using System.Collections.Generic;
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

        [Tooltip("Public corrections log. Empty hides the link.")]
        public string correctionsUrl = "";

        [Header("Clásico / Por tema")]
        public int roundsPerGame = 12;

        [Tooltip("Proposal ids remembered to avoid repeats in the next games (about 5 games).")]
        public int recentHistorySize = 60;

        [Header("A ciegas (Afinidad)")]
        [Tooltip("Blind options per party in each question. Design: 3 per party, 18 cards.")]
        public int affinityOptionsPerParty = 3;

        // Clockwise from the upper-right vertex, so top to bottom: right side pp, vox, salf; left side psoe, fa, podemos.
        [Tooltip("Fixed axis order of the Afinidad radar, clockwise from the upper-right vertex. " +
                 "Parties missing from the list are appended in the session order. Design decision, see Docs/Diseno.md.")]
        public List<string> radarPartyOrder = new List<string> { "pp", "vox", "salf", "podemos", "fa", "psoe" };

        [Header("Hipocresía")]
        public int promisesPerParty = 3;

        [Tooltip("Show the per-party honesty bar chart at the end of Hipocresía (decision recorded in Docs/Diseno.md). " +
                 "Off shows only the player's hits.")]
        public bool showPromiseBalanceByParty = true;

        // Seats in the Congreso, XV legislatura (Oct 2026): PP, PSOE, VOX, Frente Amplio (its parties sit in the
        // Sumar group), Podemos, SALF (no seats; MEPs only). Update it if the seat count changes.
        [Tooltip("Tie-break order of the Hipocresía chart (rows go from most to least honest): current weight in the " +
                 "Congreso, largest first. Parties missing from the list go last. Design decision, see Docs/Diseno.md.")]
        public List<string> promiseChartPartyOrder = new List<string> { "pp", "psoe", "vox", "fa", "podemos", "salf" };

        [Header("Barómetro")]
        [Tooltip("Parties grouped in \"Otros\" (in gray, no party colors). Split mode lets the player set each one.")]
        public List<string> barometerOtherParties = new List<string> { "ERC", "Junts", "PNV", "EH Bildu", "BNG", "CC", "UPN" };

        // Design: PP, VOX and SALF always on the right; the rest, with "otros" in the middle, on the left.
        [Tooltip("Hemicycle, left half, from the far left to the middle. \"otros\" is the gray group. Parties missing " +
                 "from both lists are added here before \"otros\". Design decision, see Docs/Diseno.md.")]
        public List<string> hemicycleLeftOrder = new List<string> { "podemos", "fa", "psoe", "otros" };

        [Tooltip("Hemicycle, right half, from the middle to the far right.")]
        public List<string> hemicycleRightOrder = new List<string> { "pp", "vox", "salf" };

        [Header("Pruebas (solo Editor)")]
        [Tooltip("Plays Hipocresía with the real draft promises in Docs/Hipocresia/promesas_borrador.json instead of " +
                 "promises.json, accepting unverified entries and missing sources. Editor only: builds always ignore it, " +
                 "and drafts never go to StreamingAssets until they pass the double review.")]
        public bool previewDraftPromises;
        [Tooltip("Plays Clásico, Por tema and Afinidad with the real draft proposals in Docs/Propuestas/propuestas_borrador.json " +
                 "(2023 general and 2024 European programs) instead of proposals.json. Parties without any proposal are left " +
                 "out of those modes. Editor only: builds always ignore it.")]
        public bool previewDraftProposals;
    }
}
