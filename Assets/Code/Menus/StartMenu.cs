// StartMenu.cs
using Core.Menu;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Menus
{
    public class StartMenu : MonoBehaviour
    {
        public GameObject startMenuUI;
        public static bool gameStarted = false;

        private void Start()
        {
            if (gameStarted)
            {
                // Already restarted / came from retry: hide start menu and run
                if (startMenuUI != null) startMenuUI.SetActive(false);
                Time.timeScale = 1f;
                return;
            }

            // Fresh launch: pause
            Time.timeScale = 0f;
            if (startMenuUI != null) startMenuUI.SetActive(true);
            gameStarted = false;
        }

        /// <summary>
        /// Called by your “START” button on the initial menu.
        /// Hides the start UI and jumps into the tutorial panel.
        /// </summary>
        public void StartGame()
        {
            Debug.Log("StartMenu → START clicked: show tutorial");
            if (startMenuUI != null) startMenuUI.SetActive(false);

            // Un‐pause time so tutorial animations (if any) can run:
            Time.timeScale = 1f;

            // Show the tutorial screen
            if (MenuController.instance != null)
                MenuController.instance.ShowTutorialMenu();

            gameStarted = true;
        }

        public void QuitGame()
        {
            Debug.Log("QuitGame() called – quitting application.");
            Application.Quit();

            #if UNITY_EDITOR
            // stop play‑mode in the editor
            EditorApplication.isPlaying = false;
            #endif
        }
    }
}
