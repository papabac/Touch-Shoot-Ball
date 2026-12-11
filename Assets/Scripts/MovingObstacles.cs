using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private float moveDistance = 4f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private bool startMovingRight = true;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 leftPosition;
    private Vector3 rightPosition;

    private bool movingRight;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        startPosition = rb.position;

        leftPosition = startPosition
            - Vector3.right * moveDistance;

        rightPosition = startPosition
            + Vector3.right * moveDistance;

        movingRight = startMovingRight;
    }

    private void FixedUpdate()
    {
        Vector3 target = movingRight
            ? rightPosition
            : leftPosition;

        Vector3 nextPosition = Vector3.MoveTowards(
            rb.position,
            target,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);

        if (Vector3.Distance(nextPosition, target) < 0.01f)
        {
            movingRight = !movingRight;
        }
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }
}