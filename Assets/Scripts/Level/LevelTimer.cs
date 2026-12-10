using UnityEngine;

namespace Voltage
{
    public class LevelTimer : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float startingSeconds = 120f;

        public float RemainingSeconds { get; private set; }
        public bool IsExpired => RemainingSeconds <= 0f;

        private void Awake()
        {
            RemainingSeconds = startingSeconds;
        }

        private void Update()
        {
            if (!IsExpired)
                RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
        }

        public void ApplyPenalty(float seconds)
        {
            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Mathf.Max(0f, seconds));
        }
    }
}
