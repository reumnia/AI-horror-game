using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class InteractionPromptView : MonoBehaviour
{
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private TMP_Text _keyText;
    [SerializeField] private TMP_Text _actionText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Image _icon;
    [SerializeField] private float _fadeSpeed = 10f;
    [SerializeField, Range(0f, 1f)] private float _blockedAlpha = 0.55f;

    private float _targetAlpha;

    private void Awake()
    {
        if (_group == null)
        {
            _group = GetComponent<CanvasGroup>();
        }
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;
    }

    public void Show(string keyLabel, InteractionPromptInfo info)
    {
        if (_keyText != null)
        {
            _keyText.text = keyLabel;
        }

        if (_actionText != null)
        {
            _actionText.text = info.Action;
        }

        if (_nameText != null)
        {
            _nameText.text = info.Name;
            _nameText.gameObject.SetActive(!string.IsNullOrEmpty(info.Name));
        }

        if (_icon != null)
        {
            _icon.sprite = info.Icon;
            _icon.enabled = info.Icon != null;
        }

        _targetAlpha = info.Blocked ? _blockedAlpha : 1f;
    }

    public void Hide()
    {
        _targetAlpha = 0f;
    }

    private void Update()
    {
        if (Mathf.Approximately(_group.alpha, _targetAlpha))
        {
            return;
        }
        _group.alpha = Mathf.MoveTowards(_group.alpha, _targetAlpha, _fadeSpeed * Time.unscaledDeltaTime);
    }
}
