using UnityEngine;

namespace Voltage
{
    [ExecuteAlways]
    [RequireComponent(typeof(CircuitNode))]
    public class SelectionOutline : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CircuitNode node;

        [Header("Colors")]
        [SerializeField]
        private Color centerColor =
            new Color(0f, 1f, 1f, 1f);

        [SerializeField]
        private Color removalColor =
            new Color(1f, 0.15f, 0.15f, 1f);

        [Header("Appearance")]
        [SerializeField, Min(2)]
        private int textureSize = 32;

        [SerializeField, Min(0.01f)]
        private float worldSize = 2f;

        private GameObject outlineObject;
        private SpriteRenderer outlineRenderer;

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            Initialize();
        }

        private void Update()
        {
            if (node == null || outlineRenderer == null)
                return;

            outlineRenderer.enabled = node.IsSelected;

            if (!node.IsSelected)
                return;

            outlineRenderer.color =
                node.IsRemovalSelected
                    ? removalColor
                    : centerColor;
        }

        private void OnValidate()
        {
            textureSize = Mathf.Max(2, textureSize);
            worldSize = Mathf.Max(0.01f, worldSize);

            Initialize();
        }

        private void Initialize()
        {
            if (node == null)
                node = GetComponent<CircuitNode>();

            CreateOutline();
        }

        private void CreateOutline()
        {
            Transform existing =
                transform.Find("SelectionOutline");

            if (existing != null)
            {
                outlineObject = existing.gameObject;

                outlineRenderer =
                    existing.GetComponent<SpriteRenderer>();

                if (outlineRenderer == null)
                    outlineRenderer =
                        outlineObject.AddComponent<SpriteRenderer>();
            }

            if (outlineObject == null)
            {
                outlineObject =
                    new GameObject("SelectionOutline");

                outlineObject.transform.SetParent(
                    transform,
                    false);

                outlineObject.transform.localPosition =
                    Vector3.zero;

                outlineRenderer =
                    outlineObject.AddComponent<SpriteRenderer>();
            }

            Texture2D texture =
                GenerateGradientTexture(textureSize);

            Sprite sprite =
                Sprite.Create(
                    texture,
                    new Rect(
                        0,
                        0,
                        texture.width,
                        texture.height),
                    new Vector2(0.5f, 0.5f),
                    textureSize / worldSize);

            Sprite previousSprite = outlineRenderer.sprite;
            Texture2D previousTexture =
                previousSprite != null
                    ? previousSprite.texture
                    : null;

            outlineRenderer.sprite = sprite;

            if (node != null)
            {
                SpriteRenderer nodeRenderer =
                    node.GetComponent<SpriteRenderer>();

                if (nodeRenderer != null)
                {
                    outlineRenderer.sortingLayerID =
                        nodeRenderer.sortingLayerID;

                    outlineRenderer.sortingOrder =
                        nodeRenderer.sortingOrder - 1;
                }
            }

            outlineRenderer.color =
                node != null && node.IsRemovalSelected
                    ? removalColor
                    : centerColor;

            outlineRenderer.enabled =
                node != null && node.IsSelected;

            // Clean up previously generated runtime sprites.
            if (Application.isPlaying)
            {
                if (previousSprite != null)
                    Destroy(previousSprite);

                if (previousTexture != null)
                    Destroy(previousTexture);
            }
        }

        private Texture2D GenerateGradientTexture(int size)
        {
            Texture2D texture =
                new Texture2D(size, size);

            texture.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u =
                        Mathf.Abs(
                            (x / (float)(size - 1) - 0.5f) *
                            2f);

                    float v =
                        Mathf.Abs(
                            (y / (float)(size - 1) - 0.5f) *
                            2f);

                    float distance =
                        Mathf.Max(u, v);

                    Color color = Color.white;

                    color.a =
                        Mathf.Clamp01(1f - distance);

                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();

            return texture;
        }
    }
}
