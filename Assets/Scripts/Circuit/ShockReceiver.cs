using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(PlayerController2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class ShockReceiver : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float stunDuration = 1.5f;
        [SerializeField, Min(0f)] private float knockbackForce = 6f;
        [SerializeField, Min(0f)] private float timePenaltyScale = 1f;

        public float TimePenaltyScale => timePenaltyScale;

        private PlayerController2D playerController;
        private Rigidbody2D body;

        private void Awake()
        {
            playerController = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.contactCount == 0)
                return;

            TryApplyShock(collision.collider, collision.GetContact(0).point);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryApplyShock(other, other.bounds.center);
        }

        private void TryApplyShock(Collider2D sourceCollider, Vector2 sourcePosition)
        {
            bool energizedWire = false;
            ConduitSegmentContact segmentContact =
                sourceCollider.GetComponent<ConduitSegmentContact>();
            if (segmentContact != null && segmentContact.WireSegment != null)
                energizedWire = segmentContact.WireSegment.IsLive;

            ConductiveHazard hazard =
                sourceCollider.GetComponentInParent<ConductiveHazard>();
            bool energizedHazard = hazard != null && hazard.IsEnergized;

            if (!energizedWire && !energizedHazard)
                return;

            Vector2 knockbackDirection =
                body.worldCenterOfMass - sourcePosition;
            if (knockbackDirection.sqrMagnitude < 0.0001f)
                knockbackDirection = Vector2.up;
            knockbackDirection.Normalize();

            playerController.TriggerStun(
                stunDuration,
                knockbackDirection * knockbackForce);

            Debug.Log(
                $"Shock received from {(energizedWire ? "live wire" : "energized hazard")} - " +
                $"duration={stunDuration:F2}s, knockback={knockbackForce:F2}.",
                this);

            // TODO: Calculate P = V * I from the energized source.
            // TODO: Scale stunDuration, knockbackForce, and timePenaltyScale from power.
            // TODO: Deduct the calculated penalty from LevelTimer.
        }
    }

    [RequireComponent(typeof(Collider2D))]
    public class ConductiveHazard : MonoBehaviour
    {
        [SerializeField] private bool isEnergized;

        public bool IsEnergized => isEnergized;

        public void SetEnergized(bool energized)
        {
            isEnergized = energized;
        }
    }
}
