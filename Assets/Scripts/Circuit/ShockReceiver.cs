using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(PlayerController2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class ShockReceiver : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float timePenaltyScale = 1f;

        public float TimePenaltyScale => timePenaltyScale;

        private PlayerController2D playerController;
        private Rigidbody2D body;
        private readonly HashSet<ConductiveSurface> shockedSurfaces =
            new HashSet<ConductiveSurface>();

        private void Awake()
        {
            playerController = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryApplyShock(collision.collider, GetContactPoint(collision));
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryApplyShock(collision.collider, GetContactPoint(collision));
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            ClearSurfaceContact(collision.collider);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryApplyShock(other, other.bounds.center);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryApplyShock(other, other.bounds.center);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            ClearSurfaceContact(other);
        }

        private void TryApplyShock(Collider2D sourceCollider, Vector2 sourcePosition)
        {
            ConductiveSurface surface =
                sourceCollider.GetComponentInParent<ConductiveSurface>();
            if (surface == null)
                return;

            if (!surface.IsConductive || !surface.IsEnergized)
            {
                shockedSurfaces.Remove(surface);
                return;
            }

            if (shockedSurfaces.Contains(surface) || playerController.IsStunned)
                return;

            Vector2 knockbackDirection =
                body.worldCenterOfMass - sourcePosition;
            if (knockbackDirection.sqrMagnitude < 0.0001f)
                knockbackDirection = Vector2.up;
            knockbackDirection.Normalize();

            shockedSurfaces.Add(surface);
            playerController.TriggerStun(
                surface.StunDuration,
                knockbackDirection * surface.KnockbackForce);

            Debug.Log(
                $"Shock received from energized conductive surface {surface.name} - " +
                $"duration={surface.StunDuration:F2}s, " +
                $"knockback={surface.KnockbackForce:F2}, " +
                $"conductivityMultiplier={surface.ConductivityMultiplier:F2}.",
                this);

            // TODO: Calculate P = V * I from the energized source.
            // TODO: Scale stunDuration, knockbackForce, and timePenaltyScale from power.
            // TODO: Deduct the calculated penalty from LevelTimer.
        }

        private static Vector2 GetContactPoint(Collision2D collision)
        {
            return collision.contactCount > 0
                ? collision.GetContact(0).point
                : collision.collider.bounds.center;
        }

        private void ClearSurfaceContact(Collider2D sourceCollider)
        {
            ConductiveSurface surface =
                sourceCollider.GetComponentInParent<ConductiveSurface>();
            if (surface != null)
                shockedSurfaces.Remove(surface);
        }
    }
}
