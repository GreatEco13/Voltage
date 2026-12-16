using UnityEngine;
using UnityEngine.SceneManagement;

namespace Voltage
{
    public class LevelSelect : MonoBehaviour
    {
        [Header("Level Selection")]
        [SerializeField] private string level1 = "Level 1";
        [SerializeField] private string level2 = "Level 2";
        [SerializeField] private string level3 = "Level 3";
        [SerializeField] private string level4 = "Level 4";
        [SerializeField] private string level5 = "Level 5";

        public void LoadLevel1()
        {
            LoadLevel(level1);
        }

        public void LoadLevel2()
        {
            LoadLevel(level2);
        }

        public void LoadLevel3()
        {
            LoadLevel(level3);
        }

        public void LoadLevel4()
        {
            LoadLevel(level4);
        }

        public void LoadLevel5()
        {
            LoadLevel(level5);
        }

        private void LoadLevel(string levelName)
        {
            if (!Application.CanStreamedLevelBeLoaded(levelName))
            {
                Debug.LogWarning(
                    $"Level '{levelName}' is not included in the build."
                );

                return;
            }

            Time.timeScale = 1f;

            SceneManager.LoadScene(levelName);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}