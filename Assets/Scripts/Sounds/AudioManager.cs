using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Enemy Footstep Sounds")]
    public AudioClip enemyLeftFootstepSound;
    [Range(0f, 1f)] public float enemyLeftFootstepVolume = 1.0f;
    public AudioClip enemyRightFootstepSound;
    [Range(0f, 1f)] public float enemyRightFootstepVolume = 1.0f;

    [Header("Archer Sounds")]
    public AudioClip archerArrowShootSound;
    [Range(0f, 1f)] public float archerArrowShootVolume = 1.0f;
    public AudioClip archerPrepareSound;
    [Range(0f, 1f)] public float archerPrepareVolume = 1.0f;

    [Header("Melee Sounds")]
    public AudioClip sword1Sound;
    [Range(0f, 1f)] public float sword1Volume = 1.0f;
    public AudioClip sword2Sound;
    [Range(0f, 1f)] public float sword2Volume = 1.0f;
    public AudioClip sword3Sound;
    [Range(0f, 1f)] public float sword3Volume = 1.0f;
    public AudioClip sword4Sound;
    [Range(0f, 1f)] public float sword4Volume = 1.0f;

    [Header("Magic Sounds")]
    public AudioClip magicCast1Sound;
    [Range(0f, 1f)] public float magicCast1Volume = 1.0f;
    public AudioClip magicCast2Sound;
    [Range(0f, 1f)] public float magicCast2Volume = 1.0f;
    public AudioClip magicCast3Sound;
    [Range(0f, 1f)] public float magicCast3Volume = 1.0f;

    [Header("Summoner Sounds")]
    public AudioClip summonerOnSummonSound;
    [Range(0f, 1f)] public float summonerOnSummonVolume = 1.0f;
    public AudioClip summonerOnSummoningSound;
    [Range(0f, 1f)] public float summonerOnSummoningVolume = 1.0f;
    public AudioClip summonerOnPop;
    [Range(0f, 1f)] public float summonerOnPopVolume = 1.0f;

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

    public AudioClip GetEnemyLeftFootstepSound()
    {
        if (enemyLeftFootstepSound == null) Debug.LogWarning("Enemy Left Footstep Sound is not assigned in AudioManager.");
        return enemyLeftFootstepSound;
    }
    public AudioClip GetEnemyRightFootstepSound()
    {
        if (enemyRightFootstepSound == null) Debug.LogWarning("Enemy Right Footstep Sound is not assigned in AudioManager.");
        return enemyRightFootstepSound;
    }
    public AudioClip GetArcherArrowShootSound()
    {
        if (archerArrowShootSound == null) Debug.LogWarning("Archer Arrow Shoot Sound is not assigned in AudioManager.");
        return archerArrowShootSound;
    }
    public AudioClip GetArcherPrepareSound()
    {
        if (archerPrepareSound == null) Debug.LogWarning("Archer Prepare Sound is not assigned in AudioManager.");
        return archerPrepareSound;
    }
    public AudioClip GetSword1Sound()
    {
        if (sword1Sound == null) Debug.LogWarning("Sword 1 Sound is not assigned in AudioManager.");
        return sword1Sound;
    }
    public AudioClip GetSword2Sound()
    {
        if (sword2Sound == null) Debug.LogWarning("Sword 2 Sound is not assigned in AudioManager.");
        return sword2Sound;
    }
    public AudioClip GetSword3Sound()
    {
        if (sword3Sound == null) Debug.LogWarning("Sword 3 Sound is not assigned in AudioManager.");
        return sword3Sound;
    }
    public AudioClip GetSword4Sound()
    {
        if (sword4Sound == null) Debug.LogWarning("Sword 4 Sound is not assigned in AudioManager.");
        return sword4Sound;
    }
    public AudioClip GetMagicCast1Sound()
    {
        if (magicCast1Sound == null) Debug.LogWarning("Magic Cast 1 Sound is not assigned in AudioManager.");
        return magicCast1Sound;
    }
    public AudioClip GetMagicCast2Sound()
    {
        if (magicCast2Sound == null) Debug.LogWarning("Magic Cast 2 Sound is not assigned in AudioManager.");
        return magicCast2Sound;
    }
    public AudioClip GetMagicCast3Sound()
    {
        if (magicCast3Sound == null) Debug.LogWarning("Magic Cast 3 Sound is not assigned in AudioManager.");
        return magicCast3Sound;
    }
    public AudioClip GetSummonerOnSummonSound()
    {
        if (summonerOnSummonSound == null) Debug.LogWarning("Summoner On Summon Sound is not assigned in AudioManager.");
        return summonerOnSummonSound;
    }
    public AudioClip GetSummonerOnSummoningSound()
    {
        if (summonerOnSummoningSound == null) Debug.LogWarning("Summoner On Summoning Sound is not assigned in AudioManager.");
        return summonerOnSummoningSound;
    }
    public AudioClip GetSummonerOnPopSound()
    {
        if (summonerOnPop == null) Debug.LogWarning("Summoner On Pop Sound is not assigned in AudioManager.");
        return summonerOnPop;
    }
}