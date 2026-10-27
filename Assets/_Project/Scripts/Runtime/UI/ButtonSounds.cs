using Quiz29N.Platform;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Picks the sound of a click from the USS classes of the clicked control, so every button gets its sound
    /// without wiring each one. Party and verdict buttons are answers: they play no click sound, and their screen
    /// plays the hit or miss sound instead.
    /// </summary>
    public static class ButtonSounds
    {
        // Most specific first: a ghost or action button is also a .btn, so those come before .btn.
        static readonly (string uss, UiSound? sound)[] ByClass =
        {
            ("party-button", null),
            ("verdict-button", null),
            ("mode-button", UiSound.Mode),
            ("topic-button", UiSound.Topic),
            ("option", UiSound.Option),
            ("vote-button", UiSound.Option),
            ("link-button", UiSound.Link),
            ("toggle", UiSound.Toggle),
            ("btn--ghost", UiSound.Back),
            ("btn--action", UiSound.Confirm),
            ("btn", UiSound.Tap),
        };

        /// <summary>
        /// Walks up from the clicked element (often a label or icon inside the button) to <paramref name="root"/>.
        /// Returns false when the click did not land on an enabled control, or landed on an answer button.
        /// </summary>
        public static bool TryClassify(VisualElement target, VisualElement root, out UiSound sound)
        {
            for (var element = target; element != null; element = element.parent)
            {
                foreach (var (uss, candidate) in ByClass)
                {
                    if (!element.ClassListContains(uss))
                        continue;
                    sound = candidate ?? default;
                    return candidate.HasValue && element.enabledInHierarchy;
                }
                if (element == root)
                    break;
            }
            sound = default;
            return false;
        }
    }
}
