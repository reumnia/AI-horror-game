using UnityEngine;

public class HorrorHudBinding : MonoBehaviour, IHudDataSource
{
    [SerializeField] private PlayerCharacter _player;
    [SerializeField] private float _inventoryCheckInterval = 0.25f;
    [SerializeField] private float _staminaActiveHold = 0.15f;

    private bool _hasFlashlight;
    private float _nextCheckTime;
    private float _previousStamina = -1f;
    private float _staminaActiveUntil;

    public float Stamina01
    {
        get
        {
            if (_player == null || _player.Stamina == null)
            {
                return 1f;
            }
            return _player.Stamina.Normalized;
        }
    }

    public bool IsStaminaActive => Time.unscaledTime < _staminaActiveUntil;

    public bool IsStaminaExhausted
    {
        get
        {
            if (_player == null || _player.Stamina == null)
            {
                return false;
            }
            return _player.Stamina.IsExhausted;
        }
    }

    public bool HasFlashlight => _hasFlashlight;

    public float Battery01
    {
        get
        {
            if (_player == null || _player.Flashlight == null)
            {
                return 0f;
            }
            return _player.Flashlight.BatteryNormalized;
        }
    }

    public bool IsFlashlightOn
    {
        get
        {
            if (_player == null || _player.Flashlight == null)
            {
                return false;
            }
            return _player.Flashlight.IsOn;
        }
    }

    public bool IsHudVisible => _player == null || !_player.IsDead;

    private void OnEnable()
    {
        RefreshFlashlight();
    }

    private void Update()
    {
        TrackStamina();

        if (Time.unscaledTime < _nextCheckTime)
        {
            return;
        }
        _nextCheckTime = Time.unscaledTime + _inventoryCheckInterval;
        RefreshFlashlight();
    }

    private void TrackStamina()
    {
        if (_player == null || _player.Stamina == null)
        {
            return;
        }

        float current = _player.Stamina.Current;
        if (_previousStamina >= 0f && current < _previousStamina - 0.0001f)
        {
            _staminaActiveUntil = Time.unscaledTime + _staminaActiveHold;
        }
        _previousStamina = current;
    }

    private void RefreshFlashlight()
    {
        _hasFlashlight = _player != null && _player.Flashlight != null && _player.Flashlight.HasFlashlight;
    }
}
