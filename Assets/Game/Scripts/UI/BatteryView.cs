using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BatteryView : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private Image[] _segments;
    [SerializeField] private TMP_Text _percentText;
    [SerializeField] private Image _onIndicator;
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private Color _fullColor = new Color(0.55f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color _lowColor = new Color(1f, 0.8f, 0.2f, 1f);
    [SerializeField] private Color _emptyColor = new Color(1f, 0.3f, 0.25f, 1f);
    [SerializeField, Range(0f, 1f)] private float _lowThreshold = 0.3f;
    [SerializeField, Range(0f, 1f)] private float _criticalThreshold = 0.1f;
    [SerializeField] private float _blinkSpeed = 7f;
    [SerializeField] private float _smoothSpeed = 4f;
    [SerializeField] private bool _startHidden = true;
    [SerializeField] private float _lingerSeconds = 1.5f;
    [SerializeField] private float _fadeSpeed = 6f;
    [SerializeField] private Color _indicatorOn = Color.white;
    [SerializeField] private Color _indicatorOff = new Color(1f, 1f, 1f, 0.25f);

    private float _target = 1f;
    private float _displayed = 1f;
    private float _linger;
    private bool _available = true;
    private bool _inUse;
    private int _lastPercent = -1;
    private int _lastLit = -1;

    private void Awake()
    {
        if (_group == null)
        {
            _group = GetComponent<CanvasGroup>();
            if (_group == null)
            {
                _group = gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (_startHidden)
        {
            _group.alpha = 0f;
        }

        Refresh();
    }

    public void SetValue(float normalized, bool instant = false)
    {
        _target = Mathf.Clamp01(normalized);
        if (instant)
        {
            _displayed = _target;
            Refresh();
        }
    }

    public void SetAvailable(bool available)
    {
        _available = available;
    }

    public void SetInUse(bool inUse)
    {
        if (_inUse && !inUse)
        {
            _linger = _lingerSeconds;
        }
        _inUse = inUse;

        if (_onIndicator != null)
        {
            _onIndicator.color = inUse ? _indicatorOn : _indicatorOff;
        }
    }

    public void Pulse()
    {
        _linger = _lingerSeconds;
    }

    private void Update()
    {
        if (!Mathf.Approximately(_displayed, _target))
        {
            _displayed = Mathf.MoveTowards(_displayed, _target, _smoothSpeed * Time.unscaledDeltaTime);
            Refresh();
        }
        else if (_displayed <= _criticalThreshold)
        {
            ApplyColor();
        }

        if (!_inUse && _linger > 0f)
        {
            _linger -= Time.unscaledDeltaTime;
        }

        float wanted = _available && (_inUse || _linger > 0f) ? 1f : 0f;
        if (!Mathf.Approximately(_group.alpha, wanted))
        {
            _group.alpha = Mathf.MoveTowards(_group.alpha, wanted, _fadeSpeed * Time.unscaledDeltaTime);
        }
    }

    private void Refresh()
    {
        if (_fill != null)
        {
            if (_fill.type == Image.Type.Filled)
            {
                _fill.fillAmount = _displayed;
            }
            else
            {
                _fill.rectTransform.localScale = new Vector3(_displayed, 1f, 1f);
            }
        }

        if (_segments != null && _segments.Length > 0)
        {
            int count = _segments.Length;
            int lit = Mathf.CeilToInt(_displayed * count - 0.0001f);
            if (lit != _lastLit)
            {
                _lastLit = lit;
                for (int i = 0; i < count; i++)
                {
                    if (_segments[i] != null)
                    {
                        _segments[i].enabled = i < lit;
                    }
                }
            }
        }

        if (_percentText != null)
        {
            int percent = Mathf.RoundToInt(_displayed * 100f);
            if (percent != _lastPercent)
            {
                _lastPercent = percent;
                _percentText.SetText("{0}%", percent);
            }
        }

        ApplyColor();
    }

    private void ApplyColor()
    {
        Color color = _fullColor;
        if (_displayed <= _criticalThreshold)
        {
            color = _emptyColor;
            float wave = (Mathf.Sin(Time.unscaledTime * _blinkSpeed) + 1f) * 0.5f;
            color.a = Mathf.Lerp(0.25f, 1f, wave);
        }
        else if (_displayed <= _lowThreshold)
        {
            color = _lowColor;
        }

        if (_fill != null)
        {
            _fill.color = color;
        }

        if (_segments != null)
        {
            for (int i = 0; i < _segments.Length; i++)
            {
                if (_segments[i] != null)
                {
                    _segments[i].color = color;
                }
            }
        }
    }
}
