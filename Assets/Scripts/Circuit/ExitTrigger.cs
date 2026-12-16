using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Voltage
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class ExitTrigger : MonoBehaviour
    {
        [SerializeField] private CircuitNode requiredNode;

        [SerializeField, TextArea(2, 5)]
        private string levelCompleteMessage =
            "Win message";

        [SerializeField]
        private UnityEvent onLevelCompleted =
            new UnityEvent();

        private bool hasCompleted;
        private float previousTimeScale = 1f;

        private PlayerController2D completedPlayer;
        private WirePlacementController wirePlacementController;

        private bool playerControllerWasEnabled;
        private bool wirePlacementControllerWasEnabled;

        private GameObject completionCanvas;

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(
            Collider2D other)
        {
            if (hasCompleted)
                return;

            PlayerController2D player =
                other.GetComponentInParent<PlayerController2D>();

            if (player == null)
                return;

            if (requiredNode != null &&
                !requiredNode.IsPowered)
            {
                return;
            }

            CompleteLevel(player);
        }

        private void CompleteLevel(
            PlayerController2D player)
        {
            hasCompleted = true;

            FreezeGameplay(player);

            ShowCompletionUI();

            onLevelCompleted?.Invoke();
        }

        private void FreezeGameplay(
            PlayerController2D player)
        {
            previousTimeScale =
                Time.timeScale;

            Time.timeScale = 0f;

            completedPlayer = player;

            playerControllerWasEnabled =
                player.enabled;

            player.enabled = false;

            wirePlacementController =
                player.GetComponent<WirePlacementController>();

            if (wirePlacementController != null)
            {
                wirePlacementControllerWasEnabled =
                    wirePlacementController.enabled;

                wirePlacementController.enabled = false;
            }
        }

        private void ShowCompletionUI()
        {
            completionCanvas =
                new GameObject(
                    "Level Complete Canvas",
                    typeof(Canvas),
                    typeof(CanvasScaler));

            Canvas canvas =
                completionCanvas.GetComponent<Canvas>();

            canvas.renderMode =
                RenderMode.ScreenSpaceOverlay;

            canvas.sortingOrder = 100;

            CanvasScaler scaler =
                completionCanvas.GetComponent<CanvasScaler>();

            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;

            scaler.referenceResolution =
                new Vector2(1280f, 720f);

            scaler.matchWidthOrHeight =
                0.5f;

            RectTransform root =
                completionCanvas.GetComponent<RectTransform>();

            CreatePanel(root);

            CreateLabel(
                root,
                "Level Complete Title",
                "LEVEL COMPLETE",
                new Vector2(0f, 120f),
                new Vector2(700f, 90f),
                48,
                new Color(
                    0.3f,
                    0.95f,
                    1f,
                    1f),
                FontStyle.Bold);

            string completionTime =
                "Time: Unknown";

            if (LevelManager.Instance != null)
            {
                completionTime =
                    $"Time: {LevelManager.Instance.FormattedTime}";
            }

            CreateLabel(
                root,
                "Completion Time",
                completionTime,
                new Vector2(0f, 45f),
                new Vector2(640f, 60f),
                28,
                Color.white,
                FontStyle.Bold);

            string message =
                levelCompleteMessage;

            if (string.IsNullOrWhiteSpace(message))
            {
                Debug.LogWarning(
                    "ExitTrigger has no physics takeaway message configured.",
                    this);

                message =
                    "Physics takeaway not configured.";
            }

            CreateLabel(
                root,
                "Physics Takeaway",
                message,
                new Vector2(0f, -70f),
                new Vector2(640f, 180f),
                26,
                Color.white,
                FontStyle.Normal);
        }

        private static void CreatePanel(
            RectTransform parent)
        {
            GameObject panelObject =
                new GameObject(
                    "Completion Panel",
                    typeof(RectTransform),
                    typeof(Image));

            RectTransform panelTransform =
                panelObject.GetComponent<RectTransform>();

            panelTransform.SetParent(
                parent,
                false);

            panelTransform.anchorMin =
                new Vector2(0.5f, 0.5f);

            panelTransform.anchorMax =
                new Vector2(0.5f, 0.5f);

            panelTransform.anchoredPosition =
                Vector2.zero;

            panelTransform.sizeDelta =
                new Vector2(
                    760f,
                    380f);

            panelObject
                .GetComponent<Image>()
                .color =
                new Color(
                    0.035f,
                    0.07f,
                    0.12f,
                    0.96f);
        }

        private static void CreateLabel(
            RectTransform parent,
            string objectName,
            string label,
            Vector2 position,
            Vector2 size,
            int fontSize,
            Color color,
            FontStyle fontStyle)
        {
            GameObject labelObject =
                new GameObject(
                    objectName,
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Text));

            RectTransform labelTransform =
                labelObject.GetComponent<RectTransform>();

            labelTransform.SetParent(
                parent,
                false);

            labelTransform.anchorMin =
                new Vector2(0.5f, 0.5f);

            labelTransform.anchorMax =
                new Vector2(0.5f, 0.5f);

            labelTransform.anchoredPosition =
                position;

            labelTransform.sizeDelta =
                size;

            Text text =
                labelObject.GetComponent<Text>();

            text.text = label;

            text.font =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf");

            text.fontSize =
                fontSize;

            text.fontStyle =
                fontStyle;

            text.color =
                color;

            text.alignment =
                TextAnchor.MiddleCenter;

            text.horizontalOverflow =
                HorizontalWrapMode.Wrap;

            text.verticalOverflow =
                VerticalWrapMode.Overflow;
        }

        private void OnDestroy()
        {
            if (!hasCompleted)
                return;

            Time.timeScale =
                previousTimeScale;

            if (completedPlayer != null)
            {
                completedPlayer.enabled =
                    playerControllerWasEnabled;
            }

            if (wirePlacementController != null)
            {
                wirePlacementController.enabled =
                    wirePlacementControllerWasEnabled;
            }

            if (completionCanvas != null)
            {
                Destroy(completionCanvas);
            }
        }
    }
}