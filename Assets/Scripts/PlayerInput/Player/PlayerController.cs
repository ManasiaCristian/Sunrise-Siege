using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerController : MonoBehaviour
{
    private PlayerInputHandler inputHandler;
    private PlayerMovementController movement;
    private PlayerCameraController cameraCtrl;
    private PlayerAnimationController animCtrl;
    private PlayerHealth healthComponent;
    private PlayerSound playerSound;

    private bool isCurrentlyDead = false;
    [SerializeField] private float respawnDelay = 1.5f;
    [Tooltip("Assign an explicit Transform (e.g., an empty GameObject) where the player should respawn.")]
    [SerializeField] private Transform respawnPoint;

    private CharacterController characterController;


    [Header("Respawn Fade Settings")]
    [SerializeField] private GameObject loadingScreenCanvas;
    [SerializeField] private Image blackScreenImage;
    [SerializeField] private float fadeToBlackDuration = 0.5f;
    [SerializeField] private float fadeFromBlackDuration = 0.5f;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        movement = GetComponent<PlayerMovementController>();
        cameraCtrl = GetComponent<PlayerCameraController>();
        animCtrl = GetComponent<PlayerAnimationController>();
        healthComponent = GetComponent<PlayerHealth>();
        playerSound = GetComponent<PlayerSound>();

        if (movement != null)
        {
            characterController = movement.GetComponent<CharacterController>();
        }
        else
        {
            Debug.LogError("PlayerMovementController not found on Player. Respawn might not work correctly.");
        }

        if (healthComponent != null)
        {
            healthComponent.OnPlayerDied += HandlePlayerDeath;
        }

        if (loadingScreenCanvas != null)
        {
            loadingScreenCanvas.SetActive(false);
        }
        if (blackScreenImage != null)
        {
            Color c = blackScreenImage.color;
            c.a = 0f;
            blackScreenImage.color = c;
        }
        else
        {
            Debug.LogError("Black Screen Image not assigned in PlayerController for fading!");
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (respawnPoint == null)
        {
            GameObject initialRespawnGO = new GameObject($"{gameObject.name}_InitialRespawnPoint");
            initialRespawnGO.transform.position = transform.position;
            initialRespawnGO.transform.rotation = transform.rotation;
            respawnPoint = initialRespawnGO.transform;
        }
    }

    private void OnDestroy()
    {
        if (healthComponent != null)
        {
            healthComponent.OnPlayerDied -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (isCurrentlyDead) return;
        Die();
    }

    public void ApplyDamage(float damage)
    {
        if (healthComponent != null && healthComponent.IsAlive)
        {
            healthComponent.TakeDamage(damage);
        }
    }

    private void Die()
    {
        isCurrentlyDead = true;
        Debug.Log("Player Die() called.");

        playerSound?.PlayDeathSound();
        animCtrl?.PlayDeath();

        if (WaveController.Instance != null)
        {
            if (WaveController.Instance.CurrentWaveIndex != -1)
            {
                StartCoroutine(DeathAndRespawnSequence());
            }
        }
        else
        {

        }
    }

    private IEnumerator FadeImageToAlpha(Image image, float targetAlpha, float duration)
    {
        if (image == null) yield break;

        float startAlpha = image.color.a;
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            Color newColor = image.color;
            newColor.a = newAlpha;
            image.color = newColor;
            yield return null;
        }

        Color finalColor = image.color;
        finalColor.a = targetAlpha;
        image.color = finalColor;
    }

    private IEnumerator DeathAndRespawnSequence()
    {
        if (loadingScreenCanvas == null || blackScreenImage == null)
        {
            Debug.LogWarning("Loading screen canvas or black screen image not set. Skipping fade.");

            if (WaveController.Instance != null) WaveController.Instance.RestartCurrentWave();
            RespawnPlayer();
            yield return new WaitForSeconds(respawnDelay);
            isCurrentlyDead = false;
            yield break;
        }

        loadingScreenCanvas.SetActive(true);

        Color initialColor = blackScreenImage.color;
        initialColor.a = 0f;
        blackScreenImage.color = initialColor;

        Debug.Log("DeathAndRespawnSequence: Starting fade to black.");
        yield return StartCoroutine(FadeImageToAlpha(blackScreenImage, 1f, fadeToBlackDuration));

        Debug.Log("DeathAndRespawnSequence: Screen faded. Restarting wave and respawning player.");
        if (WaveController.Instance != null)
        {
            WaveController.Instance.RestartCurrentWave();
        }
        RespawnPlayer();

        Debug.Log($"DeathAndRespawnSequence: Waiting for {respawnDelay} seconds (screen black).");
        yield return new WaitForSecondsRealtime(respawnDelay);

        Debug.Log("DeathAndRespawnSequence: Starting fade from black.");
        yield return StartCoroutine(FadeImageToAlpha(blackScreenImage, 0f, fadeFromBlackDuration));

        loadingScreenCanvas.SetActive(false);

        isCurrentlyDead = false;
        Debug.Log("DeathAndRespawnSequence: Player is no longer dead. Respawn complete.");
    }


    private void RespawnPlayer()
    {
        healthComponent.ResetHealth();

        if (respawnPoint != null)
        {
            if (characterController != null)
            {
                characterController.enabled = false;
            }
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
            if (characterController != null)
            {
                characterController.enabled = true;
            }
        }


        if (animCtrl != null)
        {
            animCtrl.Revive();
        }
    }
}