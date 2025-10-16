// Assets/Scripts/AI/PatrolChaseNoNav.cs
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PatrolChaseNoNav : MonoBehaviour
{
    public Transform player;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2.2f;
    public float arriveTolerance = 0.4f;
    public float waitAtPoint = 0.5f;

    [Header("Chase")]
    public float chaseSpeed = 4.2f;
    public float detectionRange = 14f;
    public float loseRange = 20f;
    public float fovAngle = 120f;            // 视野角
    public float eyeHeight = 1.6f;
    public LayerMask obstructionMask;        // 障碍层（地形/墙/树等）

    [Header("Steering / Avoidance")]
    public float turnSpeed = 540f;           // 角速度（度/秒）
    public float probeDistance = 2.0f;       // 前探距离
    public float sideProbeOffset = 0.5f;     // 侧探起点偏移
    public float sideProbeAngle = 30f;       // 侧探角度
    public float avoidStrength = 4f;         // 避障弯曲强度
    public LayerMask obstacleMask;           // 参与避障的层

    [Header("Ground")]
    public float stickToGroundForce = 20f;   // 贴地力，避免下坡漂浮
    public LayerMask groundMask;

    // -------------------- Attack（新增） --------------------
    [Header("Attack")]
    public int attackDamage = 10;            // 近战伤害
    public float attackRange = 1.9f;         // 命中半径（建议 1.6~2.2）
    public float attackCooldown = 1.0f;      // 攻击冷却
    public Vector3 hitCenterOffset = new Vector3(0f, 1.0f, 0f); // 命中球心相对敌人位置（胸口高度）
    public LayerMask playerMask;             // 只勾“Player”图层，避免误伤

    float nextAttackTime = 0f;

    [Header("Hit SFX")]
    public AudioClip hurtClip;          // 受击音效
    public float hurtVolume = 1f;       // 音量(0-1)
    // -----------------------------------------------------

    enum State { Patrol, Chase }
    State state = State.Patrol;
    int patrolIndex;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void FixedUpdate()
    {
        // 1) 状态切换
        bool seePlayer = PlayerInSight();
        float distToPlayer = player ? Vector3.Distance(transform.position, player.position) : Mathf.Infinity;

        if (state == State.Patrol && seePlayer) state = State.Chase;
        if (state == State.Chase && !seePlayer && distToPlayer > loseRange) state = State.Patrol;

        // 2) 目标方向
        Vector3 desiredDir;
        float speed;
        if (state == State.Patrol)
        {
            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                desiredDir = Vector3.zero;
                speed = 0f;
            }
            else
            {
                Transform pt = patrolPoints[patrolIndex];
                Vector3 toPt = (pt.position - transform.position); toPt.y = 0;
                if (toPt.magnitude <= arriveTolerance)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    desiredDir = Vector3.zero; // 停一下
                    speed = 0f;
                }
                else
                {
                    desiredDir = toPt.normalized;
                    speed = patrolSpeed;
                }
            }
        }
        else // Chase
        {
            Vector3 toP = (player.position - transform.position); toP.y = 0;
            desiredDir = toP.sqrMagnitude > 0.01f ? toP.normalized : Vector3.zero;
            speed = chaseSpeed;

            // 追逐阶段尝试攻击（无前摇/无音效）
            if (distToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                TryMeleeHit();
                nextAttackTime = Time.time + attackCooldown;
            }
        }

        // 3) 避障：前/侧探测，叠加转向
        Vector3 steered = ApplyAvoidance(desiredDir);

        // 4) 朝向 + 移动（刚体）
        if (steered.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(steered, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
            Vector3 move = steered * speed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
        }

        // 5) 贴地（简单）
        if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out var hit, 1f, groundMask))
        {
            rb.AddForce(-Physics.gravity + Vector3.down * stickToGroundForce, ForceMode.Acceleration);
        }
    }

    // 近战命中：用 OverlapSphere 找玩家 → 调 Health.TakeDamage()
    void TryMeleeHit()
    {
        if (!player) return;

        Vector3 center = transform.position + hitCenterOffset;

        // 不再强依赖 LayerMask 命中；先取所有碰撞体，再按组件过滤，避免“玩家没设到 Player 层”导致打不中
        Collider[] hits = Physics.OverlapSphere(center, attackRange, ~0, QueryTriggerInteraction.Collide);

        for (int i = 0; i < hits.Length; i++)
        {
            // 从碰撞体向上找 Health（适配把 Health 掛在父物体的情况）
            var hp = hits[i].GetComponentInParent<Health>();
            if (hp == null) continue;

            // 允许两种判定方式：Health.isPlayer==true 或 物体/根物体带 "Player" 标签
            bool isPlayerObj =
                (hp.isPlayer) ||
                hits[i].CompareTag("Player") ||
                hits[i].transform.root.CompareTag("Player");

            if (!isPlayerObj) continue;

            // 造成伤害
            hp.TakeDamage(attackDamage);

            // —— 播放受击音效 ——
            // 优先：用敌人身上的 AudioSource 播一次（无需玩家有 AudioSource）
            if (TryGetComponent<AudioSource>(out var enemyAudio))
            {
                if (hurtClip != null) enemyAudio.PlayOneShot(hurtClip, hurtVolume);
                else if (enemyAudio.clip != null) enemyAudio.Play();   // 你已把 Hurt 绑到 AudioSource.clip
                else AudioSource.PlayClipAtPoint(hurtClip, player.position, hurtVolume);
            }
            else
            {
                // 兜底：全局在玩家位置播
                if (hurtClip != null) AudioSource.PlayClipAtPoint(hurtClip, player.position, hurtVolume);
            }

            break; // 本次攻击只打一次
        }
    }


    bool PlayerInSight()
    {
        if (!player) return false;
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * eyeHeight;
        Vector3 toP = target - eye;

        if (toP.sqrMagnitude > detectionRange * detectionRange) return false;

        Vector3 flatToP = toP; flatToP.y = 0f;
        Vector3 flatFwd = transform.forward; flatFwd.y = 0f;
        if (Vector3.Angle(flatFwd, flatToP) > fovAngle * 0.5f) return false;

        // 视线无遮挡：命中玩家才算“看见”
        if (Physics.Raycast(eye, toP.normalized, out var hit, detectionRange, obstructionMask))
            return hit.transform == player;

        return true;
    }

    Vector3 ApplyAvoidance(Vector3 desiredDir)
    {
        if (desiredDir == Vector3.zero) return Vector3.zero;

        Vector3 fwd = transform.forward;
        Vector3 pos = transform.position + Vector3.up * 0.8f; // 探针高度
        Vector3 result = desiredDir;

        // 前方探测
        if (Physics.SphereCast(pos, 0.25f, fwd, out var fHit, probeDistance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            // 取法线侧滑
            Vector3 avoid = Vector3.ProjectOnPlane(result, fHit.normal);
            result = Vector3.Lerp(result, avoid.normalized, Time.fixedDeltaTime * avoidStrength);
        }

        // 左右侧探
        Vector3 leftDir = Quaternion.AngleAxis(-sideProbeAngle, Vector3.up) * fwd;
        Vector3 rightDir = Quaternion.AngleAxis(sideProbeAngle, Vector3.up) * fwd;
        Vector3 leftOrigin = pos - transform.right * sideProbeOffset;
        Vector3 rightOrigin = pos + transform.right * sideProbeOffset;

        bool leftBlocked = Physics.Raycast(leftOrigin, leftDir, probeDistance * 0.8f, obstacleMask);
        bool rightBlocked = Physics.Raycast(rightOrigin, rightDir, probeDistance * 0.8f, obstacleMask);

        if (leftBlocked && !rightBlocked) result += rightDir * 0.6f;
        else if (rightBlocked && !leftBlocked) result += leftDir * 0.6f;

        result.y = 0f;
        return result.normalized;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        // 视野圆/角
        Gizmos.color = new Color(1, 0.6f, 0, 0.25f);
        UnityEditor.Handles.color = Gizmos.color;
        UnityEditor.Handles.DrawSolidArc(transform.position, Vector3.up,
            Quaternion.Euler(0, -fovAngle * 0.5f, 0) * transform.forward, fovAngle, detectionRange);

        // 巡逻线
        if (patrolPoints != null && patrolPoints.Length > 1)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                var a = patrolPoints[i].position; var b = patrolPoints[(i + 1) % patrolPoints.Length].position;
                Gizmos.DrawLine(a, b);
                Gizmos.DrawSphere(patrolPoints[i].position, 0.1f);
            }
        }

        // 近战命中范围（新增）
        Gizmos.color = Color.red;
        Vector3 center = transform.position + hitCenterOffset;
        Gizmos.DrawWireSphere(center, attackRange);
    }
#endif
}
