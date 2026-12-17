using UnityEngine;

[RequireComponent(typeof(Animator), typeof(EnemyHealth))]
public class AimIndicatorUI : MonoBehaviour
{
    [Header("Indicator Settings")]
    [Tooltip("Prefab to show when aiming.")]
    [SerializeField] private GameObject indicatorPrefab;
    [Tooltip("Second prefab alert.")]
    [SerializeField] private GameObject indicatorRedPrefab;
    [Tooltip("Offset")]
    [SerializeField] private Vector3 indicatorOffset = new Vector3(0f, 2.5f, 0f);

    private GameObject indicatorInstance;
    private GameObject indicatorRedInstance;
    private Camera mainCam;
    private bool hasSpawned;

    private void Start()
    {
        EnemyHealth health = GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.OnSpawn += OnSpawnComplete;
        }

        mainCam = Camera.main;

        indicatorInstance = Instantiate(
            indicatorPrefab,
            transform.position + indicatorOffset,
            Quaternion.identity,
            transform
        );
        indicatorInstance.SetActive(false);

        if (indicatorRedPrefab != null)
        {
            indicatorRedInstance = Instantiate(
                indicatorRedPrefab,
                transform.position + indicatorOffset,
                Quaternion.identity,
                transform
            );
            indicatorRedInstance.SetActive(false);
        }
    }

    private void OnSpawnComplete()
    {
        hasSpawned = true;

        EnemyHealth health = GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.OnSpawn -= OnSpawnComplete;
        }
    }

    private void Update()
    {
        if (!hasSpawned)
            return;

        if (indicatorInstance != null)
        {
            indicatorInstance.transform.localPosition = indicatorOffset;
            if (mainCam != null)
                indicatorInstance.transform.rotation = mainCam.transform.rotation;
        }
        if (indicatorRedInstance != null)
        {
            indicatorRedInstance.transform.localPosition = indicatorOffset;
            if (mainCam != null)
                indicatorRedInstance.transform.rotation = mainCam.transform.rotation;
        }
    }

    public void ShowIndicator()
    {
        if (!hasSpawned || indicatorInstance == null)
            return;

        if (!indicatorInstance.activeSelf)
            indicatorInstance.SetActive(true);
    }

    public void HideIndicator()
    {
        if (!hasSpawned || indicatorInstance == null)
            return;

        if (indicatorInstance.activeSelf)
            indicatorInstance.SetActive(false);
    }

    public void ShowIndicatorRed()
    {
        if (!hasSpawned || indicatorRedInstance == null)
            return;

        if (!indicatorRedInstance.activeSelf)
            indicatorRedInstance.SetActive(true);
    }

    public void HideIndicatorRed()
    {
        if (!hasSpawned || indicatorRedInstance == null)
            return;

        if (indicatorRedInstance.activeSelf)
            indicatorRedInstance.SetActive(false);
    }
}
