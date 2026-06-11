using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PS1HorrorPrototype
{
    public class EndingTunnelController : MonoBehaviour
    {
        [SerializeField] private HorrorStageManager stageManager;
        [SerializeField] private int requiredStageIndex = 7;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private ProceduralAudioType footstepSound = ProceduralAudioType.Footsteps;
        [SerializeField] private Image fadeImage;
        [SerializeField] private Text endingText;
        [SerializeField] private float fadeSeconds = 2.5f;

        private bool endingStarted;

        private void OnTriggerEnter(Collider other)
        {
            if (endingStarted)
            {
                return;
            }

            if (stageManager != null && stageManager.CurrentStageIndex < requiredStageIndex)
            {
                return;
            }

            FirstPersonController player = other.GetComponent<FirstPersonController>();
            if (player == null)
            {
                return;
            }

            StartCoroutine(EndingRoutine(player));
        }

        private IEnumerator EndingRoutine(FirstPersonController player)
        {
            endingStarted = true;
            player.SetInputEnabled(false);

            if (audioSource != null)
            {
                audioSource.PlayOneShot(ProceduralAudioFactory.GetOrCreate(footstepSound), 0.85f);
            }

            if (endingText != null)
            {
                endingText.enabled = false;
            }

            float elapsed = 0f;
            while (elapsed < fadeSeconds)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeSeconds));

                if (fadeImage != null)
                {
                    fadeImage.color = new Color(0f, 0f, 0f, alpha);
                }

                yield return null;
            }

            if (endingText != null)
            {
                endingText.text = "다시 타지 마.";
                endingText.enabled = true;
            }
        }
    }
}
