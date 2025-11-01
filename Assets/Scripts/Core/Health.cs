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

    [Header("Audio Settings (Both Player & Enemy)")]
    public AudioSource audioSource;              // ✅ 玩家或敌人通用的音源
    public AudioClip[] hurtClips;                // ✅ 可播放多个音效
    [Range(0f, 1f)] public float hurtVolume = 1f;
    public float hurtSfxCooldown = 0.35f;
    public AudioClip deathClip;                  // ✅ 死亡音效（可选）

    UIManager ui;
    float _vignetteAlpha = 0f;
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
    }

    void Update()
    {
        if (isPlayer && damageVignette && _vignetteAlpha > 0f)
        {
            _vignetteAlpha = Mathf.Max(0f, _vignetteAlpha - vignetteFadeOutSpeed * Time.deltaTime);
            ApplyVignetteAlpha();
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

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider) healthSlider.value = currentHealth;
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
