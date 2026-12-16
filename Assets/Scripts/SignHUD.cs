using TMPro;
using UnityEngine;

namespace Voltage
{
    public class SignHud : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text messageText;

        private void Start()
        {
            Hide();
        }

        public void Show(string message)
        {
            panel.SetActive(true);
            messageText.text = message;
        }

        public void Hide()
        {
            panel.SetActive(false);
        }
    }
}