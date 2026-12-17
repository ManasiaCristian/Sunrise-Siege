using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Regeneration Settings")]
    [Tooltip("Delay in seconds before health regeneration starts after taking damage.")]
    [SerializeField] private float regenDelay = 1.5f;
    [Tooltip("Amount of health regenerated per second.")]
    [SerializeField] private float healthPerSecondRegen = 5f;

    private float currentHealth;
    private Coroutine regenRoutine;
    private PlayerSound playerSound;

    public event Action<float, float> OnHealthChanged;
    public event Action OnPlayerDied;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0f;
    public Vector3 Position => transform.position;

    private void Awake()
    {
        playerSound = GetComponent<PlayerSound>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        playerSound?.PlayTakeDamageSound();

        if (regenRoutine != null)
        {
            StopCoroutine(regenRoutine);
            regenRoutine = null;
        }

        if (!IsAlive)
        {
            OnPlayerDied?.Invoke();
        }
        else if (currentHealth < maxHealth)
        {
            regenRoutine = StartCoroutine(RegenAfterDelayCoroutine());
        }
    }

    private IEnumerator RegenAfterDelayCoroutine()
    {
        yield return new WaitForSeconds(regenDelay);
        if (!IsAlive) yield break;


        while (currentHealth < maxHealth && IsAlive)
        {
            float healthToAddThisFrame = healthPerSecondRegen * Time.deltaTime;
            currentHealth = Mathf.Min(currentHealth + healthToAddThisFrame, maxHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            yield return null;
        }

        if (currentHealth >= maxHealth && IsAlive)
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            playerSound?.PlayFullHealthSound();
        }
        regenRoutine = null;
    }

    public void ResetHealth()
    {
        if (regenRoutine != null)
        {
            StopCoroutine(regenRoutine);
            regenRoutine = null;
        }

        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}