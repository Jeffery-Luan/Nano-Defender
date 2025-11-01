using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject pauseMenu; // 在 Inspector 拖入你的暂停菜单 Canvas
    public GameObject victoryPanel;
    public CanvasGroup fadeOverlay;

    [Header("Pause Settings")]
    public KeyCode pauseKey = KeyCode.Escape;   // 默认 ESC
    public KeyCode testPauseKey = KeyCode.Equals; // 测试用的 "="

    [Header("Teleport targets")]
    [SerializeField] Transform tutorialSpawn;   // 拖一个空物体：TutorialSpawn
    [SerializeField] Transform gameSpawn;       // 需要返回大地图时用
    [SerializeField] GameObject player;         // 玩家对象/预制体实例

    [Header("Player Control Script")]
    public MonoBehaviour playerController; // 拖你的玩家控制脚本 (如 FPSController)

    private bool isPaused = false;

    void Start()
    {
        startPanel.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);

        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        Debug.Log("StartGame clicked");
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
        Debug.Log("StartTutorial clicked");

        // 1) 关掉所有会挡鼠标/点击的面板
        if (startPanel) startPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        isPaused = false;            // 确保内部状态同步

        // 2) 允许玩家控制
        if (playerController != null) playerController.enabled = true;

        // 3) 传送（先归零再到目标）
        Time.timeScale = 1f;

        var t  = player.transform;
        var cc = player.GetComponent<CharacterController>();
        var rb = player.GetComponent<Rigidbody>();

        if (cc) cc.enabled = false;
        if (rb) rb.isKinematic = true;

        t.position = Vector3.zero;
        t.rotation = Quaternion.identity;

        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        t.SetPositionAndRotation(tutorialSpawn.position, tutorialSpawn.rotation);

        if (rb) rb.isKinematic = false;
        if (cc) cc.enabled = true;

        // 4) 锁定鼠标/恢复游玩
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    // 放在 UIManager 类内部，和 StartTutorial 同级位置

    // 通用：先清零再传送到 target
    void TeleportZeroThenTo(Transform target)
    {
        if (!player || !target) return;

        // 统一拿玩家根
        var t = player.transform;
        while (t.parent != null) t = t.parent;

        var cc = t.GetComponent<CharacterController>();
        var rb = t.GetComponent<Rigidbody>();

        if (cc) cc.enabled = false;
        if (rb) rb.isKinematic = true;

        // —— 先“清零” —— //
        t.position = Vector3.zero;
        t.rotation = Quaternion.identity;
    #if ENABLE_INPUT_SYSTEM || true
        if (rb)
        {
            rb.linearVelocity  = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    #endif

        // —— 再传送到目标 —— //
        t.SetPositionAndRotation(target.position, target.rotation);

        if (rb) rb.isKinematic = false;
        if (cc) cc.enabled = true;
    }

    // 教程结束：回到主地图出生点（同场景）
    public void ReturnFromTutorial()
    {
        // 关掉一切 UI 遮挡 & 解除暂停
        if (startPanel)   startPanel.SetActive(false);
        if (pausePanel)   pausePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;

        // 允许玩家控制
        if (playerController) playerController.enabled = true;

        // 先清零再传送到主地图出生点
        TeleportZeroThenTo(gameSpawn);

        // 锁鼠标恢复游玩
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }


    public void PauseGame()
    {
        Debug.Log("PauseGame clicked");
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        Debug.Log("ResumeGame clicked");
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame clicked");
        Time.timeScale = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame clicked");
        Application.Quit();
    }

    public void GameOver()
    {
        Debug.Log("GameOver triggered");
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        if (playerController != null)
            playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ClosePauseMenu()
    {
        if (pauseMenu)
            pauseMenu.SetActive(false);
    }

    public void Victory()
    {
        if (victoryPanel) victoryPanel.SetActive(true);
        Time.timeScale = 0f;
        if (playerController) playerController.enabled = false;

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
