using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerWandController : MonoBehaviour
{

    [Header("UI (Wand)")]
    [SerializeField] private Image shotBar;
    [SerializeField] private GameObject manaBlinkObject;
    [SerializeField] private int blinkCount = 3;
    [SerializeField] private float blinkRate = 0.2f;
    [SerializeField] private float fillSmoothSpeed = 5f;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform attackPoint;

    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float maxRayDistance = 500f;
    [SerializeField] private float projectileLifetime = 5f;

    [Header("Ammo Settings")]
    [SerializeField] private int totalShots = 5;
    [SerializeField] private float shotCooldown = 1f;

    [Header("Regen Settings")]
    [SerializeField] private float regenDelayHigh = 1f;
    [SerializeField] private float regenDelayLow = 5f;
    [SerializeField] private float regenRate = 0.1f;

    private PlayerInputHandler inputHandler;
    private PlayerAxeController axeController;
    private int shotsRemaining;
    private float lastShotRequestTime;
    private float shotFillTarget;
    private Coroutine regenRoutine;
    private Coroutine manaBlinkRoutine;
    private bool isWandEquippedAndReady = true;

    public event Action WandEquipAnimationRequested;
    public event Action ShootAnimationRequested;

    public Transform GetAttackPoint() => attackPoint;


    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        axeController = GetComponent<PlayerAxeController>();

        shotsRemaining = totalShots;
        lastShotRequestTime = -Mathf.Infinity;
        shotFillTarget = 1f;
        shotBar.fillAmount = shotFillTarget;
        manaBlinkObject.SetActive(false);
        isWandEquippedAndReady = true;
    }

    private void OnDisable()
    {
        if (regenRoutine != null) StopCoroutine(regenRoutine);
        if (manaBlinkRoutine != null) StopCoroutine(manaBlinkRoutine);
        if (manaBlinkObject != null) manaBlinkObject.SetActive(false);
    }

    private void Update()
    {
        if (shotBar != null && !Mathf.Approximately(shotBar.fillAmount, shotFillTarget))
        {
            shotBar.fillAmount = Mathf.MoveTowards(
                shotBar.fillAmount, shotFillTarget, fillSmoothSpeed * Time.deltaTime
            );
        }

        if (inputHandler.FireHeld)
        {
            RequestShootAnimation();
        }
    }

    private void RequestShootAnimation()
    {
        if (!isWandEquippedAndReady) return;
        if (axeController != null && axeController.IsAxeDrawn) return;
        if (Time.time < lastShotRequestTime + shotCooldown) return;

        if (shotsRemaining <= 0)
        {
            if (manaBlinkObject != null && manaBlinkRoutine == null && gameObject.activeInHierarchy)
            {
                manaBlinkRoutine = StartCoroutine(BlinkUIObject(manaBlinkObject));
            }
            return;
        }

        lastShotRequestTime = Time.time;
        shotsRemaining--;
        shotFillTarget = (float)shotsRemaining / totalShots;

        ShootAnimationRequested?.Invoke();

        if (regenRoutine != null) StopCoroutine(regenRoutine);
        if (shotsRemaining < totalShots)
        {
            regenRoutine = StartCoroutine(RegenShots());
        }
    }

    public void PerformActualShot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        Vector3 dir = ray.direction;
        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            dir = (hit.point - attackPoint.position).normalized;
        }

        GameObject proj = Instantiate(projectilePrefab, attackPoint.position, Quaternion.LookRotation(dir));
        Destroy(proj, projectileLifetime);
        if (proj.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(dir * shootForce, ForceMode.Impulse);
        }
    }

    private IEnumerator RegenShots()
    {
        float pct = (float)shotsRemaining / totalShots;
        float delay = (pct > 0.25f) ? regenDelayHigh : regenDelayLow;
        yield return new WaitForSeconds(delay);

        while (shotsRemaining < totalShots)
        {
            shotsRemaining++;
            shotFillTarget = (float)shotsRemaining / totalShots;
            yield return new WaitForSeconds(regenRate);
        }
        regenRoutine = null;
    }

    private IEnumerator BlinkUIObject(GameObject uiObj)
    {
        for (int i = 0; i < blinkCount; i++)
        {
            if (uiObj == null) yield break;
            uiObj.SetActive(!uiObj.activeSelf);
            yield return new WaitForSeconds(blinkRate);
        }
        if (uiObj != null) uiObj.SetActive(false);
        manaBlinkRoutine = null;
    }

    public void RestoreAllShots()
    {
        shotsRemaining = totalShots;
        shotFillTarget = 1f;
        if (regenRoutine != null)
        {
            StopCoroutine(regenRoutine);
            regenRoutine = null;
        }
        if (shotBar != null) shotBar.fillAmount = 1f;
    }

    public void SignalWandEquipped()
    {
        isWandEquippedAndReady = false;
        WandEquipAnimationRequested?.Invoke();
    }

    public void WandNowReady()
    {
        isWandEquippedAndReady = true;
    }
}