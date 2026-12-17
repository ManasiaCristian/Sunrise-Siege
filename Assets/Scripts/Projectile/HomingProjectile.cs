using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class HomingProjectile : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 360f;
    [SerializeField] private string targetTag = "Enemy";
    [SerializeField] private float heightOffset = 2f;

    private Rigidbody rb;
    private Transform target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        var sc = GetComponent<SphereCollider>();
        sc.isTrigger = true;
    }

    private void FixedUpdate()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        rb.linearVelocity = transform.forward * currentSpeed;
        if (target != null)
        {
            Vector3 dir = (target.position + Vector3.up * heightOffset - transform.position).normalized;
            float maxRadians = rotateSpeed * Mathf.Deg2Rad * Time.fixedDeltaTime;
            Vector3 newDir = Vector3.RotateTowards(transform.forward, dir, maxRadians, 0f);
            rb.MoveRotation(Quaternion.LookRotation(newDir));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            target = other.transform;
        }
    }
}
