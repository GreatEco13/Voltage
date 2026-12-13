using UnityEngine;

namespace Voltage
{
    public class BackgroundParallax2D : MonoBehaviour
    {
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private Vector2 parallaxFactor = new Vector2(0.25f, 0.15f);
        [SerializeField] private bool snapToPixelGrid = true;
        [SerializeField, Min(1f)] private float pixelsPerUnit = 32f;

        private Vector3 initialPosition;
        private Vector3 initialCameraPosition;

        private void Awake()
        {
            if (cameraTarget == null && Camera.main != null)
                cameraTarget = Camera.main.transform;

            if (cameraTarget == null)
            {
                Debug.LogError("BackgroundParallax2D requires a camera target.", this);
                enabled = false;
                return;
            }

            initialPosition = transform.position;
            initialCameraPosition = cameraTarget.position;
        }

        private void LateUpdate()
        {
            Vector3 cameraDelta = cameraTarget.position - initialCameraPosition;
            Vector3 position = initialPosition + new Vector3(
                cameraDelta.x * parallaxFactor.x,
                cameraDelta.y * parallaxFactor.y,
                0f);

            if (snapToPixelGrid)
            {
                float unitsPerPixel = 1f / pixelsPerUnit;
                position.x = Mathf.Round(position.x / unitsPerPixel) * unitsPerPixel;
                position.y = Mathf.Round(position.y / unitsPerPixel) * unitsPerPixel;
            }

            transform.position = position;
        }

        private void OnValidate()
        {
            parallaxFactor.x = Mathf.Clamp01(parallaxFactor.x);
            parallaxFactor.y = Mathf.Clamp01(parallaxFactor.y);
            pixelsPerUnit = Mathf.Max(1f, pixelsPerUnit);
        }
    }
}