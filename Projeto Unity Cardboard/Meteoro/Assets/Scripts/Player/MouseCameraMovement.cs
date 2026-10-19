using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCameraMovement : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float maxLookAngle = 90f;
    private PlayerControls inputActions;
    private float xRotation = 0f;
    
    void Start()
    {
        #if !UNITY_EDITOR
            Destroy(this);
        #endif
    }
    
    private void Awake()
    {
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
        HandleCameraMovement();
    }
    
    private void HandleCameraMovement()
    {
        // Get mouse input
        Vector2 lookInput = inputActions.Player.Look.ReadValue<Vector2>();
        
        // Horizontal rotation (around Y axis)
        transform.parent.Rotate(Vector3.up * lookInput.x * mouseSensitivity * Time.deltaTime);
        
        // Vertical rotation (around X axis, clamped)
        xRotation -= lookInput.y * mouseSensitivity * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
