using UnityEngine;

public class HorrorInteractionPromptBinding : MonoBehaviour, IInteractionPromptBinding
{
    [SerializeField] private InteractDetector _detector;
    [SerializeField] private PlayerCharacter _player;

    private IInteractable _cachedTarget;
    private InteractionPromptOverride _cachedOverride;

    public bool TryGetPrompt(out InteractionPromptRequest request)
    {
        request = default;

        if (_detector == null || _player == null || _player.IsDead)
        {
            return false;
        }

        IInteractable target = _detector.Detected;
        if (target == null)
        {
            return false;
        }

        if (target is Object unityObject && unityObject == null)
        {
            return false;
        }

        RefreshOverride(target);

        switch (target)
        {
            case Item item:
                request.Id = item.ID;
                request.Name = item.Name;
                request.ActionId = "pick";
                break;
            case Door door:
                request.Id = door.Name;
                request.Name = door.Name;
                request.ActionId = ResolveDoorAction(door);
                break;
            case HideCloset closet:
                request.Id = closet.Name;
                request.Name = closet.Name;
                request.ActionId = _player.IsHiding ? "hide.exit" : "hide.enter";
                break;
            default:
                request.Id = target.Name;
                request.Name = target.Name;
                request.ActionId = target is IPickable ? "pick" : "use";
                break;
        }

        if (!(target is Door) && !target.CanInteract(_player))
        {
            return false;
        }

        if (_cachedOverride != null)
        {
            _cachedOverride.Apply(ref request);
        }
        return true;
    }

    private string ResolveDoorAction(Door door)
    {
        if (door.IsLocked)
        {
            bool hasKey = _player.Inventory.CheckItemExists(door.KeyID);
            return hasKey ? "door.unlock" : "door.locked";
        }
        return door.IsOpen ? "door.close" : "door.open";
    }

    private void RefreshOverride(IInteractable target)
    {
        if (ReferenceEquals(target, _cachedTarget))
        {
            return;
        }

        _cachedTarget = target;
        Component component = target as Component;
        _cachedOverride = component != null ? component.GetComponentInParent<InteractionPromptOverride>() : null;
    }
}
