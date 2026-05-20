using UnityEngine;

public class SlitLamp : MonoBehaviour, IInteractable
{
    [Header("World Space UI")]
    public GameObject infoCard; // Drag your World Space Canvas here
    private Transform playerCamera;

    private void Start()
    {
        infoCard.SetActive(false); // Hide the card on start
        playerCamera = Camera.main.transform;
    }

    private void Update()
    {
        // If the card is visible, make it constantly face the player (Billboarding)
        if (infoCard.activeSelf)
        {
            infoCard.transform.LookAt(infoCard.transform.position + playerCamera.rotation * Vector3.forward, playerCamera.rotation * Vector3.up);
        }
    }

    public void OnFocus()
    {
        infoCard.SetActive(true); // Player looked at me! Show the card.
    }

    public void OnLoseFocus()
    {
        infoCard.SetActive(false); // Player looked away. Hide it.
    }

    public void Interact()
    {

        infoCard.SetActive(false);
        InspectionManager.Instance.StartInspection(transform, 0.3f);
    }

    public string GetInteractionPrompt() { return "Inspect Slit Lamp"; }
}