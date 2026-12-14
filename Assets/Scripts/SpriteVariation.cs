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
            [Tooltip("Relative selection weight. Values are normalized automatically.")]
            public float weight = 1f;
            [Tooltip("Special variants are kept apart from other special variants.")]
            public bool specialVariant;
        }

        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private List<Variant> variants = new List<Variant>();

        private Vector2Int lastGridPosition;
        private bool hasLastGridPosition;

        private void Awake()
        {
            EnsureSpriteRenderer();
            Regenerate();
        }

        private void OnEnable()
        {
            EnsureSpriteRenderer();
            ValidateConfiguration();
            Regenerate();
        }

        private void Update()
        {
            if (Application.isPlaying)
                return;

            Vector2Int gridPosition = GetGridPosition();
            if (!hasLastGridPosition || gridPosition != lastGridPosition)
                Regenerate();
        }

        private void OnValidate()
        {
            EnsureSpriteRenderer();
            ValidateConfiguration();
            Regenerate();
        }

        [ContextMenu("Regenerate Preview")]
        public void RegeneratePreview()
        {
            EnsureSpriteRenderer();
            ValidateConfiguration();
            Regenerate();
        }

        private void Regenerate()
        {
            if (spriteRenderer == null)
                return;

            Vector2Int gridPosition = GetGridPosition();
            lastGridPosition = gridPosition;
            hasLastGridPosition = true;

            Variant selectedVariant = SelectVariant(gridPosition);
            if (selectedVariant == null)
                return;

            spriteRenderer.enabled = true;
            spriteRenderer.sprite = selectedVariant.sprite;

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(spriteRenderer);
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private Variant SelectVariant(Vector2Int gridPosition)
        {
            Variant candidate = GetWeightedVariant(gridPosition);
            if (candidate == null || !candidate.specialVariant)
                return candidate;

            if (HasAdjacentSpecialVariant(gridPosition))
                return GetHighestWeightNonSpecialVariant();

            return candidate;
        }

        private Variant GetWeightedVariant(Vector2Int gridPosition)
        {
            float totalWeight = 0f;
            foreach (Variant variant in variants)
            {
                if (variant != null && variant.sprite != null && variant.weight > 0f)
                    totalWeight += variant.weight;
            }

            if (totalWeight <= 0f)
                return null;

            float selection = HashToUnitFloat(gridPosition) * totalWeight;
            float cumulativeWeight = 0f;
            foreach (Variant variant in variants)
            {
                if (variant == null || variant.sprite == null || variant.weight <= 0f)
                    continue;

                cumulativeWeight += variant.weight;
                if (selection < cumulativeWeight)
                    return variant;
            }

            return GetHighestWeightVariant();
        }

        private bool HasAdjacentSpecialVariant(Vector2Int gridPosition)
        {
            return IsSpecialCandidate(gridPosition + Vector2Int.up) ||
                   IsSpecialCandidate(gridPosition + Vector2Int.down) ||
                   IsSpecialCandidate(gridPosition + Vector2Int.left) ||
                   IsSpecialCandidate(gridPosition + Vector2Int.right);
        }

        private bool IsSpecialCandidate(Vector2Int gridPosition)
        {
            Variant candidate = GetWeightedVariant(gridPosition);
            return candidate != null && candidate.specialVariant;
        }

        private Variant GetHighestWeightNonSpecialVariant()
        {
            Variant highestWeightVariant = null;
            foreach (Variant variant in variants)
            {
                if (variant == null ||
                    variant.sprite == null ||
                    variant.weight <= 0f ||
                    variant.specialVariant)
                    continue;

                if (highestWeightVariant == null ||
                    variant.weight > highestWeightVariant.weight)
                    highestWeightVariant = variant;
            }

            return highestWeightVariant;
        }

        private Variant GetHighestWeightVariant()
        {
            Variant highestWeightVariant = null;
            foreach (Variant variant in variants)
            {
                if (variant == null || variant.sprite == null || variant.weight <= 0f)
                    continue;

                if (highestWeightVariant == null ||
                    variant.weight > highestWeightVariant.weight)
                    highestWeightVariant = variant;
            }

            return highestWeightVariant;
        }

        private static float HashToUnitFloat(Vector2Int gridPosition)
        {
            unchecked
            {
                uint hash = 2166136261u;
                hash = (hash ^ (uint)gridPosition.x) * 16777619u;
                hash = (hash ^ (uint)gridPosition.y) * 16777619u;
                hash ^= hash >> 16;
                hash *= 2246822519u;
                hash ^= hash >> 13;
                hash *= 3266489917u;
                hash ^= hash >> 16;
                return hash / 4294967295f;
            }
        }

        private Vector2Int GetGridPosition()
        {
            return new Vector2Int(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.y));
        }

        private void EnsureSpriteRenderer()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void ValidateConfiguration()
        {
            if (spriteRenderer == null)
                Debug.LogWarning("SpriteVariation requires a SpriteRenderer.", this);

            if (variants == null || variants.Count == 0)
            {
                Debug.LogWarning("SpriteVariation requires at least one variant.", this);
                return;
            }

            float totalWeight = 0f;
            foreach (Variant variant in variants)
            {
                if (variant == null)
                    continue;

                if (variant.sprite == null)
                    Debug.LogWarning("SpriteVariation contains a variant with no Sprite.", this);
                if (variant.weight > 0f)
                    totalWeight += variant.weight;
            }

            if (totalWeight <= 0f)
                Debug.LogWarning("SpriteVariation requires at least one positive weight.", this);
        }
    }
}
