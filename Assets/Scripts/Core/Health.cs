using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Basic")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;

    [Header("Type")]
    public bool isPlayer = false;                // 玩家打勾

    [Header("Player Only - will be disabled on death")]
    public MonoBehaviour[] disableOnDeath;       // 例如 FirstPersonController, GunRayCast
    public GameObject[] hideOnDeath;             // 例如 WeaponHolder/枪模型

    [Header("Hit Feedback (Player Only)")]
    public Image damageVignette;                 // 全屏红色 Image（UI），Raycast Target 关闭
    [Range(0f, 1f)] public float vignetteMaxAlpha = 0.45f;
    public float vignetteFadeOutSpeed = 2.0f;    // 渐隐速度（每秒减小的alpha量）
    [Range(0f, 1f)] public float vignetteOnHitAlpha = 0.45f; // 受击瞬间叠加到的alpha

    public AudioSource audioSource;              // 挂在玩家身上的 AudioSource
    public AudioClip[] hurtClips;                // 受击音效（咳嗽/喘息等）
    [Range(0f, 1f)] public float hurtVolume = 1f;
    public float hurtSfxCooldown = 0.35f;        // 受击音效冷却，避免短时间连打太吵

    UIManager ui;
    float _vignetteAlpha = 0f;
    float _lastHurtSfxTime = -999f;

    void Awake()
    {
        currentHealth = maxHealth;
        if (healthSlider)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        ui = FindObjectOfType<UIManager>();

        // 初始化红屏透明度为0
        if (damageVignette)
        {
            var c = damageVignette.color;
            c.a = 0f;
            damageVignette.color = c;
        }
    }

    void Update()
    {
        // 只有玩家才做红屏渐隐
        if (isPlayer && damageVignette && _vignetteAlpha > 0f)
        {
            _vignetteAlpha = Mathf.Max(0f, _vignetteAlpha - vignetteFadeOutSpeed * Time.deltaTime);
            ApplyVignetteAlpha();
        }
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;          // 已死亡就不再处理

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (healthSlider) healthSlider.value = currentHealth;

        if (isPlayer)
        {
            OnPlayerHitFeedback();
        }

        if (currentHealth == 0)
            Die();
    }

    void OnPlayerHitFeedback()
    {
        // 1) 红屏闪烁（叠加到指定透明度）
        if (damageVignette)
        {
            _vignetteAlpha = Mathf.Clamp01(Mathf.Max(_vignetteAlpha, vignetteOnHitAlpha));
            _vignetteAlpha = Mathf.Min(_vignetteAlpha, vignetteMaxAlpha);
            ApplyVignetteAlpha();
        }

        // 2) 受击音效（带冷却）
        if (audioSource && hurtClips != null && hurtClips.Length > 0)
        {
            if (Time.time - _lastHurtSfxTime >= hurtSfxCooldown)
            {
                var clip = hurtClips[Random.Range(0, hurtClips.Length)];
                if (clip) audioSource.PlayOneShot(clip, hurtVolume);
                _lastHurtSfxTime = Time.time;
            }
        }
    }

    void ApplyVignetteAlpha()
    {
        var c = damageVignette.color;
        c.a = _vignetteAlpha;
        damageVignette.color = c;
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider) healthSlider.value = currentHealth;
    }


    void Die()
    {
        if (isPlayer)
        {
            // 1) 禁用控制与武器脚本，不要销毁玩家与相机
            foreach (var mb in disableOnDeath) if (mb) mb.enabled = false;
            foreach (var go in hideOnDeath) if (go) go.SetActive(false);

            // 2) 打开 GameOver 菜单 + 鼠标可见
            if (ui) ui.GameOver();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // 3) 玩家死亡时保持一个较强的红屏（可选）
            if (damageVignette)
            {
                _vignetteAlpha = vignetteMaxAlpha;
                ApplyVignetteAlpha();
            }
        }
        else
        {
            // 敌人正常销毁（它自己的脚本/血条随对象一起销毁，不再被访问）
            Destroy(gameObject);
        }
    }
}
