using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 focusOffset = new Vector3(0f, 1.2f, 0f);

    [Header("Distance & Angles")]
    [SerializeField] private float distance = 6.5f;
    [SerializeField] private float defaultPitch = 18f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 65f;

    [Header("Feel & Auto-Center")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float positionSmoothSpeed = 12f;
    [SerializeField] private float returnDelay = 1.5f;
    [SerializeField] private float autoCenterSpeed = 3.5f;

    private float yaw;
    private float pitch;
    private float lastLookInputTime;

    private void Start()
    {
        if (target == null) return;

        yaw = target.eulerAngles.y;
        pitch = defaultPitch;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        HandleMouseLook();
        HandleAutoCenter();
        UpdateCameraTransform();
    }

    private void HandleMouseLook()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 delta = mouse.delta.ReadValue();
        if (delta.sqrMagnitude > 0.01f)
        {
            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            lastLookInputTime = Time.time;
        }
    }

    private void HandleAutoCenter()
    {
        // Return behind the drone shortly after manual look stops
        if (Time.time - lastLookInputTime < returnDelay) return;

        float targetYaw = target.eulerAngles.y;
        yaw = Mathf.LerpAngle(yaw, targetYaw, autoCenterSpeed * Time.deltaTime);
        pitch = Mathf.Lerp(pitch, defaultPitch, autoCenterSpeed * Time.deltaTime);
    }

    private void UpdateCameraTransform()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + focusOffset;
        Vector3 desiredPosition = focusPoint - (rotation * Vector3.forward * distance);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmoothSpeed * Time.deltaTime);
        transform.LookAt(focusPoint);
    }
}