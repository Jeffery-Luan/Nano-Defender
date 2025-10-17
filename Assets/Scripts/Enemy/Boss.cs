// Scripts\Enemy\Boss.cs
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
public class Boss : MonoBehaviour
{
    [Header("UI Follow")]
    public Slider healthBar;
    public Vector3 uiOffset = new Vector3(0, 3f, 0);

    [Header("Collision Damage (optional)")]
    public int damageToPlayer = 25;
    public float knockbackForce = 10f;
    public float hitIFrame = 0.5f;

    Rigidbody rb;
    Health health;
    Camera cam;
    float lastHitTime = -999f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        cam = Camera.main;

        // 只锁旋转避免翻倒，不锁位置，交给 PatrolChaseNoNav 控制移动
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (healthBar)
        {
            healthBar.maxValue = health.maxHealth;
            healthBar.value = health.currentHealth;
        }
    }

    // 不再有 Update() 控制移动/转向
    // 保留 LateUpdate 只做血条跟随
    void LateUpdate()
    {
        if (!healthBar || !cam) return;
        var sp = cam.WorldToScreenPoint(transform.position + uiOffset);
        bool visible = sp.z > 0f;
        healthBar.gameObject.SetActive(visible);
        if (visible) healthBar.transform.position = sp;
        healthBar.value = health.currentHealth;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // 可选：碰撞就伤害玩家（如果 Patrol 脚本已有攻击，这段可删）
        var hp = collision.collider.GetComponentInParent<Health>();
        if (hp && Time.time - lastHitTime >= hitIFrame)
        {
            hp.TakeDamage(damageToPlayer);
            lastHitTime = Time.time;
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
