using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public enum ProceduralAudioType
    {
        None,
        Wind,
        LowHum,
        ChildLaugh,
        Footsteps,
        SlideMetal
    }

    public static class ProceduralAudioFactory
    {
        private const int SampleRate = 22050;
        private static readonly Dictionary<ProceduralAudioType, AudioClip> Cache = new Dictionary<ProceduralAudioType, AudioClip>();

        public static AudioClip GetOrCreate(ProceduralAudioType type)
        {
            if (type == ProceduralAudioType.None)
            {
                return null;
            }

            if (Cache.TryGetValue(type, out AudioClip clip) && clip != null)
            {
                return clip;
            }

            clip = Create(type);
            Cache[type] = clip;
            return clip;
        }

        private static AudioClip Create(ProceduralAudioType type)
        {
            float length = type == ProceduralAudioType.ChildLaugh ? 2.2f : 4f;
            if (type == ProceduralAudioType.Footsteps)
            {
                length = 3f;
            }

            int samples = Mathf.CeilToInt(SampleRate * length);
            float[] data = new float[samples];
            int seed = 773 + (int)type * 97;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float value = 0f;

                switch (type)
                {
                    case ProceduralAudioType.Wind:
                        value = Noise(ref seed) * 0.18f * (0.45f + 0.55f * Mathf.Sin(t * 1.7f));
                        value += Mathf.Sin(t * 28f) * 0.025f;
                        break;
                    case ProceduralAudioType.LowHum:
                        value = Mathf.Sin(t * 38f) * 0.12f + Mathf.Sin(t * 61f) * 0.05f;
                        break;
                    case ProceduralAudioType.ChildLaugh:
                        value = Mathf.Sin(t * (420f + Mathf.Sin(t * 19f) * 85f)) * 0.14f;
                        value *= Mathf.Clamp01(Mathf.Sin(t * Mathf.PI * 3.2f));
                        value += Noise(ref seed) * 0.035f;
                        break;
                    case ProceduralAudioType.Footsteps:
                        value = FootstepPulse(t, 0.45f, ref seed) + FootstepPulse(t, 1.15f, ref seed) + FootstepPulse(t, 2.05f, ref seed);
                        break;
                    case ProceduralAudioType.SlideMetal:
                        value = Mathf.Sin(t * Mathf.Lerp(980f, 150f, t / length)) * 0.16f;
                        value += Noise(ref seed) * 0.08f;
                        value *= Mathf.Exp(-t * 0.65f);
                        break;
                }

                data[i] = Mathf.Clamp(value, -0.8f, 0.8f);
            }

            AudioClip clip = AudioClip.Create($"Procedural_{type}", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float FootstepPulse(float t, float center, ref int seed)
        {
            float distance = Mathf.Abs(t - center);
            float envelope = Mathf.Clamp01(1f - distance / 0.12f);
            envelope *= envelope;
            return Noise(ref seed) * envelope * 0.35f;
        }

        private static float Noise(ref int seed)
        {
            seed = seed * 1103515245 + 12345;
            return ((seed >> 16) & 32767) / 16383.5f - 1f;
        }
    }
}
