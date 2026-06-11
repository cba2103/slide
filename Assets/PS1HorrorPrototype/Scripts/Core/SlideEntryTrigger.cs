using UnityEngine;

namespace PS1HorrorPrototype
{
    public class SlideEntryTrigger : MonoBehaviour
    {
        [SerializeField] private SlideController slideController;

        private void Awake()
        {
            if (slideController == null)
            {
                slideController = GetComponentInParent<SlideController>();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            TryStartSlide(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryStartSlide(other);
        }

        private void TryStartSlide(Collider other)
        {
            if (slideController == null)
            {
                return;
            }

            FirstPersonController player = other.GetComponentInParent<FirstPersonController>();
            if (player == null)
            {
                return;
            }

            slideController.TryStartSlide(player.gameObject);
        }
    }
}
