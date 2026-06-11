using UnityEngine;

namespace PS1HorrorPrototype
{
    public class FlashlightPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptText = "E - 손전등 줍기";
        [SerializeField] private FlashlightController playerFlashlight;
        [SerializeField] private FlashlightPickupModal pickupModal;
        [SerializeField] private GameObject visibleRoot;
        [SerializeField] private bool pickupOnProximity = true;

        private bool pickedUp;

        public string PromptText => promptText;

        public bool CanInteract(GameObject interactor)
        {
            return !pickedUp && interactor != null && interactor.GetComponent<FirstPersonController>() != null;
        }

        public void Interact(GameObject interactor)
        {
            PickUp();
        }

        private void OnTriggerEnter(Collider other)
        {
            TryPickUpByProximity(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryPickUpByProximity(other);
        }

        private void TryPickUpByProximity(Collider other)
        {
            if (!pickupOnProximity || pickedUp)
            {
                return;
            }

            if (other.GetComponentInParent<FirstPersonController>() == null)
            {
                return;
            }

            PickUp();
        }

        private void PickUp()
        {
            if (pickedUp)
            {
                return;
            }

            pickedUp = true;

            if (playerFlashlight != null)
            {
                playerFlashlight.SetFlashlightEnabled(true);
            }

            if (pickupModal != null)
            {
                pickupModal.Show();
            }

            if (visibleRoot != null)
            {
                visibleRoot.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
