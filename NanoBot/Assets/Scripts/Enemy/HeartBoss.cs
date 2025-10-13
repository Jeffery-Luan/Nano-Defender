using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public class HeartBoss : MonoBehaviour
{
    [Header("Boss Behavior")]
    public float detectionRange = 10f;       // 侦测玩家距离
    public float chargeSpeed = 10f;          // 冲撞速度
    public float chargeCooldown = 3f;        // 冲撞冷却时间
    public float knockbackForce = 5f;        // 击退玩家力度
    public float damageToPlayer = 30f;       // 撞到玩家造成伤害

    [Header("UI Follow")]
    public Slider healthBar;                 // 拖入 Boss 的 Slider
    public Vector3 uiOffset = new Vector3(0, 3f, 0);

    private Rigidbody rb;
    private Transform player;
    private Health health;                   // 引用通用 Health.cs
    private bool canCharge = true;
    private Camera mainCam;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        mainCam = Camera.main;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // 初始化 Boss 血量条
        if (healthBar != null)
        {
            healthBar.maxValue = health.maxHealth;
            healthBar.value = health.currentHealth;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 检测范围内进行冲撞
        if (distance <= detectionRange && canCharge)
        {
            StartCoroutine(ChargeAtPlayer());
        }

        // 血条跟随 Boss
        UpdateHealthBarPosition();

        // 同步血量（Health.cs里更新currentHealth）
        if (healthBar != null)
            healthBar.value = health.currentHealth;
    }

    IEnumerator ChargeAtPlayer()
    {
        canCharge = false;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        rb.linearVelocity = direction * chargeSpeed;

        yield return new WaitForSeconds(0.5f); // 冲撞持续
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(chargeCooldown);
        canCharge = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 玩家受伤
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage((int)damageToPlayer);
            }

            // 玩家被击退
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                Vector3 knockbackDir = (collision.transform.position - transform.position).normalized;
                playerRb.AddForce(knockbackDir * knockbackForce, ForceMode.Impulse);
            }
        }
    }

    void UpdateHealthBarPosition()
    {
        if (healthBar == null || mainCam == null) return;

        Vector3 screenPos = mainCam.WorldToScreenPoint(transform.position + uiOffset);

        if (screenPos.z > 0)
        {
            healthBar.gameObject.SetActive(true);
            healthBar.transform.position = screenPos;
        }
        else
        {
            healthBar.gameObject.SetActive(false);
        }
    }
}
