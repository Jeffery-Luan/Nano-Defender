using UnityEngine;

public class HealthBarFollow : MonoBehaviour
{
    public Transform target; // 敌人主体
    public Vector3 offset = new Vector3(-1f, 1.3f, 0); // 默认偏移量（头顶）

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}
