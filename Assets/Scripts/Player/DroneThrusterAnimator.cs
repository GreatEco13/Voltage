using UnityEngine;

namespace Voltage
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class DroneThrusterAnimator : MonoBehaviour
    {
        private enum AnimationState
        {
            Hovering,
            Moving,
            Ascending,
            IntentionalDescent,
            Grounded,
            Stunned
        }

        [Header("Renderer and Position")]
        [SerializeField] private SpriteRenderer thrusterRenderer;
        [Tooltip("World-unit offset from the drone origin; rotates with the drone but is not scaled.")]
        [SerializeField] private Vector2 thrusterOffset = new Vector2(0f, -0.5f);

        [Header("Animation")]
        [Tooltip("Assign the 12 sliced sprites in row-major order: hover, move, ascend.")]
        [SerializeField] private Sprite[] thrusterFrames = new Sprite[12];
        [SerializeField, Min(0f)] private float frameRate = 8f;
        [SerializeField, Min(0f)] private float hoverFrameRateMultiplier = 0.5f;
        [SerializeField, Min(0f)] private float moveFrameRateMultiplier = 1f;
        [SerializeField, Min(0f)] private float ascendFrameRateMultiplier = 1.25f;
        [SerializeField] private bool flipWithDirection = true;

        private PlayerController2D playerController;
        private AnimationState currentState;
        private float stateTime;
        private bool hasState;
        private bool hasValidFrames;

        private void Awake()
        {
            if (thrusterRenderer == null)
                thrusterRenderer = GetComponent<SpriteRenderer>();

            playerController = GetComponentInParent<PlayerController2D>();
            if (playerController == null)
            {
                Debug.LogError(
                    "DroneThrusterAnimator requires a parent PlayerController2D.",
                    this);
                enabled = false;
                return;
            }

            SpriteRenderer droneRenderer = playerController.GetComponent<SpriteRenderer>();
            if (droneRenderer != null && thrusterRenderer != null)
            {
                thrusterRenderer.sortingLayerID = droneRenderer.sortingLayerID;
                thrusterRenderer.sortingOrder = droneRenderer.sortingOrder - 1;
            }

            hasValidFrames = HasAllFrames();
            if (!hasValidFrames)
            {
                Debug.LogWarning(
                    "Assign all 12 sliced thruster sprites to DroneThrusterAnimator.thrusterFrames.",
                    this);
            }

            UpdateThrusterPosition();
            if (thrusterRenderer != null)
                thrusterRenderer.enabled = false;
        }

        private void LateUpdate()
        {
            UpdateThrusterPosition();
            if (thrusterRenderer == null || playerController == null)
                return;

            Vector2 movementInput = playerController.MovementInput;
            AnimationState nextState = DetermineState(movementInput);
            if (nextState == AnimationState.Stunned ||
                nextState == AnimationState.Grounded ||
                nextState == AnimationState.IntentionalDescent ||
                !hasValidFrames)
            {
                hasState = false;
                thrusterRenderer.enabled = false;
                return;
            }

            if (!hasState || nextState != currentState)
            {
                currentState = nextState;
                stateTime = 0f;
                hasState = true;
            }
            else
            {
                stateTime += Time.deltaTime;
            }

            int rowStart = GetRowStart(currentState);
            float playbackRate = frameRate * GetFrameRateMultiplier(currentState);
            int frameIndex = playbackRate > 0f
                ? Mathf.FloorToInt(stateTime * playbackRate) % 4
                : 0;
            Sprite frame = thrusterFrames[rowStart + frameIndex];
            if (frame == null)
            {
                thrusterRenderer.enabled = false;
                return;
            }

            thrusterRenderer.sprite = frame;
            thrusterRenderer.flipX = flipWithDirection && movementInput.x < 0f;
            thrusterRenderer.enabled = true;
        }

        private AnimationState DetermineState(Vector2 movementInput)
        {
            if (playerController.IsStunned)
                return AnimationState.Stunned;

            if (playerController.IsGrounded)
                return AnimationState.Grounded;

            if (playerController.IsIntentionallyDescending)
                return AnimationState.IntentionalDescent;

            if (movementInput.y > 0f && movementInput.y > Mathf.Abs(movementInput.x))
                return AnimationState.Ascending;

            if (movementInput.sqrMagnitude > 0f)
                return AnimationState.Moving;

            return AnimationState.Hovering;
        }

        private static int GetRowStart(AnimationState state)
        {
            switch (state)
            {
                case AnimationState.Moving:
                    return 4;
                case AnimationState.Ascending:
                    return 8;
                default:
                    return 0;
            }
        }

        private float GetFrameRateMultiplier(AnimationState state)
        {
            switch (state)
            {
                case AnimationState.Moving:
                    return moveFrameRateMultiplier;
                case AnimationState.Ascending:
                    return ascendFrameRateMultiplier;
                default:
                    return hoverFrameRateMultiplier;
            }
        }

        private bool HasAllFrames()
        {
            if (thrusterFrames == null || thrusterFrames.Length != 12)
                return false;

            for (int i = 0; i < thrusterFrames.Length; i++)
            {
                if (thrusterFrames[i] == null)
                    return false;
            }

            return true;
        }

        private void UpdateThrusterPosition()
        {
            if (thrusterRenderer == null)
                return;

            Transform droneTransform = playerController != null
                ? playerController.transform
                : transform.parent;
            if (droneTransform == null)
                return;

            Vector3 offset = new Vector3(thrusterOffset.x, thrusterOffset.y, 0f);
            thrusterRenderer.transform.position =
                droneTransform.position + droneTransform.rotation * offset;
        }

        private void OnDrawGizmos()
        {
            Transform droneTransform = playerController != null
                ? playerController.transform
                : transform.parent;
            if (droneTransform == null)
                return;

            Vector3 offset = new Vector3(thrusterOffset.x, thrusterOffset.y, 0f);
            Vector3 thrusterPosition =
                droneTransform.position + droneTransform.rotation * offset;
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 1f);
            Gizmos.DrawLine(droneTransform.position, thrusterPosition);
            Gizmos.DrawWireSphere(thrusterPosition, 0.08f);
        }
    }
}
