using Code.Menus;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core.Menu
{
    public class MenuController : MonoBehaviour
    {
        public static MenuController instance;

        [Header("UI Panels")]
        public GameObject startMenu;
        public GameObject mainMenu;     // 主菜单面板（含 Play/Options/Quit 按钮）
        public GameObject optionsMenu;  // 选项菜单面板（含返回按钮）
        public GameObject missionsMenu;
        public GameObject tutorialMenu;

        [Header("场景设置")]
        public string gameplaySceneName = "main"; // 游戏场景名称

        private bool isPaused = false;  // 是否处于暂停状态

        void Awake()
        {
            if (instance == null)
                instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }

            // 游戏开始时默认关闭所有菜单
            HideAllMenus();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                if (isPaused)
                    ResumeGame();
                else
                    ShowMainMenu();
            }
        }

        // =================== 菜单控制 ===================

        public void ShowMainMenu()
        {
            Debug.Log("显示主菜单");

            if (mainMenu != null)
            {
                mainMenu.SetActive(true);
            }

            SwitchToMenu(mainMenu);
            PauseGame();
        }

        public void ShowOptionsMenu()
        {
            SwitchToMenu(optionsMenu);
        }

        public void ShowTutorialMenu()
        {
            SwitchToMenu(tutorialMenu);
            PauseGame();
        }

        public void ShowMissionsMenu()
        {
            SwitchToMenu(missionsMenu);

            var display = missionsMenu.GetComponent<MissionMenuDisplay>();
            if (display != null)
                display.UpdateMissionDisplay();

            PauseGame();
        }

        public void ResumeGame()
        {
            HideAllMenus();
            UnpauseGame();
        }

        private void SwitchToMenu(GameObject targetMenu)
        {
            HideAllMenus();
            if (targetMenu != null)
                targetMenu.SetActive(true);
        }

        private void HideAllMenus()
        {
            // optionally hide startMenu as well if you’re keeping it around
            if (startMenu    != null) startMenu.SetActive(false);
            if (mainMenu     != null) mainMenu.SetActive(false);
            if (optionsMenu  != null) optionsMenu.SetActive(false);
            if (missionsMenu != null) missionsMenu.SetActive(false);
            if (tutorialMenu != null) tutorialMenu.SetActive(false);
            isPaused = false;
        }

        // =================== 游戏控制 ===================

        private void PauseGame()
        {
            Time.timeScale = 0f;
            isPaused = true;
        }

        private void UnpauseGame()
        {
            Time.timeScale = 1f;
            isPaused = false;
        }

        // 新函数：直接跳过开始场景，加载主游戏场景
        public void DirectlyStartGame()
        {
            // 确保游戏时间正常
            Time.timeScale = 1f;
            isPaused = false;
            
            // 加载游戏场景
            // 通过Build Settings中设置好的场景名称加载
            if (string.IsNullOrEmpty(gameplaySceneName))
            {
                Debug.LogError("游戏场景名称未设置！请在Inspector中设置gameplaySceneName");
                return;
            }
            
            Debug.Log($"直接加载游戏场景：{gameplaySceneName}");
            
            try
            {
                SceneManager.LoadScene(gameplaySceneName);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"加载游戏场景失败：{e.Message}");
                Debug.LogError("请确保场景已添加到Build Settings中，并且名称正确");
            }
        }
        
        // 修改的RestartLevel函数：使用DirectlyStartGame
        public void RestartLevel()
        {
            // 关闭所有菜单并恢复游戏时间
            HideAllMenus();
            UnpauseGame();
    
            // 设置静态标志，告知StartMenu不要重置游戏状态
            StartMenu.gameStarted = true;
    
            // 获取当前场景名称
            string currentSceneName = SceneManager.GetActiveScene().name;
    
            Debug.Log($"重新加载当前游戏场景并保持游戏状态: {currentSceneName}");
    
            try
            {
                // 加载当前场景
                SceneManager.LoadScene(currentSceneName);
        
                // 确保游戏时间正常运行(场景加载后)
                Time.timeScale = 1f;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"重新加载场景失败: {e.Message}");
            }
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
        
        public void SwitchToStartMenu()
        {
            // 1) Kill any pause
            Time.timeScale = 1f;
            isPaused = false;

            // 2) Clear the “we started already” flag so StartMenu shows itself on Awake
            StartMenu.gameStarted = false;

            // 3) Reload this very scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}