using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProjectileDamage : MonoBehaviour 
{
    [Header("Homing Settings")]
    [Tooltip("Speed at which the projectile rotates towards the target (degrees per second).")]
    [SerializeField] private float rotateSpeed = 360f;
    [Tooltip("The tag of GameObjects this projectile will home towards and attempt to damage.")]
    [SerializeField] private string targetTag = "Enemy";
    [Tooltip("The radius within which the projectile will detect and start homing towards targets.")]
    [SerializeField] private float homingDetectionRadius = 10f;
    [Tooltip("Vertical offset from the target's pivot point that the projectile will aim for.")]
    [SerializeField] private float heightOffset = 2f;

    [Header("Damage Settings")]
    [Tooltip("How much health this projectile removes on hit.")]
    [SerializeField] private float damageAmount = 25f;

    private Rigidbody rb;
    private Transform currentTarget;
    private SphereCollider homingTriggerCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("ProjectileDamage (with homing) requires a Rigidbody component.", this);
            enabled = false;
            return;
        }

        bool foundHomingCollider = false;
        SphereCollider[] colliders = GetComponents<SphereCollider>();
        foreach (SphereCollider sc in colliders)
        {
            if (sc.isTrigger)
            {
                homingTriggerCollider = sc;
                homingTriggerCollider.radius = homingDetectionRadius;
                foundHomingCollider = true;
                break;
            }
        }

        if (!foundHomingCollider)
        {
            homingTriggerCollider = gameObject.AddComponent<SphereCollider>();
            homingTriggerCollider.isTrigger = true;
            homingTriggerCollider.radius = homingDetectionRadius;
        }


        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        if (currentTarget != null)
        {
            if (!currentTarget.gameObject.activeInHierarchy)
            {
                currentTarget = null;
            }
            else
            {
                Vector3 directionToTarget = (currentTarget.position + (Vector3.up * heightOffset) - rb.position).normalized;
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, rotateSpeed * Time.fixedDeltaTime));
            }
        }

        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity = transform.forward * rb.linearVelocity.magnitude;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentTarget == null && other.CompareTag(targetTag))
        {
            if (other.gameObject.activeInHierarchy)
            {
                currentTarget = other.transform;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Collider otherCollider = collision.collider;

        if (otherCollider.CompareTag(targetTag))
        {
            EnemyHealth health = otherCollider.GetComponentInParent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
            }
        }
        Destroy(gameObject);
    }
}