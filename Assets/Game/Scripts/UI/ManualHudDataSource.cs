using UnityEngine;

public class ManualHudDataSource : MonoBehaviour, IHudDataSource
{
    [SerializeField, Range(0f, 1f)] private float _stamina = 1f;
    [SerializeField] private bool _isStaminaActive;
    [SerializeField] private bool _isStaminaExhausted;
    [SerializeField] private bool _hasFlashlight = true;
    [SerializeField, Range(0f, 1f)] private float _battery = 1f;
    [SerializeField] private bool _isFlashlightOn;
    [SerializeField] private bool _isHudVisible = true;

    public float Stamina01 => _stamina;
    public bool IsStaminaActive => _isStaminaActive;
    public bool IsStaminaExhausted => _isStaminaExhausted;
    public bool HasFlashlight => _hasFlashlight;
    public float Battery01 => _battery;
    public bool IsFlashlightOn => _isFlashlightOn;
    public bool IsHudVisible => _isHudVisible;
}
