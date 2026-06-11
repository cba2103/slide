using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class EnvironmentShiftManager : HorrorStageEventBase
    {
        [Serializable]
        public class TransformShift
        {
            public Transform target;
            public Vector3 localPositionOffset;
            public Vector3 localEulerOffset;
            public Vector3 localScaleMultiplier = Vector3.one;
            public bool active = true;
        }

        [Serializable]
        public class ShiftStage
        {
            public List<TransformShift> shifts = new List<TransformShift>();
        }

        private struct InitialTransform
        {
            public Vector3 LocalPosition;
            public Quaternion LocalRotation;
            public Vector3 LocalScale;
        }

        [SerializeField] private List<ShiftStage> stages = new List<ShiftStage>();
        [SerializeField] private float transitionSeconds = 0.35f;

        private readonly Dictionary<Transform, InitialTransform> initialTransforms = new Dictionary<Transform, InitialTransform>();
        private readonly Dictionary<Transform, Coroutine> activeCoroutines = new Dictionary<Transform, Coroutine>();

        private void Awake()
        {
            CacheInitialTransforms();
        }

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            CacheInitialTransforms();
            ShiftStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];

            foreach (TransformShift shift in stage.shifts)
            {
                if (shift.target == null || !initialTransforms.TryGetValue(shift.target, out InitialTransform initial))
                {
                    continue;
                }

                shift.target.gameObject.SetActive(shift.active);

                Vector3 targetPosition = initial.LocalPosition + shift.localPositionOffset;
                Quaternion targetRotation = initial.LocalRotation * Quaternion.Euler(shift.localEulerOffset);
                Vector3 targetScale = Vector3.Scale(initial.LocalScale, shift.localScaleMultiplier);

                if (activeCoroutines.TryGetValue(shift.target, out Coroutine running) && running != null)
                {
                    StopCoroutine(running);
                }

                activeCoroutines[shift.target] = StartCoroutine(AnimateTransform(shift.target, targetPosition, targetRotation, targetScale));
            }
        }

        private void CacheInitialTransforms()
        {
            foreach (ShiftStage stage in stages)
            {
                foreach (TransformShift shift in stage.shifts)
                {
                    if (shift.target != null && !initialTransforms.ContainsKey(shift.target))
                    {
                        initialTransforms[shift.target] = new InitialTransform
                        {
                            LocalPosition = shift.target.localPosition,
                            LocalRotation = shift.target.localRotation,
                            LocalScale = shift.target.localScale
                        };
                    }
                }
            }
        }

        private System.Collections.IEnumerator AnimateTransform(Transform target, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (target == null)
            {
                yield break;
            }

            Vector3 startPosition = target.localPosition;
            Quaternion startRotation = target.localRotation;
            Vector3 startScale = target.localScale;
            float elapsed = 0f;

            while (elapsed < transitionSeconds)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / transitionSeconds));
                target.localPosition = Vector3.Lerp(startPosition, position, t);
                target.localRotation = Quaternion.Slerp(startRotation, rotation, t);
                target.localScale = Vector3.Lerp(startScale, scale, t);
                yield return null;
            }

            target.localPosition = position;
            target.localRotation = rotation;
            target.localScale = scale;
            activeCoroutines.Remove(target);
        }
    }
}
