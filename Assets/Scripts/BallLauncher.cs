using System.Collections.Generic;
using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Football")]
    [SerializeField] private GameObject footballPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform centerSpawnPoint;
    [SerializeField] private Transform leftSpawnPoint;
    [SerializeField] private Transform rightSpawnPoint;

    [Header("Launch Settings")]
    [SerializeField] private float launchSpeed = 12f;
    [SerializeField] private float upwardSpeed = 2f;

    private bool useCenter = true;
    private bool useLeft = false;
    private bool useRight = false;

    public void ConfigureLauncher(
        float speed,
        float upward,
        bool center,
        bool left,
        bool right)
    {
        launchSpeed = speed;
        upwardSpeed = upward;

        useCenter = center;
        useLeft = left;
        useRight = right;
    }

    public GameObject LaunchBall()
    {
        List<Transform> availablePoints =
            new List<Transform>();

        if (useCenter && centerSpawnPoint != null)
            availablePoints.Add(centerSpawnPoint);

        if (useLeft && leftSpawnPoint != null)
            availablePoints.Add(leftSpawnPoint);

        if (useRight && rightSpawnPoint != null)
            availablePoints.Add(rightSpawnPoint);

        if (availablePoints.Count == 0)
        {
            Debug.LogError("No available spawn points!");
            return null;
        }

        Transform selectedPoint = availablePoints[
            Random.Range(0, availablePoints.Count)
        ];

        GameObject ball = Instantiate(
            footballPrefab,
            selectedPoint.position,
            selectedPoint.rotation
        );

        Rigidbody rb = ball.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 force =
                selectedPoint.forward * launchSpeed
                + Vector3.up * upwardSpeed;

            rb.AddForce(
                force,
                ForceMode.VelocityChange
            );
        }

        return ball;
    }
}