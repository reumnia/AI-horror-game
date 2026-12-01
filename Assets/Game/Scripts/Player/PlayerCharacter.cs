using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] public PlayerCharacterMovement _movement;
    [SerializeField] public PlayerStamina _stamina;
    [SerializeField] public InventoryManager _inventory;

    public PlayerCharacterMovement Movement => _movement;
    public PlayerStamina Stamina => _stamina;
    public InventoryManager Inventory => _inventory;
}
