using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float drainRate = 20f;
    [SerializeField] float regenRate = 15f;

    [Header("Exhaustion")]
    [SerializeField, Range(0f, 1f)] float recoverThreshold = 0.2f;
    [SerializeField] float regenDelay = 1f;

    float _stamina;
    float _regenTimer;
    bool _exhausted;

    public float Current => _stamina;
    public float Max => maxStamina;
    public float Normalized => _stamina/maxStamina;
    public bool IsExhausted => _exhausted;

    public bool HasStamina => !_exhausted && _stamina > 0f;

    public event Action<float, float>OnChanged;
    public event Action<bool> OnExhaustedChanged;

    void Awake()
    {
        _stamina = maxStamina;
    }

    public void Tick(bool isDraining)
    {
        float previous = _stamina;

        if (isDraining)
        {
            _stamina -= drainRate * Time.deltaTime;
            _regenTimer = regenDelay;

            if (_stamina <= 0f)
            {
                _stamina = 0f;
                SetExhausted(true);
            }
        }
        else if (_regenTimer > 0f)
        {
            _regenTimer -= Time.deltaTime;
        }
        else
        {
            _stamina = Mathf.Min(_stamina + regenRate * Time.deltaTime, maxStamina);
            if (_exhausted && Normalized >= recoverThreshold)
            {
                SetExhausted(false);
            }
        }
        if (!Mathf.Approximately(previous, _stamina))
        {
            OnChanged?.Invoke(_stamina, maxStamina);
        }
    }
    void SetExhausted(bool value)
    {
        if (_exhausted == value) return;
        _exhausted = value;
        OnExhaustedChanged?.Invoke(value);
    }
}
