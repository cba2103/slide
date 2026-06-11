using System;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class ObjectActivationStageEvent : HorrorStageEventBase
    {
        [Serializable]
        public class ActivationEntry
        {
            public GameObject target;
            public bool active;
        }

        [Serializable]
        public class ActivationStage
        {
            public List<ActivationEntry> entries = new List<ActivationEntry>();
        }

        [SerializeField] private List<ActivationStage> stages = new List<ActivationStage>();

        public override void ApplyStage(int stageIndex, HorrorStageManager manager)
        {
            if (stages.Count == 0)
            {
                return;
            }

            ActivationStage stage = stages[Mathf.Clamp(stageIndex, 0, stages.Count - 1)];
            foreach (ActivationEntry entry in stage.entries)
            {
                if (entry.target != null)
                {
                    entry.target.SetActive(entry.active);
                }
            }
        }
    }
}
