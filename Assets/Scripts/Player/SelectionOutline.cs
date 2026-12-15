using UnityEngine;

namespace Voltage
{
    [ExecuteAlways]
    [RequireComponent(typeof(CircuitNode))]
    public class SelectionOutline : MonoBehaviour
    {
        [SerializeField] private CircuitNode node;

        [SerializeField]
        private Color centerColor =
            new Color(0f, 1f, 1f, 1f);

        [SerializeField]
        private int textureSize = 32;

        [SerializeField]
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
            if (node == null)
                return;

            if (outlineRenderer != null)
                outlineRenderer.enabled = node.IsSelected;
        }

        private void OnValidate()
        {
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

            outlineRenderer.sprite = sprite;
            outlineRenderer.sortingOrder = -1;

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

            outlineRenderer.enabled =
                node != null &&
                node.IsSelected;
        }

        private Texture2D GenerateGradientTexture(
            int size)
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
                            (x / (float)(size - 1) - 0.5f) * 2f);

                    float v =
                        Mathf.Abs(
                            (y / (float)(size - 1) - 0.5f) * 2f);

                    float distance =
                        Mathf.Max(u, v);

                    Color color = centerColor;

                    color.a = 1f - distance;

                    texture.SetPixel(
                        x,
                        y,
                        color);
                }
            }

            texture.Apply();

            return texture;
        }
    }
}