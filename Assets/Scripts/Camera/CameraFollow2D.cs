using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float followSmoothTime = 0.15f;
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 0f, -10f);
        [SerializeField] private BoxCollider2D cameraBounds;

        private Camera followCamera;
        private Vector3 smoothVelocity;

        private void Awake()
        {
            followCamera = GetComponent<Camera>();

            if (target == null)
            {
                PlayerController2D player = FindFirstObjectByType<PlayerController2D>();
                if (player != null)
                    target = player.transform;
            }

            if (target == null)
            {
                Debug.LogError("CameraFollow2D requires a target Transform.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 destination = target.position + cameraOffset;
            Vector3 smoothedPosition = Vector3.SmoothDamp(
                transform.position,
                destination,
                ref smoothVelocity,
                Mathf.Max(0.0001f, followSmoothTime));
            transform.position = ClampToBounds(smoothedPosition);
        }

        private Vector3 ClampToBounds(Vector3 position)
        {
            if (cameraBounds == null || !cameraBounds.enabled || !followCamera.orthographic)
                return position;

            Bounds bounds = cameraBounds.bounds;
            float halfHeight = followCamera.orthographicSize;
            float halfWidth = halfHeight * followCamera.aspect;
            position.x = ClampAxis(position.x, bounds.min.x + halfWidth, bounds.max.x - halfWidth, bounds.center.x);
            position.y = ClampAxis(position.y, bounds.min.y + halfHeight, bounds.max.y - halfHeight, bounds.center.y);
            return position;
        }

        private static float ClampAxis(float value, float minimum, float maximum, float center)
        {
            if (minimum > maximum)
                return center;

            return Mathf.Clamp(value, minimum, maximum);
        }
    }
}
