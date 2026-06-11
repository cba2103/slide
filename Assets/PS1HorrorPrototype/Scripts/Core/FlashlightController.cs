using UnityEngine;

namespace PS1HorrorPrototype
{
    public class FlashlightController : MonoBehaviour
    {
        private static readonly int FlashlightPositionId = Shader.PropertyToID("_PS1FlashlightPosition");
        private static readonly int FlashlightDirectionId = Shader.PropertyToID("_PS1FlashlightDirection");
        private static readonly int FlashlightParamsId = Shader.PropertyToID("_PS1FlashlightParams");
        private static readonly int FlashlightBlendParamsId = Shader.PropertyToID("_PS1FlashlightBlendParams");
        private static readonly int FlashlightColorId = Shader.PropertyToID("_PS1FlashlightColor");
        private const float MaxShaderIntensity = 0.08f;

        [Header("Beam")]
        [SerializeField] private bool flashlightEnabled;
        [SerializeField] private float range = 23f;
        [SerializeField, Range(8f, 80f)] private float coneAngle = 56f;
        [SerializeField, Range(4f, 60f)] private float coreAngle = 22f;
        [SerializeField] private float intensity = 0.08f;
        [SerializeField, Range(0f, 0.5f)] private float spillIntensity = 0.16f;
        [SerializeField, Range(0.35f, 2.5f)] private float distanceFalloff = 0.7f;
        [SerializeField, Range(0.5f, 3f)] private float edgeSoftness = 1.15f;
        [SerializeField] private Color color = new Color(0.62f, 0.76f, 0.52f);

        [Header("Unity Light")]
        [SerializeField] private Light spotLight;

        private void Awake()
        {
            if (spotLight == null)
            {
                spotLight = GetComponent<Light>();
            }

            ApplyLightState();
            PushShaderGlobals();
        }

        private void LateUpdate()
        {
            PushShaderGlobals();
        }

        private void OnDisable()
        {
            Shader.SetGlobalVector(FlashlightParamsId, Vector4.zero);
            Shader.SetGlobalVector(FlashlightBlendParamsId, Vector4.zero);
        }

        public void SetFlashlightEnabled(bool enabled)
        {
            flashlightEnabled = enabled;
            ApplyLightState();
            PushShaderGlobals();
        }

        private void ApplyLightState()
        {
            if (spotLight == null)
            {
                return;
            }

            spotLight.enabled = flashlightEnabled;
            spotLight.type = LightType.Spot;
            spotLight.range = range;
            spotLight.spotAngle = coneAngle;
            spotLight.innerSpotAngle = coneAngle;
            spotLight.intensity = 0f;
            spotLight.color = color;
        }

        private void PushShaderGlobals()
        {
            if (!flashlightEnabled)
            {
                Shader.SetGlobalVector(FlashlightParamsId, Vector4.zero);
                Shader.SetGlobalVector(FlashlightBlendParamsId, Vector4.zero);
                return;
            }

            float outerCos = Mathf.Cos(coneAngle * 0.5f * Mathf.Deg2Rad);
            float innerCos = Mathf.Cos(Mathf.Min(coreAngle, coneAngle) * 0.5f * Mathf.Deg2Rad);
            Shader.SetGlobalVector(FlashlightPositionId, new Vector4(transform.position.x, transform.position.y, transform.position.z, 1f));
            Shader.SetGlobalVector(FlashlightDirectionId, new Vector4(transform.forward.x, transform.forward.y, transform.forward.z, 0f));
            Shader.SetGlobalVector(FlashlightColorId, new Vector4(color.r, color.g, color.b, 1f));
            Shader.SetGlobalVector(FlashlightParamsId, new Vector4(range, outerCos, innerCos, 1f));
            Shader.SetGlobalVector(FlashlightBlendParamsId, new Vector4(Mathf.Min(intensity, MaxShaderIntensity), spillIntensity, distanceFalloff, edgeSoftness));
        }
    }
}
