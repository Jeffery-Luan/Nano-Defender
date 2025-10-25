using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[DisallowMultipleComponent]
public class BossVictoryOnHPZero : MonoBehaviour
{
    [Header("Link the Boss HP Slider")]
    public Slider hpSlider;

    [Header("BGM indexes (match BGMManager.playlist)")]
    [Tooltip("0=start, 1=shoot, 2=boss, 3=success")]
    public int successIndex = 3;

    [Header("Audio")]
    public float successFadeSeconds = 1.2f;
    [Tooltip("播放完一遍 success 是否自动淡出停止；不需要就关掉")]
    public bool stopAfterOneLoop = false;
    public float extraHoldSeconds = 0f; // 播完后再保留几秒

    [Header("After victory (optional)")]
    public bool releaseZonesAfter = false;   // 播完后交还区域逻辑
    // 需要切场景/开胜利面板的可以在这里再加参数/事件

    private bool triggered = false;

    void Reset()
    {
        hpSlider = GetComponent<Slider>(); // 放在同一物体上时自动抓
    }

    void OnEnable()
    {
        if (hpSlider == null) hpSlider = GetComponent<Slider>();
        if (hpSlider != null)
        {
            hpSlider.onValueChanged.AddListener(OnHPChanged);
            // 防止初始就为 0 却没触发
            OnHPChanged(hpSlider.value);
        }
    }

    void OnDisable()
    {
        if (hpSlider != null)
            hpSlider.onValueChanged.RemoveListener(OnHPChanged);
    }

    private void OnHPChanged(float v)
    {
        if (triggered) return;
        if (v <= 0.0001f)
        {
            TriggerVictory();
        }
    }

    private void TriggerVictory()
    {
        if (triggered) return;
        triggered = true;
        
        // 强制切到 success 曲目（会覆盖区域逻辑）
        MusicZoneDirector.Instance?.ForcePlayIndex(successIndex, successFadeSeconds);

        // 后续处理（是否只播一遍、是否恢复区域逻辑等）
        StartCoroutine(AfterVictoryFlow());
    }

    private IEnumerator AfterVictoryFlow()
    {
        // 取 success 时长
        float wait = 5f;
        var clip = (BGMManager.Instance != null && 
                    successIndex >= 0 && successIndex < BGMManager.Instance.playlist.Count)
                   ? BGMManager.Instance.playlist[successIndex]
                   : null;
        if (clip != null) wait = Mathf.Max(clip.length, 3f);
        wait += Mathf.Max(0f, extraHoldSeconds);

        // 用未缩放时间，避免你在胜利面板里把 timeScale 设为 0
        float t = 0f;
        while (t < wait) { t += Time.unscaledDeltaTime; yield return null; }

        if (stopAfterOneLoop)
        {
            BGMManager.Instance?.StopMusic(1.0f); // 淡出停止
        }

        if (releaseZonesAfter)
        {
            MusicZoneDirector.Instance?.ReleaseForce(); // 交还区域控制（继续开放世界）
        }

        // 这里可以触发你的胜利 UI / 切换场景等
        // e.g. VictoryPanel.SetActive(true);
        // e.g. SceneManager.LoadScene("NextScene");
    }
}
