using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    public abstract class AppScreen
    {
        protected readonly AppController App;
        public VisualElement Root { get; protected set; }

        /// <summary>The music this screen asks for. Menus, by default.</summary>
        public virtual MusicCue Music => MusicCue.Menu;

        protected AppScreen(AppController app)
        {
            App = app;
        }

        /// <summary>Android back button and on-screen back buttons.</summary>
        public virtual void OnBack() => App.ShowHome();

        protected T Q<T>(string name) where T : VisualElement => Root.Q<T>(name);
    }

    public class LoadingScreen : AppScreen
    {
        public LoadingScreen(AppController app) : base(app)
        {
            Root = new VisualElement();
            Root.AddToClassList("screen");
            Root.AddToClassList("screen--center");
            Root.Add(Ui.MakeLabel("CARGANDO PROPUESTAS…", "title", "title--small"));
        }

        public override MusicCue Music => MusicCue.None;

        public override void OnBack()
        {
        }
    }
}
