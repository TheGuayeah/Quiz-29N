using System.Collections.Generic;
using UnityEngine;

namespace Quiz29N.Platform
{
    /// <summary>
    /// Plays the theme music: one source for the jingles and one for the menu loop, which fades in and out.
    /// <c>AppController</c> calls <see cref="Enter"/> with the cue of every screen it shows. Can be turned
    /// off from the home screen, separately from the button sounds.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        const float JingleVolume = 0.7f;
        const float LoopVolume = 0.55f;
        const float FadeSeconds = 0.6f;

        AudioSource jingleSource;
        AudioSource loopSource;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        MusicCue cue = MusicCue.None;
        bool themePlayed;
        bool loopWanted;
        bool musicEnabled = true;

        public bool Enabled
        {
            get => musicEnabled;
            set
            {
                musicEnabled = value;
                if (value)
                    return; // Update starts the loop again if the current screen wants it.
                jingleSource.Stop();
                loopSource.Stop();
            }
        }

        void Awake()
        {
            jingleSource = CreateSource(false);
            loopSource = CreateSource(true);
        }

        AudioSource CreateSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = loop;
            return source;
        }

        public void Enter(MusicCue next)
        {
            var step = MusicPlan.Next(cue, next, themePlayed);
            cue = next;
            loopWanted = step.Loop;
            // Counts as played even with the music off, so turning it on later starts the loop, not the theme.
            if (step.Jingle == Jingle.Theme)
                themePlayed = true;
            if (musicEnabled && step.Jingle != Jingle.None)
                PlayJingle(step.Jingle);
        }

        void PlayJingle(Jingle jingle)
        {
            var clip = Clip(MusicPlan.ClipName(jingle));
            if (clip == null)
                return;
            jingleSource.clip = clip;
            jingleSource.volume = JingleVolume;
            jingleSource.Play();
        }

        void Update()
        {
            if (!musicEnabled)
                return;

            // The loop waits for the jingle, then fades in; it fades out as soon as a screen does not want it.
            if (loopWanted && !loopSource.isPlaying && !jingleSource.isPlaying)
            {
                var clip = Clip(MusicPlan.LoopClip);
                if (clip == null)
                {
                    loopWanted = false;
                    return;
                }
                loopSource.clip = clip;
                loopSource.volume = 0f;
                loopSource.Play();
            }

            if (!loopSource.isPlaying)
                return;
            var target = loopWanted ? LoopVolume : 0f;
            loopSource.volume = Mathf.MoveTowards(loopSource.volume, target, LoopVolume / FadeSeconds * Time.unscaledDeltaTime);
            if (!loopWanted && loopSource.volume <= 0f)
                loopSource.Stop();
        }

        AudioClip Clip(string name)
        {
            if (clips.TryGetValue(name, out var clip))
                return clip;
            clip = Resources.Load<AudioClip>(MusicPlan.Folder + name);
            if (clip == null)
                Debug.LogWarning($"[Música] Falta Resources/{MusicPlan.Folder}{name}. Genera la música con Tools/generate_theme_music.py.");
            clips[name] = clip;
            return clip;
        }
    }
}
