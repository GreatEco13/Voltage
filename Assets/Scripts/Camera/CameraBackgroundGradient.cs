using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(Camera))]
    public class CameraBackgroundGradient : MonoBehaviour
    {
        private const int GradientHeight = 512;

        [SerializeField] private Color topColor = new Color(0.035f, 0.07f, 0.14f, 1f);
        [SerializeField] private Color middleColor = new Color(0.12f, 0.22f, 0.33f, 1f);
        [SerializeField] private Color bottomColor = new Color(0.25f, 0.36f, 0.46f, 1f);

        private Camera targetCamera;
        private Transform backgroundTransform;
        private Texture2D gradientTexture;
        private Sprite gradientSprite;

        private void Awake()
        {
            targetCamera = GetComponent<Camera>();
            CreateGradientSprite();
            FitBackgroundToCamera();
        }

        private void LateUpdate()
        {
            FitBackgroundToCamera();
        }

        private void OnDestroy()
        {
            if (backgroundTransform != null)
                Destroy(backgroundTransform.gameObject);
            if (gradientSprite != null)
                Destroy(gradientSprite);
            if (gradientTexture != null)
                Destroy(gradientTexture);
        }

        private void CreateGradientSprite()
        {
            gradientTexture = new Texture2D(1, GradientHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "Camera Background Gradient"
            };

            var pixels = new Color[GradientHeight];
            for (int y = 0; y < GradientHeight; y++)
            {
                float verticalPosition = y / (float)(GradientHeight - 1);
                pixels[y] = verticalPosition < 0.5f
                    ? Color.Lerp(bottomColor, middleColor, verticalPosition * 2f)
                    : Color.Lerp(middleColor, topColor, (verticalPosition - 0.5f) * 2f);
            }

            gradientTexture.SetPixels(pixels);
            gradientTexture.Apply(false, false);
            gradientSprite = Sprite.Create(
                gradientTexture,
                new Rect(0f, 0f, 1f, GradientHeight),
                new Vector2(0.5f, 0.5f),
                GradientHeight);

            var backgroundObject = new GameObject("Background Gradient");
            backgroundTransform = backgroundObject.transform;
            backgroundTransform.SetParent(transform, false);
            backgroundTransform.localPosition =
                Vector3.forward * Mathf.Max(targetCamera.nearClipPlane + 0.1f, targetCamera.farClipPlane - 1f);

            SpriteRenderer backgroundRenderer = backgroundObject.AddComponent<SpriteRenderer>();
            backgroundRenderer.sprite = gradientSprite;
            backgroundRenderer.sortingOrder = -32000;
        }

        private void FitBackgroundToCamera()
        {
            if (backgroundTransform == null || !targetCamera.orthographic)
                return;

            float height = targetCamera.orthographicSize * 2f;
            float width = height * targetCamera.aspect;
            backgroundTransform.localScale =
                new Vector3(width * GradientHeight, height, 1f);
        }
    }
}
