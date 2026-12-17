using UnityEngine;

public class EnemySound : MonoBehaviour
{
    [Tooltip("Audio source to play sounds from this enemy.")]
    public AudioSource audioSource;

    private void Start()
    {
        if (audioSource == null)
        {
            Debug.LogError($"AudioSource is not assigned on {gameObject.name}. Please assign an AudioSource component.", this);
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogWarning($"No AudioSource found on {gameObject.name}, adding one.", this);
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        if (audioSource.spatialBlend == 0f && audioSource.playOnAwake)
        {
            audioSource.spatialBlend = 1.0f;
        }


        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found in the scene. Make sure an AudioManager object exists and is active.", this);
        }
    }

    public void LeftFootstepEvent()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetEnemyLeftFootstepSound(), AudioManager.Instance.enemyLeftFootstepVolume, "Left Footstep");
    }

    public void RightFootstepEvent()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetEnemyRightFootstepSound(), AudioManager.Instance.enemyRightFootstepVolume, "Right Footstep");
    }

    public void OnAimComplete()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetArcherArrowShootSound(), AudioManager.Instance.archerArrowShootVolume, "Archer Arrow Shoot");
    }
    public void ShowIndicator()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetArcherPrepareSound(), AudioManager.Instance.archerPrepareVolume, "Archer Prepare");
    }

    public void sword1()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSword1Sound(), AudioManager.Instance.sword1Volume, "Sword 1");
    }

    public void sword2()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSword2Sound(), AudioManager.Instance.sword2Volume, "Sword 2");
    }

    public void sword3()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSword3Sound(), AudioManager.Instance.sword3Volume, "Sword 3");
    }

    public void sword4()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSword4Sound(), AudioManager.Instance.sword4Volume, "Sword 4");
    }


    public void CastEvent()
    {
        if (AudioManager.Instance == null) return;
        int randomIndex = Random.Range(1, 4);
        AudioClip clip = null;
        float volume = 1.0f;
        string debugName = "Magic Cast";

        switch (randomIndex)
        {
            case 1:
                clip = AudioManager.Instance.GetMagicCast1Sound();
                volume = AudioManager.Instance.magicCast1Volume;
                debugName = "Magic Cast 1";
                break;
            case 2:
                clip = AudioManager.Instance.GetMagicCast2Sound();
                volume = AudioManager.Instance.magicCast2Volume;
                debugName = "Magic Cast 2";
                break;
            case 3:
                clip = AudioManager.Instance.GetMagicCast3Sound();
                volume = AudioManager.Instance.magicCast3Volume;
                debugName = "Magic Cast 3";
                break;
        }
        if (clip != null)
        {
            PlaySound(clip, volume, debugName);
        }
        else
        {
            Debug.LogWarning($"No clip found for {debugName} (random index {randomIndex})", this);
        }
    }

    public void OnSummonEvent()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSummonerOnSummonSound(), AudioManager.Instance.summonerOnSummonVolume, "Summoner On Summon");
    }

    public void OnSummoning()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSummonerOnSummoningSound(), AudioManager.Instance.summonerOnSummoningVolume, "Summoner On Summoning");
    }

    public void OnPop()
    {
        if (AudioManager.Instance == null) return;
        PlaySound(AudioManager.Instance.GetSummonerOnPopSound(), AudioManager.Instance.summonerOnPopVolume, "Summoner On Pop");
    }

    private void PlaySound(AudioClip clip, float volumeScale, string soundNameForDebug)
    {
        if (AudioManager.Instance == null && clip != null)
        {
            Debug.LogWarning($"AudioManager not available to play {soundNameForDebug} sound on {gameObject.name}. This check might be redundant if clip is passed directly.", this);
        }

        if (clip == null)
        {
            return;
        }
        if (audioSource == null)
        {
            Debug.LogError($"AudioSource is missing or not assigned on {gameObject.name}, cannot play {soundNameForDebug} sound.", this);
            return;
        }

        audioSource.PlayOneShot(clip, volumeScale);
    }
}