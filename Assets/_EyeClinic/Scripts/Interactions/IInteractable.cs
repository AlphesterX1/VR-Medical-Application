public interface IInteractable
{
    void Interact();
    string GetInteractionPrompt();
    
    void OnFocus();
    void OnLoseFocus();
}