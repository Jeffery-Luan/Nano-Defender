using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;

    [Header("Pause Settings")]
    public KeyCode pauseKey = KeyCode.Escape;   // 默认 ESC
    public KeyCode testPauseKey = KeyCode.Equals; // 测试用的 "="

    [Header("Player Control Script")]
    public MonoBehaviour playerController; // 拖你的玩家控制脚本 (如 FPSController)

    private bool isPaused = false;

    void Start()
    {
        startPanel.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;

        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // ✅ 新增函数：进入教程关卡
    public void StartTutorial()
    {
        Time.timeScale = 1f;

        // 如果玩家控制脚本存在，禁用防止残留输入
        if (playerController != null)
            playerController.enabled = false;

        // 加载教程场景
        SceneManager.LoadScene("Tutorial");   // 教程场景名与 Build Settings 一致

        // 解锁鼠标，方便教程场景控制 UI
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if ((Input.GetKeyDown(pauseKey) || Input.GetKeyDown(testPauseKey))
            && !startPanel.activeSelf && !gameOverPanel.activeSelf)
        {
            if (!isPaused) PauseGame();
            else ResumeGame();
        }
    }
}
