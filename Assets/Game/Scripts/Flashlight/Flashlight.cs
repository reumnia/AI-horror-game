using System.Collections;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private PlayerCharacter _owner;
    [SerializeField] private float _initialBatteryLevel = 100;
    [SerializeField] private float _batteryDrainRate = 1;

    [Header("Low Battery")]
    [SerializeField, Range(0f, 1f)] private float _dimThreshold = 0.15f;
    [SerializeField, Range(0f, 1f)] private float _minDimMultiplier = 0.3f;
    [Header("Flicker")]
    [SerializeField] private float _flickerDuration = 2f;
    [SerializeField] private Vector2 _flickerInterval = new Vector2(0.03f, 0.15f);
    private float _baseIntensity;
    private float _baseRange;
    private bool _isFlickering;
    private Coroutine _flickerRoutine;
    public float BatteryLevel => _batteryLevel;
    private float _batteryLevel;
    public bool HasFlashlight => _owner.Inventory.CheckItemExists("Flashlight");
    public bool HasBattery => _batteryLevel > 0;
    public float BatteryNormalized => _initialBatteryLevel > 0f ? _batteryLevel / _initialBatteryLevel : 0f;
    public bool IsOn => _light != null && _light.enabled;
    private void Awake()
    {
        _batteryLevel = _initialBatteryLevel;
        if (_light != null)
        {
        _baseIntensity = _light.intensity;
        _baseRange = _light.range;
        _light.enabled = false;
        }
    }
    private void Update()
    {
        UpdateBatteryLevel();
    }
    public void UseFlashlight()
    {
        if (!HasFlashlight || _light == null || _isFlickering) return;
        {
            if (HasBattery)
            {
                _light.enabled = ! _light.enabled;
                UpdateIntensity();
            }
            else
            {
                _light.enabled = false;
            }
            
        }
    }
    public void SetBatteryLevel(float batteryLevel)
    {
        _batteryLevel = Mathf.Clamp(_batteryLevel + batteryLevel, 0, _initialBatteryLevel);
        if (_isFlickering && _batteryLevel > 0)
        {
            StopCoroutine(_flickerRoutine);
            _isFlickering = false;
        }
        UpdateIntensity();
    }
    private void UpdateBatteryLevel()
    {
        if (_light == null || !_light.enabled || _isFlickering || !HasFlashlight) return;
        _batteryLevel = Mathf.Max(0f, _batteryLevel - _batteryDrainRate * Time.deltaTime);
        
        if (_batteryLevel <= 0f)
        {
            _flickerRoutine = StartCoroutine(FlickerAndDie());
            return;
        }
        UpdateIntensity();
    }
    private void UpdateIntensity()
    {
        if (_light == null || _isFlickering) return;
        
        float percent = _batteryLevel / _initialBatteryLevel;
        float t = Mathf.InverseLerp(0f, _dimThreshold, percent);
        float multiplier = Mathf.Lerp( _minDimMultiplier, 1f, t);
        _light.intensity = _baseIntensity * multiplier;
        _light.range = _baseRange * Mathf.Lerp(0.6f, 1f, multiplier);
    }
    private IEnumerator FlickerAndDie()
    {
        _isFlickering = true;
        float elapsed = 0f;

        while (elapsed < _flickerDuration)
        {
            float deadChance = Mathf.Lerp(0.3f, 0.8f, elapsed / _flickerDuration);
            bool off = Random.value < deadChance;

            _light.intensity = off ? 0f : _baseIntensity * Random.Range(0.2f, _minDimMultiplier + 0.3f);

            float wait = Random.Range(_flickerInterval.x, _flickerInterval.y);
            elapsed += wait;
            yield return new WaitForSeconds(wait);
        }
        _light.enabled = false;
        _light.intensity = _baseIntensity;
        _light.range = _baseRange;
        _isFlickering = false;
    }
}
