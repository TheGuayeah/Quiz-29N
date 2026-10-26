using Quiz29N.Game;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>Direct access to the four modes, with the legal information button highlighted.</summary>
    public class HomeScreen : AppScreen
    {
        public HomeScreen(AppController app) : base(app)
        {
            Root = Ui.Load("Home");
            var banner = Q<Label>("sample-banner");
            Ui.SetVisible(banner, app.Content.IsSample || app.Content.IsDraftPreview);
            if (app.Content.IsDraftPreview)
            {
                var parts = new System.Collections.Generic.List<string>();
                if (app.Content.HasDraftProposals)
                    parts.Add("PROPUESTAS 2023-2026");
                if (app.Content.HasDraftPromises)
                    parts.Add("HIPOCRESÍA");
                banner.text = $"BORRADOR SIN VERIFICAR: {string.Join(" · ", parts)}";
            }

            Bind("mode-classic", GameMode.Classic, app.StartClassic, app.Content.Proposals.Count > 0);
            Bind("mode-topic", GameMode.ByTopic, app.ShowTopicSelect, app.Content.Proposals.Count > 0);
            Bind("mode-affinity", GameMode.Affinity, app.StartAffinity, app.Content.Proposals.Count > 0);
            Bind("mode-hypocrisy", GameMode.Hypocrisy, app.StartHypocrisy, app.Content.Promises.Count > 0);
            Q<Button>("legal").clicked += () => app.ShowInfo(InfoScreen.Page.Legal);
            Q<Button>("methodology").clicked += () => app.ShowInfo(InfoScreen.Page.Methodology);
            Q<Button>("credits").clicked += () => app.ShowInfo(InfoScreen.Page.Credits);

            var sound = Q<Toggle>("sound");
            sound.SetValueWithoutNotify(app.Store.Data.soundEnabled);
            sound.RegisterValueChangedCallback(e =>
            {
                app.Store.Data.soundEnabled = e.newValue;
                Platform.UiSounds.Enabled = e.newValue;
                app.Store.Save();
            });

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

        void Bind(string name, GameMode mode, System.Action action, bool available)
        {
            var button = Q<Button>(name);
            button.Insert(0, new ModeIcon(mode));
            button.clicked += action;
            button.SetEnabled(available);
        }

        public override void OnBack()
        {
        }
    }
}
