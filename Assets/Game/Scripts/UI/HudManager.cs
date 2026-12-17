using UnityEngine;

public class HudManager : MonoBehaviour
{
    [SerializeField] private MonoBehaviour _dataSource;
    [SerializeField] private FillBarView _staminaBar;
    [SerializeField] private BatteryView _batteryView;
    [SerializeField] private CanvasGroup _barsGroup;
    [SerializeField] private bool _showStaminaWhenExhausted = true;
    [SerializeField] private float _groupFadeSpeed = 4f;
    [SerializeField] private float _changeThreshold = 0.002f;
    [SerializeField] private float _batteryRefillThreshold = 0.01f;

    private IHudDataSource _source;
    private float _lastStamina = -1f;
    private float _lastBattery = -1f;
    private int _lastHasFlashlight = -1;
    private int _lastFlashlightOn = -1;
    private bool _forceHidden;

    public void SetForceHidden(bool hidden)
    {
        _forceHidden = hidden;
    }

    private void Awake()
    {
        _source = _dataSource as IHudDataSource;
        if (_source == null)
        {
            Debug.LogError("Data Source belum diisi atau tidak mengimplementasikan IHudDataSource.", this);
        }
    }

    private void OnValidate()
    {
        if (_dataSource != null && !(_dataSource is IHudDataSource))
        {
            Debug.LogWarning("Komponen itu tidak mengimplementasikan IHudDataSource.", this);
            _dataSource = null;
        }
    }

    private void Start()
    {
        PushValues(true);
    }

    private void Update()
    {
        if (_source == null)
        {
            return;
        }

        UpdateGroupVisibility();
        PushValues(false);
    }

    private void UpdateGroupVisibility()
    {
        if (_barsGroup == null)
        {
            return;
        }

        float wanted = _source.IsHudVisible && !_forceHidden ? 1f : 0f;
        if (!Mathf.Approximately(_barsGroup.alpha, wanted))
        {
            _barsGroup.alpha = Mathf.MoveTowards(_barsGroup.alpha, wanted, _groupFadeSpeed * Time.unscaledDeltaTime);
        }
    }

    private void PushValues(bool instant)
    {
        if (_source == null)
        {
            return;
        }

        PushStamina(instant);
        PushBattery(instant);
    }

    private void PushStamina(bool instant)
    {
        if (_staminaBar == null)
        {
            return;
        }

        float stamina = _source.Stamina01;
        if (instant || Mathf.Abs(stamina - _lastStamina) > _changeThreshold)
        {
            _lastStamina = stamina;
            _staminaBar.SetValue(stamina, instant);
        }

        bool show = _source.IsStaminaActive || (_showStaminaWhenExhausted && _source.IsStaminaExhausted);
        _staminaBar.SetShown(show);
    }

    private void PushBattery(bool instant)
    {
        if (_batteryView == null)
        {
            return;
        }

        bool hasFlashlight = _source.HasFlashlight;
        int hasFlashlightValue = hasFlashlight ? 1 : 0;
        if (instant || hasFlashlightValue != _lastHasFlashlight)
        {
            _lastHasFlashlight = hasFlashlightValue;
            _batteryView.SetAvailable(hasFlashlight);
        }

        float battery = _source.Battery01;
        if (instant || Mathf.Abs(battery - _lastBattery) > _changeThreshold)
        {
            if (!instant && battery > _lastBattery + _batteryRefillThreshold)
            {
                _batteryView.Pulse();
            }
            _lastBattery = battery;
            _batteryView.SetValue(battery, instant);
        }

        bool flashlightOn = _source.IsFlashlightOn;
        int flashlightOnValue = flashlightOn ? 1 : 0;
        if (instant || flashlightOnValue != _lastFlashlightOn)
        {
            _lastFlashlightOn = flashlightOnValue;
            _batteryView.SetInUse(flashlightOn);
        }
    }
}
