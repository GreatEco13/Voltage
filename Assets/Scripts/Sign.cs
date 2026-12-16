using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class Sign : MonoBehaviour
    {
        [TextArea(3, 6)]
        [SerializeField] private string message;

        public string Message => message;
    }
}