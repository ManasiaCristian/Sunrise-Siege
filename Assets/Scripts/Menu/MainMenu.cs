using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Audio")]
    [Tooltip("Sound to play when a UI button is clicked. Assign this in the Inspector.")]
    [SerializeField] private AudioClip buttonClickSound;
    [Range(0f, 1f)]
    [SerializeField] private float buttonClickVolume = 0.7f;

    [Header("Loading Screen Elements")]
    [SerializeField] private GameObject loadingScreenCanvas;

    [Header("Loading Settings")]
    [SerializeField] private float minimumLoadTime = 2.0f;

    [SerializeField] private Animator loadingScreenAnimator;

    private MainMenuMusicPlayer menuMusicPlayer;
    private AudioSource uiAudioSource;

    void Awake()
    {
        menuMusicPlayer = GetComponent<MainMenuMusicPlayer>();
        if (menuMusicPlayer == null)
        {
            Debug.LogWarning("MainMenuMusicPlayer component not found on " + gameObject.name + ". Menu music will not play/fade.", this);
        }

        AudioSource[] allAudioSources = GetComponents<AudioSource>();
        if (menuMusicPlayer != null && menuMusicPlayer.audioSource != null)
        {
            foreach (AudioSource source in allAudioSources)
            {
                if (source != menuMusicPlayer.audioSource)
                {
                    uiAudioSource = source;
                    break;
                }
            }
        }

        if (uiAudioSource == null)
        {
            if (allAudioSources.Length > 0 && (menuMusicPlayer == null || menuMusicPlayer.audioSource == null))
            {
                uiAudioSource = allAudioSources[0];
            }
            else
            {
                Debug.LogWarning("No dedicated AudioSource for UI sounds on " + gameObject.name + ". Adding a new one for UI.", this);
                uiAudioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        if (uiAudioSource != null)
        {
            uiAudioSource.playOnAwake = false;
            uiAudioSource.loop = false;
            uiAudioSource.spatialBlend = 0f;

            if (menuMusicPlayer == null || uiAudioSource != menuMusicPlayer.audioSource)
            {
                uiAudioSource.volume = 1f;
            }
        }
        else
        {
            Debug.LogError("Failed to initialize uiAudioSource on " + gameObject.name, this);
        }
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null && uiAudioSource != null)
        {
            uiAudioSource.PlayOneShot(buttonClickSound, buttonClickVolume);
        }
        else
        {
            if (buttonClickSound == null) Debug.LogWarning("Button Click Sound is not assigned in MainMenu script's Inspector on " + gameObject.name);
            if (uiAudioSource == null) Debug.LogWarning("UI AudioSource not available/assigned for button clicks on " + gameObject.name);
        }
    }

    public void ExitButton()
    {
        PlayButtonClickSound();
        Debug.Log("Exit button pressed");
        StartCoroutine(QuitAfterDelay(buttonClickSound != null ? buttonClickSound.length * buttonClickVolume : 0.3f));
    }

    private IEnumerator QuitAfterDelay(float delay)
    {
        float actualDelay = delay;
        if (menuMusicPlayer != null && menuMusicPlayer.fadeOutDuration > delay)
        {
        }

        yield return new WaitForSecondsRealtime(actualDelay);
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void StartGame()
    {
        PlayButtonClickSound();

        if (menuMusicPlayer != null)
        {
            menuMusicPlayer.StartFadeOutMusic();
        }

        if (loadingScreenCanvas != null)
        {
            loadingScreenCanvas.SetActive(true);
            if (loadingScreenAnimator != null) loadingScreenAnimator.SetTrigger("Start");
            if (!Application.isEditor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        else
        {
            Debug.LogError("MainMenu: Loading Screen Canvas is not assigned in the Inspector on " + gameObject.name);
        }

        StartCoroutine(LoadLevelAsync("Game"));
    }

    IEnumerator LoadLevelAsync(string levelToLoad)
    {
        float musicFadeTime = 0f;
        if (menuMusicPlayer != null)
        {
            musicFadeTime = menuMusicPlayer.fadeOutDuration;
        }

        float actualWaitTime = Mathf.Max(minimumLoadTime, musicFadeTime);

        Debug.Log($"LoadLevelAsync: Waiting for {actualWaitTime} seconds (min load: {minimumLoadTime}, music fade: {musicFadeTime}).");

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelToLoad);
        loadOperation.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (!loadOperation.isDone)
        {
            elapsedTime += Time.unscaledDeltaTime;
            if (loadOperation.progress >= 0.9f && elapsedTime >= actualWaitTime)
            {
                break;
            }
            yield return null;
        }

        Debug.Log("LoadLevelAsync: Allowing scene activation.");
        loadOperation.allowSceneActivation = true;
    }
}