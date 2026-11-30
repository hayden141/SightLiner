using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLookAndPause : MonoBehaviour
{
    [Header("Camera Look")]
    public Transform cameraTransform;
    public float mouseSensitivity = 0.15f;
    public float minPitch = -75f;
    public float maxPitch = 75f;

    [Header("Pause Link")]
    public UIManager uiManager;

    private float yaw;
    private float pitch;
    private bool isPaused = false;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main != null ? Camera.main.transform : transform;
        }

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        Vector3 angles = cameraTransform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        if (pitch > 180f) pitch -= 360f;

        LockCursor();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePauseWithCursor();
        }

        if (isPaused || Time.timeScale == 0f) return;

        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;
            yaw += delta.x;
            pitch -= delta.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            cameraTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    public void TogglePauseWithCursor()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            UnlockCursor();
        }
        else
        {
            LockCursor();
        }

        if (uiManager != null)
        {
            if (isPaused)
            {
                Time.timeScale = 0f;
                if (uiManager.pausePanel != null) uiManager.pausePanel.SetActive(true);
            }
            else
            {
                uiManager.ResumeGame();
            }
        }
        else
        {
            Time.timeScale = isPaused ? 0f : 1f;
        }
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDisable()
    {
        UnlockCursor();
    }
}