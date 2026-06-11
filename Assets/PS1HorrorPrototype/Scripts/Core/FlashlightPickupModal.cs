using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PS1HorrorPrototype
{
    public class FlashlightPickupModal : MonoBehaviour
    {
        [Header("Editable Text")]
        [SerializeField] private string bodyText = "A lost flashlight, luckily it still has some battery left.";
        [SerializeField] private string itemName = "Flashlight";
        [SerializeField] private string closeText = "Close";

        [Header("UI References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text bodyLabel;
        [SerializeField] private Text itemNameLabel;
        [SerializeField] private Text closeLabel;
        [SerializeField] private Button closeButton;

        private CursorLockMode previousLockMode;
        private bool previousCursorVisible;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            ApplyText();
            HideImmediate();
        }

        private void Update()
        {
            if (panelRoot == null || !panelRoot.activeSelf)
            {
                return;
            }

            if (WasClosePressed())
            {
                Hide();
            }
        }

        public void Show()
        {
            ApplyText();
            previousLockMode = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        public void Hide()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            Cursor.lockState = previousLockMode;
            Cursor.visible = previousCursorVisible;
        }

        private void HideImmediate()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void ApplyText()
        {
            if (bodyLabel != null)
            {
                bodyLabel.text = bodyText;
            }

            if (itemNameLabel != null)
            {
                itemNameLabel.text = itemName;
            }

            if (closeLabel != null)
            {
                closeLabel.text = closeText;
            }
        }

        private bool WasClosePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null
                && (keyboard.escapeKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E);
#endif
        }
    }
}
