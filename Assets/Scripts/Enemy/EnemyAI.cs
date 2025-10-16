using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;                  // 拖 PlayerCapsule（或玩家根节点）
    private NavMeshAgent agent;

    [Header("Movement")]
    public float detectionRange = 12f;
    public float chaseSpeed = 4f;
    public float patrolSpeed = 2f;
    public Transform[] patrolPoints;
    private int patrolIndex = 0;

    [Header("Melee Attack")]
    public int attackDamage = 10;
    public float attackRange = 1.9f;         // 命中半径（建议 1.6~2.2）
    public float attackCooldown = 1.0f;
    public LayerMask playerMask;              // 只勾 Player 图层，避免误伤
    public Vector3 hitCenterOffset = new Vector3(0f, 1.0f, 0f); // 从敌人身上偏移一点（胸口高度）

    private float nextAttackTime = 0f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (agent != null)
        {
            agent.speed = patrolSpeed;
            GoNextPatrol();
        }
    }

    void Update()
    {
        if (!player || !agent) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= detectionRange)
        {
            // 追击
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);

            // 近战攻击（无前摇）
            if (dist <= attackRange && Time.time >= nextAttackTime)
            {
                TryMeleeHit();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            // 简单巡逻
            agent.speed = patrolSpeed;
            PatrolTick();
        }
    }

    void TryMeleeHit()
    {
        // 在敌人身前/身上一个球形范围内找玩家的碰撞体（不依赖玩家的 CharacterController 碰撞）
        Vector3 center = transform.position + hitCenterOffset;
        Collider[] hits = Physics.OverlapSphere(center, attackRange, playerMask, QueryTriggerInteraction.Collide);

        bool didHit = false;
        for (int i = 0; i < hits.Length; i++)
        {
            // 从命中的碰撞体向上找 Health（玩家通常把 Health 挂在根节点/父物体）
            var hp = hits[i].GetComponentInParent<Health>();
            if (hp != null && hp.isPlayer)  // 只对玩家生效，避免误伤自己/同伴
            {
                hp.TakeDamage(attackDamage);
                didHit = true;
                break; // 只打一次
            }
        }

        // 调试用：确认是否命中
        // Debug.Log(didHit ? "Melee hit player" : "Melee no hit");
    }

    // --- 巡逻（保留简单逻辑） ---
    void PatrolTick()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= 0.3f)
            GoNextPatrol();
    }

    void GoNextPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        agent.isStopped = false;
        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

#if UNITY_EDITOR
    // 可视化近战命中范围（编辑器里选中敌人可见）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = transform.position + hitCenterOffset;
        Gizmos.DrawWireSphere(center, attackRange);
    }
#endif
}
