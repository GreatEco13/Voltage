using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(PlayerController2D))]
    public class ShockReceiver : MonoBehaviour
    {
        [SerializeField] private LevelTimer levelTimer;
        [SerializeField, Min(0f)] private float penaltySecondsPerPowerUnit = 2f;
        [SerializeField, Min(0f)] private float stunSecondsPerPowerUnit = 0.25f;

        private PlayerController2D playerController;

        private void Awake()
        {
            playerController = GetComponent<PlayerController2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryReceiveShock(other);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryReceiveShock(collision.collider);
        }

        private void TryReceiveShock(Collider2D other)
        {
            CircuitNode node = other.GetComponentInParent<CircuitNode>();
            if (node != null)
            {
                ReceiveShock(node.ShockStrength);
                return;
            }

            WireSegment wire = other.GetComponentInParent<WireSegment>();
            if (wire != null)
                ReceiveShock(wire.ShockStrength);
        }

        private void ReceiveShock(float strength)
        {
            if (strength <= 0f)
                return;

            if (levelTimer == null)
            {
                Debug.LogError("Shock receiver requires a level timer.", this);
            }
            else
                levelTimer.ApplyPenalty(strength * penaltySecondsPerPowerUnit);

            playerController.Stun(strength * stunSecondsPerPowerUnit);
        }
    }
}
