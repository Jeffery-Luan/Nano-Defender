using UnityEngine;
using UnityEngine.AI;   // NavMeshAgent 在这里

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints;

    [Header("Behaviours")]
    public float detectRange = 12f;
    public float attackRange = 2f;

    private NavMeshAgent agent;
    private int patrolIndex;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!player)
        {
            Patrol();
            return;
        }

        float d = Vector3.Distance(transform.position, player.position);

        if (d <= detectRange)
        {
            // 追击
            agent.stoppingDistance = attackRange;
            agent.SetDestination(player.position);

            // 到达攻击距离可在此触发攻击
            // if (d <= attackRange) { ... }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= 0.25f)
        {
            agent.SetDestination(patrolPoints[patrolIndex].position);
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }
    }
}
