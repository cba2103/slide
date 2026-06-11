using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class AmbientAudioManager : HorrorStageEventBase
    {
        [Serializable]
        public class StageAudioLayer
        {
            public AudioSource source;
            public AudioClip clip;
            public ProceduralAudioType proceduralFallback = ProceduralAudioType.None;
            [Range(0f, 1f)] public float volume = 0.25f;
            public float pitch = 1f;
            public bool loop = true;
            public bool playOneShot;
        }

        [Serializable]
        public class AudioStage
        {
            public List<StageAudioLayer> layers = new List<StageAudioLayer>();
        }

        [SerializeField] private List<AudioStage> stages = new List<AudioStage>();

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            AudioStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];

            foreach (AudioStage audioStage in stages)
            {
                foreach (StageAudioLayer layer in audioStage.layers)
                {
                    if (layer.source != null && !layer.playOneShot)
                    {
                        layer.source.Stop();
                    }
                }
            }

            foreach (StageAudioLayer layer in stage.layers)
            {
                if (layer.source == null)
                {
                    continue;
                }

                AudioClip clip = layer.clip != null ? layer.clip : ProceduralAudioFactory.GetOrCreate(layer.proceduralFallback);
                if (clip == null)
                {
                    continue;
                }

                layer.source.volume = layer.volume;
                layer.source.pitch = layer.pitch;
                layer.source.loop = layer.loop && !layer.playOneShot;

                if (layer.playOneShot)
                {
                    layer.source.PlayOneShot(clip, layer.volume);
                }
                else
                {
                    layer.source.clip = clip;
                    layer.source.Play();
                }
            }
        }
    }
}
