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

    UIManager ui;

    void Awake()
    {
        currentHealth = maxHealth;
        if (healthSlider)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        ui = FindObjectOfType<UIManager>();
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;          // 已死亡就不再处理
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (healthSlider) healthSlider.value = currentHealth;
        if (currentHealth == 0) Die();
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
        }
        else
        {
            // 敌人正常销毁（它自己的脚本/血条随对象一起销毁，不再被访问）
            Destroy(gameObject);
        }
    }
}
