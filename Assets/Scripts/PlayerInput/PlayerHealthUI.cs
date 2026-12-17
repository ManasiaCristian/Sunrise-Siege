using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerHealth))]
public class HealthCooldownUI : MonoBehaviour
{
    [Header("Health Bars")]
    [SerializeField] private Image healthBar;
    [SerializeField] private Image healthBlinkCooldownBar;

    [Header("Blink Settings")]
    [SerializeField] private GameObject healthBlinkObject;
    [SerializeField] private int blinkCount = 3;
    [SerializeField] private float blinkRate = 0.2f;

    [Header("Fill Smoothness")]
    [SerializeField] private float fillSmoothSpeed = 5f;

    private PlayerHealth playerHealth;
    private float targetFill = 1f;
    private float lastFill = 1f;
    private Coroutine blinkRoutine;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandleHealthChanged;

        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        if (healthBlinkObject != null)
            healthBlinkObject.SetActive(false);

        blinkRoutine = null;
    }

    private void Start()
    {
        UpdateFill(playerHealth != null && playerHealth.MaxHealth > 0
            ? playerHealth.CurrentHealth / playerHealth.MaxHealth
            : 1f);
        if (healthBlinkObject != null) healthBlinkObject.SetActive(false);
    }

    private void Update()
    {
        UpdateBar(healthBar);
        UpdateBar(healthBlinkCooldownBar);
    }

    private void UpdateBar(Image bar)
    {
        if (bar != null && !Mathf.Approximately(bar.fillAmount, targetFill))
            bar.fillAmount = Mathf.MoveTowards(bar.fillAmount, targetFill, fillSmoothSpeed * Time.deltaTime);
    }

    private void HandleHealthChanged(float current, float max)
    {
        float fill = (max > 0) ? current / max : 0f;
        UpdateFill(fill);

        if (fill < lastFill && healthBlinkObject != null && blinkRoutine == null && gameObject.activeInHierarchy)
            blinkRoutine = StartCoroutine(BlinkHealthIndicator());

        lastFill = fill;
    }

    private void UpdateFill(float fill)
    {
        targetFill = fill;
        lastFill = fill;
        if (healthBar != null) healthBar.fillAmount = fill;
        if (healthBlinkCooldownBar != null) healthBlinkCooldownBar.fillAmount = fill;
    }

    private IEnumerator BlinkHealthIndicator()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            if (healthBlinkObject == null) yield break;
            healthBlinkObject.SetActive(!healthBlinkObject.activeSelf);
            yield return new WaitForSeconds(blinkRate);
        }
        if (healthBlinkObject != null) healthBlinkObject.SetActive(false);
        blinkRoutine = null;
    }
}
