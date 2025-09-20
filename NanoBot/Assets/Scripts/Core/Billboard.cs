using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    void LateUpdate()
    {
        if (Camera.main != null)
        {
            if (cam == null) cam = Camera.main.transform;
            transform.LookAt(transform.position + cam.forward, cam.up);
        }
    }
}
