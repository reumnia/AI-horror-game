using UnityEngine;

public interface IInteractable
{
    public string Name { get; }
    public bool CanInteract(PlayerCharacter playerCharacter);
    public void Interact(PlayerCharacter playerCharacter);
}
