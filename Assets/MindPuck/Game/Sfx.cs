using UnityEngine;

namespace MindPuck.Game
{
    /// <summary>The game's sounds.</summary>
    public enum Sound
    {
        Hit,
        Go,
        LevelStart,
        PadEnter,
        Goal,
        Restart,
        Skip,
        Mode,
        Toggle,
        Confirm,
        Warning,
    }

    /// <summary>
    /// Every sound is synthesized from code when the game starts: short tones and noise bursts, no
    /// sample files. A small pool of sources lets sounds overlap.
    /// </summary>
    public sealed class Sfx : MonoBehaviour
    {
        private const int Rate = 44100;
        private const int Voices = 8;

        [Range(0f, 1f)] public float volume = 0.6f;
        public bool muted;

        private AudioClip[] clips;
        private AudioSource[] sources;
        private int next;

        private void Awake()
        {
            sources = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                sources[i] = gameObject.AddComponent<AudioSource>();
                sources[i].playOnAwake = false;
                sources[i].spatialBlend = 0f;
            }

            clips = new AudioClip[System.Enum.GetValues(typeof(Sound)).Length];
            clips[(int)Sound.Hit] = Make("hit", Mix(Tone(170, 80, 0.09f, Wave.Sine, 0.001f), Noise(0.025f, 0.5f)));
            clips[(int)Sound.Go] = Make("go", Tone(660, 700, 0.07f, Wave.Triangle, 0.003f));
            clips[(int)Sound.LevelStart] = Make("level", Notes(0.08f, Wave.Triangle, 440, 660));
            clips[(int)Sound.PadEnter] = Make("pad", Tone(880, 880, 0.18f, Wave.Sine, 0.004f));
            clips[(int)Sound.Goal] = Make("goal", Notes(0.09f, Wave.Triangle, 523, 659, 784, 1047, 1047));
            clips[(int)Sound.Restart] = Make("restart", Tone(520, 330, 0.11f, Wave.Triangle, 0.003f));
            clips[(int)Sound.Skip] = Make("skip", Notes(0.06f, Wave.Triangle, 587, 880));
            clips[(int)Sound.Mode] = Make("mode", Mix(Tone(520, 520, 0.14f, Wave.Sine, 0.004f), Tone(780, 780, 0.14f, Wave.Sine, 0.02f, 0.4f)));
            clips[(int)Sound.Toggle] = Make("toggle", Tone(1000, 1000, 0.035f, Wave.Square, 0.001f, 0.5f));
            clips[(int)Sound.Confirm] = Make("confirm", Notes(0.07f, Wave.Sine, 660, 990));
            clips[(int)Sound.Warning] = Make("warning", Notes(0.12f, Wave.Square, 220, 0, 220));
        }

        /// <summary>Play a sound at a share of the master volume, optionally at another pitch.</summary>
        public void Play(Sound sound, float gain = 1f, float pitch = 1f)
        {
            if (muted || clips == null || gain <= 0f) return;
            AudioSource source = sources[next];
            next = (next + 1) % sources.Length;
            source.pitch = pitch;
            source.PlayOneShot(clips[(int)sound], Mathf.Clamp01(gain) * volume);
        }

        // ---- synthesis ----

        private enum Wave
        {
            Sine,
            Triangle,
            Square,
        }

        private static AudioClip Make(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create("sfx-" + name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A tone gliding from one frequency to another, with a quick attack and an exponential fade.</summary>
        private static float[] Tone(float from, float to, float seconds, Wave wave, float attack, float level = 1f)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
            var data = new float[n];
            if (from <= 0f) return data;
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float k = i / (float)n;
                phase += (from + (to - from) * k) / Rate;
                float p = (float)(phase - System.Math.Floor(phase));
                float s = wave == Wave.Sine ? Mathf.Sin(p * Mathf.PI * 2f)
                    : wave == Wave.Triangle ? 1f - 4f * Mathf.Abs(p - 0.5f)
                    : (p < 0.5f ? 0.35f : -0.35f);
                float env = Mathf.Min(1f, t / attack) * Mathf.Exp(-4f * k) * (1f - k);
                data[i] = s * env * level * 0.8f;
            }
            return data;
        }

        private static float[] Noise(float seconds, float level)
        {
            int n = Mathf.RoundToInt(seconds * Rate);
            var data = new float[n];
            uint state = 0x9E3779B9u;
            for (int i = 0; i < n; i++)
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                float k = i / (float)n;
                data[i] = ((state & 0xFFFF) / 32768f - 1f) * level * (1f - k) * (1f - k);
            }
            return data;
        }

        /// <summary>A run of short notes, one after another. A frequency of 0 is a rest.</summary>
        private static float[] Notes(float each, Wave wave, params float[] freqs)
        {
            int step = Mathf.RoundToInt(each * Rate);
            var data = new float[step * (freqs.Length + 1)];
            for (int i = 0; i < freqs.Length; i++)
            {
                bool last = i == freqs.Length - 1;
                float[] note = Tone(freqs[i], freqs[i], last ? each * 2f : each * 1.3f, wave, 0.004f);
                for (int j = 0; j < note.Length && step * i + j < data.Length; j++) data[step * i + j] += note[j];
            }
            return data;
        }

        private static float[] Mix(float[] a, float[] b)
        {
            var data = new float[Mathf.Max(a.Length, b.Length)];
            for (int i = 0; i < a.Length; i++) data[i] += a[i];
            for (int i = 0; i < b.Length; i++) data[i] += b[i];
            return data;
        }
    }
}
