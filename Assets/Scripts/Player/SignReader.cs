using UnityEngine;

namespace Voltage
{
    public class SignReader : MonoBehaviour
    {
        [SerializeField] private SignHud signHud;

        private Sign currentSign;

        private void OnTriggerEnter2D(Collider2D other)
        {
            Sign sign = other.GetComponent<Sign>();

            if (sign == null)
                return;

            currentSign = sign;

            if (signHud != null)
                signHud.Show(sign.Message);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            Sign sign = other.GetComponent<Sign>();

            if (sign == null)
                return;

            if (sign != currentSign)
                return;

            currentSign = null;

            if (signHud != null)
                signHud.Hide();
        }
    }
}