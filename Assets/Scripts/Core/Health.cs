// Core\Health.cs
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
    public Image damageVignette;                 // 全屏红色 Image（UI）
    [Range(0f, 1f)] public float vignetteMaxAlpha = 0.45f;
    public float vignetteFadeOutSpeed = 2.0f;
    [Range(0f, 1f)] public float vignetteOnHitAlpha = 0.45f;

    // Heal Feedback (Player Only)
    [Header("Heal Feedback (Player Only)")]
    public Image healVignette;                         // 全屏绿色 Image（UI）
    [Range(0f, 1f)] public float healVignetteMaxAlpha = 0.45f;
    public float healVignetteFadeOutSpeed = 2.0f;
    [Range(0f, 1f)] public float healVignetteOnHealAlpha = 0.35f;

    // （可选）回血音效
    public AudioClip healClip;
    [Range(0f,1f)] public float healVolume = 1f;


    [Header("Audio Settings (Both Player & Enemy)")]
    public AudioSource audioSource;              // ✅ 玩家或敌人通用的音源
    public AudioClip[] hurtClips;                // ✅ 可播放多个音效
    [Range(0f, 1f)] public float hurtVolume = 1f;
    public float hurtSfxCooldown = 0.35f;
    public AudioClip deathClip;                  // ✅ 死亡音效（可选）

    UIManager ui;
    float _vignetteAlpha = 0f;
    float _healVignetteAlpha = 0f;
    float _lastHurtSfxTime = -999f;
    
    public System.Action OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        if (healthSlider)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        ui = FindObjectOfType<UIManager>();

        if (damageVignette)
        {
            var c = damageVignette.color;
            c.a = 0f;
            damageVignette.color = c;
        }

        if (healVignette)
        {
            var c2 = healVignette.color;
            c2.a = 0f;
            healVignette.color = c2;
        }

    }

    void Update()
    {
        if (isPlayer && damageVignette && _vignetteAlpha > 0f)
        {
            _vignetteAlpha = Mathf.Max(0f, _vignetteAlpha - vignetteFadeOutSpeed * Time.deltaTime);
            ApplyVignetteAlpha();
        }

        if (isPlayer && healVignette && _healVignetteAlpha > 0f)
        {
            _healVignetteAlpha = Mathf.Max(0f, _healVignetteAlpha - healVignetteFadeOutSpeed * Time.deltaTime);
            ApplyHealVignetteAlpha();
        }

    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (healthSlider) healthSlider.value = currentHealth;

        // ✅ 播放受伤音效（玩家 + 敌人）
        PlayHurtSound();

        // 玩家特效
        if (isPlayer)
            OnPlayerHitFeedback();

        if (currentHealth == 0)
            Die();
    }

    void PlayHurtSound()
    {
        if (!audioSource || hurtClips == null || hurtClips.Length == 0)
            return;

        if (Time.time - _lastHurtSfxTime >= hurtSfxCooldown)
        {
            var clip = hurtClips[Random.Range(0, hurtClips.Length)];
            if (clip) audioSource.PlayOneShot(clip, hurtVolume);
            _lastHurtSfxTime = Time.time;
        }
    }

    void OnPlayerHitFeedback()
    {
        if (damageVignette)
        {
            _vignetteAlpha = Mathf.Clamp01(Mathf.Max(_vignetteAlpha, vignetteOnHitAlpha));
            _vignetteAlpha = Mathf.Min(_vignetteAlpha, vignetteMaxAlpha);
            ApplyVignetteAlpha();
        }
    }

    void ApplyVignetteAlpha()
    {
        var c = damageVignette.color;
        c.a = _vignetteAlpha;
        damageVignette.color = c;
    }

    void ApplyHealVignetteAlpha()
    {
        var c = healVignette.color;
        c.a = _healVignetteAlpha;
        healVignette.color = c;
    }

/*
    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider) healthSlider.value = currentHealth;
    }
*/
    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;

        int before = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider) healthSlider.value = currentHealth;

        // 只有玩家并且确实回血才播放UI/音效
        if (isPlayer && currentHealth > before)
        {
            if (healVignette)
            {
                // 叠加到指定阈值，并限制最大值
                _healVignetteAlpha = Mathf.Clamp01(Mathf.Max(_healVignetteAlpha, healVignetteOnHealAlpha));
                _healVignetteAlpha = Mathf.Min(_healVignetteAlpha, healVignetteMaxAlpha);
                ApplyHealVignetteAlpha();
            }

            if (audioSource && healClip) audioSource.PlayOneShot(healClip, healVolume);
        }
    }


    void Die()
    {
        // ✅ 死亡音效（玩家或敌人）
        if (audioSource && deathClip)
            audioSource.PlayOneShot(deathClip);
        
        
        OnDeath?.Invoke();  // 先触发所有监听者（比如Boss）
        Destroy(gameObject); // 再销毁

        if (isPlayer)
        {
            foreach (var mb in disableOnDeath) if (mb) mb.enabled = false;
            foreach (var go in hideOnDeath) if (go) go.SetActive(false);

            if (ui) ui.GameOver();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (damageVignette)
            {
                _vignetteAlpha = vignetteMaxAlpha;
                ApplyVignetteAlpha();
            }
        }
        else
        {
            Destroy(gameObject, deathClip ? deathClip.length : 0f);
        }
    }
}
