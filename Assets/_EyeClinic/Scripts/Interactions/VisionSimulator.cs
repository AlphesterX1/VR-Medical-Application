using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class VisionSimulator : MonoBehaviour, IInteractable
{
    [Header("Post-Processing Settings")]
    [Tooltip("Drag the VisionSimulatorVolume here")]
    public Volume visionVolume;
    public float transitionSpeed = 3f;

    private bool isSimulating = false;
    private Coroutine transitionCoroutine;
    private MeshRenderer meshRenderer;
    private Color originalColor;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null) 
        {
            originalColor = meshRenderer.material.color;
        }

        
        if (visionVolume != null) 
        {
            visionVolume.weight = 0f;
        }
    }

    public void Interact()
    {
        if (visionVolume == null) return;

        isSimulating = !isSimulating;
        
    
        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(TransitionVolume(isSimulating ? 1f : 0f));
    }

    private IEnumerator TransitionVolume(float targetWeight)
    {
        while (Mathf.Abs(visionVolume.weight - targetWeight) > 0.01f)
        {
            visionVolume.weight = Mathf.Lerp(visionVolume.weight, targetWeight, Time.deltaTime * transitionSpeed);
            yield return null; 
        }
        
        visionVolume.weight = targetWeight;
    }

    public void OnFocus()
    {
        if (meshRenderer != null) meshRenderer.material.color = Color.yellow;
    }

    public void OnLoseFocus()
    {
        if (meshRenderer != null) meshRenderer.material.color = originalColor;
    }

    public string GetInteractionPrompt()
    {
        return isSimulating ? "Remove Vision Simulator" : "Simulate Cataracts & Glaucoma";
    }
}