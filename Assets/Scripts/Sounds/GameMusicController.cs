using UnityEngine;
using System.Collections;

public class GameMusicController : MonoBehaviour
{
    [Header("Audio Clips")]
    [Tooltip("Music to play when the game scene starts (e.g., exploration music).")]
    public AudioClip explorationMusic;
    [Tooltip("Music to play when the waves/combat start.")]
    public AudioClip waveMusic;

    [Header("AudioSource")]
    [Tooltip("The AudioSource to play the music. Assign or it will be added.")]
    public AudioSource audioSource;

    [Header("Fade Settings")]
    [Range(0f, 1f)]
    public float maxVolume = 0.5f;
    public float fadeInDuration = 2.0f;
    public float fadeOutDuration = 1.5f;

    private Coroutine currentFadeCoroutine;
    private AudioClip currentPlayingClip;

    public static GameMusicController Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0f;
    }

    void Start()
    {
        PlayMusicWithFadeIn(explorationMusic, "Exploration");
    }

    public void PlayMusicWithFadeIn(AudioClip clipToPlay, string clipNameForDebug = "Music")
    {
        if (clipToPlay == null)
        {
            Debug.LogWarning($"GameMusicController: {clipNameForDebug} clip is null. Cannot play.");
            return;
        }

        if (audioSource.isPlaying && audioSource.clip == clipToPlay && audioSource.volume > 0.01f)
        {
            Debug.Log($"GameMusicController: {clipNameForDebug} music ({clipToPlay.name}) is already playing and audible.");
            return;
        }

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        audioSource.clip = clipToPlay;
        currentPlayingClip = clipToPlay;
        audioSource.Play();
        currentFadeCoroutine = StartCoroutine(Fade(true, fadeInDuration, maxVolume));
        Debug.Log($"GameMusicController: Starting to play and fade in {clipNameForDebug} music ({clipToPlay.name}).");
    }

    public void FadeOutCurrentMusic(bool stopAfterFade = true)
    {
        if (!audioSource.isPlaying && audioSource.volume < 0.01f)
        {
            Debug.Log("GameMusicController: Music is already silent or not playing. No fade out needed.");
            return;
        }

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }
        currentFadeCoroutine = StartCoroutine(Fade(false, fadeOutDuration, 0f, stopAfterFade));
        Debug.Log("GameMusicController: Starting to fade out current music.");
    }

    private IEnumerator Fade(bool fadeIn, float duration, float targetVolume, bool stopWhenFadedOut = false)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        AudioClip clipAtFadeStart = audioSource.clip;

        while (timer < duration)
        {
            if (audioSource.clip != clipAtFadeStart && audioSource.clip != currentPlayingClip)
            {
                Debug.LogWarning("GameMusicController: Audio clip changed during fade. Stopping this fade coroutine.");
                currentFadeCoroutine = null;
                yield break;
            }

            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, timer / duration);
            yield return null;
        }

        audioSource.volume = targetVolume;

        if (!fadeIn && targetVolume == 0f && stopWhenFadedOut)
        {
            audioSource.Stop();
            Debug.Log($"GameMusicController: Faded out and stopped music ({clipAtFadeStart?.name}).");
        }
        else if (fadeIn)
        {
            Debug.Log($"GameMusicController: Faded in music ({clipAtFadeStart?.name}) to volume {targetVolume}.");
        }
        currentFadeCoroutine = null;
    }

    public void SwitchTrack(AudioClip newClip, bool fadeInNew = true, string clipNameForDebug = "Music")
    {
        FadeOutCurrentMusic(true);
        if (fadeInNew)
        {
            PlayMusicWithFadeIn(newClip, clipNameForDebug);
        }
        else
        {
            audioSource.clip = newClip;
            currentPlayingClip = newClip;
            audioSource.volume = maxVolume;
            audioSource.Play();
        }
    }
}