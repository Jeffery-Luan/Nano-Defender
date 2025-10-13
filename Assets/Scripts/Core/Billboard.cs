using UnityEngine;

public class Billboard : MonoBehaviour
{
    public bool onlyRotateY = true;

    void LateUpdate()
    {
        var cam = targetCamera ? targetCamera : Camera.main;
        if (!cam) return;

        if (onlyRotateY)
        {
            Vector3 dir = cam.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(-dir.normalized, Vector3.up);
        }
        else
        {
            // 直接朝向相机
            transform.rotation = Quaternion.LookRotation(
                transform.position - cam.transform.position,
                Vector3.up
            );
        }
    }
}
