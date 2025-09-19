using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        // 让血条面向相机，但保持水平（Y轴不倾斜）
        Vector3 lookPos = transform.position + cam.transform.rotation * Vector3.forward;
        Vector3 upDir = cam.transform.rotation * Vector3.up;
        transform.LookAt(lookPos, upDir);
    }
}
