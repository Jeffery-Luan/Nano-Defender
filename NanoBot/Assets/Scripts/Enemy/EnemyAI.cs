using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 10f;
    public float chaseSpeed = 4f;
    public float patrolSpeed = 2f;
    public float attackRange = 2f;
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;

    private NavMeshAgent agent;
    private int patrolIndex = 0;
    public Transform[] patrolPoints;

    private float nextAttackTime = 0f;

    private enum State { Patrol, Chase, Attack }
    private State state = State.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        GoToNextPatrol();
    }

    void Update()
    {
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer <= attackRange)
        {
            state = State.Attack;
        }
        else if (distToPlayer <= detectionRange)
        {
            state = State.Chase;
        }
        else
        {
            state = State.Patrol;
        }

        if (state == State.Patrol)
        {
            Patrol();
        }
        else if (state == State.Chase)
        {
            Chase();
        }
        else if (state == State.Attack)
        {
            Attack();
        }
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPatrol();
        }
    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Attack()
    {
        agent.SetDestination(transform.position); // 停止移动

        // 面向玩家
        Vector3 lookDir = (player.position - transform.position).normalized;
        lookDir.y = 0;
        transform.rotation = Quaternion.LookRotation(lookDir);

        if (Time.time >= nextAttackTime)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Enemy attacked player for " + attackDamage + " damage!");
            }
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void GoToNextPatrol()
    {
        if (patrolPoints.Length == 0) return;
        agent.destination = patrolPoints[patrolIndex].position;
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }
}
