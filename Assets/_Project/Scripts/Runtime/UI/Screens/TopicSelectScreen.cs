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
            foreach (var topic in Topics.All)
            {
                var count = app.Content.Proposals.Count(p => p.topic == topic);
                var button = Ui.MakeButton(Topics.DisplayName(topic).ToUpperInvariant(), () => app.StartByTopic(topic), "topic-button");
                // Topics left empty by equalization (one party had nothing) stay visible but disabled.
                button.SetEnabled(count > 0);
                list.Add(button);
            }
        }
    }
}
