using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class LightingStageController : HorrorStageEventBase
    {
        [Serializable]
        public class LightBinding
        {
            public Light light;
            public bool enabled = true;
            public float intensity = 1f;
            public Color color = Color.white;
            public bool flicker;
            public float flickerAmount = 0.2f;
            public float flickerSpeed = 9f;
        }

        [Serializable]
        public class LightingStage
        {
            public Color ambientColor = new Color(0.025f, 0.03f, 0.035f);
            public List<LightBinding> lights = new List<LightBinding>();
        }

        [SerializeField] private List<LightingStage> stages = new List<LightingStage>();
        [SerializeField, Min(0f)] private float transitionDuration = 2.6f;

        private readonly Dictionary<Light, LightBinding> activeFlickerLights = new Dictionary<Light, LightBinding>();
        private Coroutine transitionRoutine;
        private bool hasAppliedStage;

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            LightingStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];
            if (!hasAppliedStage || transitionDuration <= 0.001f || !Application.isPlaying)
            {
                ApplyLightingStage(stage);
                hasAppliedStage = true;
                return;
            }

            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
            }

            transitionRoutine = StartCoroutine(BlendToStage(stage));
        }

        private IEnumerator BlendToStage(LightingStage targetStage)
        {
            Color startAmbient = RenderSettings.ambientLight;
            List<LightTransitionState> lightStates = new List<LightTransitionState>();
            activeFlickerLights.Clear();

            foreach (LightBinding binding in targetStage.lights)
            {
                if (binding.light == null)
                {
                    continue;
                }

                Light light = binding.light;
                LightTransitionState state = new LightTransitionState
                {
                    binding = binding,
                    light = light,
                    startEnabled = light.enabled,
                    startIntensity = light.enabled ? light.intensity : 0f,
                    startColor = light.color,
                    targetIntensity = binding.enabled ? binding.intensity : 0f,
                    targetColor = binding.color
                };
                lightStates.Add(state);

                if (binding.enabled || state.startEnabled)
                {
                    light.enabled = true;
                }
            }

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                t = t * t * (3f - 2f * t);

                RenderSettings.ambientLight = Color.Lerp(startAmbient, targetStage.ambientColor, t);

                foreach (LightTransitionState state in lightStates)
                {
                    if (state.light == null)
                    {
                        continue;
                    }

                    state.light.color = Color.Lerp(state.startColor, state.targetColor, t);
                    state.light.intensity = Mathf.Lerp(state.startIntensity, state.targetIntensity, t);
                }

                yield return null;
            }

            ApplyLightingStage(targetStage);
            transitionRoutine = null;
        }

        private void ApplyLightingStage(LightingStage stage)
        {
            RenderSettings.ambientLight = stage.ambientColor;
            activeFlickerLights.Clear();

            foreach (LightBinding binding in stage.lights)
            {
                if (binding.light == null)
                {
                    continue;
                }

                binding.light.enabled = binding.enabled;
                binding.light.color = binding.color;
                binding.light.intensity = binding.enabled ? binding.intensity : 0f;

                if (binding.enabled && binding.flicker)
                {
                    activeFlickerLights[binding.light] = binding;
                }
            }
        }

        private class LightTransitionState
        {
            public LightBinding binding;
            public Light light;
            public bool startEnabled;
            public float startIntensity;
            public float targetIntensity;
            public Color startColor;
            public Color targetColor;
        }

        private void OnDisable()
        {
            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
                transitionRoutine = null;
            }
        }

        private void Update()
        {
            foreach (KeyValuePair<Light, LightBinding> pair in activeFlickerLights)
            {
                if (pair.Key == null)
                {
                    continue;
                }

                float n = Mathf.PerlinNoise(Time.time * pair.Value.flickerSpeed, pair.Key.transform.position.x);
                float pulse = Mathf.Lerp(1f - pair.Value.flickerAmount, 1f + pair.Value.flickerAmount, n);
                pair.Key.intensity = Mathf.Max(0f, pair.Value.intensity * pulse);
            }
        }
    }
}
