using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyProjectileDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [Tooltip("How much damage this projectile deals on hit.")]
    [SerializeField] private float damageAmount = 10f;
    [Tooltip("How long before the projectile self-destructs.")]
    [SerializeField] private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerHealth>(out var player))
        {
            player.TakeDamage(damageAmount);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }

    public void SetDamage(float damage)
    {
        damageAmount = damage;
    }
}
