using UnityEngine;
using UnityEngine.Events;

public abstract class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private string _name;
    [SerializeField] protected Transform _doorTransform;
    [SerializeField] protected float _duration = 1f;
    [SerializeField] protected bool _isLocked;
    [SerializeField] protected string _keyID;

    protected bool _isOpen;
    public UnityEvent OnDoorOpen;
    public UnityEvent OnDoorClose;
    public string Name => _name;
    [ContextMenu("Interact Door")]
    public void Interact(PlayerCharacter playerCharacter)
    {
        if (_isLocked)
        {
            return;
        }
        if (_isOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public virtual void Open()
    {
        _isOpen = true;
        OnDoorOpen?.Invoke();
    }

    public virtual void Close()
    {
        _isOpen = false;
        OnDoorClose?.Invoke();
    }
}
