using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class MonsterAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public MonsterAudio audioManager;

    // DRAG YOUR 'HitSensor' OBJECT HERE IN INSPECTOR
    public GameObject hitSensor;

    private NavMeshAgent agent;
    private Animator anim;

    [Header("AI Settings")]
    public float walkRadius = 10f;
    public float chaseDistance = 15f;
    public float attackDistance = 2.5f;
    public float patrolWaitTime = 2f;
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float attackCooldown = 2.0f;

    [Header("Attack Timing")]
    public float delayToFirstHit = 0.4f;   // Time until first hand hits
    public float delayToSecondHit = 0.5f;  // Time between first and second hit
    public float hitboxDuration = 0.1f;    // How long the hitbox stays active (keep small)

    private float attackTimer = 0f;
    public bool isAttacking = false;
    private bool wasChasing = false;

    // ... (Patrol Variables omitted for brevity, logic handles them below) ...
    private Vector3 patrolTarget;
    private float waitTimer = 0f;
    [Header("Patrol Settings")]
    public Transform mapCenter;
    public float mapSize = 100f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        if (audioManager == null) audioManager = GetComponent<MonsterAudio>();

        // Ensure the HitSensor starts OFF so it doesn't hurt us while walking
        if (hitSensor != null) hitSensor.SetActive(false);

        agent.updatePosition = true;
        agent.updateRotation = true;

        if (player == null && GameObject.FindGameObjectWithTag("Player"))
            player = GameObject.FindGameObjectWithTag("Player").transform;

        if (mapCenter == null)
        {
            GameObject centerObj = GameObject.Find("MapCenter");
            if (centerObj != null) mapCenter = centerObj.transform;
        }

        agent.speed = walkSpeed;
        ChoosePatrolPoint();
    }

    void Update()
    {
        if (player == null) return;

        if (attackTimer > 0) attackTimer -= Time.deltaTime;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackDistance)
        {
            AttackPlayerLogic();
        }
        else if (distanceToPlayer <= chaseDistance)
        {
            if (!wasChasing)
            {
                if (audioManager) audioManager.PlayScream();
                wasChasing = true;
            }
            ChasePlayer();
        }
        else
        {
            if (wasChasing) wasChasing = false;
            Patrol();
        }

        float currentSpeed = agent.velocity.magnitude;
        anim.SetFloat("Speed", currentSpeed);
        if (currentSpeed > 0.1f && !isAttacking) anim.speed = currentSpeed / agent.speed;
        else anim.speed = 1f;
    }

    // ... (Standard Patrol/Chase/ChoosePatrolPoint functions - keep your existing ones) ...
    void Patrol()
    { /* Keep your existing Patrol Logic */
        isAttacking = false;
        agent.speed = walkSpeed;
        agent.isStopped = false;
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= patrolWaitTime) ChoosePatrolPoint();
        }
    }
    void ChoosePatrolPoint()
    { /* Keep your existing Logic */
        Vector3 centerPoint = (mapCenter != null) ? mapCenter.position : transform.position;
        float searchRadius = (mapCenter != null) ? mapSize : walkRadius;
        for (int i = 0; i < 30; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * searchRadius;
            Vector3 randomPoint = centerPoint + new Vector3(randomCircle.x, 0, randomCircle.y);
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 50.0f, NavMesh.AllAreas))
            {
                patrolTarget = hit.position;
                agent.SetDestination(patrolTarget);
                waitTimer = 0f;
                return;
            }
        }
    }
    void ChasePlayer()
    { /* Keep your existing Logic */
        isAttacking = false;
        agent.speed = runSpeed;
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    // --- THE NEW ATTACK LOGIC ---
    void AttackPlayerLogic()
    {
        agent.velocity = Vector3.zero;
        agent.isStopped = true;
        isAttacking = true;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        if (attackTimer <= 0)
        {
            StartCoroutine(DoubleHitAttack());
            attackTimer = attackCooldown;
        }
    }

    IEnumerator DoubleHitAttack()
    {
        anim.SetTrigger("AttackTrig");

        // 1. Wait for "Left Hand" timing
        yield return new WaitForSeconds(delayToFirstHit);

        // Turn Hitbox ON (Hit 1)
        if (hitSensor != null) hitSensor.SetActive(true);

        // Wait briefly (duration of the hit)
        yield return new WaitForSeconds(hitboxDuration);

        // Turn Hitbox OFF
        if (hitSensor != null) hitSensor.SetActive(false);

        // 2. Wait for "Right Hand" timing
        yield return new WaitForSeconds(delayToSecondHit);

        // Turn Hitbox ON (Hit 2)
        if (hitSensor != null) hitSensor.SetActive(true);

        // Wait briefly
        yield return new WaitForSeconds(hitboxDuration);

        // Turn Hitbox OFF
        if (hitSensor != null) hitSensor.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}