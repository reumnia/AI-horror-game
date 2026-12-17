using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField] private ItemData _data;
    public string Name => _data.Name;
    public string ID => _data.ID;
    public UnityEvent OnPick { get; private set; } = new UnityEvent();
    [ContextMenu("Interact")]
    public bool CanInteract(PlayerCharacter playerCharacter) => true;
    public void Interact(PlayerCharacter playerCharacter)
    {
        Pick(playerCharacter);
    }
    public virtual void Pick(PlayerCharacter playerCharacter)
    {
        ItemData newData = new ItemData(_data.ID, _data.Name);
        playerCharacter.Inventory.AddItem(newData);
        OnPick?.Invoke();
        Destroy(gameObject);
    }
}
