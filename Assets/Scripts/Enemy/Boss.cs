using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(SphereCollider))] // 作为伤害触发区
public class Boss : MonoBehaviour
{
    [Header("UI Follow")]
    public Slider healthBar;
    public Vector3 uiOffset = new Vector3(0, 3f, 0);

    [Header("Trigger Zone Damage")]
    public int zoneDamage = 25;
    public float zoneCooldown = 1.5f;
    public bool oncePerEntry = true;

    [Header("(Optional) Collision Knockback")]
    public int collisionDamage = 0;
    public float knockbackForce = 10f;
    public float hitIFrame = 0.5f;

    private Rigidbody rb;
    private Health health;
    private Camera cam;
    private float lastZoneHitTime = -999f;
    private bool hasHitThisEntry = false;
    private float lastCollisionHitTime = -999f;

    private bool triggered = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        cam = Camera.main;

        // 保证触发器生效
        var sc = GetComponent<SphereCollider>();
        sc.isTrigger = true;

        // 初始化刚体
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        // 设置血条
        if (healthBar)
        {
            healthBar.maxValue = health.maxHealth;
            healthBar.value = health.currentHealth;
        }

        // ✅ 监听 Health 的死亡事件（防止被销毁前错过）
        health.OnDeath += OnBossDeath;
    }

    void OnDestroy()
    {
        if (health != null)
            health.OnDeath -= OnBossDeath;
    }

    void LateUpdate()
    {
        if (!healthBar || !cam) return;
        var sp = cam.WorldToScreenPoint(transform.position + uiOffset);
        bool visible = sp.z > 0f;
        healthBar.gameObject.SetActive(visible);
        if (visible) healthBar.transform.position = sp;
        healthBar.value = health.currentHealth;
    }

    // ✅ Boss死亡触发函数（一定在销毁前执行）
    private void OnBossDeath()
    {
        if (triggered) return;
        triggered = true;
        Debug.Log("Boss defeated! Triggering Victory UI.");

        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.Victory();
        }
        else
        {
            Debug.LogWarning("⚠️ UIManager not found in scene.");
        }
    }

    // ========= 触发区伤害 =========
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        TryZoneHit(other);
        if (oncePerEntry) hasHitThisEntry = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        hasHitThisEntry = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!oncePerEntry) TryZoneHit(other);
    }

    void TryZoneHit(Collider other)
    {
        if (oncePerEntry && hasHitThisEntry) return;
        if (Time.time - lastZoneHitTime < zoneCooldown) return;

        var hp = other.GetComponent<Health>() ?? other.GetComponentInParent<Health>();
        if (hp != null)
        {
            hp.TakeDamage(zoneDamage);
            lastZoneHitTime = Time.time;
        }
    }

    // ========= 可选碰撞伤害 =========
    void OnCollisionEnter(Collision collision)
    {
        if (collisionDamage <= 0) return;
        if (!collision.collider.CompareTag("Player")) return;

        if (Time.time - lastCollisionHitTime >= hitIFrame)
        {
            var hp = collision.collider.GetComponentInParent<Health>();
            if (hp) hp.TakeDamage(collisionDamage);
            lastCollisionHitTime = Time.time;
        }

        var prb = collision.collider.attachedRigidbody;
        if (prb)
        {
            Vector3 knock = collision.transform.position - transform.position;
            knock.y = 0f;
            if (knock.sqrMagnitude > 0.001f) knock.Normalize();
            prb.AddForce(knock * knockbackForce, ForceMode.Impulse);
        }
    }
}
