using System;
using System.Linq;
using NUnit.Framework;
using Quiz29N.Platform;
using Quiz29N.UI;
using UnityEngine.UIElements;

namespace Quiz29N.Tests
{
    public class UiSoundTests
    {
        const int SampleRate = 44100;

        static UiSound[] AllSounds => (UiSound[])Enum.GetValues(typeof(UiSound));

        [Test]
        public void Render_EverySoundIsShortAndWithinPeak()
        {
            foreach (var sound in AllSounds)
            {
                var samples = UiSoundSynth.Render(sound, SampleRate);

                Assert.Greater(samples.Length, 0, sound.ToString());
                Assert.Less(samples.Length, SampleRate * 0.3f, $"{sound} should stay under 300 ms");
                Assert.LessOrEqual(samples.Max(s => Math.Abs(s)), UiSoundSynth.Peak + 1e-4f, sound.ToString());
                Assert.Greater(samples.Max(s => Math.Abs(s)), 0.1f, $"{sound} should be audible");
            }
        }

        [Test]
        public void Render_EachKindOfButtonSoundsDifferent()
        {
            var rendered = AllSounds.Select(s => UiSoundSynth.Render(s, SampleRate)).ToList();

            for (var i = 0; i < rendered.Count; i++)
            for (var j = i + 1; j < rendered.Count; j++)
                Assert.IsFalse(rendered[i].SequenceEqual(rendered[j]), $"{AllSounds[i]} and {AllSounds[j]} are identical");
        }

        [Test]
        public void TryClassify_UsesMostSpecificClassOfTheClickedControl()
        {
            var root = new VisualElement();
            var ghost = Control(root, "btn", "btn--ghost");
            var action = Control(root, "btn", "btn--action");
            var mode = Control(root, "mode-button");
            var label = new Label("CLÁSICO");
            mode.Add(label);

            Assert.AreEqual(UiSound.Back, Classify(ghost, root));
            Assert.AreEqual(UiSound.Confirm, Classify(action, root));
            Assert.AreEqual(UiSound.Mode, Classify(label, root), "a click on the label inside the button counts as the button");
        }

        [Test]
        public void TryClassify_AnswerButtonsLeaveTheSoundToTheScreen()
        {
            var root = new VisualElement();
            var party = Control(root, "party-button");
            var verdict = Control(root, "btn", "verdict-button");

            Assert.IsFalse(ButtonSounds.TryClassify(party, root, out _), "the screen plays hit or miss");
            Assert.IsFalse(ButtonSounds.TryClassify(verdict, root, out _), "the screen plays hit or miss");
        }

        [Test]
        public void TryClassify_IgnoresDisabledControlsAndPlainElements()
        {
            var root = new VisualElement();
            var disabled = Control(root, "btn", "btn--action");
            disabled.SetEnabled(false);
            var plain = new Label("texto");
            root.Add(plain);

            Assert.IsFalse(ButtonSounds.TryClassify(disabled, root, out _));
            Assert.IsFalse(ButtonSounds.TryClassify(plain, root, out _));
        }

        static VisualElement Control(VisualElement root, params string[] classes)
        {
            var button = new Button();
            foreach (var c in classes)
                button.AddToClassList(c);
            root.Add(button);
            return button;
        }

        static UiSound Classify(VisualElement target, VisualElement root)
        {
            Assert.IsTrue(ButtonSounds.TryClassify(target, root, out var sound));
            return sound;
        }
    }
}
