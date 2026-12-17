using UnityEngine;
using UnityEngine.AI;
using UnityHFSM;

[RequireComponent(typeof(EnemyHealth), typeof(NavMeshAgent), typeof(Animator))]
public abstract class EnemyController : MonoBehaviour
{
    protected StateMachine<string, string> fsm;
    protected NavMeshAgent agent;
    protected EnemyHealth healthComp;
    protected PlayerHealth player;
    protected Animator animator;

    [Header("Combat Settings")]
    [Tooltip("How close before this enemy can hit the player.")]
    [SerializeField] protected float attackRange = 2f;
    [Tooltip("Seconds between consecutive attacks.")]
    [SerializeField] protected float attackCooldown = 1f;

    [Header("Chase Settings")]
    [Tooltip("Don’t chase the player closer than this.")]
    [SerializeField] protected float minChaseDistance = 0f;

    [Header("Flee Settings")]
    [Tooltip("If player is closer than this, run away until this far.")]
    [SerializeField] protected float runAwayDistance = 0f;

    [Header("Sink Settings")]
    [Tooltip("Vertical speed at which the enemy sinks into the ground after dying.")]
    [SerializeField] private float sinkSpeed = 2f;
    [Tooltip("Time in seconds before the object is destroyed once sinking begins.")]
    [SerializeField] private float sinkDuration = 2f;

    private bool isSinking = false;
    private float sinkStartTime = 0f;

    private float originalSpeed;
    private bool isRunningAway;
    private float lastAttackTime;
    private bool spawnEventFired;

    private Vector3 randomFleeDir;

    protected virtual bool HasAttack => true;

    public float Health { get; protected set; }

    protected virtual void Awake()
    {
        if (!TryGetComponent<NavMeshAgent>(out agent))
            Debug.LogError($"[{name}] Missing NavMeshAgent");
        if (!TryGetComponent<EnemyHealth>(out healthComp))
            Debug.LogError($"[{name}] Missing EnemyHealth");
        if (!TryGetComponent<Animator>(out animator))
            Debug.LogError($"[{name}] Missing Animator");

        player = FindAnyObjectByType<PlayerHealth>();
        originalSpeed = agent != null ? agent.speed : 0f;

        Health = healthComp.GetMaxHealth();
        healthComp.OnDamaged += newHP => Health = newHP;
        healthComp.OnDeath += () => Health = 0f;
        healthComp.OnSpawn += () => spawnEventFired = true;

        fsm = new StateMachine<string, string>();

        fsm.AddState("Spawn",
            onEnter: state => { if (agent != null) agent.isStopped = true; spawnEventFired = false; },
            onLogic: state => { },
            onExit: state => { if (agent != null) agent.isStopped = false; },
            canExit: state => spawnEventFired,
            needsExitTime: true
        );

        fsm.AddState("Chase",
            onEnter: state => { if (agent != null) agent.isStopped = false; },
            onLogic: state =>
            {
                if (player == null || !player.IsAlive || agent == null || !agent.isOnNavMesh)
                {
                    if (agent != null) agent.isStopped = true;
                    return;
                }
                float dist = DistanceToPlayer();
                if (dist > minChaseDistance)
                    agent.SetDestination(player.Position);
                else
                    agent.isStopped = true;
            },
            onExit: state => { }
        );

        if (runAwayDistance > 0f)
        {
            fsm.AddState("RunAway",
                onEnter: state =>
                {
                    isRunningAway = true;
                    if (agent != null)
                    {
                        agent.isStopped = false;
                        agent.speed = originalSpeed * 0.5f;
                        Vector3 baseDir = (transform.position - player.Position).normalized;
                        float angle = Random.Range(-45f, 45f);
                        randomFleeDir = Quaternion.Euler(0, angle, 0) * baseDir;
                    }
                },
                onLogic: state =>
                {
                    if (player == null || !player.IsAlive || agent == null || !agent.isOnNavMesh) return;
                    Vector3 dest = transform.position + randomFleeDir * runAwayDistance;
                    agent.SetDestination(dest);
                },
                onExit: state =>
                {
                    isRunningAway = false;
                    if (agent != null)
                        agent.speed = originalSpeed;
                },
                canExit: state => DistanceToPlayer() >= runAwayDistance,
                needsExitTime: false
            );
            fsm.AddTransition("Chase", "RunAway", t => DistanceToPlayer() < runAwayDistance);
            fsm.AddTransition("RunAway", "Chase", t => DistanceToPlayer() >= runAwayDistance);
        }

        if (HasAttack)
        {
            fsm.AddState("Attack",
                onEnter: state => { if (agent != null) agent.isStopped = true; },
                onLogic: state =>
                {
                    if (Time.time >= lastAttackTime + attackCooldown)
                    {
                        AttackLogic();
                        lastAttackTime = Time.time;
                    }
                },
                onExit: state => { if (agent != null) agent.isStopped = false; },
                canExit: state => DistanceToPlayer() > attackRange || Health <= 0f,
                needsExitTime: false
            );
            fsm.AddTransition("Chase", "Attack", t => DistanceToPlayer() <= attackRange && Health > 0f);
            fsm.AddTransition("Attack", "Chase", t => DistanceToPlayer() > attackRange);
            if (runAwayDistance > 0f)
                fsm.AddTransition("Attack", "RunAway", t => DistanceToPlayer() < runAwayDistance, forceInstantly: true);
        }

        fsm.AddState("Die",
            onEnter: state =>
            {
                if (agent != null)
                {
                    agent.isStopped = true;
                    agent.enabled = false;
                }
                foreach (var col in GetComponentsInChildren<Collider>())
                    col.enabled = false;

                isSinking = true;
                sinkStartTime = Time.time;

                var rb = GetComponent<Rigidbody>();
                if (rb != null)
                    rb.isKinematic = true;
            },
            onLogic: state => { },
            onExit: state => { }
        );
        fsm.AddTransitionFromAny("Die", t => Health <= 0f, forceInstantly: true);
        fsm.AddTransition("Spawn", "Chase", t => true);

        fsm.SetStartState("Spawn");
    }

    protected virtual void Start() => fsm.Init();

    protected virtual void Update()
    {
        fsm.OnLogic();

        if (Health > 0f && !isRunningAway && player != null)
        {
            Vector3 look = player.Position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0f)
                transform.rotation = Quaternion.LookRotation(look);
        }

        if (agent != null && agent.isOnNavMesh)
        {
            Vector3 vel = agent.isStopped ? Vector3.zero : agent.velocity;
            Vector3 localVel = transform.InverseTransformDirection(vel);
            animator.SetFloat("VelocityX", localVel.x);
            animator.SetFloat("VelocityZ", localVel.z);
        }

        if (isSinking)
        {
            float drop = sinkSpeed * Time.deltaTime;
            transform.Translate(Vector3.down * drop, Space.World);

            if (Time.time >= sinkStartTime + sinkDuration)
            {
                Destroy(gameObject);
            }
        }
    }

    protected abstract void AttackLogic();

    protected float DistanceToPlayer()
    {
        return player == null ? float.PositiveInfinity : Vector3.Distance(transform.position, player.Position);
    }
}