using System;
using NUnit.Framework;
using Quiz29N.Platform;
using UnityEngine;

namespace Quiz29N.Tests
{
    public class MusicPlanTests
    {
        static MusicStep Next(MusicCue from, MusicCue to, bool themePlayed = true) => MusicPlan.Next(from, to, themePlayed);

        [Test]
        public void FirstMenu_PlaysTheThemeThenTheLoop()
        {
            var step = Next(MusicCue.None, MusicCue.Menu, themePlayed: false);

            Assert.AreEqual(Jingle.Theme, step.Jingle);
            Assert.IsTrue(step.Loop);
        }

        [Test]
        public void BackToMenu_OnlyResumesTheLoop()
        {
            foreach (var from in new[] { MusicCue.Menu, MusicCue.Game, MusicCue.Results, MusicCue.Quiet })
            {
                var step = Next(from, MusicCue.Menu);
                Assert.AreEqual(Jingle.None, step.Jingle, from.ToString());
                Assert.IsTrue(step.Loop, from.ToString());
            }
        }

        [Test]
        public void StartingAGame_PlaysTheStingerAndSilencesTheLoop()
        {
            foreach (var from in new[] { MusicCue.Menu, MusicCue.Results, MusicCue.Quiet })
            {
                var step = Next(from, MusicCue.Game);
                Assert.AreEqual(Jingle.Start, step.Jingle, from.ToString());
                Assert.IsFalse(step.Loop, from.ToString());
            }
            Assert.AreEqual(Jingle.None, Next(MusicCue.Game, MusicCue.Game).Jingle, "no stinger between screens of the same game");
        }

        [Test]
        public void Results_PlayTheFanfareButAffinityResultsStayQuiet()
        {
            Assert.AreEqual(Jingle.Results, Next(MusicCue.Game, MusicCue.Results).Jingle);
            Assert.IsFalse(Next(MusicCue.Game, MusicCue.Results).Loop);

            var affinity = Next(MusicCue.Game, MusicCue.Quiet);
            Assert.AreEqual(Jingle.None, affinity.Jingle);
            Assert.IsFalse(affinity.Loop);
        }

        [Test]
        public void EveryClipIsInResources()
        {
            foreach (Jingle jingle in Enum.GetValues(typeof(Jingle)))
            {
                if (jingle == Jingle.None)
                    continue;
                var name = MusicPlan.ClipName(jingle);
                Assert.IsNotNull(Resources.Load<AudioClip>(MusicPlan.Folder + name), $"{name} (Tools/generate_theme_music.py)");
            }
            Assert.IsNotNull(Resources.Load<AudioClip>(MusicPlan.Folder + MusicPlan.LoopClip), MusicPlan.LoopClip);
        }
    }
}
