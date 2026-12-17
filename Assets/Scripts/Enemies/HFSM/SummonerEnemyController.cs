using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityHFSM;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class SummonerEnemyController : EnemyController
{
    [Header("Summoner Settings")]
    [SerializeField] private GameObject meleePrefab;
    [SerializeField] private float summonInterval = 5f;
    [SerializeField] private float summonRadius = 3f;
    [SerializeField] private int maxMinions = 3;

    protected override bool HasAttack => false;

    private float lastSummonTime;
    private bool hasSpawned;
    private readonly List<EnemyHealth> activeMinions = new List<EnemyHealth>();

    protected override void Awake()
    {
        base.Awake();
        lastSummonTime = Time.time;

        fsm.AddState("Summon",
            onEnter: state =>
            {
                if (agent != null) agent.isStopped = true;
                hasSpawned = false;
                lastSummonTime = Time.time;
                if (animator != null)
                {
                    animator.ResetTrigger("Summon");
                    animator.SetTrigger("Summon");
                }
            },
            onLogic: state => { },
            onExit: state => { if (agent != null) agent.isStopped = false; },
            canExit: state => hasSpawned,
            needsExitTime: true
        );

        fsm.AddTransition("Chase", "Summon",
            t => activeMinions.Count < maxMinions
                 && Time.time >= lastSummonTime + summonInterval
                 && (player == null || DistanceToPlayer() >= minChaseDistance)
        );
        fsm.AddTransition("Summon", "Chase",
            t => hasSpawned
        );
    }

    public void OnSummonEvent()
    {
        for (int i = activeMinions.Count - 1; i >= 0; i--)
        {
            if (activeMinions[i] == null)
                activeMinions.RemoveAt(i);
        }

        if (activeMinions.Count < maxMinions && meleePrefab != null)
        {
            Vector3 spawnPos = transform.position + Random.insideUnitSphere * summonRadius;
            spawnPos.y = transform.position.y;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(spawnPos, out hit, summonRadius * 2, NavMesh.AllAreas))
            {
                spawnPos = hit.position;
            }
            else
            {
                Debug.LogWarning($"[{name}] Could not find valid NavMesh position near {spawnPos} for minion. Spawning at summoner's position.");
                spawnPos = transform.position;
            }

            GameObject go = Instantiate(meleePrefab, spawnPos, Quaternion.identity);
            if (go.TryGetComponent<EnemyHealth>(out var eh))
            {
                activeMinions.Add(eh);
                eh.OnDeath += () =>
                {
                    if (activeMinions.Contains(eh))
                    {
                        activeMinions.Remove(eh);
                    }
                };

                if (WaveController.Instance != null && WaveController.Instance.IsWaveInProgress)
                {
                    WaveController.Instance.RegisterEnemySpawned();
                    eh.MarkAsRegisteredByWaveSystem();
                }
            }
        }
        else if (meleePrefab == null)
        {
            Debug.LogWarning($"[{name}] meleePrefab not assigned in SummonerEnemyController.");
        }

        hasSpawned = true;
    }

    protected override void AttackLogic() { }
}

