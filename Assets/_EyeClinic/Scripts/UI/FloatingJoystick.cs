using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI References")]
    public RectTransform joystickBackground;
    [Tooltip("The actual knob that moves")]
    public RectTransform joystickKnob;

    [Header("Settings")]
    public float movementRange = 100f;

    public Vector2 InputVector { get; private set; }

    private Canvas parentCanvas;

    private void Start()
    {
        parentCanvas = GetComponentInParent<Canvas>();

        joystickBackground.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
  
        joystickBackground.gameObject.SetActive(true);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.transform as RectTransform,
            eventData.position,
            parentCanvas.worldCamera,
            out Vector2 localPoint);

        joystickBackground.localPosition = localPoint;
        
        joystickKnob.anchoredPosition = Vector2.zero;
        InputVector = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
    
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

       
        Vector2 clampedPosition = Vector2.ClampMagnitude(localPoint, movementRange);
        joystickKnob.anchoredPosition = clampedPosition;

        
        InputVector = clampedPosition / movementRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       
        joystickBackground.gameObject.SetActive(false);
        InputVector = Vector2.zero;
        joystickKnob.anchoredPosition = Vector2.zero;
    }
}