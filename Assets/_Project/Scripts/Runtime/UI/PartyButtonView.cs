using System;
using Quiz29N.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// One generic party button: brand color, unmodified logo and the name always in text,
    /// so color is never the only cue (PSOE red and VOX green look the same with deuteranopia).
    /// </summary>
    public class PartyButtonView
    {
        public enum State
        {
            Idle,
            Correct,
            Wrong,
            Faded,
        }

        public readonly PartyDefinition Party;
        public readonly Button Root;
        readonly VisualElement badge;
        readonly IconElement icon;

        public PartyButtonView(PartyDefinition party, Action<PartyButtonView> onClick)
        {
            Party = party;
            Root = new Button(() => onClick(this));
            Root.AddToClassList("party-button");
            Root.style.backgroundColor = party.brandColor;
            if (party.textShadow)
                Root.AddToClassList("party-button--shadow");

            var logo = new VisualElement();
            logo.AddToClassList("party-button__logo");
            if (party.logo != null)
            {
                logo.style.backgroundImage = new StyleBackground(party.logo);
            }
            else
            {
                // Until the press-kit logo is in place, a neutral placeholder keeps the layout identical for all six.
                logo.AddToClassList("party-button__logo--placeholder");
            }
            Root.Add(logo);

            var name = Ui.MakeLabel(party.displayName.ToUpperInvariant(), "party-button__name");
            name.style.color = party.textColor;
            Root.Add(name);

            badge = new VisualElement();
            badge.AddToClassList("party-button__badge");
            icon = new IconElement();
            badge.Add(icon);
            Root.Add(badge);
            Ui.SetVisible(badge, false);
        }

        public void SetState(State state)
        {
            Root.EnableInClassList("party-button--correct", state == State.Correct);
            Root.EnableInClassList("party-button--wrong", state == State.Wrong);
            Root.EnableInClassList("party-button--faded", state == State.Faded);

            Ui.SetVisible(badge, state == State.Correct || state == State.Wrong);
            badge.style.backgroundColor = state == State.Correct ? Ui.HitGreen : Ui.PosterRed;
            icon.Set(state == State.Correct ? IconElement.Kind.Check : IconElement.Kind.Cross, Color.white);

            if (state == State.Correct)
                Pulse();
            else if (state == State.Wrong)
                Shake();
        }

        void Pulse()
        {
            Root.AddToClassList("party-button--pulse");
            Ui.After(Root, 180, () => Root.RemoveFromClassList("party-button--pulse"));
        }

        void Shake()
        {
            var offsets = new[] { -10f, 10f, -8f, 8f, -4f, 4f, 0f };
            var step = 0;
            Root.schedule.Execute(() =>
            {
                if (step >= offsets.Length)
                    return;
                Root.style.translate = new Translate(new Length(offsets[step], LengthUnit.Pixel), 0);
                step++;
            }).Every(40).Until(() => step >= offsets.Length);
        }
    }
}
