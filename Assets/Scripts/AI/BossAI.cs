// Assets/Scripts/AI/BossAI.cs
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class BossAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    private Rigidbody rb;
    private Health selfHealth; // 用于排除自身 AOE
    private Collider bossCol;
    private Collider playerCol;

    [Header("General")]
    public float detectionRange = 16f;
    public float faceTurnSpeed = 720f;
    public bool stayAtHomeWhenIdle = true;

    [Header("Initial Aggro (仅首次识别触发)")]
    public bool enableInitialWindup = true;  // 打开则在首次识别玩家时进行一次性前摇
    public float initialWindupSeconds = 5f;  // 前摇时长（仅第一次）
    private bool initialWindupDone = false;  // 是否已经完成过一次前摇
    private bool initialWindupRunning = false;

    [Header("Return To Home (回原位)")]
    public bool returnInstantly = false;
    public float returnSpeed = 7f;
    public bool faceHomeWhileReturning = true;

    [Header("Facing Options")]
    public bool facePlayerWhenInRange = true;
    public bool facePlayerWhileReturning = true;

    [Header("Jump Smash（跳砸 -> 落地AOE -> 回原位）")]
    public float apexHeight = 3.0f;      // 抛物线顶点相对起点/目标的高度增量
    public float jumpCooldown = 5.0f;    // 技能冷却
    public float smashAOERadius = 3.5f;  // 落地伤害半径
    public int   smashDamage = 30;       // 落地伤害
    [Tooltip("落地点相对玩家向后的偏移（正数=落在玩家前方）")]
    public float landingOffset = 2.5f;

    [Header("Layers")]
    [Tooltip("被 AOE 命中的层。建议只勾 Player 层。")]
    public LayerMask damageMask = ~0;

    [Header("Hit SFX（玩家被打时的音效，由 Boss 播）")]
    public AudioSource sfxSource;                 // 可为空；为空则用 PlayClipAtPoint
    public AudioClip playerHurtClip;
    [Range(0f, 1f)] public float playerHurtVolume = 1f;
    public float playerHurtSfxCooldown = 0.35f;
    private float _lastHurtSfxTime = -999f;

    [Header("Debug")]
    public bool drawGizmos = true;

    // 内部状态
    private Vector3 homePos;
    private Quaternion homeRot;
    private float nextJumpTime = 0f;
    private bool busy = false;
    private bool isReturning = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        bossCol = GetComponent<Collider>();
        selfHealth = GetComponent<Health>();

        if (player == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go) player = go.transform;
        }
        if (player) playerCol = player.GetComponentInChildren<Collider>();

        homePos = transform.position;
        homeRot = transform.rotation;
    }

    void Update()
    {
        if (busy) return;

        // 空闲：钉在出生点
        if (stayAtHomeWhenIdle)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if ((transform.position - homePos).sqrMagnitude > 0.0004f)
                rb.MovePosition(homePos);
            if (Quaternion.Angle(transform.rotation, homeRot) > 0.2f)
                rb.MoveRotation(homeRot);
        }

        if (!player) return;
        if ((player.position - homePos).sqrMagnitude > detectionRange * detectionRange) return;

        // —— 首次识别玩家 → 一次性前摇 ——
        if (enableInitialWindup && !initialWindupDone && !initialWindupRunning)
        {
            StartCoroutine(DoInitialWindup());
            return; // 前摇期间不做其它
        }

        // 面向玩家（非攻击/非返回中）
        if (facePlayerWhenInRange && !busy && !isReturning)
            FaceTowards(player.position);

        // 冷却好了就跳砸
        if (Time.time >= nextJumpTime)
            StartCoroutine(DoJumpSmash());
    }

    void LateUpdate()
    {
        // 目前无
    }

    // ================== 首次前摇 ==================
    private IEnumerator DoInitialWindup()
    {
        initialWindupRunning = true;
        busy = true;

        // 可选：略微推后第一次技能，避免前摇结束瞬间秒放
        nextJumpTime = Mathf.Max(nextJumpTime, Time.time + 0.25f);

        float t = 0f;
        while (t < initialWindupSeconds)
        {
            if (player)
                FaceTowards(player.position);

            // 保持在出生点的“钉住”手感
            if (stayAtHomeWhenIdle)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

                if ((transform.position - homePos).sqrMagnitude > 0.0004f)
                    rb.MovePosition(homePos);
                if (Quaternion.Angle(transform.rotation, homeRot) > 0.2f)
                    rb.MoveRotation(homeRot);
            }

            t += Time.deltaTime;
            yield return null;
        }

        initialWindupDone = true;
        initialWindupRunning = false;
        busy = false;
    }

    // ================== 跳砸主流程 ==================
    private IEnumerator DoJumpSmash()
    {
        busy = true;
        nextJumpTime = Time.time + jumpCooldown;

        Vector3 origin = homePos;
        Quaternion originRot = homeRot;

        if (player) yield return StartCoroutine(FaceTarget(player.position, 0.12f));
        if (!player) { busy = false; yield break; }

        // 1) 计算落点：玩家前方 landingOffset 米
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : transform.forward;
        Vector3 target = player.position - dir * Mathf.Max(0f, landingOffset);

        // 射线修正到地面
        if (Physics.Raycast(target + Vector3.up * 5f, Vector3.down, out var downHit, 20f, ~0, QueryTriggerInteraction.Ignore))
            target = downHit.point;

        // 2) 计算抛物线初速度
        if (!TryComputeBallisticVelocity(transform.position, target, apexHeight, out var v0))
            v0 = (target - transform.position).normalized * 8f + Vector3.up * 6f;

        // 3) 飞行期间忽略与玩家的碰撞（避免穿模/挤飞）
        TogglePlayerCollision(false);

        // 起跳
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(v0, ForceMode.VelocityChange);

        // 4) 等待落地
        bool landed = false;
        float maxAir = 4f, airT = 0f;
        while (!landed && airT < maxAir)
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out var hit, 0.35f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (rb.linearVelocity.y <= 0.05f) landed = true;
            }
            airT += Time.deltaTime;
            yield return null;
        }

        // 5) 落地 AOE（只对玩家生效 & 排除自己），并在命中时播放玩家受击音
        DoAOEDamage(transform.position + Vector3.up * 0.6f, smashAOERadius, smashDamage);

        // 6) 恢复与玩家的物理碰撞
        TogglePlayerCollision(true);

        // 7) 回原位
        yield return StartCoroutine(ReturnHome(origin, originRot));

        busy = false;
    }

    // ================== 回原位 ==================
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

    // ================== 实用函数 ==================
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
            if (h == selfHealth) continue;   // 排除自己
            if (!h.isPlayer) continue;       // 只打玩家（若以后要 PVE 互伤，移除此行）

            h.TakeDamage(damage);

            // 命中玩家 → 播放受击音效（不依赖 Health）
            PlayPlayerHurtSfx(cols[i].transform.position);

            break; // 单人玩家，命中一个就够了
        }
    }

    private void PlayPlayerHurtSfx(Vector3 atPosition)
    {
        if (!playerHurtClip) return;
        if (Time.time - _lastHurtSfxTime < playerHurtSfxCooldown) return;

        if (sfxSource)
            sfxSource.PlayOneShot(playerHurtClip, playerHurtVolume);
        else
            AudioSource.PlayClipAtPoint(playerHurtClip, atPosition, playerHurtVolume);

        _lastHurtSfxTime = Time.time;
    }

    private void TogglePlayerCollision(bool enable)
    {
        if (!bossCol) bossCol = GetComponent<Collider>();
        if (!playerCol && player) playerCol = player.GetComponentInChildren<Collider>();
        if (bossCol && playerCol)
            Physics.IgnoreCollision(bossCol, playerCol, !enable);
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
