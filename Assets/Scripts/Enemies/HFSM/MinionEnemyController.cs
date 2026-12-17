using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MinionEnemyController : EnemyController
{
    [Header("Melee Settings")]
    [Tooltip("Damage dealt per melee hit.")]
    [SerializeField] private int meleeDamage = 10;

    private bool hasAppliedDamage;
    private float damageRange;

    protected override void Awake()
    {
        attackRange = 6f;
        damageRange = 8f;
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

        int variant = Random.Range(1, 5);
        switch (variant)
        {
            case 1: animator.SetTrigger("MeleeAttack1"); break;
            case 2: animator.SetTrigger("MeleeAttack2"); break;
            case 3: animator.SetTrigger("MeleeAttack3"); break;
            case 4: animator.SetTrigger("MeleeAttack4"); break;
            default: animator.SetTrigger("MeleeAttack1"); break;
        }

        hasAppliedDamage = false;
    }

    public void MeleeHitEvent()
    {
        if (hasAppliedDamage)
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

        if (DistanceToPlayer() <= damageRange)
        {
            player.TakeDamage(meleeDamage);
            hasAppliedDamage = true;
        }
    }
}
