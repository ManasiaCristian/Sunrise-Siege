using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static GameEnter;

public class altarLogic : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float outerRadius = 5f;
    [SerializeField] private float innerRadius = 2f;
    [SerializeField] private string outerText = "ALTAR";
    [SerializeField] private string innerText = "Press F to interact.";
    [SerializeField] private TextMeshProUGUI textDisplay;

    [SerializeField] private GameObject border;
    [SerializeField] private GameObject Day;
    [SerializeField] private GameObject Night;

    [SerializeField] private GameObject loadingScreenCanvas;
    [SerializeField] private Animator loadingScreenAnimator;
    [SerializeField] private Animator textAnimator;
    [SerializeField] private TextMeshProUGUI topScreenText;
    [SerializeField] private List<MessageData> messagesWave = new List<MessageData>();
    private int currentMessageIndex = 0;

    [Header("Wave Controller Reference")]
    [SerializeField] private WaveController waveController;

    [Header("Player Position Reference")]
    [SerializeField] private Transform playerPosUp;

    private PlayerInputHandler inputHandler;
    private bool isInInnerRadius = false;
    private bool hasInteracted = false;


    private void Awake()
    {
        inputHandler = player.GetComponent<PlayerInputHandler>();
        if (inputHandler == null)
        {
            Debug.LogError("PlayerInputHandler not found on the player object!");
        }
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.InteractInput += OnInteract;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.InteractInput -= OnInteract;
        }
    }

    private void Update()
    {
        if (hasInteracted)
        {
            if (textDisplay != null) textDisplay.gameObject.SetActive(false);
            return;
        }

        if (player == null || textDisplay == null) return; 

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= outerRadius)
        {
            if (distance <= innerRadius)
            {
                textDisplay.text = innerText;
                isInInnerRadius = true;
            }
            else
            {
                textDisplay.text = outerText;
                isInInnerRadius = false;
            }
            textDisplay.gameObject.SetActive(true);
        }
        else
        {
            textDisplay.gameObject.SetActive(false);
            isInInnerRadius = false;
        }
    }

    private void OnInteract()
    {
        if (isInInnerRadius && !hasInteracted)
        {
            Debug.Log("Interacted with the altar!");
            hasInteracted = true;

            if (textDisplay != null) textDisplay.gameObject.SetActive(false);

            if (GameMusicController.Instance != null)
            {
                GameMusicController.Instance.FadeOutCurrentMusic();
            }

            if (loadingScreenCanvas != null) loadingScreenCanvas.SetActive(true);
            if (player != null && playerPosUp != null)
            {
                CharacterController characterController = player.GetComponent<CharacterController>();
                if (characterController != null)
                {
                    characterController.enabled = false;
                    player.position = playerPosUp.position;
                    characterController.enabled = true;
                }
                else
                {
                    player.position = playerPosUp.position;
                }
                Debug.Log($"Player moved to position: {playerPosUp.position}");
            }

            if (border != null) border.SetActive(true);
            if (loadingScreenAnimator != null) loadingScreenAnimator.SetTrigger("StartToWave");
            if (Night != null) Night.SetActive(false);
            if (Day != null) Day.SetActive(true);
        }
    }

    public void TransitionEndToWave()
    {
        Debug.Log("Altar transition animation ended. Hiding loading screen, showing messages.");
        if (loadingScreenCanvas != null) loadingScreenCanvas.SetActive(false);
        ShowNextMessage();
    }

    private void ShowNextMessage()
    {
        if (currentMessageIndex < messagesWave.Count)
        {
            if (topScreenText == null || textAnimator == null)
            {
                Debug.LogError("topScreenText or textAnimator not assigned in altarLogic!");
                StartFirstWave();
                return;
            }

            MessageData currentMessage = messagesWave[currentMessageIndex];
            Debug.Log($"Displaying altar message {currentMessageIndex + 1}/{messagesWave.Count}: {currentMessage.message}");

            topScreenText.text = currentMessage.message;
            topScreenText.color = currentMessage.color;
            topScreenText.fontSize = currentMessage.fontSize;

            topScreenText.gameObject.SetActive(true);
            textAnimator.SetTrigger("Show");
            textAnimator.speed = 2f / currentMessage.duration;

            Invoke(nameof(HideCurrentMessageAndProceed), currentMessage.duration);
        }
        else
        {
            StartFirstWave();
        }
    }

    private void HideCurrentMessageAndProceed()
    {
        if (topScreenText != null) topScreenText.gameObject.SetActive(false);
        if (textAnimator != null) textAnimator.speed = 1f;

        currentMessageIndex++;

        if (currentMessageIndex < messagesWave.Count)
        {
            ShowNextMessage();
        }
        else
        {
            StartFirstWave();
        }
    }

    private void StartFirstWave()
    {
        Debug.Log("Altar messages complete. Starting first wave via WaveController.");
        if (waveController != null)
        {
            waveController.StartWave(0);
        }
        else
        {
            Debug.LogError("WaveController not assigned in altarLogic!");
        }
    }
}