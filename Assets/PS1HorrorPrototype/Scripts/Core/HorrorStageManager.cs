using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PS1HorrorPrototype
{
    public class HorrorStageManager : MonoBehaviour
    {
        [Serializable]
        public class HorrorStage
        {
            [Tooltip("Designer-facing name, e.g. '3 - Empty child laugh'.")]
            public string stageName;

            [TextArea]
            [Tooltip("Short intent note. This does not affect gameplay.")]
            public string description;

            [Tooltip("Components that apply this stage. Add/remove entries to change the stage without editing code.")]
            public List<HorrorStageEventBase> events = new List<HorrorStageEventBase>();
        }

        [Header("Stage Flow")]
        [SerializeField] private List<HorrorStage> stages = new List<HorrorStage>();
        [SerializeField] private int startingStage;
        [SerializeField] private bool applyStartingStageOnStart = true;

        [Header("Debug")]
        [SerializeField] private bool allowNumberKeyDebugAdvance = true;

        public UnityEvent<int> StageChanged;

        public int CurrentStageIndex { get; private set; }
        public int StageCount => stages.Count;

        private void Start()
        {
            CurrentStageIndex = Mathf.Clamp(startingStage, 0, Mathf.Max(0, stages.Count - 1));

            if (applyStartingStageOnStart && stages.Count > 0)
            {
                ApplyCurrentStage();
            }
        }

        private void Update()
        {
            if (!allowNumberKeyDebugAdvance)
            {
                return;
            }

            if (WasAdvancePressed())
            {
                AdvanceStage();
            }

            if (WasBackPressed())
            {
                SetStage(CurrentStageIndex - 1);
            }
        }

        public void AdvanceStage()
        {
            SetStage(CurrentStageIndex + 1);
        }

        public void SetStage(int stageIndex)
        {
            if (stages.Count == 0)
            {
                Debug.LogWarning("HorrorStageManager has no stages.");
                return;
            }

            CurrentStageIndex = Mathf.Clamp(stageIndex, 0, stages.Count - 1);
            ApplyCurrentStage();
        }

        public void ApplyCurrentStage()
        {
            HorrorStage stage = stages[CurrentStageIndex];

            foreach (HorrorStageEventBase stageEvent in stage.events)
            {
                if (stageEvent != null)
                {
                    stageEvent.ApplyStage(CurrentStageIndex, this);
                }
            }

            StageChanged?.Invoke(CurrentStageIndex);
            Debug.Log($"Horror stage {CurrentStageIndex + 1}/{stages.Count}: {stage.stageName}");
        }

        private bool WasAdvancePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.equalsKey.wasPressedThisFrame || keyboard.numpadPlusKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus);
#endif
        }

        private bool WasBackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.minusKey.wasPressedThisFrame || keyboard.numpadMinusKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus);
#endif
        }
    }
}
