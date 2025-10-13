using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Ranges & Speeds")]
    public float detectionRange = 10f;
    public float chaseSpeed = 4f;
    public float patrolSpeed = 2f;
    public float attackRange = 2f;

    [Header("Attack")]
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float arriveTolerance = 0.5f;

    [Header("NavMesh Safety")]
    public float snapToNavMeshMaxDistance = 100f; // 建议调到 10~20
    public bool autoResnapIfOffMesh = true;      // 运行时若离网格会尝试重吸附
    public float resnapCooldown = 1.0f;

    private NavMeshAgent agent;
    private int patrolIndex = 0;
    private float nextAttackTime = 0f;
    private float nextResnapTime = 0f;

    private enum State { Patrol, Chase, Attack }
    private State state = State.Patrol;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        // 开局吸附
        TrySnapToNavMesh(snapToNavMeshMaxDistance);

        if (IsAgentUsable())
        {
            agent.isStopped = false;
            agent.speed = patrolSpeed;
            GoToNextPatrol();
        }
    }

    void Update()
    {
        // 若此刻不在网格上，尝试定期重吸附
        if (!IsAgentUsable())
        {
            if (autoResnapIfOffMesh && Time.time >= nextResnapTime)
            {
                TrySnapToNavMesh(snapToNavMeshMaxDistance);
                nextResnapTime = Time.time + resnapCooldown;
            }
            return;
        }

        // 玩家引用失效：保持巡逻
        if (player == null)
        {
            state = State.Patrol;
            SafePatrol();
            return;
        }

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer <= attackRange)
            state = State.Attack;
        else if (distToPlayer <= detectionRange)
            state = State.Chase;
        else
            state = State.Patrol;

        switch (state)
        {
            case State.Patrol: SafePatrol(); break;
            case State.Chase:  SafeChase();  break;
            case State.Attack: SafeAttack(); break;
        }
    }

    // ---------------------------
    // 状态行为（安全写法）
    // ---------------------------
    void SafePatrol()
    {
        if (!IsAgentUsable()) return;

        agent.isStopped = false;
        agent.speed = patrolSpeed;

        float dist;
        if (!agent.pathPending && TryGetRemainingDistance(out dist))
        {
            if (dist < arriveTolerance)
                GoToNextPatrol();
        }
        else if (!agent.hasPath) // 启动时或路径丢失时，重新下一个点
        {
            GoToNextPatrol();
        }
    }

    void SafeChase()
    {
        if (!IsAgentUsable()) return;

        agent.isStopped = false;
        agent.speed = chaseSpeed;

        // 距离变化显著或每帧都可以设置；为稳妥先每帧设置
        TrySetDestination(player.position);
    }

    void SafeAttack()
    {
        if (!IsAgentUsable()) return;

        agent.isStopped = true;

        // 面向玩家
        Vector3 lookDir = (player.position - transform.position);
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(lookDir.normalized);

        if (Time.time >= nextAttackTime)
        {
            var playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void GoToNextPatrol()
    {
        if (!IsAgentUsable()) return;
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        // 确保目标点在NavMesh上，避免SetDestination失败
        int attempts = 0;
        while (attempts < patrolPoints.Length)
        {
            Vector3 target = patrolPoints[patrolIndex].position;
            if (TrySetDestination(target)) break;

            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            attempts++;
        }

        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    // ---------------------------
    // NavMesh 安全工具
    // ---------------------------
    bool IsAgentUsable()
    {
        if (agent == null) return false;
        if (!agent.isActiveAndEnabled) return false;
#if UNITY_2021_2_OR_NEWER
        if (!agent.isOnNavMesh) return false;
#endif
        return true;
    }

    bool TryGetRemainingDistance(out float distance)
    {
        distance = Mathf.Infinity;

        if (!IsAgentUsable()) return false;
        if (agent.pathPending) return false;
        if (!agent.hasPath) return false;
        if (agent.pathStatus == NavMeshPathStatus.PathInvalid) return false;

        distance = agent.remainingDistance;
        return true;
    }

    bool TrySetDestination(Vector3 target)
    {
        if (!IsAgentUsable()) return false;
        return agent.SetDestination(target);
    }

    bool TrySnapToNavMesh(float maxDistance)
    {
        if (agent == null) return false;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, maxDistance, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
            return true;
        }
        else
        {
            // 失败先禁用Agent，避免外部误用
            if (agent.enabled) agent.enabled = false;
            Debug.LogWarning($"{name}: Not on NavMesh and cannot snap within {maxDistance}m. NavMeshAgent disabled.");
            return false;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        // 画检测/攻击半径与巡逻点
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (patrolPoints != null)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (!patrolPoints[i]) continue;
                Gizmos.DrawWireSphere(patrolPoints[i].position, 0.3f);
                if (i + 1 < patrolPoints.Length && patrolPoints[i + 1])
                    Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[i + 1].position);
            }
        }
    }
#endif
}
