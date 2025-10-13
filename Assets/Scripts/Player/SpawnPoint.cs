using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("这个ID在跨场景/关卡定位出生点时用到")]
    public string id = "Chapter2_Start";

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.25f);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 1.0f);
    }
#endif
}
