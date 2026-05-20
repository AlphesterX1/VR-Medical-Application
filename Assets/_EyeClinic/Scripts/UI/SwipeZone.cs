using UnityEngine;
using UnityEngine.EventSystems;

public class SwipeZone : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Swipe Output")]
    [Tooltip("The raw X/Y delta of the thumb swipe. Read this in your Player script.")]
    public Vector2 swipeDelta;

    private bool isTouching = false;
    private int touchFingerId = -1;
    private Vector2 lastPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        
        if (!isTouching)
        {
            isTouching = true;
            touchFingerId = eventData.pointerId;
            lastPosition = eventData.position;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
       
        if (isTouching && eventData.pointerId == touchFingerId)
        {
            
            swipeDelta = eventData.position - lastPosition;
            lastPosition = eventData.position;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == touchFingerId)
        {
            isTouching = false;
            touchFingerId = -1;
            swipeDelta = Vector2.zero; 
        }
    }

    private void OnDisable()
    {
        isTouching = false;
        swipeDelta = Vector2.zero;
    }
}