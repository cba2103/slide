using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class PassageStageController : HorrorStageEventBase
    {
        [Serializable]
        public class PassageStage
        {
            public bool passageActive;
            public Color undersideColor = Color.black;
            public float undersideIntensity = 1f;
        }

        [SerializeField] private GameObject passageRoot;
        [SerializeField] private Renderer slideUndersideRenderer;
        [SerializeField] private List<PassageStage> stages = new List<PassageStage>();

        private Material undersideMaterial;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            if (slideUndersideRenderer != null)
            {
                undersideMaterial = slideUndersideRenderer.material;
            }
        }

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            PassageStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];

            if (passageRoot != null)
            {
                passageRoot.SetActive(stage.passageActive);
            }

            if (undersideMaterial != null && undersideMaterial.HasProperty(BaseColorId))
            {
                Color color = stage.undersideColor * stage.undersideIntensity;
                color.a = 1f;
                undersideMaterial.SetColor(BaseColorId, color);
            }
        }
    }
}
