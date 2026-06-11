using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PS1HorrorPrototype
{
    public class SlideController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HorrorStageManager stageManager;
        [SerializeField] private Transform[] slidePath;
        [SerializeField] private Transform slideExitPoint;
        [SerializeField] private AudioSource slideAudioSource;

        [Header("Trigger")]
        [SerializeField] private bool advanceStageDuringSlide = true;
        [SerializeField, Range(0.05f, 0.95f)] private float stageAdvanceProgress = 0.48f;

        [Header("Slide Motion")]
        [SerializeField] private float slideDuration = 4.8f;
        [SerializeField] private AnimationCurve slideEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField, Range(4, 40)] private int pathSamplesPerSegment = 22;
        [SerializeField] private float lookAheadDistance = 0.45f;
        [SerializeField] private bool lookAlongPath = true;

        [Header("Sound Defaults")]
        [SerializeField] private ProceduralAudioType fallbackSlideSound = ProceduralAudioType.SlideMetal;
        [SerializeField] private float slideVolume = 0.55f;
        [SerializeField] private float slidePitch = 1f;

        private bool isSliding;
        private AudioClip cachedFallbackClip;
        private readonly List<Vector3> sampledPath = new List<Vector3>();
        private readonly List<float> sampledDistances = new List<float>();
        private float sampledPathLength;

        public bool IsSliding => isSliding;

        public bool CanStartSlide(GameObject interactor)
        {
            return !isSliding
                && interactor != null
                && interactor.GetComponent<FirstPersonController>() != null
                && slidePath != null
                && slidePath.Length >= 2;
        }

        public bool TryStartSlide(GameObject interactor)
        {
            if (!CanStartSlide(interactor))
            {
                return false;
            }

            StartCoroutine(SlideRoutine(interactor.transform));
            return true;
        }

        public void SetSlideSound(float volume, float pitch, ProceduralAudioType fallbackType)
        {
            slideVolume = volume;
            slidePitch = pitch;
            fallbackSlideSound = fallbackType;
        }

        private IEnumerator SlideRoutine(Transform player)
        {
            isSliding = true;

            FirstPersonController controller = player.GetComponent<FirstPersonController>();
            CharacterController characterController = player.GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.SetInputEnabled(false);
            }

            if (characterController != null)
            {
                characterController.enabled = false;
            }

            PlaySlideSound();
            BuildSampledPath();

            float elapsed = 0f;
            bool advancedStageThisSlide = false;
            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = slideEase.Evaluate(Mathf.Clamp01(elapsed / slideDuration));
                MoveAlongPath(player, t, controller);
                advancedStageThisSlide = TryAdvanceStageDuringSlide(t, advancedStageThisSlide);
                yield return null;
            }

            MoveAlongPath(player, 1f, controller);
            TryAdvanceStageDuringSlide(1f, advancedStageThisSlide);

            if (slideExitPoint != null)
            {
                player.position = slideExitPoint.position;
            }

            if (controller != null)
            {
                controller.ResetVerticalVelocity();
            }

            if (characterController != null)
            {
                characterController.enabled = true;
            }

            if (controller != null)
            {
                controller.SetInputEnabled(true);
            }

            isSliding = false;
        }

        private void MoveAlongPath(Transform target, float normalized, FirstPersonController controller)
        {
            if (sampledPath.Count < 2)
            {
                BuildSampledPath();
            }

            float pathDistance = Mathf.Clamp01(normalized) * sampledPathLength;
            Vector3 cameraPosition = EvaluateSampledPath(pathDistance);

            Vector3 cameraOffset = Vector3.up * 1.55f;
            if (controller != null && controller.ViewCamera != null)
            {
                cameraOffset = controller.ViewCamera.transform.position - target.position;
            }

            target.position = cameraPosition - cameraOffset;

            if (lookAlongPath)
            {
                Vector3 direction = EvaluateSampledPath(pathDistance + lookAheadDistance) - cameraPosition;
                if (direction.sqrMagnitude > 0.001f)
                {
                    if (controller != null)
                    {
                        controller.SetViewDirection(direction);
                    }
                    else
                    {
                        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
                        if (flatDirection.sqrMagnitude > 0.001f)
                        {
                            target.rotation = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
                        }
                    }
                }
            }
        }

        private bool TryAdvanceStageDuringSlide(float pathProgress, bool alreadyAdvanced)
        {
            if (alreadyAdvanced || !advanceStageDuringSlide || stageManager == null)
            {
                return alreadyAdvanced;
            }

            if (pathProgress < stageAdvanceProgress)
            {
                return false;
            }

            stageManager.AdvanceStage();
            return true;
        }

        private void BuildSampledPath()
        {
            sampledPath.Clear();
            sampledDistances.Clear();
            sampledPathLength = 0f;

            if (slidePath == null || slidePath.Length < 2)
            {
                return;
            }

            int samplesPerSegment = Mathf.Max(4, pathSamplesPerSegment);
            for (int segment = 0; segment < slidePath.Length - 1; segment++)
            {
                for (int sample = 0; sample <= samplesPerSegment; sample++)
                {
                    if (segment > 0 && sample == 0)
                    {
                        continue;
                    }

                    float t = sample / (float)samplesPerSegment;
                    Vector3 position = EvaluateControlPath(segment, t);

                    if (sampledPath.Count > 0)
                    {
                        sampledPathLength += Vector3.Distance(sampledPath[sampledPath.Count - 1], position);
                    }

                    sampledPath.Add(position);
                    sampledDistances.Add(sampledPathLength);
                }
            }
        }

        private Vector3 EvaluateControlPath(int segment, float t)
        {
            Vector3 p0 = GetPathPosition(segment - 1);
            Vector3 p1 = GetPathPosition(segment);
            Vector3 p2 = GetPathPosition(segment + 1);
            Vector3 p3 = GetPathPosition(segment + 2);
            float t2 = t * t;
            float t3 = t2 * t;

            return 0.5f * (
                2f * p1
                + (-p0 + p2) * t
                + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private Vector3 GetPathPosition(int index)
        {
            index = Mathf.Clamp(index, 0, slidePath.Length - 1);
            return slidePath[index].position;
        }

        private Vector3 EvaluateSampledPath(float distance)
        {
            if (sampledPath.Count == 0)
            {
                return transform.position;
            }

            if (sampledPath.Count == 1 || sampledPathLength <= 0.001f)
            {
                return sampledPath[0];
            }

            float clampedDistance = Mathf.Clamp(distance, 0f, sampledPathLength);
            for (int i = 1; i < sampledDistances.Count; i++)
            {
                if (sampledDistances[i] < clampedDistance)
                {
                    continue;
                }

                float previousDistance = sampledDistances[i - 1];
                float segmentLength = sampledDistances[i] - previousDistance;
                float t = segmentLength > 0.0001f ? (clampedDistance - previousDistance) / segmentLength : 0f;
                return Vector3.Lerp(sampledPath[i - 1], sampledPath[i], t);
            }

            return sampledPath[sampledPath.Count - 1];
        }

        private void PlaySlideSound()
        {
            if (slideAudioSource == null)
            {
                return;
            }

            if (slideAudioSource.clip == null && fallbackSlideSound != ProceduralAudioType.None)
            {
                cachedFallbackClip = ProceduralAudioFactory.GetOrCreate(fallbackSlideSound);
                slideAudioSource.clip = cachedFallbackClip;
            }

            slideAudioSource.volume = slideVolume;
            slideAudioSource.pitch = slidePitch;
            slideAudioSource.loop = false;
            slideAudioSource.Play();
        }
    }
}
