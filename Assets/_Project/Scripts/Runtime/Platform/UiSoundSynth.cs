using System;
using System.Collections.Generic;

namespace Quiz29N.Platform
{
    /// <summary>
    /// One sound per kind of button, plus the answer feedback. Party and verdict buttons play no click sound of
    /// their own: they play <see cref="Hit"/> or <see cref="Miss"/>, which depend on the answer, never on the party.
    /// </summary>
    public enum UiSound
    {
        /// <summary>Generic button (Compartir, Jugar otra, Información legal).</summary>
        Tap,
        /// <summary>Ghost buttons: Salir, Volver, Inicio, Ninguna.</summary>
        Back,
        /// <summary>Main action of a game screen: Siguiente, Ver resultado.</summary>
        Confirm,
        Mode,
        Topic,
        /// <summary>Right answer: party button in Clásico and Por tema, verdict button in Hipocresía.</summary>
        Hit,
        /// <summary>Wrong answer.</summary>
        Miss,
        /// <summary>Blind proposal cards in Afinidad.</summary>
        Option,
        Link,
        Toggle,
    }

    /// <summary>
    /// Synthesizes the button sounds in code, so the project ships no audio files. Pure C#: it returns mono samples
    /// in [-1, 1] and <see cref="UiSounds"/> turns them into AudioClips.
    /// </summary>
    public static class UiSoundSynth
    {
        enum Wave
        {
            Sine,
            Triangle,
            /// <summary>Square softened by keeping only its first odd harmonics.</summary>
            SoftSquare,
        }

        readonly struct Note
        {
            public readonly float Start;
            public readonly float Duration;
            public readonly float FromHz;
            public readonly float ToHz;
            public readonly Wave Wave;
            public readonly float Gain;

            public Note(float start, float duration, float fromHz, float toHz, Wave wave, float gain)
            {
                Start = start;
                Duration = duration;
                FromHz = fromHz;
                ToHz = toHz;
                Wave = wave;
                Gain = gain;
            }
        }

        /// <summary>Highest absolute sample value after normalizing, below 1 to leave headroom.</summary>
        public const float Peak = 0.8f;

        const float Attack = 0.004f;

        static IEnumerable<Note> Notes(UiSound sound)
        {
            switch (sound)
            {
                case UiSound.Tap:
                    yield return new Note(0f, 0.07f, 880f, 990f, Wave.Sine, 1f);
                    yield return new Note(0f, 0.05f, 1760f, 1980f, Wave.Sine, 0.25f);
                    break;
                case UiSound.Back:
                    yield return new Note(0f, 0.09f, 660f, 440f, Wave.Triangle, 1f);
                    break;
                case UiSound.Confirm:
                    yield return new Note(0f, 0.06f, 660f, 660f, Wave.Sine, 0.9f);
                    yield return new Note(0.055f, 0.09f, 990f, 990f, Wave.Sine, 1f);
                    break;
                case UiSound.Mode:
                    yield return new Note(0f, 0.06f, 523.25f, 523.25f, Wave.Triangle, 0.9f);
                    yield return new Note(0.05f, 0.06f, 659.25f, 659.25f, Wave.Triangle, 0.9f);
                    yield return new Note(0.1f, 0.1f, 783.99f, 783.99f, Wave.Triangle, 1f);
                    break;
                case UiSound.Topic:
                    yield return new Note(0f, 0.11f, 740f, 735f, Wave.Triangle, 1f);
                    yield return new Note(0f, 0.04f, 2220f, 2220f, Wave.Sine, 0.2f);
                    break;
                case UiSound.Hit:
                    // Bright rising major arpeggio (C6, E6, G6).
                    yield return new Note(0f, 0.07f, 1046.5f, 1046.5f, Wave.Sine, 0.8f);
                    yield return new Note(0.06f, 0.07f, 1318.5f, 1318.5f, Wave.Sine, 0.85f);
                    yield return new Note(0.12f, 0.13f, 1568f, 1568f, Wave.Sine, 1f);
                    yield return new Note(0.12f, 0.1f, 3136f, 3136f, Wave.Sine, 0.15f);
                    break;
                case UiSound.Miss:
                    // Two low, buzzy notes going down.
                    yield return new Note(0f, 0.11f, 330f, 300f, Wave.SoftSquare, 0.8f);
                    yield return new Note(0.1f, 0.17f, 247f, 196f, Wave.SoftSquare, 1f);
                    break;
                case UiSound.Option:
                    yield return new Note(0f, 0.05f, 1175f, 1245f, Wave.Sine, 0.7f);
                    break;
                case UiSound.Link:
                    yield return new Note(0f, 0.035f, 1500f, 1500f, Wave.Sine, 0.5f);
                    break;
                case UiSound.Toggle:
                    yield return new Note(0f, 0.025f, 1000f, 1000f, Wave.SoftSquare, 0.6f);
                    yield return new Note(0.045f, 0.03f, 1300f, 1300f, Wave.SoftSquare, 0.6f);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
        }

        /// <summary>Gain applied after normalizing: secondary sounds (links, cards, toggles) stay quieter.</summary>
        static float Loudness(UiSound sound)
        {
            switch (sound)
            {
                case UiSound.Link:
                case UiSound.Toggle:
                    return 0.6f;
                case UiSound.Option:
                    return 0.75f;
                default:
                    return 1f;
            }
        }

        public static float[] Render(UiSound sound, int sampleRate)
        {
            if (sampleRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(sampleRate));

            var notes = new List<Note>(Notes(sound));
            var length = 0f;
            foreach (var note in notes)
                length = Math.Max(length, note.Start + note.Duration);

            var samples = new float[(int)Math.Ceiling(length * sampleRate) + 1];
            foreach (var note in notes)
                AddNote(samples, note, sampleRate);

            Normalize(samples, Peak * Loudness(sound));
            return samples;
        }

        static void AddNote(float[] samples, Note note, int sampleRate)
        {
            var first = (int)(note.Start * sampleRate);
            var count = (int)(note.Duration * sampleRate);
            var phase = 0.0;
            for (var i = 0; i < count && first + i < samples.Length; i++)
            {
                var t = (float)i / sampleRate;
                var progress = (float)i / count;
                // Linear glide between the two pitches; phase is accumulated so the glide has no clicks.
                var hz = note.FromHz + (note.ToHz - note.FromHz) * progress;
                phase += 2.0 * Math.PI * hz / sampleRate;
                samples[first + i] += (float)(Oscillator(note.Wave, phase) * Envelope(t, note.Duration) * note.Gain);
            }
        }

        static double Oscillator(Wave wave, double phase)
        {
            switch (wave)
            {
                case Wave.Triangle:
                    return 2.0 / Math.PI * Math.Asin(Math.Sin(phase));
                case Wave.SoftSquare:
                    return Math.Sin(phase) + Math.Sin(3 * phase) / 3 + Math.Sin(5 * phase) / 5;
                default:
                    return Math.Sin(phase);
            }
        }

        /// <summary>Short linear attack, then an exponential decay that reaches about -40 dB at the note's end.</summary>
        static double Envelope(float t, float duration)
        {
            if (t < Attack)
                return t / Attack;
            return Math.Exp(-4.6 * (t - Attack) / Math.Max(duration - Attack, 1e-4f));
        }

        static void Normalize(float[] samples, float peak)
        {
            var max = 0f;
            foreach (var s in samples)
                max = Math.Max(max, Math.Abs(s));
            if (max <= 0f)
                return;
            var scale = peak / max;
            for (var i = 0; i < samples.Length; i++)
                samples[i] *= scale;
        }
    }
}
