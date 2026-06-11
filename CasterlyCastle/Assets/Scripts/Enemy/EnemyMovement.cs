using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [Header("Targets")]
    public Transform intermediateTarget;
    public Transform defaultTarget;
    public Transform player;

    [Header("Progress")]
    public static bool gateOpened = false;
    private bool passedGate = false;

    private NavMeshAgent agent;
    private Animator animator;
    private Enemy enemy;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float movementThreshold = 0.1f;

    [Header("Target Movement")]
    [SerializeField] private float targetStopDistance = 2f;
    [SerializeField] private float intermediateReachDistance = 1.5f;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip footstepSound;

    public enum EnemyState { Default, Chase, Attack }
    private EnemyState currentState = EnemyState.Default;

    private bool reachedIntermediateTarget = false;
    private float lastAttackTime = -Mathf.Infinity;

    private Transform currentCombatTarget;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        enemy = GetComponent<Enemy>();

        agent.updateRotation = false;

        if (audioSource != null && footstepSound != null)
        {
            audioSource.clip = footstepSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        if (enemy == null || enemy.IsDead)
            return;

        UpdateState();
        ExecuteState();

        HandleRotation();
        HandleAnimation();
        HandleFootsteps();
    }

    public void MarkGatePassed()
    {
        passedGate = true;
    }

    private void UpdateState()
    {
        float distToPlayer = player != null
            ? Vector3.Distance(transform.position, player.position)
            : Mathf.Infinity;

        Transform envTarget = GetCurrentEnvironmentalTarget();

        if (!passedGate && !gateOpened)
        {
            currentCombatTarget = envTarget;
        }
        else if (distToPlayer <= detectionRange)
        {
            currentCombatTarget = player;
        }
        else
        {
            currentCombatTarget = envTarget;
        }

        float distToCurrentTarget = Mathf.Infinity;

        if (currentCombatTarget != null)
        {
            if (currentCombatTarget == player)
            {
                distToCurrentTarget = distToPlayer;
            }
            else
            {
                distToCurrentTarget = (agent.hasPath && !agent.pathPending)
                    ? agent.remainingDistance
                    : Vector3.Distance(transform.position, currentCombatTarget.position);
            }
        }

        switch (currentState)
        {
            case EnemyState.Default:
                if (currentCombatTarget == player)
                {
                    TransitionTo(EnemyState.Chase);
                }
                else if (currentCombatTarget != null &&
                         distToCurrentTarget <= attackRange &&
                         HasHealth(currentCombatTarget))
                {
                    TransitionTo(EnemyState.Attack);
                }
                break;

            case EnemyState.Chase:
                if (currentCombatTarget != player)
                    TransitionTo(EnemyState.Default);
                else if (distToPlayer <= attackRange)
                    TransitionTo(EnemyState.Attack);
                break;

            case EnemyState.Attack:
                if (currentCombatTarget == null || distToCurrentTarget > attackRange)
                {
                    if (currentCombatTarget == player)
                        TransitionTo(EnemyState.Chase);
                    else
                        TransitionTo(EnemyState.Default);
                }
                break;
        }
    }

    private void ExecuteState()
    {
        switch (currentState)
        {
            case EnemyState.Default:
                HandleDefaultMovement();
                break;

            case EnemyState.Chase:
                if (player != null)
                {
                    agent.stoppingDistance = 0f;
                    agent.SetDestination(player.position);
                }
                break;

            case EnemyState.Attack:
                agent.ResetPath();

                if (currentCombatTarget != null)
                    FaceTarget(currentCombatTarget);

                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    lastAttackTime = Time.time;

                    animator.ResetTrigger("Attack");
                    animator.SetTrigger("Attack");
                }
                break;
        }
    }

    private void HandleDefaultMovement()
    {
        if (!passedGate && !gateOpened)
        {
            if (!reachedIntermediateTarget && intermediateTarget != null)
            {
                agent.stoppingDistance = 0f;
                agent.SetDestination(intermediateTarget.position);

                float dist = GetFlatDistance(
                    transform.position,
                    intermediateTarget.position
                );

                if (dist <= intermediateReachDistance)
                    reachedIntermediateTarget = true;

                return;
            }

            agent.ResetPath();

            if (intermediateTarget != null)
                FaceTarget(intermediateTarget);

            return;
        }

        if (defaultTarget != null)
        {
            agent.stoppingDistance = targetStopDistance;
            agent.SetDestination(defaultTarget.position);
        }
    }

    private Transform GetCurrentEnvironmentalTarget()
    {
        if (gateOpened || passedGate)
        {
            if (defaultTarget != null)
                return defaultTarget;
        }

        if (!reachedIntermediateTarget && intermediateTarget != null)
            return intermediateTarget;

        if (defaultTarget != null)
            return defaultTarget;

        return null;
    }

    private bool HasHealth(Transform target)
    {
        if (target == player) return true;
        return target.GetComponent<TargetHealth>() != null ||
            target.GetComponent<GateAttackTarget>() != null;
    }

    public void OnAttackHit()
    {
        if (currentCombatTarget == null)
            return;

        float dist = GetFlatDistance(
            transform.position,
            currentCombatTarget.position
        );

        if (dist <= attackRange)
        {
            if (currentCombatTarget == player)
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                playerHealth?.TakeDamage(enemy.attackDamage);
            }
            else
            {
                GateAttackTarget gateAttackTarget =
                    currentCombatTarget.GetComponent<GateAttackTarget>();

                if (gateAttackTarget != null &&
                    gateAttackTarget.gateHealth != null)
                {
                    gateAttackTarget.gateHealth.TakeDamage(enemy.attackDamage);
                    return;
                }

                TargetHealth targetHealth =
                    currentCombatTarget.GetComponent<TargetHealth>();

                if (targetHealth != null)
                {
                    targetHealth.TakeDamage(enemy.attackDamage);
                }
            }
        }
    }

    private float GetFlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private void TransitionTo(EnemyState newState)
    {
        currentState = newState;
    }

    private void HandleRotation()
    {
        Vector3 direction =
            currentState == EnemyState.Attack && currentCombatTarget != null
                ? currentCombatTarget.position - transform.position
                : agent.velocity;

        if (direction.magnitude > 0.1f)
        {
            direction.y = 0f;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void FaceTarget(Transform t)
    {
        if (t == null) return;

        Vector3 dir = t.position - transform.position;
        dir.y = 0f;

        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void HandleAnimation()
    {
        if (animator == null) return;

        float speed = agent.velocity.magnitude;
        animator.SetBool("isMoving", speed > movementThreshold);
    }

    private void HandleFootsteps()
    {
        if (audioSource == null || footstepSound == null)
            return;

        bool isMoving =
            agent.velocity.magnitude > movementThreshold &&
            !agent.isStopped;

        if (isMoving)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}