using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDelay = 3f;

    [Header("Death Settings")]
    [SerializeField] private float deathDelay = 2f;

    private float currentHealth;
    private Animator animator;
    private bool isRegisteredWithWaveController = false;

    public event Action OnSpawn;
    public event Action<float> OnDamaged;
    public event Action OnDeath;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        StartCoroutine(HandleSpawn());
    }

    private IEnumerator HandleSpawn()
    {
        yield return new WaitForSeconds(spawnDelay);
        OnSpawn?.Invoke();
        if (animator != null)
            animator.SetTrigger("Spawn");
    }

    public void MarkAsRegisteredByWaveSystem()
    {
        isRegisteredWithWaveController = true;
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);

        if (animator != null)
            animator.SetTrigger("Hurt");

        OnDamaged?.Invoke(currentHealth);

        if (currentHealth <= 0f)
        {
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        OnDeath?.Invoke();
        TryDeregisterFromWaveController();
        TryDisableAnimatorLayer();

        if (animator != null)
            animator.SetTrigger("Dead");

        yield return new WaitForSeconds(deathDelay);
        Destroy(gameObject);
    }

    private void TryDeregisterFromWaveController()
    {
        if (isRegisteredWithWaveController && WaveController.Instance != null)
        {
            WaveController.Instance.RegisterEnemyDefeated();
            isRegisteredWithWaveController = false;
        }
    }

    private void OnDestroy()
    {
        TryDeregisterFromWaveController();
    }

    private void TryDisableAnimatorLayer()
    {
        if (animator == null || string.IsNullOrEmpty("Attack"))
        {
            return;
        }

        int layerIndex = animator.GetLayerIndex("Attack");
        if (layerIndex != -1)
        {
            animator.SetLayerWeight(layerIndex, 0f);
        }
    }

    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;

    public void SetMaxHealth(float newMax)
    {
        maxHealth = newMax;
        currentHealth = maxHealth;
    }

    public float GetSpawnDelay() => spawnDelay;
}