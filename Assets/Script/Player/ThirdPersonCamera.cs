using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 4.0f;
    public float mouseSensitivity = 3.0f;

    public float minY = -15f;
    public float maxY = 60f;

    private float yaw = 0.0f;
    private float pitch = 15.0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (!target) return;

        if (Time.timeScale == 0f) return;

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            yaw += mouseDelta.x * (mouseSensitivity * 0.1f);
            pitch -= mouseDelta.y * (mouseSensitivity * 0.1f);
        }

        pitch = Mathf.Clamp(pitch, minY, maxY);

        Vector3 rotation = new Vector3(pitch, yaw, 0);
        Quaternion targetRotation = Quaternion.Euler(rotation);

        Vector3 targetPosition = target.position - (targetRotation * Vector3.forward * distance);

        transform.rotation = targetRotation;
        transform.position = targetPosition;

        target.rotation = Quaternion.Euler(0, yaw, 0);
    }
}