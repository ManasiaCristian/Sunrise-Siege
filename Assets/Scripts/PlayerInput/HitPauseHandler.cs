using System.Collections;
using UnityEngine;

public class HitPauseHandler : MonoBehaviour
{
    [Range(0f, 1f)]
    public float timeScaleMultiplier = 0.2f;

    public float slowDuration = 1f;

    private bool isSlowed;
    private float originalTimeScale;
    private float originalFixedDeltaTime;

    private void Awake()
    {
        originalTimeScale = Time.timeScale;
        originalFixedDeltaTime = Time.fixedDeltaTime;
    }

    private void OnDisable()
    {
        ResetTimeScale();
    }

    private void OnDestroy()
    {
        ResetTimeScale();
    }

    public void ExecuteHitPause()
    {
        if (!isSlowed && gameObject.activeInHierarchy)
        {
            StartCoroutine(HitSlowCoroutine());
        }
    }

    private IEnumerator HitSlowCoroutine()
    {
        isSlowed = true;

        Time.timeScale = originalTimeScale * timeScaleMultiplier;
        Time.fixedDeltaTime = originalFixedDeltaTime * timeScaleMultiplier;

        yield return new WaitForSecondsRealtime(slowDuration);

        ResetTimeScale();
    }

    private void ResetTimeScale()
    {
        if (isSlowed)
        {
            Time.timeScale = originalTimeScale;
            Time.fixedDeltaTime = originalFixedDeltaTime;
            isSlowed = false;
        }
    }
}