using UnityEngine;

public class TargetDummySpawner : MonoBehaviour
{
    public enum EnemyType
    {
        Melee,
        Magic,
        Archer,
        Summoner,
        Boss
    }

    [Header("Spawner Settings")]
    [SerializeField] private EnemyType spawnType;
    [SerializeField] private string enemyTagForCleanup = "Enemy";

    [Header("Melee Variants")]
    [SerializeField] private GameObject meleeTextureA;
    [SerializeField] private GameObject meleeTextureB;

    [Header("Magic Variants")]
    [SerializeField] private GameObject magicTextureA;
    [SerializeField] private GameObject magicTextureB;

    [Header("Archer Variants")]
    [SerializeField] private GameObject archerTextureA;
    [SerializeField] private GameObject archerTextureB;

    [Header("Summoner Variants")]
    [SerializeField] private GameObject summonerTextureA;
    [SerializeField] private GameObject summonerTextureB;

    [Header("Boss Variants")]
    [SerializeField] private GameObject bossTextureA;
    [SerializeField] private GameObject bossTextureB;

    public void SpawnDummy()
    {
        GameObject prefabToSpawn = GetRandomPrefabForType(spawnType);
        if (prefabToSpawn == null)
        {
            return;
        }

        GameObject go = Instantiate(prefabToSpawn, transform.position, transform.rotation);
        go.tag = enemyTagForCleanup;

        if (WaveController.Instance != null && WaveController.Instance.IsWaveInProgress)
        {
            WaveController.Instance.RegisterEnemySpawned();
            EnemyHealth enemyHealth = go.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.MarkAsRegisteredByWaveSystem();
            }
        }
    }

    private GameObject GetRandomPrefabForType(EnemyType type)
    {
        GameObject selectedPrefab = null;
        switch (type)
        {
            case EnemyType.Melee:
                selectedPrefab = Random.value < 0.5f ? meleeTextureA : meleeTextureB;
                break;
            case EnemyType.Magic:
                selectedPrefab = Random.value < 0.5f ? magicTextureA : magicTextureB;
                break;
            case EnemyType.Archer:
                selectedPrefab = Random.value < 0.5f ? archerTextureA : archerTextureB;
                break;
            case EnemyType.Summoner:
                selectedPrefab = Random.value < 0.5f ? summonerTextureA : summonerTextureB;
                break;
            case EnemyType.Boss:
                selectedPrefab = Random.value < 0.5f ? bossTextureA : bossTextureB;
                break;
        }
        if (selectedPrefab == null)
        {
            if (type == EnemyType.Melee) selectedPrefab = meleeTextureA ?? meleeTextureB;
            if (type == EnemyType.Magic) selectedPrefab = magicTextureA ?? magicTextureB;
            if (type == EnemyType.Archer) selectedPrefab = archerTextureA ?? archerTextureB;
            if (type == EnemyType.Summoner) selectedPrefab = summonerTextureA ?? summonerTextureB;
            if (type == EnemyType.Boss) selectedPrefab = bossTextureA ?? bossTextureB;
        }
        return selectedPrefab;
    }

    public void NotifyEnemyDestroyedExternally()
    {
        if (WaveController.Instance != null && WaveController.Instance.IsWaveInProgress)
        {
            WaveController.Instance.RegisterEnemyDefeated();
        }
    }
}