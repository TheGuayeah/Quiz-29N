using System;
using Quiz29N.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>Small helpers shared by the screens.</summary>
    public static class Ui
    {
        public static readonly Color Ink = new Color32(0x14, 0x17, 0x1F, 0xFF);
        public static readonly Color Cream = new Color32(0xF4, 0xEC, 0xD8, 0xFF);
        public static readonly Color Mustard = new Color32(0xF4, 0xC4, 0x30, 0xFF);
        public static readonly Color PosterRed = new Color32(0xD7, 0x36, 0x2B, 0xFF);
        public static readonly Color HitGreen = new Color32(0x2E, 0x9E, 0x4F, 0xFF);

        /// <summary>Instantiates Resources/UI/{name}.uxml.</summary>
        public static VisualElement Load(string name)
        {
            var asset = Resources.Load<VisualTreeAsset>("UI/" + name);
            if (asset == null)
            {
                Debug.LogError($"[UI] Falta Resources/UI/{name}.uxml");
                return new VisualElement();
            }
            var root = asset.Instantiate();
            root.style.flexGrow = 1;
            return root;
        }

        public static Label MakeLabel(string text, params string[] classes)
        {
            var label = new Label(text);
            foreach (var c in classes)
                label.AddToClassList(c);
            return label;
        }

        public static Button MakeButton(string text, Action onClick, params string[] classes)
        {
            var button = new Button(onClick) { text = text };
            foreach (var c in classes)
                button.AddToClassList(c);
            return button;
        }

        public static void SetVisible(VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        /// <summary>Hides without collapsing, so the layout does not jump.</summary>
        public static void SetShown(VisualElement element, bool shown) =>
            element.style.visibility = shown ? Visibility.Visible : Visibility.Hidden;

        public static string PartyName(PartyCatalog catalog, string partyId) =>
            catalog.Find(partyId)?.displayName ?? partyId;

        /// <summary>
        /// Party tag in brand colors with the name in text, so color is never the only cue. No logo, so every chip
        /// has the same layout; <paramref name="compact"/> is the smaller size used by the radar.
        /// </summary>
        public static VisualElement MakePartyChip(PartyDefinition party, bool compact = false)
        {
            var chip = new VisualElement();
            chip.AddToClassList("party-chip");
            chip.EnableInClassList("party-chip--compact", compact);
            chip.style.backgroundColor = party.brandColor;

            // Same text for every chip: white with a shadow (.party-chip__name), so it reads on all six brand colors.
            chip.Add(MakeLabel(party.displayName.ToUpperInvariant(), "party-chip__name"));
            return chip;
        }

        /// <summary>Chip for a party id; plain text if the id is not in the catalog.</summary>
        public static VisualElement MakePartyChip(PartyCatalog catalog, string partyId)
        {
            var party = catalog.Find(partyId);
            return party != null ? MakePartyChip(party) : MakeLabel(partyId, "results__line");
        }

        public static void OpenUrl(string url)
        {
            if (!string.IsNullOrEmpty(url))
                Application.OpenURL(url);
        }

        /// <summary>Calls <paramref name="action"/> once after <paramref name="delayMs"/>.</summary>
        public static void After(VisualElement element, long delayMs, Action action) =>
            element.schedule.Execute(action).StartingIn(delayMs);
    }
}
