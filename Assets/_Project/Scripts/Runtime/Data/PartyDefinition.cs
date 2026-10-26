using UnityEngine;

namespace Quiz29N.Data
{
    /// <summary>
    /// A party shown as an answer button. Colors and logos come from each party's official press kit
    /// and live in assets, never in code.
    /// </summary>
    [CreateAssetMenu(menuName = "Quiz 29N/Party Definition", fileName = "Party")]
    public class PartyDefinition : ScriptableObject
    {
        [Tooltip("Stable id used by the content JSON: pp, psoe, vox, fa, podemos, salf.")]
        public string id;

        [Tooltip("Name shown on the button. The color is never the only cue.")]
        public string displayName;

        [Tooltip("Button background.")]
        public Color brandColor = Color.gray;

        [Tooltip("Button text color. Must reach WCAG AA contrast against brandColor.")]
        public Color textColor = Color.white;

        [Tooltip("Adds a text shadow when the brand color does not reach AA contrast with any text color.")]
        public bool textShadow;

        [Tooltip("Official logo from the press kit, unmodified. Leave empty until the kit is available.")]
        public Sprite logo;

        [Tooltip("Link to the official program PDF for the 29N general election.")]
        public string programUrl;

        [Tooltip("Whether the party ran in the 2023 general election (its parties may have run inside another list).")]
        public bool ranInGeneral2023 = true;

        [Tooltip("Link to the program for the 2023 general election (source for Hipocresía). Empty if pending.")]
        public string program2023Url;

        [Tooltip("Link to the official program for the 2024 European election (source for Hipocresía). Empty if pending or none.")]
        public string europeanProgramUrl;
    }
}
