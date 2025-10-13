using UnityEngine;

public class SpawnAtPoint : MonoBehaviour
{
    [Header("Assign a Transform near the right-side pill")]
    public Transform spawnPoint;
    public bool matchRotation = true;

    [Header("Ground snap (optional)")]
    public bool snapToGround = true;
    public LayerMask groundMask = ~0; // Everything
    public float raycastUp = 2f;      // how high above spawn to raycast from
    public float raycastDown = 10f;   // how far to raycast down

    void Start()
    {
        if (!spawnPoint) { Debug.LogWarning("SpawnAtPoint: spawnPoint not set."); return; }

        // 1) 计算最终落点（可选贴地）
        Vector3 finalPos = spawnPoint.position;
        Quaternion finalRot = matchRotation ? spawnPoint.rotation : transform.rotation;

        if (snapToGround)
        {
            Vector3 rayOrigin = spawnPoint.position + Vector3.up * raycastUp;
            if (Physics.Raycast(rayOrigin, Vector3.down, out var hit, raycastDown + raycastUp, groundMask, QueryTriggerInteraction.Ignore))
            {
                finalPos = hit.point;
            }
        }

        // 2) 安全传送：如果有 CharacterController/刚体，先暂时禁用再复位
        var cc = GetComponent<CharacterController>();
        var rb = GetComponent<Rigidbody>();

        if (cc)
        {
            bool prev = cc.enabled;
            cc.enabled = false;
            transform.SetPositionAndRotation(finalPos, finalRot);
            cc.enabled = prev;
        }
        else if (rb)
        {
            rb.isKinematic = true;
            rb.position = finalPos;
            rb.rotation = finalRot;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = false;
        }
        else
        {
            transform.SetPositionAndRotation(finalPos, finalRot);
        }

        // 3) 确保开始菜单/鼠标状态可用（如有需要）
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

#if UNITY_EDITOR
    // Scene 里画出一个可见的出生点图标
    void OnDrawGizmos()
    {
        if (!spawnPoint) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(spawnPoint.position, 0.25f);
        // 朝前方向
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(spawnPoint.position, spawnPoint.position + spawnPoint.forward * 1.0f);
    }
#endif
}
