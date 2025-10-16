using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public class Boss : MonoBehaviour
{
    [Header("Detection & Charge")]
    public float detectionRange = 15f;      // 发现玩家的距离（比Heart略大）
    public float windupTime = 0.4f;         // 冲刺前摇时间
    public float chargeSpeed = 10f;         // 冲刺速度
    public float chargeDuration = 1.0f;     // 冲刺持续时间
    public float chargeCooldown = 2.5f;     // 冲刺冷却时间
    public float stopDistance = 2.0f;       // 距离太近就停止移动

    [Header("Damage & Knockback")]
    public int damageToPlayer = 25;         // 碰到玩家造成的伤害
    public float knockbackForce = 10f;      // 击退力度
    public float hitIFrame = 0.5f;          // 连续命中最小间隔（防止多次触发）

    [Header("UI Follow")]
    public Slider healthBar;
    public Vector3 uiOffset = new Vector3(0, 3f, 0);

    Rigidbody rb;
    Transform player;
    Health health;
    Camera mainCam;

    bool canCharge = true;
    bool isCharging = false;
    float lastHitTime = -999f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        mainCam = Camera.main;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (healthBar != null)
        {
            healthBar.maxValue = health.maxHealth;
            healthBar.value = health.currentHealth;
        }
    }

    void Update()
    {
        if (player == null) return;

        // 朝玩家方向转动（只转Y轴）
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.001f)
        {
            Quaternion face = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, face, Time.deltaTime * 10f);
        }

        float distance = Vector3.Distance(transform.position, player.position);

        // 检测范围内且可冲刺时执行
        if (!isCharging && canCharge && distance <= EffectiveDetect())
        {
            StartCoroutine(ChargeAtPlayer());
        }

        // 更新血条位置 & 数值
        UpdateHealthBarPosition();
        if (healthBar != null)
            healthBar.value = health.currentHealth;
    }

    IEnumerator ChargeAtPlayer()
    {
        isCharging = true;
        canCharge = false;

        // 前摇
        rb.linearVelocity = Vector3.zero;
        float t = 0f;
        while (t < windupTime)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // 冲刺阶段
        float timer = 0f;
        while (timer < chargeDuration)
        {
            Vector3 dir = (player.position - transform.position);
            dir.y = 0f;

            float dist = dir.magnitude;
            if (dist <= stopDistance) break;

            if (dist > 0.001f)
            {
                dir.Normalize();
                rb.linearVelocity = dir * chargeSpeed;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // 停止移动
        rb.linearVelocity = Vector3.zero;

        // 冷却
        yield return new WaitForSeconds(chargeCooldown);
        isCharging = false;
        canCharge = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isCharging) return;

        if (collision.collider.CompareTag("Player"))
        {
            var playerHealth = collision.collider.GetComponentInParent<Health>();
            if (playerHealth != null && Time.time - lastHitTime >= hitIFrame)
            {
                playerHealth.TakeDamage(damageToPlayer);
                lastHitTime = Time.time;
            }

            // 击退效果
            var playerRb = collision.collider.attachedRigidbody;
            if (playerRb != null)
            {
                Vector3 knock = (collision.transform.position - transform.position);
                knock.y = 0f;
                if (knock.sqrMagnitude > 0.001f) knock.Normalize();
                playerRb.AddForce(knock * knockbackForce, ForceMode.Impulse);
            }
        }
    }

    void UpdateHealthBarPosition()
    {
        if (healthBar == null || mainCam == null) return;
        Vector3 screenPos = mainCam.WorldToScreenPoint(transform.position + uiOffset);
        bool visible = screenPos.z > 0f;
        healthBar.gameObject.SetActive(visible);
        if (visible)
            healthBar.transform.position = screenPos;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }

    float EffectiveDetect()
    {
        var col = GetComponentInChildren<Collider>();
        float size = col ? col.bounds.extents.magnitude : 1f;
        return Mathf.Max(detectionRange, size * 2f);
    }
}
