using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSound : MonoBehaviour
{
    [Tooltip("Audio source to play sounds from this player.")]
    public AudioSource audioSource;

    private void Start()
    {
        if (audioSource == null)
        {
            Debug.LogError($"AudioSource is not assigned on {gameObject.name} (PlayerSound). Please assign an AudioSource component.", this);
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogWarning($"No AudioSource found on {gameObject.name} (PlayerSound), adding one.", this);
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        if (audioSource.spatialBlend == 0f && audioSource.playOnAwake)
        {
            audioSource.spatialBlend = 1.0f;
        }

        if (PlayerAudioManager.Instance == null)
        {
            Debug.LogError("PlayerAudioManager instance not found in the scene. Make sure a PlayerAudioManager object exists and is active.", this);
        }
    }

    public void PlayJumpSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerJumpSound(), PlayerAudioManager.Instance.playerJumpVolume, "Player Jump");
    }


    public void PlayAxeSwingStartSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerAxeSwingStartSound(), PlayerAudioManager.Instance.playerAxeSwingStartVolume, "Player Axe Swing Start");
    }

    public void PlayAxeWhooshGroundedSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerAxeWhooshGroundedSound(), PlayerAudioManager.Instance.playerAxeWhooshGroundedVolume, "Player Axe Whoosh Grounded");
    }

    public void PlayAxeWhooshMidAirSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerAxeWhooshMidAirSound(), PlayerAudioManager.Instance.playerAxeWhooshMidAirVolume, "Player Axe Whoosh Mid-Air");
    }

    public void WandEquipReadyAnimEvent()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerWandEquipSound(), PlayerAudioManager.Instance.playerWandEquipVolume, "Player Wand Equip/Ready");
    }

    public void WandFireProjectileAnimEvent()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerWandFireSound(), PlayerAudioManager.Instance.playerWandFireVolume, "Player Wand Fire");
    }

    public void PlayTakeDamageSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerTakeDamageSound(), PlayerAudioManager.Instance.playerTakeDamageVolume, "Player Take Damage");
    }

    public void PlayDeathSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerDeathSound(), PlayerAudioManager.Instance.playerDeathVolume, "Player Death");
    }


    public void PlayFullHealthSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerFullHealthSound(), PlayerAudioManager.Instance.playerFullHealthVolume, "Player Full Health");
    }

    public void PlayInteractSound()
    {
        if (PlayerAudioManager.Instance == null) return;
        PlaySound(PlayerAudioManager.Instance.GetPlayerInteractSound(), PlayerAudioManager.Instance.playerInteractVolume, "Player Interact");
    }

    private void PlaySound(AudioClip clip, float volumeScale, string soundNameForDebug)
    {
        if (clip == null)
        {
            return;
        }
        if (audioSource == null)
        {
            Debug.LogError($"AudioSource is missing on {gameObject.name} (PlayerSound), cannot play {soundNameForDebug}.", this);
            return;
        }
        audioSource.PlayOneShot(clip, volumeScale);
    }
}