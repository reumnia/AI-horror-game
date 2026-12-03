using UnityEngine;

public class LookPosition : MonoBehaviour
{
    [SerializeField] InputManager input;
    [SerializeField] Transform cameraPivot;
    [SerializeField] float sensitivity = 0.5f;
    [SerializeField] float maxLookAngle = 65f;

    private float _pitch;
    private float _yaw;
    public float Yaw => _yaw;
    public float pitch => _pitch;

    public void ResetRotation()
    {
        _pitch = 0f;
        _yaw = 0f;
        ApplyRotation();
    }
    public void SetYaw(float yaw)
    {
        _yaw = yaw;
        ApplyRotation();
    }
    public void SetPitch(float pitch)
    {
        _pitch = Mathf.Clamp(pitch, - maxLookAngle, maxLookAngle);
        ApplyRotation();
    }
    private void ApplyRotation()
    {
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
    }

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _yaw = transform.eulerAngles.y;
    }
    void LateUpdate()
    {
        _yaw += input.Look.x * sensitivity;
        _pitch = Mathf.Clamp(_pitch - input.Look.y * sensitivity, -maxLookAngle, maxLookAngle);
        ApplyRotation();
    }
}
