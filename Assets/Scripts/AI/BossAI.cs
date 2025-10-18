// AI\BossAI.cs
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class BossAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    private Rigidbody rb;
    private Health selfHealth; // ← 缓存自己，避免 AOE 打到自己

    [Header("General")]
    public float detectionRange = 16f;
    public float faceTurnSpeed = 720f;
    public bool stayAtHomeWhenIdle = true;

    [Header("Return To Home (回原位)")]
    public bool returnInstantly = false;
    public float returnSpeed = 7f;
    public bool faceHomeWhileReturning = true;

    [Header("Facing Options")]
    public bool facePlayerWhenInRange = true;
    public bool facePlayerWhileReturning = true;

    [Header("Jump Smash（跳砸 -> 落地AOE -> 回原位）")]
    public float apexHeight = 3.0f;
    public float jumpCooldown = 5.0f;
    public float smashAOERadius = 3.5f;
    public int   smashDamage = 30;

    [Header("Layers")]
    public LayerMask damageMask = ~0; // 建议只勾 Player 层

    [Header("Debug")]
    public bool drawGizmos = true;

    private Vector3 homePos;
    private Quaternion homeRot;
    private float nextJumpTime = 0f;
    private bool busy = false;
    private bool isReturning = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        selfHealth = GetComponent<Health>(); // ← 拿到自己的 Health

        if (player == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go) player = go.transform;
        }
        homePos = transform.position;
        homeRot = transform.rotation;
    }

    void Update()
    {
        if (busy) return;

        // 空闲时钉在原位（不追）
        if (stayAtHomeWhenIdle)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if ((transform.position - homePos).sqrMagnitude > 0.0004f)
                rb.MovePosition(homePos);
            if (Quaternion.Angle(transform.rotation, homeRot) > 0.2f)
                rb.MoveRotation(homeRot);
        }

        if (player == null) return;
        if ((player.position - homePos).sqrMagnitude > detectionRange * detectionRange) return;

        // 在范围内且当前不在攻击/返回：持续面向玩家（不移动）
        if (facePlayerWhenInRange && !busy && !isReturning)
        {
            FaceTowards(player.position);
        }

        // 只有跳砸：冷却好了就放
        if (Time.time >= nextJumpTime)
        {
            StartCoroutine(DoJumpSmash());
        }
    }

    void LateUpdate()
    {
        if (isReturning && faceHomeWhileReturning)
        {
            rb.angularVelocity = Vector3.zero;
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, homeRot, faceTurnSpeed * Time.deltaTime));
        }
    }

    // ============ 跳砸 ============
    private IEnumerator DoJumpSmash()
    {
        busy = true;
        nextJumpTime = Time.time + jumpCooldown;

        Vector3 origin = homePos;
        Quaternion originRot = homeRot;

        if (player) yield return StartCoroutine(FaceTarget(player.position, 0.12f));
        if (player == null) { busy = false; yield break; }

        // 锁定落点（起跳瞬间）
        Vector3 target = player.position;
        if (Physics.Raycast(target + Vector3.up * 5f, Vector3.down, out var hitInfo, 20f, ~0, QueryTriggerInteraction.Ignore))
            target = hitInfo.point;

        // 弹道解算
        if (!TryComputeBallisticVelocity(transform.position, target, apexHeight, out var v0))
        {
            v0 = (target - transform.position).normalized * 8f + Vector3.up * 6f;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(v0, ForceMode.VelocityChange);

        // 等落地
        bool landed = false;
        float maxAir = 4f, airT = 0f;
        while (!landed && airT < maxAir)
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out var hit, 0.25f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (rb.linearVelocity.y <= 0.05f) landed = true;
            }
            airT += Time.deltaTime;
            yield return null;
        }

        // 落地AOE（只对玩家生效 & 排除自己）
        DoAOEDamage(transform.position + Vector3.up * 0.6f, smashAOERadius, smashDamage);

        // 回原位
        yield return StartCoroutine(ReturnHome(origin, originRot));

        busy = false;
    }

    // ============ 回原位 ============
    private IEnumerator ReturnHome(Vector3 pos, Quaternion rot)
    {
        isReturning = true;

        if (returnInstantly)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.MovePosition(pos);
            rb.MoveRotation(rot);
            isReturning = false;
            yield break;
        }

        Vector3 start = transform.position;
        Quaternion startRot = transform.rotation;
        float dist = Vector3.Distance(start, pos);
        float duration = Mathf.Max(0.01f, dist / Mathf.Max(0.01f, returnSpeed));
        float t = 0f;

        while (t < duration)
        {
            float p = t / duration;
            Vector3 next = Vector3.Lerp(start, pos, p);
            rb.MovePosition(next);

            // 回原位途中：优先盯玩家；否则看配置是否面向 homeRot
            if (facePlayerWhileReturning && player != null)
            {
                Vector3 dir = player.position - transform.position; dir.y = 0f;
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion r = Quaternion.LookRotation(dir.normalized, Vector3.up);
                    rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, r, faceTurnSpeed * Time.deltaTime));
                }
            }
            else if (faceHomeWhileReturning)
            {
                Quaternion r = Quaternion.Slerp(startRot, rot, p);
                rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, r, faceTurnSpeed * Time.deltaTime));
            }

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            t += Time.deltaTime;
            yield return null;
        }

        rb.MovePosition(pos);
        rb.MoveRotation(rot);
        isReturning = false;
    }

    // ============ 工具函数 ============
    private IEnumerator FaceTarget(Vector3 worldPos, float time)
    {
        float t = 0f;
        while (t < time)
        {
            FaceTowards(worldPos);
            t += Time.deltaTime;
            yield return null;
        }
    }

    private void FaceTowards(Vector3 worldPos)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion q = Quaternion.LookRotation(dir.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, q, faceTurnSpeed * Time.deltaTime));
        }
    }

    private void DoAOEDamage(Vector3 center, float radius, int damage)
    {
        Collider[] cols = Physics.OverlapSphere(center, radius, damageMask, QueryTriggerInteraction.Collide);
        for (int i = 0; i < cols.Length; i++)
        {
            var h = cols[i].GetComponentInParent<Health>();
            if (h == null) continue;
            if (h == selfHealth) continue; // ← 排除自己
            if (!h.isPlayer) continue;     // ← 只伤玩家（如果以后要 PVE 互伤，移除此行）

            h.TakeDamage(damage);
            break; // 单人玩家，命中一个就够了
        }
    }

    // 计算从 start 以抛物线在达到 apexHeight 后落到 target 的初速度
    private bool TryComputeBallisticVelocity(Vector3 start, Vector3 target, float apexHeight, out Vector3 v0)
    {
        v0 = Vector3.zero;
        float g = Mathf.Abs(Physics.gravity.y);
        if (g < 1e-3f) g = 9.81f;

        float yApex = Mathf.Max(start.y, target.y) + apexHeight;
        if (yApex <= start.y + 0.01f) yApex = start.y + 0.01f;

        float vy0 = Mathf.Sqrt(2f * g * Mathf.Max(0.01f, yApex - start.y));
        float tUp = vy0 / g;
        float downH = Mathf.Max(0.0f, yApex - target.y);
        float tDown = Mathf.Sqrt(2f * downH / g);

        float tFlight = tUp + tDown;
        if (tFlight < 1e-2f) return false;

        Vector3 toTarget = target - start;
        Vector3 toTargetXZ = new Vector3(toTarget.x, 0f, toTarget.z);
        Vector3 vHoriz = toTargetXZ.magnitude > 1e-3f ? toTargetXZ / tFlight : Vector3.zero;

        v0 = vHoriz + Vector3.up * vy0;
        return true;
    }

    // Gizmos
    void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Gizmos.color = Color.yellow;
        Vector3 hp = Application.isPlaying ? homePos : transform.position;
        Gizmos.DrawWireSphere(hp, detectionRange);

        Gizmos.color = new Color(1f, 0.4f, 0.4f, 0.6f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.6f, smashAOERadius);
    }
}
