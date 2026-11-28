using UnityEngine;

public class ItemInventory : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField] private string _name;
    public string Name => _name;
    public void Interact()
    {
        Pickup();
    }
}
