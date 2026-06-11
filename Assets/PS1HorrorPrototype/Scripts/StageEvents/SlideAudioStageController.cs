using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class SlideAudioStageController : HorrorStageEventBase
    {
        [Serializable]
        public class SlideAudioStage
        {
            [Range(0f, 1f)] public float volume = 0.55f;
            public float pitch = 1f;
            public ProceduralAudioType fallbackSound = ProceduralAudioType.SlideMetal;
        }

        [SerializeField] private SlideController slideController;
        [SerializeField] private List<SlideAudioStage> stages = new List<SlideAudioStage>();

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (slideController == null || stages.Count == 0)
            {
                return;
            }

            SlideAudioStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];
            slideController.SetSlideSound(stage.volume, stage.pitch, stage.fallbackSound);
        }
    }
}
