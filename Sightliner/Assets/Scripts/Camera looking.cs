using UnityEngine;
using UnityEngine.InputSystem;

public class Cameralooking : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.25f;
    [SerializeField] private float minPitch = -90f;
    [SerializeField] private float maxPitch = 90f;

    private float yaw;
    private float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        if (pitch > 180f) pitch -= 360f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector2 delta = Vector2.zero;
        bool isDragging = false;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            delta = Touchscreen.current.primaryTouch.delta.ReadValue();
            isDragging = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            delta = Mouse.current.delta.ReadValue();
            isDragging = true;
        }

        if (!isDragging) return;

        yaw += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
