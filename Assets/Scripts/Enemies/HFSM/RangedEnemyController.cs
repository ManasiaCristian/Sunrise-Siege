using UnityEngine;

public class RangedEnemyController : EnemyController
{
    [Header("Ranged Settings")]
    [Tooltip("Projectile prefab to shoot at the player.")]
    [SerializeField] private GameObject projectilePrefab;
    [Tooltip("Spawn point for projectiles.")]
    [SerializeField] private Transform projectileSpawnPoint;
    [Tooltip("Launch speed of the projectile.")]
    [SerializeField] private float projectileSpeed = 10f;

    [Header("Projectile Config")]
    [Tooltip("Lifetime of the projectile before destruction.")]
    [SerializeField] private float projectileLifetime = 5f;
    [Tooltip("Damage dealt by this projectile.")]
    [SerializeField] private float projectileDamage = 10f;

    private bool hasFired;

    protected override void Awake()
    {
        attackRange = 30f;
        attackCooldown = 1f;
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

        if (projectilePrefab == null)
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

        animator.SetTrigger("MagicAttack");
        hasFired = false;
    }

    public void CastEvent()
    {
        if (hasFired)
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
        hasFired = true;

        Vector3 spawnPos;
        if (projectileSpawnPoint != null)
        {
            spawnPos = projectileSpawnPoint.position;
        }
        else
        {
            spawnPos = transform.position;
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

        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(aimDir));
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = aimDir * projectileSpeed;
        }

        EnemyProjectileDamage pd = proj.GetComponent<EnemyProjectileDamage>();
        if (pd != null)
        {
            pd.SetDamage(projectileDamage);
        }
        Destroy(proj, projectileLifetime);
    }
}