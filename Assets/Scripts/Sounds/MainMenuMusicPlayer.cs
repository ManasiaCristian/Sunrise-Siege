using UnityEngine;
using System.Collections;

public class MainMenuMusicPlayer : MonoBehaviour
{
    [Header("Music Settings")]
    [Tooltip("The music clip to play in the main menu.")]
    public AudioClip menuMusicClip;

    [Tooltip("The AudioSource component that will play the music. Should be on this GameObject.")]
    public AudioSource audioSource;

    [Range(0f, 1f)]
    [Tooltip("Volume for the menu music.")]
    public float musicVolume = 0.5f;

    [Header("Fade Settings")]
    [Tooltip("How long the music should take to fade out when transitioning scenes (in seconds).")]
    public float fadeOutDuration = 1.0f;

    private Coroutine fadeMusicCoroutine;
    private bool isFadingOut = false;

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogWarning("No AudioSource found on " + gameObject.name + " for MainMenuMusicPlayer. Adding one.", this);
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
    }

    void Start()
    {
        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        if (menuMusicClip == null)
        {
            Debug.LogError("Menu Music Clip is not assigned in MainMenuMusicPlayer.", this);
            return;
        }

        if (isFadingOut)
        {
            Debug.Log("PlayMenuMusic called while fading out. Ignoring.");
            return;
        }

        if (!audioSource.isPlaying || audioSource.clip != menuMusicClip)
        {
            audioSource.clip = menuMusicClip;
            audioSource.volume = musicVolume;
            audioSource.Play();
            Debug.Log("Playing Main Menu Music: " + menuMusicClip.name);
        }
    }

    public void StartFadeOutMusic()
    {
        if (isFadingOut) return;

        if (fadeMusicCoroutine != null)
        {
            StopCoroutine(fadeMusicCoroutine);
        }

        if (audioSource.isPlaying && audioSource.clip == menuMusicClip && audioSource.loop)
        {
            isFadingOut = true;
            fadeMusicCoroutine = StartCoroutine(FadeOutCore(fadeOutDuration));
        }
        else if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private IEnumerator FadeOutCore(float duration)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        Debug.Log($"Starting music fade out. Target clip: {menuMusicClip?.name}, Current clip: {audioSource.clip?.name}, Start volume: {startVolume}");

        while (timer < duration)
        {
            timer += Time.deltaTime;
            if (audioSource.clip == menuMusicClip && audioSource.isPlaying)
            {
                audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            }
            else
            {
                Debug.LogWarning("Menu music clip changed or stopped playing during fade. Exiting fade coroutine.");
                isFadingOut = false;
                fadeMusicCoroutine = null;
                yield break;
            }
            yield return null;
        }

        if (audioSource.clip == menuMusicClip)
        {
            audioSource.volume = 0f;
            audioSource.Stop();
            Debug.Log("Faded out and stopped Main Menu Music");
        }
        isFadingOut = false;
        fadeMusicCoroutine = null;
    }
}