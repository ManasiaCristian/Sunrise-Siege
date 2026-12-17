using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameEnter : MonoBehaviour
{
    [System.Serializable]
    public class MessageData
    {
        public string message;
        public float duration = 2f;
        public Color color = Color.white;
        public float fontSize = 36f;
    }

    [Header("Loading Screen Elements")]
    [SerializeField] private GameObject loadingScreenCanvas;
    [SerializeField] private Animator loadingScreenAnimator;
    [SerializeField] private Animator textAnimator;

    [Header("Day/Night Elements")]
    [SerializeField] private GameObject Day;
    [SerializeField] private GameObject Night;

    [Header("Text Display")]
    [SerializeField] private TextMeshProUGUI topScreenText;
    [SerializeField] private List<MessageData> messages = new List<MessageData>();

    private int currentMessageIndex = 0;

    void Start()
    {
        loadingScreenCanvas.SetActive(true);
        loadingScreenAnimator.SetTrigger("Start");

        Day.SetActive(false);
        Night.SetActive(true);
    }

    public void TransitionEnd()
    {
        loadingScreenCanvas.SetActive(false);

        ShowNextMessage();
    }

    private void ShowNextMessage()
    {
        if (currentMessageIndex < messages.Count)
        {
            MessageData currentMessage = messages[currentMessageIndex];

            topScreenText.text = currentMessage.message;
            topScreenText.color = currentMessage.color;
            topScreenText.fontSize = currentMessage.fontSize;

            topScreenText.gameObject.SetActive(true);
            textAnimator.SetTrigger("Show");

            textAnimator.speed = 2f / currentMessage.duration;

            Invoke(nameof(HideCurrentMessage), currentMessage.duration);
        }
    }

    private void HideCurrentMessage()
    {
        topScreenText.gameObject.SetActive(false);
        currentMessageIndex++;

        textAnimator.speed = 1f;

        if (currentMessageIndex < messages.Count)
        {
            ShowNextMessage();
        }
    }
}