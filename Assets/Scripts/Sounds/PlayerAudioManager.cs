using UnityEngine;

public class PlayerAudioManager : MonoBehaviour
{
    public static PlayerAudioManager Instance { get; private set; }

    [Header("Player Action Sounds")]
    public AudioClip playerJumpSound;
    [Range(0f, 1f)] public float playerJumpVolume = 1.0f;

    [Header("Player Axe Combat Sounds")]
    [Tooltip("Sound for the player initiating an axe swing (e.g., effort, weapon readying).")]
    public AudioClip playerAxeSwingStartSound;
    [Range(0f, 1f)] public float playerAxeSwingStartVolume = 1.0f;
    [Tooltip("Sound for the axe swinging through the air (grounded). Triggered by Animation Event.")]
    public AudioClip playerAxeWhooshGroundedSound;
    [Range(0f, 1f)] public float playerAxeWhooshGroundedVolume = 1.0f;
    [Tooltip("Sound for the axe swinging through the air (mid-air). Triggered by Animation Event.")]
    public AudioClip playerAxeWhooshMidAirSound;
    [Range(0f, 1f)] public float playerAxeWhooshMidAirVolume = 1.0f;

    [Header("Player Wand Combat Sounds")]
    public AudioClip playerWandEquipSound;
    [Range(0f, 1f)] public float playerWandEquipVolume = 1.0f;
    public AudioClip playerWandFireSound;
    [Range(0f, 1f)] public float playerWandFireVolume = 1.0f;

    [Header("Player Health & Status Sounds")]
    public AudioClip playerTakeDamageSound;
    [Range(0f, 1f)] public float playerTakeDamageVolume = 1.0f;
    public AudioClip playerDeathSound;
    [Range(0f, 1f)] public float playerDeathVolume = 1.0f;
    [Tooltip("Sound played when player reaches full health.")]
    public AudioClip playerFullHealthSound;
    [Range(0f, 1f)] public float playerFullHealthVolume = 1.0f;

    [Header("Player Interaction Sounds")]
    public AudioClip playerInteractSound;
    [Range(0f, 1f)] public float playerInteractVolume = 1.0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public AudioClip GetPlayerJumpSound()
    {
        if (playerJumpSound == null) Debug.LogWarning("Player Jump Sound is not assigned in PlayerAudioManager.");
        return playerJumpSound;
    }
    public AudioClip GetPlayerAxeSwingStartSound()
    {
        if (playerAxeSwingStartSound == null) Debug.LogWarning("Player Axe Swing Start Sound is not assigned in PlayerAudioManager.");
        return playerAxeSwingStartSound;
    }
    public AudioClip GetPlayerAxeWhooshGroundedSound()
    {
        if (playerAxeWhooshGroundedSound == null) Debug.LogWarning("Player Axe Whoosh Grounded Sound is not assigned in PlayerAudioManager.");
        return playerAxeWhooshGroundedSound;
    }
    public AudioClip GetPlayerAxeWhooshMidAirSound()
    {
        if (playerAxeWhooshMidAirSound == null) Debug.LogWarning("Player Axe Whoosh Mid-Air Sound is not assigned in PlayerAudioManager.");
        return playerAxeWhooshMidAirSound;
    }
    public AudioClip GetPlayerWandEquipSound()
    {
        if (playerWandEquipSound == null) Debug.LogWarning("Player Wand Equip Sound is not assigned in PlayerAudioManager.");
        return playerWandEquipSound;
    }
    public AudioClip GetPlayerWandFireSound()
    {
        if (playerWandFireSound == null) Debug.LogWarning("Player Wand Fire Sound is not assigned in PlayerAudioManager.");
        return playerWandFireSound;
    }
    public AudioClip GetPlayerTakeDamageSound()
    {
        if (playerTakeDamageSound == null) Debug.LogWarning("Player Take Damage Sound is not assigned in PlayerAudioManager.");
        return playerTakeDamageSound;
    }
    public AudioClip GetPlayerDeathSound()
    {
        if (playerDeathSound == null) Debug.LogWarning("Player Death Sound is not assigned in PlayerAudioManager.");
        return playerDeathSound;
    }
    public AudioClip GetPlayerFullHealthSound()
    {
        if (playerFullHealthSound == null) Debug.LogWarning("Player Full Health Sound is not assigned in PlayerAudioManager.");
        return playerFullHealthSound;
    }
    public AudioClip GetPlayerInteractSound()
    {
        if (playerInteractSound == null) Debug.LogWarning("Player Interact Sound is not assigned in PlayerAudioManager.");
        return playerInteractSound;
    }
}