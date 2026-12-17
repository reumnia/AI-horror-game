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
    protected bool _isAnimating;
    public string Name => _name;
    public bool IsAnimating => _isAnimating;
    public bool IsOpen => _isOpen;
    public bool IsLocked => _isLocked;
    public string KeyID => _keyID;
    [ContextMenu("Interact Door")]
    public void Interact(PlayerCharacter playerCharacter)
    {
        if (_isLocked == true)
        {
            bool hasKey = playerCharacter.Inventory.CheckItemExists(_keyID);
            if (hasKey == true)
            {
                _isLocked = false;
                Open();
            }
        }
        else
        {
            if (_isOpen == true)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }
    public bool CanInteract(PlayerCharacter playerCharacter)
    {
        if (_isLocked)
           return playerCharacter.Inventory.CheckItemExists(_keyID);
        return true;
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
