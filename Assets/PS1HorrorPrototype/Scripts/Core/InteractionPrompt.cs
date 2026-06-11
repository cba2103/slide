using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PS1HorrorPrototype
{
    public class InteractionPrompt : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera viewCamera;
        [SerializeField] private Text promptLabel;

        [Header("Interaction")]
        [SerializeField] private float interactDistance = 2.5f;
        [SerializeField] private LayerMask interactMask = ~0;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        private IInteractable currentInteractable;

        private void Awake()
        {
            if (viewCamera == null)
            {
                viewCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Update()
        {
            FindInteractable();
            UpdatePrompt();

            if (currentInteractable != null && WasInteractPressed())
            {
                currentInteractable.Interact(gameObject);
            }
        }

        private void FindInteractable()
        {
            currentInteractable = null;

            if (viewCamera == null)
            {
                return;
            }

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Collide))
            {
                return;
            }

            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null && interactable.CanInteract(gameObject))
            {
                currentInteractable = interactable;
            }
        }

        private void UpdatePrompt()
        {
            if (promptLabel == null)
            {
                return;
            }

            bool show = currentInteractable != null;
            promptLabel.enabled = show;
            promptLabel.text = show ? currentInteractable.PromptText : string.Empty;
        }

        private bool WasInteractPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            switch (interactKey)
            {
                case KeyCode.F:
                    return keyboard.fKey.wasPressedThisFrame;
                case KeyCode.Space:
                    return keyboard.spaceKey.wasPressedThisFrame;
                case KeyCode.Return:
                    return keyboard.enterKey.wasPressedThisFrame;
                default:
                    return keyboard.eKey.wasPressedThisFrame;
            }
#else
            return Input.GetKeyDown(interactKey);
#endif
        }
    }
}
