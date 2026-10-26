using System;
using System.Globalization;
using System.Linq;
using Quiz29N.Data;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    public class TopicSelectScreen : AppScreen
    {
        public TopicSelectScreen(AppController app) : base(app)
        {
            Root = Ui.Load("TopicSelect");
            Q<Button>("back").clicked += OnBack;

            var list = Q<ScrollView>("topics");
            // Alphabetical by display name, ignoring accents ("Economía" before "Educación").
            var alphabetical = Topics.All.OrderBy(Topics.DisplayName,
                StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase));
            foreach (var topic in alphabetical)
            {
                var count = app.Content.Proposals.Count(p => p.topic == topic);
                // Icon on the left, name centered; the spacer balances the icon so the text stays centered.
                var button = new Button(() => app.StartByTopic(topic));
                button.AddToClassList("topic-button");
                button.Add(new TopicIcon(topic));
                button.Add(Ui.MakeLabel(Topics.DisplayName(topic).ToUpperInvariant(), "topic-button__label"));
                var spacer = new VisualElement();
                spacer.AddToClassList("topic-button__spacer");
                button.Add(spacer);
                // Topics left empty by equalization (one party had nothing) stay visible but disabled.
                button.SetEnabled(count > 0);
                list.Add(button);
            }
        }
    }
}
