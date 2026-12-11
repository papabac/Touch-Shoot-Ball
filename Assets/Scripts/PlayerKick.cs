
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerKick : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Kick Settings")]
    [SerializeField] private float kickForce = 18f;
    [SerializeField] private float kickRange = 2.5f;
    [SerializeField] private float kickRadius = 0.5f;
    [SerializeField] private float upwardForce = 2f;
    [SerializeField] private float kickCooldown = 0.3f;

    private float nextKickTime;

    void Update()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame
            && Time.time >= nextKickTime)
        {
            KickBall();
        }
    }

    private void KickBall()
    {
        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;

        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            kickRadius,
            direction,
            kickRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        Rigidbody closestBall = null;
        float closestDistance = float.MaxValue;

        // Find the closest football
        foreach (RaycastHit hit in hits)
        {
            Rigidbody ball = hit.collider.attachedRigidbody;

            if (ball == null || ball.isKinematic)
                continue;

            if (!ball.CompareTag("Football"))
                continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestBall = ball;
            }
        }

        if (closestBall == null)
            return;

        // Kick toward the camera's aiming direction
        Vector3 kickDirection = direction;

        // Prevent the player from kicking into the ground
        kickDirection.y = Mathf.Max(kickDirection.y, 0f);
        kickDirection.Normalize();

        // Cancel the incoming ball's velocity
        closestBall.linearVelocity = Vector3.zero;

        // Apply the kick
        closestBall.AddForce(
            kickDirection * kickForce +
            Vector3.up * upwardForce,
            ForceMode.VelocityChange
        );

        nextKickTime = Time.time + kickCooldown;

        Debug.Log("Football kicked!");
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null)
            return;

        Gizmos.color = Color.yellow;

        Vector3 origin = playerCamera.transform.position;
        Vector3 end = origin +
            playerCamera.transform.forward * kickRange;

        Gizmos.DrawLine(origin, end);
        Gizmos.DrawWireSphere(origin, kickRadius);
        Gizmos.DrawWireSphere(end, kickRadius);
    }
}
