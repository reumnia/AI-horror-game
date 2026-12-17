using UnityEngine;

public class InteractionPromptOverride : MonoBehaviour
{
    [SerializeField] private string _id;
    [SerializeField] private string _displayName;
    [SerializeField] private string _actionId;

    public void Apply(ref InteractionPromptRequest request)
    {
        if (!string.IsNullOrEmpty(_id))
        {
            request.Id = _id;
        }
        if (!string.IsNullOrEmpty(_displayName))
        {
            request.Name = _displayName;
        }
        if (!string.IsNullOrEmpty(_actionId))
        {
            request.ActionId = _actionId;
        }
    }
}
