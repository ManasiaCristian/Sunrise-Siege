using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerAxeController))]
public class AxeCooldownUI : MonoBehaviour
{
    [SerializeField] private Image axeCooldownBar;
    [SerializeField] private Image axeBlinkCooldownBar; 
    [SerializeField] private GameObject axeBlinkObject;  
    [SerializeField] private int blinkCount = 3;
    [SerializeField] private float blinkRate = 0.2f;
    [SerializeField] private float fillSmoothSpeed = 5f;

    private PlayerAxeController axeController;
    private Coroutine blinkRoutine;

    private void Awake()
    {
        axeController = GetComponent<PlayerAxeController>();

        axeBlinkObject.SetActive(false);
        axeCooldownBar.fillAmount = 1f;
        axeBlinkCooldownBar.fillAmount = 1f;
    }

    private void Update()
    {
        if (axeController == null) return;

        float normalized = axeController.GetCooldownFraction();
        if (axeCooldownBar != null && !Mathf.Approximately(axeCooldownBar.fillAmount, normalized))
        {
            axeCooldownBar.fillAmount = Mathf.MoveTowards(
                axeCooldownBar.fillAmount, normalized, fillSmoothSpeed * Time.deltaTime
            );
        }
        if (axeBlinkCooldownBar != null && !Mathf.Approximately(axeBlinkCooldownBar.fillAmount, normalized))
        {
            axeBlinkCooldownBar.fillAmount = Mathf.MoveTowards(
                axeBlinkCooldownBar.fillAmount, normalized, fillSmoothSpeed * Time.deltaTime
            );
        }
    }

    public void TriggerCooldownBlink()
    {
        if (blinkRoutine == null)
        {
            blinkRoutine = StartCoroutine(BlinkCooldownIndicator());
        }
    }

    public void OnSwingStarted()
    {
        if (axeCooldownBar != null) axeCooldownBar.fillAmount = 0f;
        if (axeBlinkCooldownBar != null) axeBlinkCooldownBar.fillAmount = 0f;
    }

    public void OnCooldownRefreshed()
    {
        float normalized = axeController.GetCooldownFraction();
        if (axeCooldownBar != null) axeCooldownBar.fillAmount = normalized;
        if (axeBlinkCooldownBar != null) axeBlinkCooldownBar.fillAmount = normalized;
    }

    private IEnumerator BlinkCooldownIndicator()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            axeBlinkObject.SetActive(!axeBlinkObject.activeSelf);
            yield return new WaitForSeconds(blinkRate);
        }
        axeBlinkObject.SetActive(false);
        blinkRoutine = null;
    }
}