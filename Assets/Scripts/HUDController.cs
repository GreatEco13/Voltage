using TMPro;
using UnityEngine;

namespace Voltage
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;

        [SerializeField] private TMP_Text wireText;
        [SerializeField] private TMP_Text timerText;

        private void Awake()
        {
            if (levelManager == null)
                levelManager = LevelManager.Instance;
        }

        private void Update()
        {
            if (levelManager == null)
            {
                levelManager = LevelManager.Instance;

                if (levelManager == null)
                    return;
            }

            if (wireText != null)
            {
                wireText.text =
                    $"{levelManager.WireCount}/" +
                    $"{levelManager.WireLimit}";
            }

            if (timerText != null)
            {
                timerText.text =
                    levelManager.FormattedTime;
            }
        }
    }
}