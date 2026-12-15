using UnityEngine;

namespace Voltage
{
    [ExecuteAlways]
    public class Scaler : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private BoxCollider2D boxCollider;

        [SerializeField] private Vector2 size = Vector2.one;

        private void OnValidate()
        {
            if (spriteRenderer != null)
                spriteRenderer.size = size;

            if (boxCollider != null)
                boxCollider.size = size;
        }
    }
}