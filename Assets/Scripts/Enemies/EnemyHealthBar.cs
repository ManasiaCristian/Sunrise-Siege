using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private Vector3 barOffset = new Vector3(0f, 2f, 0f);

    private EnemyHealth enemyHealth;
    private Image fillImage;
    private RectTransform barReact;
    private Camera mainCam;

    private void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        mainCam = Camera.main;

        GameObject barInstance = Instantiate(
            healthBarPrefab,
            transform.position + barOffset,
            Quaternion.identity,
            transform
        );
        barReact = barInstance.GetComponent<RectTransform>();
        if (barReact == null)
        {
            Debug.LogError($"[{name}] Missing RectTransform on health bar prefab.");
            return;
        }

        Transform container = barInstance.transform.Find("HealthContainer");
        if (container == null)
        {
            Debug.LogError($"[{name}] 'HealthContainer' not found in health bar prefab.");
            return;
        }
        Transform health = container.Find("Health");
        if (health == null)
        {
            Debug.LogError($"[{name}] 'Health' image object not found under HealthContainer.");
            return;
        }
        fillImage = health.GetComponent<Image>();
        if (fillImage == null)
        {
            Debug.LogError($"[{name}] No Image component on 'Health' UI element.");
            return;
        }

        barReact.gameObject.SetActive(false);
        enemyHealth.OnSpawn += ShowHealthBar;
    }

    private void ShowHealthBar()
    {
        if (barReact != null)
            barReact.gameObject.SetActive(true);

        enemyHealth.OnSpawn -= ShowHealthBar;
    }

    private void Update()
    {
        if (barReact == null || fillImage == null)
            return;

        barReact.localPosition = barOffset;
        if (mainCam != null)
            barReact.rotation = mainCam.transform.rotation;

        float pct = enemyHealth.GetCurrentHealth() / enemyHealth.GetMaxHealth();
        fillImage.fillAmount = pct;

        if (pct <= 0f)
        {
            barReact.gameObject.SetActive(false);
        }
    }
}
