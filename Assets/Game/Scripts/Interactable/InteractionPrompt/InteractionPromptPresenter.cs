using UnityEngine;

public class InteractionPromptPresenter : MonoBehaviour
{
    [SerializeField] private MonoBehaviour _binding;
    [SerializeField] private InteractionPromptDatabase _database;
    [SerializeField] private InteractionPromptView _view;
    [SerializeField] private string _keyLabel = "E";

    private IInteractionPromptBinding _promptBinding;
    private string _lastId;
    private string _lastName;
    private string _lastActionId;
    private bool _isShowing;

    public bool Suppressed { get; set; }

    private void Awake()
    {
        _promptBinding = _binding as IInteractionPromptBinding;
        if (_promptBinding == null)
        {
            Debug.LogError("Binding belum diisi atau tidak mengimplementasikan IInteractionPromptBinding.", this);
        }
    }

    private void OnValidate()
    {
        if (_binding != null && !(_binding is IInteractionPromptBinding))
        {
            Debug.LogWarning("Komponen itu tidak mengimplementasikan IInteractionPromptBinding.", this);
            _binding = null;
        }
    }

    public void SetKeyLabel(string keyLabel)
    {
        _keyLabel = keyLabel;
        _isShowing = false;
    }

    private void Update()
    {
        if (_promptBinding == null || _view == null)
        {
            return;
        }

        if (Suppressed || !_promptBinding.TryGetPrompt(out InteractionPromptRequest request))
        {
            Hide();
            return;
        }

        bool changed = !_isShowing
            || request.Id != _lastId
            || request.Name != _lastName
            || request.ActionId != _lastActionId;
        if (!changed)
        {
            return;
        }

        _lastId = request.Id;
        _lastName = request.Name;
        _lastActionId = request.ActionId;

        InteractionPromptInfo info = InteractionPromptDatabase.Resolve(_database, request);
        _view.Show(_keyLabel, info);
        _isShowing = true;
    }

    private void Hide()
    {
        if (!_isShowing)
        {
            return;
        }
        _view.Hide();
        _isShowing = false;
        _lastId = null;
        _lastName = null;
        _lastActionId = null;
    }
}
