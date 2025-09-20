using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform[] patrolPoints;     // 巡逻点
    private int currentPatrolIndex = 0;
    private NavMeshAgent agent;

    public Transform player;             // 玩家目标
    public float detectionRange = 10f;   // 发现玩家的距离
    public float chaseSpeed = 5f;
    public float patrolSpeed = 2f;

    private enum State { Patrol, Chase }
    private State state = State.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        GoToNextPatrolPoint();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            state = State.Chase;
        }
        else if (state == State.Chase && distanceToPlayer > detectionRange * 1.5f)
        {
            // 玩家跑远，恢复巡逻
            state = State.Patrol;
            agent.speed = patrolSpeed;
            GoToNextPatrolPoint();
        }

        if (state == State.Patrol)
        {
            Patrol();
        }
        else if (state == State.Chase)
        {
            Chase();
        }
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPatrolPoint();
        }
    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        agent.destination = player.position;
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        agent.destination = patrolPoints[currentPatrolIndex].position;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }
}
