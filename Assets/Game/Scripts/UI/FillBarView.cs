using UnityEngine;
using UnityEngine.UI;

public class FillBarView : MonoBehaviour
{
    public enum FillMode
    {
        ImageFilled,
        ScaleX
    }

    [SerializeField] private Image _fill;
    [SerializeField] private FillMode _mode = FillMode.ImageFilled;
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private float _smoothSpeed = 6f;
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _lowColor = new Color(1f, 0.35f, 0.3f, 1f);
    [SerializeField, Range(0f, 1f)] private float _lowThreshold = 0.25f;
    [SerializeField] private bool _pulseWhenLow = true;
    [SerializeField] private float _pulseSpeed = 8f;
    [SerializeField] private bool _startHidden = true;
    [SerializeField] private float _lingerSeconds = 0.5f;
    [SerializeField] private float _fadeSpeed = 6f;

    private float _target = 1f;
    private float _displayed = 1f;
    private float _linger;
    private bool _shown;
    private bool _wasLow;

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

        Apply();
        ApplyColor(false);
    }

    public void SetValue(float normalized, bool instant = false)
    {
        _target = Mathf.Clamp01(normalized);
        if (instant)
        {
            _displayed = _target;
            Apply();
        }
    }

    public void SetShown(bool shown)
    {
        _shown = shown;
        if (shown)
        {
            _linger = _lingerSeconds;
        }
    }

    private void Update()
    {
        if (_fill != null)
        {
            if (!Mathf.Approximately(_displayed, _target))
            {
                _displayed = Mathf.MoveTowards(_displayed, _target, _smoothSpeed * Time.unscaledDeltaTime);
                Apply();
            }

            bool low = _target <= _lowThreshold;
            if ((low && _pulseWhenLow) || low != _wasLow)
            {
                ApplyColor(low);
                _wasLow = low;
            }
        }

        UpdateVisibility();
    }

    private void Apply()
    {
        if (_fill == null)
        {
            return;
        }

        if (_mode == FillMode.ImageFilled && _fill.type == Image.Type.Filled)
        {
            _fill.fillAmount = _displayed;
        }
        else
        {
            _fill.rectTransform.localScale = new Vector3(_displayed, 1f, 1f);
        }
    }

    private void ApplyColor(bool low)
    {
        if (_fill == null)
        {
            return;
        }

        Color color = low ? _lowColor : _normalColor;
        if (low && _pulseWhenLow)
        {
            float wave = (Mathf.Sin(Time.unscaledTime * _pulseSpeed) + 1f) * 0.5f;
            color.a = Mathf.Lerp(0.35f, color.a, wave);
        }
        _fill.color = color;
    }

    private void UpdateVisibility()
    {
        if (!_shown && _linger > 0f)
        {
            _linger -= Time.unscaledDeltaTime;
        }

        float wanted = (_shown || _linger > 0f) ? 1f : 0f;
        if (!Mathf.Approximately(_group.alpha, wanted))
        {
            _group.alpha = Mathf.MoveTowards(_group.alpha, wanted, _fadeSpeed * Time.unscaledDeltaTime);
        }
    }
}
