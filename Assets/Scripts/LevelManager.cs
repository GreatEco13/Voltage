using UnityEngine;

namespace Voltage
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Wire Limits")]
        [SerializeField, Min(1)]
        private int wireLimit = 5;

        [Header("Timer")]
        [SerializeField]
        private bool timerEnabled = true;

        private float elapsedTime;
        private int wireCount;

        public int WireLimit => wireLimit;
        public int WireCount => wireCount;
        public int WiresRemaining =>
            Mathf.Max(0, wireLimit - wireCount);

        public float ElapsedTime => elapsedTime;

        public string FormattedTime
        {
            get
            {
                int minutes =
                    Mathf.FloorToInt(elapsedTime / 60f);

                int seconds =
                    Mathf.FloorToInt(elapsedTime % 60f);

                return $"{minutes:00}:{seconds:00}";
            }
        }

        private void Awake()
        {
            if (Instance != null &&
                Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if (!timerEnabled)
                return;

            elapsedTime += Time.deltaTime;
        }

        public bool CanPlaceWire()
        {
            return wireCount < wireLimit;
        }

        public void RegisterWire()
        {
            wireCount++;
        }

        public void UnregisterWire()
        {
            wireCount = Mathf.Max(0, wireCount - 1);
        }

        public void ResetLevelStats()
        {
            wireCount = 0;
            elapsedTime = 0f;
        }
    }
}