using UnityEngine;

public class SpawnAtPoint : MonoBehaviour
{
    [Header("Default spawn (for game start)")]
    public Transform spawnPoint;
    [Tooltip("自动在 Start() 执行一次默认出生。")]
    public bool runOnStart = true;
    [Tooltip("只在第一次执行，之后不再自动改位置。")]
    public bool onlyOnce = true;
    [Tooltip("是否对齐旋转到 spawnPoint 的朝向。")]
    public bool matchRotation = true;

    [Header("Ground snap (optional)")]
    public bool snapToGround = true;
    public LayerMask groundMask = ~0;   // Everything
    public float raycastUp = 2f;        // how high above spawn to raycast from
    public float raycastDown = 10f;     // how far to raycast down

    // --- 内部状态 ---
    bool hasSpawnedOnce = false;

    void Start()
    {
        if (!runOnStart) return;
        if (onlyOnce && hasSpawnedOnce) return;

        if (!spawnPoint)
        {
            Debug.LogWarning("SpawnAtPoint: spawnPoint not set on " + name);
            return;
        }

        Teleport(spawnPoint);       // ✅ 只在开局按需要执行一次
        hasSpawnedOnce = true;
    }

    public void Teleport(Transform target)
    {
        if (!target)
        {
            Debug.LogWarning("SpawnAtPoint.Teleport: target is null on " + name);
            return;
        }

        Vector3 finalPos = target.position;
        Quaternion finalRot = matchRotation ? target.rotation : transform.rotation;

        if (snapToGround)
        {
            Vector3 rayOrigin = target.position + Vector3.up * raycastUp;
            if (Physics.Raycast(rayOrigin, Vector3.down, out var hit,
                                raycastDown + raycastUp, groundMask, QueryTriggerInteraction.Ignore))
            {
                finalPos = hit.point;
            }
        }

        // 安全移动：根据组件类型分别处理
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
            bool prevK = rb.isKinematic;
            rb.isKinematic = true;           // 传送瞬间避免物理抖动
            rb.position = finalPos;
            rb.rotation = finalRot;
            rb.linearVelocity = Vector3.zero;      // ✅ 正确字段
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = prevK;
        }
        else
        {
            transform.SetPositionAndRotation(finalPos, finalRot);
        }
    }

    public void TeleportExact(Transform target)
    {
        if (!target) { Debug.LogWarning("Teleport target null"); return; }

        // 1) 暂停会改位置的组件
        var cc   = GetComponent<CharacterController>();
        var rb   = GetComponent<Rigidbody>();
        var agent= GetComponent<UnityEngine.AI.NavMeshAgent>();

        if (agent) agent.enabled = false;
        if (cc)    cc.enabled    = false;

        // 2) 解除父子关系（避免被父物体缩放/旋转/移动带偏）
        transform.SetParent(null, true);

        // 3) 真正的传送（完全按目标的世界位姿）
        Vector3 pos = target.position;
        Quaternion rot = target.rotation;

        if (rb)
        {
            bool k = rb.isKinematic;
            rb.isKinematic = true;
            rb.position = pos;
            rb.rotation = rot;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = k;
        }
        else
        {
            transform.SetPositionAndRotation(pos, rot);
        }

        // 4) 恢复组件
        if (agent) { agent.Warp(transform.position); agent.enabled = true; }
        if (cc)    cc.enabled = true;

        Debug.Log($"[TeleportExact] -> {transform.position} / rotY={transform.eulerAngles.y}");
    }

#if UNITY_EDITOR
    // Scene 里画出可视化指示
    void OnDrawGizmos()
    {
        if (!spawnPoint) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(spawnPoint.position, 0.25f);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(spawnPoint.position, spawnPoint.position + spawnPoint.forward * 1.0f);
    }
#endif
}
