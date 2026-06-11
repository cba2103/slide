using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class RetroMaterialController : HorrorStageEventBase
    {
        [Header("Materials")]
        [SerializeField] private List<Material> targetMaterials = new List<Material>();

        [Header("PS1 Vertex Snapping")]
        [SerializeField] private float baseJitterGrid = 0.035f;
        [SerializeField] private float finalJitterGrid = 0.12f;
        [SerializeField] private AnimationCurve stageJitter = AnimationCurve.Linear(0f, 0f, 7f, 1f);

        [Header("Palette Limiting")]
        [SerializeField, Range(4, 64)] private int baseColorSteps = 24;
        [SerializeField, Range(4, 64)] private int finalColorSteps = 10;

        private static readonly int JitterGridId = Shader.PropertyToID("_JitterGrid");
        private static readonly int ColorStepsId = Shader.PropertyToID("_ColorSteps");

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            float t = stageJitter.Evaluate(stageIndex);
            float jitter = Mathf.Lerp(baseJitterGrid, finalJitterGrid, t);
            float colorSteps = Mathf.Lerp(baseColorSteps, finalColorSteps, t);

            foreach (Material material in targetMaterials)
            {
                if (material == null)
                {
                    continue;
                }

                if (material.HasProperty(JitterGridId))
                {
                    material.SetFloat(JitterGridId, jitter);
                }

                if (material.HasProperty(ColorStepsId))
                {
                    material.SetFloat(ColorStepsId, colorSteps);
                }
            }
        }
    }
}
