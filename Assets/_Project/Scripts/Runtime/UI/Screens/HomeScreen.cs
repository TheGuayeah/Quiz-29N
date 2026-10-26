using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>Direct access to the four modes, with the legal information button highlighted.</summary>
    public class HomeScreen : AppScreen
    {
        public HomeScreen(AppController app) : base(app)
        {
            Root = Ui.Load("Home");
            Ui.SetVisible(Q<Label>("sample-banner"), app.Content.IsSample);

            Bind("mode-classic", app.StartClassic, app.Content.Proposals.Count > 0);
            Bind("mode-topic", app.ShowTopicSelect, app.Content.Proposals.Count > 0);
            Bind("mode-affinity", app.StartAffinity, app.Content.Proposals.Count > 0);
            Bind("mode-hypocrisy", app.StartHypocrisy, app.Content.Promises.Count > 0);
            Q<Button>("legal").clicked += () => app.ShowInfo(InfoScreen.Page.Legal);
            Q<Button>("methodology").clicked += () => app.ShowInfo(InfoScreen.Page.Methodology);
            Q<Button>("credits").clicked += () => app.ShowInfo(InfoScreen.Page.Credits);

            var music = Q<Toggle>("music");
            music.SetValueWithoutNotify(app.Store.Data.musicEnabled);
            music.RegisterValueChangedCallback(e =>
            {
                app.Store.Data.musicEnabled = e.newValue;
                app.Music.Enabled = e.newValue;
                app.Store.Save();
            });

            var haptics = Q<Toggle>("haptics");
            haptics.SetValueWithoutNotify(app.Store.Data.hapticsEnabled);
            haptics.RegisterValueChangedCallback(e =>
            {
                app.Store.Data.hapticsEnabled = e.newValue;
                Platform.Haptics.Enabled = e.newValue;
                app.Store.Save();
            });
        }

        void Bind(string name, System.Action action, bool available)
        {
            var button = Q<Button>(name);
            button.clicked += action;
            button.SetEnabled(available);
        }

        public override void OnBack()
        {
        }
    }
}
