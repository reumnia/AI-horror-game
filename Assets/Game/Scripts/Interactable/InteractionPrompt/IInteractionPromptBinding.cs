public interface IInteractionPromptBinding
{
    bool TryGetPrompt(out InteractionPromptRequest request);
}
