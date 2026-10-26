using System.Collections.Generic;

namespace Quiz29N.Data
{
    /// <summary>The eight topics of the proposal bank. Ids are the values of <c>Proposal.topic</c>.</summary>
    public static class Topics
    {
        public const string Housing = "vivienda";
        public const string Economy = "economia";
        public const string Employment = "empleo";
        public const string Health = "sanidad";
        public const string Education = "educacion";
        public const string Immigration = "inmigracion";
        public const string Territorial = "territorial";
        public const string Environment = "medioambiente";

        public static readonly IReadOnlyList<string> All = new[]
        {
            Housing, Economy, Employment, Health, Education, Immigration, Territorial, Environment
        };

        static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>
        {
            { Housing, "Vivienda" },
            { Economy, "Economía e impuestos" },
            { Employment, "Empleo" },
            { Health, "Sanidad" },
            { Education, "Educación" },
            { Immigration, "Inmigración" },
            { Territorial, "Modelo territorial" },
            { Environment, "Medio ambiente y energía" },
        };

        public static bool IsValid(string topicId) => topicId != null && DisplayNames.ContainsKey(topicId);

        public static string DisplayName(string topicId) =>
            topicId != null && DisplayNames.TryGetValue(topicId, out var name) ? name : topicId;
    }
}
