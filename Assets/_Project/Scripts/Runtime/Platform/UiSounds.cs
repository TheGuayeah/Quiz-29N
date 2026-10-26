using System.Collections.Generic;
using UnityEngine;

namespace Quiz29N.Platform
{
    /// <summary>Plays the button sounds. Clips are synthesized on first use. Can be turned off from the home screen.</summary>
    public static class UiSounds
    {
        public static bool Enabled = true;

        const float Volume = 0.5f;
        const int FallbackSampleRate = 44100;

        static AudioSource source;
        static readonly Dictionary<UiSound, AudioClip> Clips = new Dictionary<UiSound, AudioClip>();

        /// <summary>Adds the 2D AudioSource to <paramref name="host"/>, and an AudioListener if the scene has none.</summary>
        public static void Init(GameObject host)
        {
            if (UnityEngine.Object.FindAnyObjectByType<AudioListener>() == null)
                host.AddComponent<AudioListener>();
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        public static void Play(UiSound sound)
        {
            if (!Enabled || source == null)
                return;
            source.PlayOneShot(Clip(sound), Volume);
        }

        static AudioClip Clip(UiSound sound)
        {
            if (Clips.TryGetValue(sound, out var clip) && clip != null)
                return clip;
            var rate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : FallbackSampleRate;
            var samples = UiSoundSynth.Render(sound, rate);
            clip = AudioClip.Create($"ui-{sound}", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            Clips[sound] = clip;
            return clip;
        }
    }
}
