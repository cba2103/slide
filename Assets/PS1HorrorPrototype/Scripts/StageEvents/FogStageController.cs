using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class FogStageController : HorrorStageEventBase
    {
        [Serializable]
        public class FogStage
        {
            public Color fogColor = new Color(0.03f, 0.035f, 0.04f);
            public FogMode fogMode = FogMode.ExponentialSquared;
            public float fogDensity = 0.035f;
            public float linearFogStart = 4f;
            public float linearFogEnd = 28f;
            public float cameraFarClip = 42f;
            [Range(0f, 1f)] public float sceneDarkness;
        }

        [SerializeField] private Camera targetCamera;
        [SerializeField, Min(0f)] private float transitionDuration = 2.6f;
        [SerializeField] private List<FogStage> stages = new List<FogStage>();

        private static readonly int SceneDarknessId = Shader.PropertyToID("_PS1SceneDarkness");
        private Coroutine transitionRoutine;
        private bool hasAppliedStage;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            FogStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];
            if (!hasAppliedStage || transitionDuration <= 0.001f || !Application.isPlaying)
            {
                ApplyFogStage(stage);
                hasAppliedStage = true;
                return;
            }

            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
            }

            transitionRoutine = StartCoroutine(BlendToStage(stage));
        }

        private IEnumerator BlendToStage(FogStage targetStage)
        {
            Color startFogColor = RenderSettings.fogColor;
            FogMode startFogMode = RenderSettings.fogMode;
            float startFogDensity = RenderSettings.fogDensity;
            float startFogStart = RenderSettings.fogStartDistance;
            float startFogEnd = RenderSettings.fogEndDistance;
            float startDarkness = Shader.GetGlobalFloat(SceneDarknessId);
            float startFarClip = targetCamera != null ? targetCamera.farClipPlane : targetStage.cameraFarClip;
            Color startBackgroundColor = targetCamera != null ? targetCamera.backgroundColor : targetStage.fogColor;

            RenderSettings.fog = true;
            RenderSettings.fogMode = targetStage.fogMode;

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                t = t * t * (3f - 2f * t);

                RenderSettings.fogColor = Color.Lerp(startFogColor, targetStage.fogColor, t);
                RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, targetStage.fogDensity, t);
                RenderSettings.fogStartDistance = Mathf.Lerp(startFogStart, targetStage.linearFogStart, t);
                RenderSettings.fogEndDistance = Mathf.Lerp(startFogEnd, targetStage.linearFogEnd, t);
                Shader.SetGlobalFloat(SceneDarknessId, Mathf.Lerp(startDarkness, targetStage.sceneDarkness, t));

                if (targetCamera != null)
                {
                    targetCamera.farClipPlane = Mathf.Lerp(startFarClip, targetStage.cameraFarClip, t);
                    targetCamera.backgroundColor = Color.Lerp(startBackgroundColor, targetStage.fogColor, t);
                }

                yield return null;
            }

            RenderSettings.fogMode = startFogMode == targetStage.fogMode ? startFogMode : targetStage.fogMode;
            ApplyFogStage(targetStage);
            transitionRoutine = null;
        }

        private void ApplyFogStage(FogStage stage)
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = stage.fogColor;
            RenderSettings.fogMode = stage.fogMode;
            RenderSettings.fogDensity = stage.fogDensity;
            RenderSettings.fogStartDistance = stage.linearFogStart;
            RenderSettings.fogEndDistance = stage.linearFogEnd;
            Shader.SetGlobalFloat(SceneDarknessId, stage.sceneDarkness);

            if (targetCamera != null)
            {
                targetCamera.farClipPlane = stage.cameraFarClip;
                targetCamera.backgroundColor = stage.fogColor;
            }
        }
    }
}
