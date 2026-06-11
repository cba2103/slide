using UnityEngine;
using UnityEngine.UI;

namespace PS1HorrorPrototype
{
    [RequireComponent(typeof(Camera))]
    public class RetroRenderController : MonoBehaviour
    {
        [Header("Low Resolution Render")]
        [SerializeField] private int renderWidth = 320;
        [SerializeField] private int renderHeight = 180;
        [SerializeField] private bool keepCrispPixels = true;

        [Header("Composite")]
        [SerializeField] private Material compositeMaterial;
        [SerializeField, Range(0f, 1f)] private float ditheringStrength = 0.02f;
        [SerializeField, Range(0f, 1f)] private float scanlineStrength = 0.005f;
        [SerializeField, Range(4, 64)] private int colorSteps = 32;

        private Camera sourceCamera;
        private RenderTexture renderTexture;
        private Canvas canvas;
        private RawImage outputImage;
        private Camera displayCamera;

        private void Awake()
        {
            sourceCamera = GetComponent<Camera>();
            CreateOutput();
        }

        private void OnEnable()
        {
            ApplyRenderTexture();
        }

        private void OnDisable()
        {
            if (sourceCamera != null && sourceCamera.targetTexture == renderTexture)
            {
                sourceCamera.targetTexture = null;
            }
        }

        private void OnDestroy()
        {
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }

            if (canvas != null)
            {
                Destroy(canvas.gameObject);
            }

            if (displayCamera != null)
            {
                Destroy(displayCamera.gameObject);
            }
        }

        private void OnValidate()
        {
            renderWidth = Mathf.Max(64, renderWidth);
            renderHeight = Mathf.Max(64, renderHeight);
            colorSteps = Mathf.Max(4, colorSteps);
        }

        private void Update()
        {
            if (renderTexture == null || renderTexture.width != renderWidth || renderTexture.height != renderHeight)
            {
                ApplyRenderTexture();
            }

            if (compositeMaterial != null)
            {
                compositeMaterial.SetFloat("_DitherStrength", ditheringStrength);
                compositeMaterial.SetFloat("_ScanlineStrength", scanlineStrength);
                compositeMaterial.SetFloat("_ColorSteps", colorSteps);
            }
        }

        private void CreateOutput()
        {
            GameObject displayCameraObject = new GameObject("Retro Display Camera");
            displayCameraObject.transform.SetParent(transform, false);
            displayCamera = displayCameraObject.AddComponent<Camera>();
            displayCamera.clearFlags = CameraClearFlags.SolidColor;
            displayCamera.backgroundColor = sourceCamera != null ? sourceCamera.backgroundColor : new Color(0.70f, 0.84f, 1.00f);
            displayCamera.cullingMask = 0;
            displayCamera.depth = sourceCamera != null ? sourceCamera.depth - 10f : -10f;
            displayCamera.allowHDR = false;
            displayCamera.allowMSAA = false;

            GameObject canvasObject = new GameObject("Retro Low Resolution Output");
            canvasObject.transform.SetParent(transform, false);

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -100;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(renderWidth, renderHeight);

            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject imageObject = new GameObject("Pixelated Frame");
            imageObject.transform.SetParent(canvasObject.transform, false);

            outputImage = imageObject.AddComponent<RawImage>();
            outputImage.color = Color.white;
            outputImage.material = compositeMaterial;

            RectTransform rect = outputImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void ApplyRenderTexture()
        {
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }

            renderTexture = new RenderTexture(renderWidth, renderHeight, 16, RenderTextureFormat.ARGB32)
            {
                name = "PS1_LowResolution_RT",
                filterMode = keepCrispPixels ? FilterMode.Point : FilterMode.Bilinear,
                useMipMap = false,
                antiAliasing = 1
            };

            sourceCamera.targetTexture = renderTexture;

            if (outputImage != null)
            {
                outputImage.texture = renderTexture;
                outputImage.material = compositeMaterial;
            }
        }
    }
}
