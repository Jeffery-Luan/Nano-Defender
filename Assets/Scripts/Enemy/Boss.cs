// Scripts\Enemy\Boss.cs
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(SphereCollider))] // 作为伤害触发区（IsTrigger = true）
public class Boss : MonoBehaviour
{
    [Header("UI Follow")]
    public Slider healthBar;
    public Vector3 uiOffset = new Vector3(0, 3f, 0);

    [Header("Trigger Zone Damage")]
    public int zoneDamage = 25;          // 进入触发区时对玩家造成的伤害
    public float zoneCooldown = 1.5f;    // 冷却（离开后再次进入仍需满足冷却）
    public bool oncePerEntry = true;     // 每次进入只打一次（离开重置）

    [Header("(Optional) Collision Knockback")]
    public int collisionDamage = 0;      // 若保持0则仅触发区伤害
    public float knockbackForce = 10f;
    public float hitIFrame = 0.5f;       // 碰撞型伤害的硬直间隔

    Rigidbody rb;
    Health health;
    Camera cam;

    // 触发区用到的计时与“本次已命中”标记（单玩家场景足够）
    float lastZoneHitTime = -999f;
    bool hasHitThisEntry = false;

    // 碰撞型（可选）命中间隔
    float lastCollisionHitTime = -999f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        cam = Camera.main;

        // 物理设置
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        // 触发器确保开启
        var sc = GetComponent<SphereCollider>();
        sc.isTrigger = true;

        if (healthBar)
        {
            healthBar.maxValue = health.maxHealth;
            healthBar.value = health.currentHealth;
        }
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

    // ========= 触发区：进入伤一次 =========
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        TryZoneHit(other);
        if (oncePerEntry) hasHitThisEntry = true; // 本次进入已命中
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        hasHitThisEntry = false; // 离开后可再次受击
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // 如果不想“只进一次”，可以用冷却在圈内重复伤害
        if (!oncePerEntry)
            TryZoneHit(other);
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

    // ========= （可选）碰撞型伤害与击退 =========
    void OnCollisionEnter(Collision collision)
    {
        if (collisionDamage <= 0) return; // 设为0即关闭碰撞伤害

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
