using UnityEngine;

public class ArcherEnemyController : EnemyController
{
    [Header("Archer Settings")]
    [Tooltip("Arrow prefab to shoot at the player.")]
    [SerializeField] private GameObject arrowPrefab;
    [Tooltip("Speed at which the arrow is launched.")]
    [SerializeField] private float arrowSpeed = 12f;
    [Tooltip("Spawn point for arrows.")]
    [SerializeField] private Transform arrowSpawnPoint;
    [Tooltip("Height offset if no spawn point is set.")]
    [SerializeField] private float spawnHeightOffset = 1.5f;

    [Header("Attack Delay")]
    [Tooltip("Seconds between each shot attempt.")]
    [SerializeField] private float attackDelay = 4f;

    private bool hasAimed;
    private bool hasFired;

    protected override void Awake()
    {
        attackRange = 300f;
        attackCooldown = attackDelay;
        base.Awake();
    }

    protected override void AttackLogic()
    {
        if (runAwayDistance > 0f)
        {
            float dist = DistanceToPlayer();
            if (dist < runAwayDistance)
            {
                return;
            }
        }

        if (arrowPrefab == null)
        {
            return;
        }
        if (player == null)
        {
            return;
        }
        if (!player.IsAlive)
        {
            return;
        }

        Vector3 dir = player.Position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }

        animator.SetTrigger("ArrowAim");

        hasAimed = true;
        hasFired = false;
    }

    public void OnAimComplete()
    {
        if (hasAimed)
        {
            animator.SetTrigger("ArrowShoot");
            hasAimed = false;
        }
    }

    public void ArrowShoot()
    {
        if (hasFired)
        {
            return;
        }
        hasFired = true;

        Vector3 spawnPos;
        if (arrowSpawnPoint != null)
        {
            spawnPos = arrowSpawnPoint.position;
        }
        else
        {
            spawnPos = transform.position + Vector3.up * spawnHeightOffset;
        }

        Vector3 aimDir;
        if (player != null)
        {
            aimDir = (player.Position - spawnPos).normalized;
        }
        else
        {
            aimDir = transform.forward;
        }

        GameObject arrow = Instantiate(
            arrowPrefab,
            spawnPos,
            Quaternion.LookRotation(aimDir)
        );
        arrow.transform.Rotate(-90f, 0f, 0f, Space.Self);

        Rigidbody rb = arrow.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = aimDir * arrowSpeed;
        }
    }
}
