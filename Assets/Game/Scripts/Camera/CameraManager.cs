using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private LookPosition _lookPosition;
    public float CurrentYaw => _lookPosition.Yaw;
    public float CurrentPitch => _lookPosition.pitch;

    public void SetCameraInputEnabled(bool isActive)
    {
        _lookPosition.enabled = isActive;
    }

    public void ResetCameraRotation()
    {
        _lookPosition.ResetRotation();
    }

    public void SetPanAxisValue(float panValue)
    {
        _lookPosition.SetYaw(panValue);
    }

    public void SetTiltAxisValue(float tiltValue)
    {
        _lookPosition.SetPitch(tiltValue);
    }
}
