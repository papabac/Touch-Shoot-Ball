using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private Transform playerBody;

    private float xRotation = 0f;

    private void Start()
    {
        mouseSensitivity = Mathf.Clamp(
            PlayerPrefs.GetFloat("MouseSensitivity", 0.15f),
            0.05f,
            0.5f
        );

        Debug.Log("Loaded Mouse Sensitivity: " + mouseSensitivity);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Mouse.current == null || playerBody == null)
            return;

        if (Time.timeScale == 0f)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        playerBody.Rotate(Vector3.up * mouseX);
    }

    public void SetSensitivity(float value)
    {
        mouseSensitivity = Mathf.Clamp(value, 0.05f, 0.5f);
    }
}