// 文件：Assets/Scripts/UI/Billboard.cs
using UnityEngine;

public class Billboard : MonoBehaviour
{
    public bool onlyYaw = true; // 只在水平面旋转（避免上下抖动）
    private Transform cam;

    void Start()
    {
        if (Camera.main != null)
            cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        // 如果游戏中主摄像机可能被销毁/替换（比如切场景），自动重新获取
        if (!cam && Camera.main != null)
            cam = Camera.main.transform;

        if (!cam) return;

        if (onlyYaw)
        {
            // 仅水平旋转朝向摄像机
            Vector3 lookDir = transform.position - cam.position;
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
        }
        else
        {
            // 完全朝向摄像机
            transform.forward = (transform.position - cam.position).normalized;
        }
    }
}
