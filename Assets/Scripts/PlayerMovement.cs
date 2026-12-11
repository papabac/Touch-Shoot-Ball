
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        Vector3 direction = Vector3.zero;

        // WASD movement
        if (Keyboard.current.wKey.isPressed)
            direction.z += 1;

        if (Keyboard.current.sKey.isPressed)
            direction.z -= 1;

        if (Keyboard.current.aKey.isPressed)
            direction.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            direction.x += 1;

        direction = direction.normalized;

        // Movement relative to player orientation
        Vector3 movement =
            transform.forward * direction.z +
            transform.right * direction.x;

        movement *= moveSpeed;

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Jump
        if (controller.isGrounded &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;
        movement.y = verticalVelocity;

        // Move player
        controller.Move(movement * Time.deltaTime);

        // Animations
        if (animator != null)
        {
            animator.SetFloat("MoveSpeed", direction.magnitude);
            animator.SetBool("Grounded", controller.isGrounded);
        }
    }
}
