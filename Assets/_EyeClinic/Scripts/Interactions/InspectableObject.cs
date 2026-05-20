using UnityEngine;

[RequireComponent(typeof(Collider))]
public class InspectableObject : MonoBehaviour, IInteractable
{
    public string GetInteractionPrompt()
    {
        return "Tap to Inspect";
    }

    public void Interact()
    {
        InspectionManager.Instance.StartInspection(this.transform);
    }

    public void OnFocus(){}
    public void OnLoseFocus(){}
}