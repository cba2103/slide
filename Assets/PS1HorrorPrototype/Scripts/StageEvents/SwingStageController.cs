using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class SwingStageController : HorrorStageEventBase
    {
        [Serializable]
        public class SwingStage
        {
            public bool moving;
            public float amplitude = 2f;
            public float speed = 0.8f;
        }

        [SerializeField] private Transform swingSeat;
        [SerializeField] private List<SwingStage> stages = new List<SwingStage>();

        private Quaternion initialRotation;
        private SwingStage activeStage;

        private void Awake()
        {
            if (swingSeat != null)
            {
                initialRotation = swingSeat.localRotation;
            }
        }

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            activeStage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];
        }

        private void Update()
        {
            if (swingSeat == null || activeStage == null || !activeStage.moving)
            {
                return;
            }

            float angle = Mathf.Sin(Time.time * activeStage.speed) * activeStage.amplitude;
            swingSeat.localRotation = initialRotation * Quaternion.Euler(angle, 0f, 0f);
        }
    }
}
