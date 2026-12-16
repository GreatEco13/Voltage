using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Voltage
{
    public class ReturnToMenu : MonoBehaviour
    {
        [Header("Menu")]
        [SerializeField]
        private string menuSceneName = "LevelSelect";

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                GoToMenu();
            }
        }

        public void GoToMenu()
        {
            if (!Application.CanStreamedLevelBeLoaded(menuSceneName))
            {
                Debug.LogError(
                    $"Menu scene '{menuSceneName}' is not included in the build.",
                    this);

                return;
            }

            Time.timeScale = 1f;

            SceneManager.LoadScene(menuSceneName);
        }
    }
}
