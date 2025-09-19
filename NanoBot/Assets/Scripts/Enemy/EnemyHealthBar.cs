using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    public Transform target;   // 敌人主体（比如 Enemy 根节点）
    public Vector3 offset;     // 额外微调

    private Camera cam;
    private float targetHeight;

    void Start()
    {
        cam = Camera.main;

        if (target == null)
        {
            target = transform.parent; // 默认用父对象
        }

        // 自动计算敌人高度（用 Collider）
        Collider col = target.GetComponent<Collider>();
        if (col != null)
        {
            targetHeight = col.bounds.size.y;
        }
        else
        {
            targetHeight = 2f; // 没有 Collider 时的默认高度
        }
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;

        // 位置 = 敌人位置 + 高度 + 偏移
        Vector3 worldPos = target.position + new Vector3(0, targetHeight, 0) + offset;
        transform.position = worldPos;

        // 始终面向相机
        transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward,
                         cam.transform.rotation * Vector3.up);
    }
}
