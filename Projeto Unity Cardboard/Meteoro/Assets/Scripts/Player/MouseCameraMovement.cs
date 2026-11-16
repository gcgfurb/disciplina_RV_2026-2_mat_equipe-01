using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCameraMovement : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 15f;
    [SerializeField] private float maxLookAngle = 90f;

    private PlayerControls inputActions;
    private float xRotation = 0f;

    private void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Destroy(this);
        return;
#endif
        inputActions = new PlayerControls();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            LockCursor();

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            UnlockCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
            HandleCameraMovement();
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandleCameraMovement()
    {
        Vector2 lookInput = inputActions.Player.Look.ReadValue<Vector2>();

        transform.parent.Rotate(lookInput.x * mouseSensitivity * Time.deltaTime * Vector3.up);

        xRotation -= lookInput.y * mouseSensitivity * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}