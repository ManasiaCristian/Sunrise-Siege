using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(AxeCooldownUI), typeof(PlayerMovementController))]
public class PlayerAxeController : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float damageAmount = 25f;
    [SerializeField] private float swingRange = 2f;
    [SerializeField] private float InstaKillThreshold = 0.75f;

    [Header("Hit-Pause")]
    [SerializeField] private HitPauseHandler hitPauseHandler;

    [Header("References")]
    [SerializeField] private Transform attackPoint;

    [Header("Axe Settings")]
    [SerializeField] private GameObject wandObject;
    [SerializeField] private GameObject axeObject;
    [SerializeField] private float axeDuration = 3f;
    [SerializeField] private float axeCooldown = 1.5f;
    [SerializeField] private float axeRefundMultiplier = 0.25f;

    private PlayerInputHandler inputHandler;
    private PlayerWandController wandController;
    private PlayerMovementController movementController;
    private AxeCooldownUI axeUI;

    private bool canSwingAxe = true;
    private bool isAxeDrawn = false;

    private float lastAxeTime = -Mathf.Infinity;

    private Coroutine axeCooldownRoutine;
    private Coroutine axeDrawRoutine;

    public event Action AxeSwingStarted;
    public event Action AxeSwingMidAirStarted;
    public bool IsAxeDrawn => isAxeDrawn;
    public Transform GetAttackPoint() => attackPoint;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        wandController = GetComponent<PlayerWandController>();
        movementController = GetComponent<PlayerMovementController>();
        axeUI = GetComponent<AxeCooldownUI>();

        if (inputHandler != null)
        {
            inputHandler.AxeSwingInput += OnAxeInput;
        }

        if (wandObject != null) wandObject.SetActive(true);
        if (axeObject != null) axeObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.AxeSwingInput -= OnAxeInput;
        }
        StopCoroutineSafely(ref axeDrawRoutine);
        StopCoroutineSafely(ref axeCooldownRoutine);
    }

    private void OnAxeInput()
    {
        if (!canSwingAxe)
        {
            axeUI?.TriggerCooldownBlink();
            return;
        }

        bool isMidAir = !movementController.IsGroundedRaw;

        canSwingAxe = false;
        StopCoroutineSafely(ref axeDrawRoutine);
        StopCoroutineSafely(ref axeCooldownRoutine);

        lastAxeTime = Time.time;
        axeUI?.OnSwingStarted();

        ToggleAxe(true);
        axeDrawRoutine = StartCoroutine(DrawAxeRoutine());
        axeCooldownRoutine = StartCoroutine(AxeCooldownRoutine(axeCooldown));

        if (!isMidAir)
        {
            AxeSwingStarted?.Invoke();
        }
        else
        {
            AxeSwingMidAirStarted?.Invoke();
        }
    }

    private IEnumerator AxeCooldownRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        canSwingAxe = true;
        axeCooldownRoutine = null;
    }

    private IEnumerator DrawAxeRoutine()
    {
        yield return new WaitForSeconds(axeDuration);
        ToggleAxe(false);
        wandController?.SignalWandEquipped();
    }

    private void ToggleAxe(bool isActive)
    {
        if (wandObject != null) wandObject.SetActive(!isActive);
        if (axeObject != null) axeObject.SetActive(isActive);
        isAxeDrawn = isActive;
    }

    public void ApplyAxeDamage(bool midAir)
    {
        StartCoroutine(ProcessAxeDamageCoroutine(midAir));
    }

    private IEnumerator ProcessAxeDamageCoroutine(bool midAir)
    {
        Collider[] hits = Physics.OverlapSphere(
            (attackPoint != null) ? attackPoint.position : transform.position,
            swingRange
        );
        bool enemyKilled = false;

        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                continue;

            var health = hit.GetComponent<EnemyHealth>();
            if (health == null)
                continue;

            float prevHealth = health.GetCurrentHealth();
            if (midAir && ((prevHealth / health.GetMaxHealth() <= InstaKillThreshold)))
            {
                health.TakeDamage(prevHealth);
            }
            else
            {
                health.TakeDamage(damageAmount);
            }

            if (health.GetCurrentHealth() <= 0f && prevHealth > 0f)
            {
                enemyKilled = true;
            }
        }

        if (enemyKilled)
        {
            if (hitPauseHandler != null)
            {
                hitPauseHandler.ExecuteHitPause();
            }
            RefundAxeCooldown();
        }

        yield return null;
    }

    private void RefundAxeCooldown()
    {
        StopCoroutineSafely(ref axeCooldownRoutine);
        float newCooldownDuration = axeCooldown * axeRefundMultiplier;
        axeCooldownRoutine = StartCoroutine(AxeCooldownRoutine(newCooldownDuration));
        lastAxeTime = Time.time - (axeCooldown * (1f - axeRefundMultiplier));
        axeUI?.OnCooldownRefreshed();
    }

    public float GetCooldownFraction()
    {
        if (canSwingAxe) return 1f;
        if (axeCooldown <= 0f) return 1f;
        return Mathf.Clamp01((Time.time - lastAxeTime) / axeCooldown);
    }

    private void StopCoroutineSafely(ref Coroutine routine)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
    }
}