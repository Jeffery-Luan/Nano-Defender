using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("Bindings")]
    public Health health;         // 拖敌人身上的 Health
    public Image fill;            // 填充条（Image，Type=Filled，Fill Method=Horizontal）
    public GameObject root;       // 整个血条根节点（可直接拖本物体）

    [Header("Behavior")]
    public bool hideWhenFull = true;
    public float showOnHitSeconds = 2.0f;   // 受击后显示多久
    float _hideAt = -1f;

    void Awake()
    {
        if (!root) root = gameObject;
        ApplyInstant();
    }

    void OnEnable()
    {
        // 首帧同步一次
        ApplyInstant();
    }

    void Update()
    {
        if (!health || health.maxHealth <= 0) return;

        // 实时更新（也可订阅事件，简单起见每帧取一次）
        float ratio = Mathf.Clamp01((float)health.currentHealth / health.maxHealth);
        if (fill) fill.fillAmount = ratio;

        // 受击显示计时 + 满血隐藏
        if (hideWhenFull)
        {
            bool full = (health.currentHealth >= health.maxHealth);
            bool timeExpired = (Time.time >= _hideAt);
            root.SetActive(!full || !timeExpired);
        }
    }

    // 供 Health 在受击/治疗时调用（可选）
    public void PingShow(float seconds = 2f)
    {
        _hideAt = Time.time + seconds;
        if (root && !root.activeSelf) root.SetActive(true);
    }

    public void ApplyInstant()
    {
        if (!health || !fill) return;
        float ratio = Mathf.Clamp01((float)health.currentHealth / health.maxHealth);
        fill.fillAmount = ratio;
        if (root) root.SetActive(!(hideWhenFull && ratio >= 0.999f));
    }
}
