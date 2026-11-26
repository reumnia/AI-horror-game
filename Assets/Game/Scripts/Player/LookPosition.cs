using UnityEngine;

public class LookPosition : MonoBehaviour
{
    [SerializeField] InputManager input;
    [SerializeField] Transform cameraPivot;
    [SerializeField] float sensitivity = 0.1f;
    [SerializeField] float maxLookAngle = 85f;

    float pitch;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void LateUpdate()
    {
        float mouseX = input.Look.x * sensitivity;
        float mouseY = input.Look.y * sensitivity;
        transform.Rotate(0, mouseX, 0);
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}
