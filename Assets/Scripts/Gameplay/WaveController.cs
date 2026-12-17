using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static GameEnter;

public class WaveController : MonoBehaviour
{
    [System.Serializable]
    public class EnemyTypeSpawnSettings
    {
        public TargetDummySpawner.EnemyType enemyType;
        public int spawnCount;
    }

    [System.Serializable]
    public class WaveSettings
    {
        public List<EnemyTypeSpawnSettings> enemyTypeSettings = new List<EnemyTypeSpawnSettings>();
        public List<MessageData> waveMessages = new List<MessageData>();
    }

    [Header("Wave Settings")]
    [SerializeField] private List<WaveSettings> waves = new List<WaveSettings>();

    [Header("Spawn Points")]
    [SerializeField] private List<Transform> meleeSpawnPoints = new List<Transform>();
    [SerializeField] private List<Transform> magicSpawnPoints = new List<Transform>();
    [SerializeField] private List<Transform> archerSpawnPoints = new List<Transform>();
    [SerializeField] private List<Transform> summonerSpawnPoints = new List<Transform>();
    [SerializeField] private List<Transform> bossSpawnPoints = new List<Transform>();

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI topScreenText;
    [SerializeField] private Animator textAnimator;

    [Header("Wave Control Config")]
    [SerializeField] private string enemyTagForCleanup = "Enemy";

    private Dictionary<TargetDummySpawner.EnemyType, List<Transform>> spawnPointDictionary;
    private int currentWaveIndex = -1;
    private int currentMessageIndexInWave = 0;
    private int activeEnemies = 0;
    private bool isWaveInProgress = false;
    private int totalEnemiesExpectedThisWave = 0;

    public static WaveController Instance { get; private set; }
    public bool IsWaveInProgress => isWaveInProgress;
    public int CurrentWaveIndex => currentWaveIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeSpawnPoints();
    }

    private void InitializeSpawnPoints()
    {
        spawnPointDictionary = new Dictionary<TargetDummySpawner.EnemyType, List<Transform>>
        {
            { TargetDummySpawner.EnemyType.Melee, meleeSpawnPoints },
            { TargetDummySpawner.EnemyType.Magic, magicSpawnPoints },
            { TargetDummySpawner.EnemyType.Archer, archerSpawnPoints },
            { TargetDummySpawner.EnemyType.Summoner, summonerSpawnPoints },
            { TargetDummySpawner.EnemyType.Boss, bossSpawnPoints }
        };
    }

    public void StartWave(int waveIndex)
    {
        if (isWaveInProgress && waveIndex == currentWaveIndex) return;
        if (waveIndex < 0 || waveIndex >= waves.Count)
        {
            if (waveIndex >= waves.Count && waves.Count > 0)
            {
            }
            return;
        }

        currentWaveIndex = waveIndex;
        isWaveInProgress = true;
        activeEnemies = 0;
        totalEnemiesExpectedThisWave = 0;
        currentMessageIndexInWave = 0;

        ShowWaveSpecificMessages();
    }

    private void ShowWaveSpecificMessages()
    {
        if (currentWaveIndex < 0 || currentWaveIndex >= waves.Count) return;

        WaveSettings currentWaveSettings = waves[currentWaveIndex];
        if (currentMessageIndexInWave < currentWaveSettings.waveMessages.Count)
        {
            if (topScreenText == null || textAnimator == null)
            {
                CommenceSpawningForCurrentWave();
                return;
            }

            MessageData msg = currentWaveSettings.waveMessages[currentMessageIndexInWave];
            topScreenText.text = msg.message;
            topScreenText.color = msg.color;
            topScreenText.fontSize = msg.fontSize;
            topScreenText.gameObject.SetActive(true);
            textAnimator.SetTrigger("Show");
            textAnimator.speed = (msg.duration > 0) ? (2f / msg.duration) : 1f;

            Invoke(nameof(HideWaveSpecificMessageAndProceed), msg.duration);
        }
        else
        {
            CommenceSpawningForCurrentWave();
        }
    }

    private void HideWaveSpecificMessageAndProceed()
    {
        if (topScreenText != null) topScreenText.gameObject.SetActive(false);
        if (textAnimator != null) textAnimator.speed = 1f;

        currentMessageIndexInWave++;
        ShowWaveSpecificMessages();
    }

    private void CommenceSpawningForCurrentWave()
    {
        if (currentWaveIndex < 0 || currentWaveIndex >= waves.Count) return;


        WaveSettings waveSettings = waves[currentWaveIndex];
        totalEnemiesExpectedThisWave = 0;
        foreach (var enemyTypeSetting in waveSettings.enemyTypeSettings)
        {
            SpawnEnemiesOfType(enemyTypeSetting);
        }
        if (activeEnemies == 0 && totalEnemiesExpectedThisWave == 0 && isWaveInProgress)
        {
            HandleWaveCompletion();
        }
    }

    private void SpawnEnemiesOfType(EnemyTypeSpawnSettings enemyTypeSettings)
    {
        if (!spawnPointDictionary.TryGetValue(enemyTypeSettings.enemyType, out List<Transform> availableSpawnPoints) || availableSpawnPoints.Count == 0)
        {
            return;
        }

        ShuffleList(availableSpawnPoints);
        int spawnedCountThisType = 0;
        for (int i = 0; i < enemyTypeSettings.spawnCount; i++)
        {
            if (spawnedCountThisType >= availableSpawnPoints.Count) break;

            Transform spawnPointTransform = availableSpawnPoints[spawnedCountThisType];
            TargetDummySpawner spawner = spawnPointTransform.GetComponent<TargetDummySpawner>();

            if (spawner != null)
            {
                spawner.SpawnDummy();
                spawnedCountThisType++;
            }
            else
            {
            }
        }
    }

    public void RegisterEnemySpawned()
    {
        if (!isWaveInProgress) return;
        activeEnemies++;
        totalEnemiesExpectedThisWave++;
    }

    public void RegisterEnemyDefeated()
    {
        if (!isWaveInProgress) return;

        activeEnemies--;

        if (activeEnemies <= 0 && totalEnemiesExpectedThisWave > 0)
        {
            HandleWaveCompletion();
        }
        else if (activeEnemies < 0)
        {
            activeEnemies = 0;
        }
    }

    private void HandleWaveCompletion()
    {
        if (!isWaveInProgress) return;
        isWaveInProgress = false;

        if (currentWaveIndex < waves.Count - 1)
        {
            StartNextWaveLogic();
        }
        else
        {
            Debug.Log("All waves completed. No more waves to start.");
        }
    }

    private void StartNextWaveLogic()
    {
        ProceedToNextWave();
    }

    private void ProceedToNextWave()
    {
        if (currentWaveIndex < waves.Count - 1)
        {
            StartWave(currentWaveIndex + 1);
        }
    }

    private void CleanUpCurrentWaveEnemies()
    {
        GameObject[] activeWaveEnemies = GameObject.FindGameObjectsWithTag(enemyTagForCleanup);
        foreach (GameObject enemy in activeWaveEnemies)
        {
            Destroy(enemy);
        }
        activeEnemies = 0;
    }

    public void RestartCurrentWave()
    {
        if (currentWaveIndex < 0 || currentWaveIndex >= waves.Count) return;

        CancelInvoke(nameof(HideWaveSpecificMessageAndProceed));
        CancelInvoke(nameof(ProceedToNextWave));

        CleanUpCurrentWaveEnemies();

        isWaveInProgress = false;

        StartWave(currentWaveIndex);
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count - 1; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            if (randomIndex != i)
            {
                (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        CancelInvoke();
    }
}