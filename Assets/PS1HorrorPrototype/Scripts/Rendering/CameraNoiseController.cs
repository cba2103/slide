using UnityEngine;

namespace PS1HorrorPrototype
{
    public class CameraNoiseController : MonoBehaviour
    {
        [Header("Tiny Head/Camera Unease")]
        [SerializeField] private float positionAmount = 0.018f;
        [SerializeField] private float noiseSpeed = 1.7f;

        [Header("Stage Scaling")]
        [SerializeField] private HorrorStageManager stageManager;
        [SerializeField] private AnimationCurve stageIntensity = AnimationCurve.Linear(0f, 0.25f, 7f, 1f);

        private Vector3 startLocalPosition;
        private float seed;

        private void Awake()
        {
            startLocalPosition = transform.localPosition;
            seed = Random.value * 100f;
        }

        private void LateUpdate()
        {
            float stage = stageManager != null ? stageManager.CurrentStageIndex : 0f;
            float intensity = stageIntensity.Evaluate(stage);
            float t = Time.time * noiseSpeed;

            Vector3 offset = new Vector3(
                (Mathf.PerlinNoise(seed, t) - 0.5f) * positionAmount,
                (Mathf.PerlinNoise(seed + 11f, t * 1.2f) - 0.5f) * positionAmount,
                0f) * intensity;

            transform.localPosition = startLocalPosition + offset;
        }
    }
}
