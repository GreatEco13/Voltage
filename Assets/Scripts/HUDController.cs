using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Voltage
{
    public class HudController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelManager levelManager;

        [SerializeField] private TMP_Text wireText;
        [SerializeField] private TMP_Text timerText;

        [SerializeField] private Image wireIcon;
        [SerializeField] private Image timerIcon;

        [Header("Layout")]
        [SerializeField] private RectTransform wireIconRect;

        [SerializeField] private RectTransform wireTextRect;

        [SerializeField] private RectTransform timerIconRect;

        [SerializeField] private RectTransform timerTextRect;

        [Header("Positions")]
        [SerializeField]
        private Vector2 wireIconPosition =
            new Vector2(20f, -20f);

        [SerializeField]
        private Vector2 wireTextPosition =
            new Vector2(80f, -20f);

        [SerializeField]
        private Vector2 timerIconPosition =
            new Vector2(20f, -80f);

        [SerializeField]
        private Vector2 timerTextPosition =
            new Vector2(80f, -80f);

        private void Awake()
        {
            if (levelManager == null)
                levelManager =
                    FindFirstObjectByType<LevelManager>();
        }

        private void Start()
        {
            ApplyLayout();
        }

        private void Update()
        {
            if (levelManager == null)
                return;

            UpdateWireDisplay();
            UpdateTimerDisplay();
        }

        private void UpdateWireDisplay()
        {
            if (wireText == null)
                return;

            wireText.text =
                $"{levelManager.WireCount}/" +
                $"{levelManager.WireLimit}";
        }

        private void UpdateTimerDisplay()
        {
            if (timerText == null)
                return;

            timerText.text =
                levelManager.FormattedTime;
        }

        private void ApplyLayout()
        {
            if (wireIconRect != null)
                wireIconRect.anchoredPosition =
                    wireIconPosition;

            if (wireTextRect != null)
                wireTextRect.anchoredPosition =
                    wireTextPosition;

            if (timerIconRect != null)
                timerIconRect.anchoredPosition =
                    timerIconPosition;

            if (timerTextRect != null)
                timerTextRect.anchoredPosition =
                    timerTextPosition;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            ApplyLayout();
        }
#endif
    }
}