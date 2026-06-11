using UnityEngine;

namespace PS1HorrorPrototype
{
    // Attach one event component per system: lighting, fog, audio, object shifts, passage, etc.
    // HorrorStageManager calls these components; the actual effect data stays editable here.
    public abstract class HorrorStageEventBase : MonoBehaviour
    {
        [Tooltip("Optional note shown in the Inspector so you can remember what this event does.")]
        [SerializeField] private string designerNote;

        public string DesignerNote => designerNote;

        public abstract void ApplyStage(int stageIndex, HorrorStageManager manager);
    }
}
