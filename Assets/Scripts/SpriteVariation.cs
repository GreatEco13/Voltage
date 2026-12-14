using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    [ExecuteAlways]
    public class SpriteVariation : MonoBehaviour
    {
        [System.Serializable]
        public class Variant
        {
            public Sprite sprite;
            public float weight = 1f;
            public bool specialVariant;
        }

        [Header("Grid")]
        [SerializeField] private int tileWidth = 19;
        [SerializeField] private int tileHeight = 1;
        [SerializeField] private float tileSize = 1f;

        [Header("Offset")]
        [SerializeField] private Vector2 tileOffset = Vector2.zero;

        [Header("Variants")]
        [SerializeField] private List<Variant> variants = new();

        private const string TILE_PREFIX = "__GeneratedTile_";

        [ContextMenu("Regenerate Preview")]
        public void RegeneratePreview()
        {
            ClearGeneratedTiles();
            GenerateTiles();
        }

        [ContextMenu("Clear Generated Tiles")]
        public void ClearGeneratedTiles()
        {
            List<GameObject> children = new();

            foreach (Transform child in transform)
            {
                if (child.name.StartsWith(TILE_PREFIX))
                    children.Add(child.gameObject);
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                foreach (var go in children)
                    DestroyImmediate(go);
            }
            else
#endif
            {
                foreach (var go in children)
                    Destroy(go);
            }
        }

        private void OnEnable()
        {
            if (!Application.isPlaying)
                RegeneratePreview();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying)
                RegeneratePreview();
        }

        private void GenerateTiles()
        {
            if (variants.Count == 0)
                return;

            HashSet<Vector2Int> specialTiles = new();

            float xOffset =
                -(tileWidth - 1) * tileSize * 0.5f +
                tileOffset.x;

            float yOffset =
                -(tileHeight - 1) * tileSize * 0.5f +
                tileOffset.y;

            int sortingLayerId = 0;
            int sortingOrder = 0;

            SpriteRenderer parentRenderer =
                GetComponent<SpriteRenderer>();

            if (parentRenderer != null)
            {
                sortingLayerId = parentRenderer.sortingLayerID;
                sortingOrder = parentRenderer.sortingOrder;
                parentRenderer.enabled = false;
            }

            for (int y = 0; y < tileHeight; y++)
            {
                for (int x = 0; x < tileWidth; x++)
                {
                    Vector2Int gridPos = new(x, y);

                    Variant chosen =
                        SelectVariant(gridPos, specialTiles);

                    if (chosen == null ||
                        chosen.sprite == null)
                        continue;

                    GameObject tile =
                        new($"{TILE_PREFIX}{x}_{y}");

                    tile.transform.SetParent(
                        transform,
                        false);

                    tile.transform.localPosition =
                        new Vector3(
                            xOffset + x * tileSize,
                            yOffset + y * tileSize,
                            0f);

                    SpriteRenderer sr =
                        tile.AddComponent<SpriteRenderer>();

                    sr.sprite = chosen.sprite;
                    sr.sortingLayerID = sortingLayerId;
                    sr.sortingOrder = sortingOrder;

                    if (chosen.specialVariant)
                        specialTiles.Add(gridPos);
                }
            }
        }

        private Variant SelectVariant(
            Vector2Int pos,
            HashSet<Vector2Int> specialTiles)
        {
            Variant candidate =
                GetWeightedVariant(pos);

            if (candidate == null)
                return null;

            if (!candidate.specialVariant)
                return candidate;

            if (specialTiles.Contains(pos + Vector2Int.up) ||
                specialTiles.Contains(pos + Vector2Int.down) ||
                specialTiles.Contains(pos + Vector2Int.left) ||
                specialTiles.Contains(pos + Vector2Int.right))
            {
                return GetHighestWeightNonSpecial();
            }

            return candidate;
        }

        private Variant GetWeightedVariant(
            Vector2Int pos)
        {
            float totalWeight = 0f;

            foreach (var v in variants)
            {
                if (v != null &&
                    v.sprite != null &&
                    v.weight > 0f)
                {
                    totalWeight += v.weight;
                }
            }

            if (totalWeight <= 0f)
                return null;

            float value =
                HashToFloat(pos) * totalWeight;

            float cumulative = 0f;

            foreach (var v in variants)
            {
                if (v == null ||
                    v.sprite == null ||
                    v.weight <= 0f)
                    continue;

                cumulative += v.weight;

                if (value <= cumulative)
                    return v;
            }

            return variants[0];
        }

        private Variant GetHighestWeightNonSpecial()
        {
            Variant best = null;

            foreach (var v in variants)
            {
                if (v == null ||
                    v.sprite == null ||
                    v.specialVariant)
                    continue;

                if (best == null ||
                    v.weight > best.weight)
                {
                    best = v;
                }
            }

            return best;
        }

        private static float HashToFloat(
            Vector2Int pos)
        {
            unchecked
            {
                uint hash = 2166136261u;

                hash ^= (uint)pos.x;
                hash *= 16777619u;

                hash ^= (uint)pos.y;
                hash *= 16777619u;

                hash ^= hash >> 13;
                hash *= 1274126177u;

                return hash /
                       (float)uint.MaxValue;
            }
        }
    }
}