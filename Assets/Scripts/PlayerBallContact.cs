
using UnityEngine;

public class PlayerBallContact : MonoBehaviour
{
    [SerializeField] private float contactRadius = 2f;
    [SerializeField] private float contactHeight = 0.9f;
    [SerializeField] private float pushSpeed = 6f;

    private void FixedUpdate()
    {
        Vector3 center = transform.position
                         + Vector3.up * contactHeight;

        Collider[] hits = Physics.OverlapSphere(
            center,
            contactRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;

            if (rb == null || rb.isKinematic)
                continue;

            if (rb.transform.IsChildOf(transform))
                continue;

            Debug.Log("Detected: " + rb.gameObject.name);

            Vector3 direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();

            rb.linearVelocity = direction * pushSpeed;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position + Vector3.up * contactHeight,
            contactRadius
        );
    }

    private void Start()
    {
        Debug.Log("PlayerBallContact is running!");
    }
}
