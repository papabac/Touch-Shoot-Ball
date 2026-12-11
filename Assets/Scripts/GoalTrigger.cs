
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody ball = other.attachedRigidbody;

        if (ball == null)
            return;

        if (!ball.CompareTag("Football"))
            return;

        gameManager.RegisterGoal(ball.gameObject);
    }
}
